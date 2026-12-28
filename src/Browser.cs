using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
namespace ShorelandsCatalogue
{
 internal sealed class Browser : IDisposable
 {
  readonly string directory,home;
  readonly Action<string> log;
  IntPtr module,surface;
  int pipe;
  uint handle,width=1000,height=650;
  ulong pending;
  int selectedCosmetic=-1,queuedCosmetic=-1,backSequence,backPending;double backDeadline;
  string lastDownloadTitle;
  bool pageReady,builder;
  public bool InBuilder=>visible&&pageReady&&builder;
  public event Action<string> BuilderRequest;
  public void ConfirmRecipe(string token,string list,int total,int free,bool extra,bool deposit=false){
   if(!InBuilder)return;
   using(var reader=new StreamReader(typeof(Browser).Assembly.GetManifestResourceStream("confirm.js"))){
    var encoded=Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(list));
    Script("("+reader.ReadToEnd()+")('"+token+"','"+encoded+"',"+total+","+free+","+(extra?"true":"false")+","+(deposit?"true":"false")+");");
   }
  }
  public void DismissRecipe(){
   if(builder)Script("document.getElementById('koi-confirm-recipe')?.remove()");
  }
  public void BuilderReply(string message,bool busy,string inventory){
   if(InBuilder)Script("window.dispatchEvent(new CustomEvent('koi-reply',{detail:{message:'"+message+"',busy:"+(busy?"true":"false")+",counts:"+inventory+"}}));");
  }
  bool initialized,surfaceReady,visible;
  double deadline,nextPump;
  public event Action<IntPtr,uint,uint> Paint;
  public event Action<bool> FocusChanged;
  public event Action<int> CosmeticSelected;
  public event Action<bool> BackHandled;
  public event Action<int> PickColourRequested;
  public event Action<int> PickColourCancelled;
  public string Status {get;private set;}="Ready";
  public uint Width=>width;
  public uint Height=>height;
  public bool Ready=>handle!=0;
  public Browser(string directory,string home,Action<string> log){this.directory=directory;this.home=home;this.log=log;}
  public void Open(uint w,uint h)
  {
   visible=true;width=w;height=h;
   if(handle!=0){Native.SteamAPI_ISteamHTMLSurface_SetBackgroundMode(surface,handle,false);Resize(w,h);return;}
   if(pending!=0)return;
   try
   {
    if(module==IntPtr.Zero)
    {
     module=Native.LoadLibraryExW(Path.Combine(directory,"ShorelandsCatalogueSteam.dll"),IntPtr.Zero,8);
     if(module==IntPtr.Zero)throw new InvalidOperationException("The bundled browser interface could not be loaded (Windows error "+Marshal.GetLastWin32Error()+").");
    }
    if(!initialized)
    {
     var prior=Environment.GetEnvironmentVariable("SteamAppId");
     if(string.IsNullOrEmpty(prior))Environment.SetEnvironmentVariable("SteamAppId","5408810");
     try{if(!Native.SteamAPI_InitSafe())throw new InvalidOperationException("Steam could not initialize. Start Shorelands Playtest through Steam and keep Steam running.");}
     finally{if(string.IsNullOrEmpty(prior))Environment.SetEnvironmentVariable("SteamAppId",prior);}
     initialized=true;Native.SteamAPI_ManualDispatch_Init();pipe=Native.SteamAPI_GetHSteamPipe();surface=Native.SteamAPI_SteamHTMLSurface_v005();
     if(pipe==0||surface==IntPtr.Zero)throw new InvalidOperationException("Steam HTML Surface is not available in this Steam session.");
    }
    if(!surfaceReady){if(!Native.SteamAPI_ISteamHTMLSurface_Init(surface))throw new InvalidOperationException("Steam HTML Surface could not initialize.");surfaceReady=true;}
    pending=Native.SteamAPI_ISteamHTMLSurface_CreateBrowser(surface,"ShorelandsCatalogue/0.4.1","");
    if(pending==0)throw new InvalidOperationException("Steam did not create a browser.");
    deadline=Time.realtimeSinceStartupAsDouble+25;Status="Connecting…";
   }
   catch(Exception e){Status=e.Message;log("Browser startup: "+e.GetType().Name+": "+e.Message);pending=0;}
  }
  public void Hide(){DismissRecipe();backPending=0;visible=false;Focus(false);if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_SetBackgroundMode(surface,handle,true);}
  public void Resize(uint w,uint h){if(!Layout.ValidSize(w,h))return;width=w;height=h;if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_SetSize(surface,handle,w,h);}
  public void Reload(){lastDownloadTitle=null;backPending=0;if(handle!=0){queuedCosmetic=selectedCosmetic;pageReady=false;Status="Loading…";Native.SteamAPI_ISteamHTMLSurface_Reload(surface,handle);}else Open(width,height);}
  public void Tick()
  {
   if(!initialized||surface==IntPtr.Zero)return;
   var now=Time.realtimeSinceStartupAsDouble;
   if(backPending!=0&&now>backDeadline){backPending=0;Status="Back request timed out. Retry, or use X to close the window.";BackHandled?.Invoke(true);}
   if(pending!=0&&now>deadline){pending=0;Status="The browser did not respond. Use Reload to retry.";}
   if(now<nextPump)return;nextPump=now+(visible?0.05:0.2);
   try
   {
    Native.SteamAPI_ManualDispatch_RunFrame(pipe);
    int count=0;
    while(count++<512&&Native.SteamAPI_ManualDispatch_GetNextCallback(pipe,out var message))
    {
     try{Dispatch(message);}finally{Native.SteamAPI_ManualDispatch_FreeLastCallback(pipe);}
    }
   }
   catch(Exception e){Status="Browser error. Use Reload to retry.";log("Browser callback: "+e.GetType().Name+": "+e.Message);Focus(false);}
  }
  void Dispatch(Native.CallbackMessage message)
  {
   if(message.Data==IntPtr.Zero)return;
   if(message.Id==703&&message.Size>=16)
   {
    var done=Marshal.PtrToStructure<Native.CallComplete>(message.Data);
    if(done.Call!=pending||done.Callback!=4501||done.Size!=4)return;
    var result=Marshal.AllocHGlobal(4);
    try{if(Native.SteamAPI_ManualDispatch_GetAPICallResult(pipe,done.Call,result,4,4501,out var failed)&&!failed)Created((uint)Marshal.ReadInt32(result));else{pending=0;Status="Steam failed to create the browser.";}}
    finally{Marshal.FreeHGlobal(result);}return;
   }
   if(message.Id==4501&&message.Size>=4){Created((uint)Marshal.ReadInt32(message.Data));return;}
   if(message.Size<4||handle==0||(uint)Marshal.ReadInt32(message.Data)!=handle)return;
   switch(message.Id)
   {
    case 4502:
     if(message.Size<Marshal.SizeOf<Native.Paint>())return;
     var paint=Marshal.PtrToStructure<Native.Paint>(message.Data);
     if(visible&&paint.Bgra!=IntPtr.Zero&&Layout.ValidSize(paint.Width,paint.Height)){Paint?.Invoke(paint.Bgra,paint.Width,paint.Height);Status="";}
     break;
    case 4503:
     if(message.Size<Marshal.SizeOf<Native.Request>())return;
     var request=Marshal.PtrToStructure<Native.Request>(message.Data);var address=Native.Text(request.Url);
     if(Layout.CosmeticRequest(address,home,out var id)){Native.SteamAPI_ISteamHTMLSurface_AllowStartRequest(surface,handle,false);SelectedInCatalogue(id);break;}
     if(Layout.DownloadRequest(address,home)){Native.SteamAPI_ISteamHTMLSurface_AllowStartRequest(surface,handle,false);External(address);break;}
     var allowed=Layout.AllowedUrl(address,home);
     if(allowed&&address!="about:blank"){pageReady=false;lastDownloadTitle=null;}Native.SteamAPI_ISteamHTMLSurface_AllowStartRequest(surface,handle,allowed);
     if(!allowed)External(address);
     break;
    case 4504:pageReady=false;handle=0;pending=0;Status="Browser closed. Use Reload to reopen.";Focus(false);break;
    case 4506:
     Status="";
     if(message.Size>=16&&Layout.AllowedUrl(Native.Text(Marshal.ReadIntPtr(message.Data,8)),home))
     {
      pageReady=true;
      builder=Uri.TryCreate(Native.Text(Marshal.ReadIntPtr(message.Data,8)),UriKind.Absolute,out var page)&&page.AbsolutePath=="/builder.html";
      if(builder)Script("window.__koiInventory=true;(function(){var form=document.getElementById('packForm'),disconnect=document.getElementById('disconnect');if(form){form.hidden=true;form.style.setProperty('display','none','important');if(disconnect&&!disconnect.hidden)disconnect.click()}document.querySelectorAll('#guide p').forEach(function(p){if(p.textContent.includes('Dunkbin backpack'))p.textContent=p.textContent.replace('Load your Dunkbin backpack','Use Sync my statue');if(p.textContent.includes('Backpacks are remembered'))p.textContent='Use duplicates allows up to four copies per cosmetic. Sync my statue includes your backpack and hotbar.'});var s=document.getElementById('sync');if(!s||document.getElementById('deposit-all'))return;var b=document.createElement('button'),n=0;b.type='button';b.id='deposit-all';b.textContent='Deposit all';b.disabled=s.disabled;s.after(b);b.onclick=function(){if(!s.disabled)document.title='KoiRecipe:deposit:'+(++n)};window.addEventListener('koi-reply',function(e){b.disabled=!!e.detail.busy})})();window.dispatchEvent(new Event('koi-ready'));");
      Script("if(!window.__shorelandsBridge){window.__shorelandsBridge=true;var serial=0;window.addEventListener('click',function(e){var a=e.target&&e.target.closest?e.target.closest('a[href]'):null;if(!a||e.button!==0||e.defaultPrevented)return;try{var u=new URL(a.href,location.href);if(u.origin==='https://github.com'){e.preventDefault();e.stopImmediatePropagation();if(u.username||u.password||!e.isTrusted)return;serial=(serial+1)>>>0;document.title='ShorelandsCatalogue:github:'+encodeURIComponent(u.href)+':'+serial;return;}if(u.protocol!=='https:'||u.origin!==location.origin||u.username||u.password||u.pathname.indexOf('/downloads/')!==0||!(/\\.zip$/i).test(u.pathname))return;e.preventDefault();e.stopImmediatePropagation();serial=(serial+1)>>>0;document.title='ShorelandsCatalogue:download:'+encodeURIComponent(u.href)+':'+serial;}catch(error){}},true);window.addEventListener('shorelands-cosmetic-selected',function(e){var id=e.detail&&e.detail.id;if(Number.isInteger(id)&&id>=0&&id<=2147483647){serial=(serial+1)>>>0;document.title='ShorelandsCatalogue:select:'+id+':'+serial;}});window.addEventListener('shorelands-pick-colour',function(e){var id=e.detail&&e.detail.requestId;if(Number.isInteger(id)&&id>=0&&id<=2147483647){serial=(serial+1)>>>0;document.title='ShorelandsCatalogue:pick-colour:'+id+':'+serial;}});window.addEventListener('shorelands-cancel-colour-pick',function(e){var id=e.detail&&e.detail.requestId;if(Number.isInteger(id)&&id>=0&&id<=2147483647){serial=(serial+1)>>>0;document.title='ShorelandsCatalogue:cancel-colour:'+id+':'+serial;}});}window.__shorelandsFeatures={colourPicker:true};window.dispatchEvent(new Event('shorelands-bridge-ready')); ");
      SendSelection();
     }
     break;
    case 4508:
     if(pageReady&&message.Size>=16)
     {
      var title=Native.Text(Marshal.ReadIntPtr(message.Data,8));
      if(InBuilder&&title!=null&&title.Length<210&&title.StartsWith("KoiRecipe:",StringComparison.Ordinal)){
       var parts=title.Split(':');if(parts.Length==3&&uint.TryParse(parts[2],out var serial))BuilderRequest?.Invoke(parts[1]);
      }
      else if(Layout.DownloadTitle(title,home,out var download)||Layout.GitHubTitle(title,out download)){if(title!=lastDownloadTitle){lastDownloadTitle=title;External(download);}}
      else if(Layout.CosmeticTitle(title,out var titleId))SelectedInCatalogue(titleId);
      else if(Layout.ColourRequestTitle(title,out var colourRequest)){if(PickColourRequested!=null)PickColourRequested.Invoke(colourRequest);else ColourPickResult(colourRequest,null,1);}
      else if(Layout.ColourCancelTitle(title,out var cancelledRequest))PickColourCancelled?.Invoke(cancelledRequest);
      else if(Layout.BackHandledTitle(title,out var handledRequest))FinishBack(handledRequest,true);
      else if(Layout.BackRootTitle(title,out var rootRequest))FinishBack(rootRequest,false);
     }
     break;
    case 4507:case 4521:
     if(message.Size>=16)External(Native.Text(Marshal.ReadIntPtr(message.Data,8)));
     break;
    case 4514:case 4515:
     if(message.Size<Marshal.SizeOf<Native.TextMessage>())return;
     var text=Marshal.PtrToStructure<Native.TextMessage>(message.Data);
     bool confirm=message.Id==4515;
     int choice=Native.MessageBoxW(Native.GetActiveWindow(),Native.Text(text.Text),"Cosmikoi Catalogue",confirm?0x24u:0x40u);
     Native.SteamAPI_ISteamHTMLSurface_JSDialogResponse(surface,handle,!confirm||choice==6);
     break;
    case 4516:
     string selected=FilePicker.Open();IntPtr pointer=IntPtr.Zero,array=Marshal.AllocHGlobal(IntPtr.Size*2);Marshal.WriteIntPtr(array,IntPtr.Zero);Marshal.WriteIntPtr(array,IntPtr.Size,IntPtr.Zero);
     try
     {
      if(selected!=null){var bytes=System.Text.Encoding.UTF8.GetBytes(selected+"\0");pointer=Marshal.AllocHGlobal(bytes.Length);Marshal.Copy(bytes,0,pointer,bytes.Length);Marshal.WriteIntPtr(array,pointer);}
      Native.SteamAPI_ISteamHTMLSurface_FileLoadDialogResponse(surface,handle,array);
     }finally{if(array!=IntPtr.Zero)Marshal.FreeHGlobal(array);if(pointer!=IntPtr.Zero)Marshal.FreeHGlobal(pointer);}
     break;
   }
  }
  void Created(uint browser)
  {
   if(browser==0||handle!=0)return;
   handle=browser;queuedCosmetic=selectedCosmetic;pending=0;Resize(width,height);Native.SteamAPI_ISteamHTMLSurface_SetBackgroundMode(surface,handle,!visible);Native.SteamAPI_ISteamHTMLSurface_LoadURL(surface,handle,home,"");Status="Loading catalogue…";
  }
  void Script(string script){if(handle!=0&&pageReady)Native.SteamAPI_ISteamHTMLSurface_ExecuteJavascript(surface,handle,script);}
  void SelectedInCatalogue(int id){selectedCosmetic=id;queuedCosmetic=-1;CosmeticSelected?.Invoke(id);}
  public void ShowCosmetic(int id){if(id<0)return;selectedCosmetic=id;queuedCosmetic=id;SendSelection();}
  void SendSelection()
  {
   if(queuedCosmetic<0||handle==0||!pageReady)return;
   var id=queuedCosmetic;queuedCosmetic=-1;
   Script("window.__shorelandsPendingCosmetic="+id.ToString(System.Globalization.CultureInfo.InvariantCulture)+";window.dispatchEvent(new CustomEvent('shorelands-select-cosmetic',{detail:{id:window.__shorelandsPendingCosmetic}}));");
  }
  public bool RequestBack()
  {
   if(backPending!=0)return true;
   if(handle==0||!pageReady)return false;
   backSequence=backSequence==int.MaxValue?1:backSequence+1;backPending=backSequence;backDeadline=Time.realtimeSinceStartupAsDouble+2;
   Script("(function(){var handled=false;try{if(typeof window.__shorelandsHandleBack==='function'){handled=window.__shorelandsHandleBack()===true;}else{var dialogs=document.querySelectorAll('dialog[open]');var dialog=dialogs.length?dialogs[dialogs.length-1]:null;if(dialog){var cancel=new Event('cancel',{cancelable:true});if(dialog.dispatchEvent(cancel))dialog.close();handled=true;}}}catch(error){handled=true;}window.__shorelandsBackSerial=((window.__shorelandsBackSerial||0)+1)>>>0;document.title='ShorelandsCatalogue:back-'+(handled?'handled:':'root:')+'"+backPending.ToString(System.Globalization.CultureInfo.InvariantCulture)+"'+':'+window.__shorelandsBackSerial;})();");return true;
  }
  void FinishBack(int request,bool handled){if(request!=backPending||backPending==0)return;backPending=0;BackHandled?.Invoke(handled);}
  public void ColourPickResult(int request,string hex,int code)
  {
   if(request<0)return;
   var colour=Layout.ValidColour(hex)?"'"+hex.ToUpperInvariant()+"'":"null";
   Script("window.dispatchEvent(new CustomEvent('shorelands-colour-picked',{detail:{requestId:"+request.ToString(System.Globalization.CultureInfo.InvariantCulture)+",hex:"+colour+",code:"+(code==0&&colour!="null"?"0":code==1?"1":"2")+"}}));");
  }
  public void StatueResult(int code)
  {
   Script("window.dispatchEvent(new CustomEvent('shorelands-statue-result',{detail:{code:"+code.ToString(System.Globalization.CultureInfo.InvariantCulture)+"}}));");
  }
  void External(string address)
  {
   if(Uri.TryCreate(address,UriKind.Absolute,out var uri)&&(uri.Scheme=="https"||uri.Scheme=="mailto"))Application.OpenURL(address);
  }
  public void Focus(bool on){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_SetKeyFocus(surface,handle,on);FocusChanged?.Invoke(on);}
  public void Move(int x,int y){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_MouseMove(surface,handle,x,y);}
  public void Down(int button){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_MouseDown(surface,handle,button);}
  public void Up(int button){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_MouseUp(surface,handle,button);}
  public void Wheel(int amount){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_MouseWheel(surface,handle,amount);}
  public void Key(uint key,int modifiers,bool down){if(handle==0)return;if(down)Native.SteamAPI_ISteamHTMLSurface_KeyDown(surface,handle,key,modifiers,false);else Native.SteamAPI_ISteamHTMLSurface_KeyUp(surface,handle,key,modifiers);}
  public void Character(char c,int modifiers){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_KeyChar(surface,handle,c,modifiers);}
  public void Copy(){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_CopyToClipboard(surface,handle);}
  public void Paste(){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_PasteFromClipboard(surface,handle);}
  public void Dispose()
  {
   Focus(false);
   try{if(surfaceReady&&surface!=IntPtr.Zero){if(handle!=0)Native.SteamAPI_ISteamHTMLSurface_RemoveBrowser(surface,handle);Native.SteamAPI_ISteamHTMLSurface_Shutdown(surface);}if(initialized)Native.SteamAPI_Shutdown();}
   catch(Exception e){log("Browser shutdown: "+e.GetType().Name);}
   backPending=0;handle=0;pending=0;surface=IntPtr.Zero;initialized=false;surfaceReady=false;
  }
 }
}
