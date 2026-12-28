using System.Reflection;
using System.Runtime.InteropServices;
using ShorelandsCatalogue;
static void Check(bool value,string label){if(!value)throw new Exception(label);Console.WriteLine("PASS "+label);}
using var browser=new Browser(".","https://cosmikoi-catalogue.netlify.app",_=>{});
var flags=BindingFlags.Instance|BindingFlags.NonPublic;
void Field(string name,object value)=>typeof(Browser).GetField(name,flags)!.SetValue(browser,value);
void Message(int code,string value)
{
 var pointer=Marshal.StringToCoTaskMemUTF8(value);
 var memory=Marshal.AllocHGlobal(16);
 try
 {
  Marshal.WriteInt32(memory,1);Marshal.WriteIntPtr(memory,8,pointer);
  typeof(Browser).GetMethod("Dispatch",flags)!.Invoke(browser,new object[]{new Native.CallbackMessage{Id=code,Size=16,Data=memory}});
 }
 finally{Marshal.FreeHGlobal(memory);Marshal.FreeCoTaskMem(pointer);}
}
int Commands()=>Native.Scripts.Count(script=>script.StartsWith("window.__shorelandsPendingCosmetic="));
Field("handle",1u);Field("surface",new IntPtr(1));
browser.ShowCosmetic(545);
Check(Commands()==0,"statue selection waits until the page is ready");
Message(4506,"https://cosmikoi-catalogue.netlify.app/");
Check(Commands()==1&&Native.Scripts.Last().Contains("=545;"),"queued statue selection is delivered once");
Message(4506,"https://cosmikoi-catalogue.netlify.app/");
Check(Commands()==1,"repeated load callbacks do not replay the old statue selection");
int selected=-1;browser.CosmeticSelected+=id=>selected=id;
Message(4508,"ShorelandsCatalogue:select:1825:1");
Check(selected==1825,"catalogue title callback routes the newly selected cosmetic to the statue");
Message(4506,"https://cosmikoi-catalogue.netlify.app/");
Check(Commands()==1,"load completion after catalogue selection cannot overwrite it with the old statue cosmetic");
Message(4508,"ShorelandsCatalogue:select:545:2");
Message(4508,"ShorelandsCatalogue:select:545:3");
Check(selected==545,"repeated catalogue selection remains supported without navigation");
Message(4508,"ShorelandsCatalogue:select:-1:4");
Check(selected==545,"invalid title commands do not change the statue selection");
browser.Reload();Message(4506,"https://cosmikoi-catalogue.netlify.app/");
Check(Commands()==2&&Native.Scripts.Last().Contains("=545;"),"explicit reload restores the latest catalogue choice once");
Message(4506,"https://cosmikoi-catalogue.netlify.app/");
Check(Commands()==2,"further finished callbacks leave the user search untouched");
browser.ShowCosmetic(819);
Check(Commands()==3&&Native.Scripts.Last().Contains("=819;"),"a fresh manual statue click still updates the catalogue immediately");
int colourRequest=-1,cancelled=-1;
browser.PickColourRequested+=id=>colourRequest=id;browser.PickColourCancelled+=id=>cancelled=id;
Message(4508,"ShorelandsCatalogue:pick-colour:7:1");
Check(colourRequest==7,"native colour picker receives the website request");
browser.ColourPickResult(7,"#79aef2",0);
Check(Native.Scripts.Last().Contains("requestId:7,hex:'#79AEF2',code:0"),"sampled RGB colour returns to the matching website request");
browser.ColourPickResult(7,"';alert(1)",0);
Check(Native.Scripts.Last().Contains("hex:null,code:2")&&!Native.Scripts.Last().Contains("alert"),"invalid colours cannot inject browser scripts");
Message(4508,"ShorelandsCatalogue:cancel-colour:7:2");
Check(cancelled==7,"closing a colour editor cancels the matching game picker");
void Navigate(string value)
{
 var pointer=Marshal.StringToCoTaskMemUTF8(value);var memory=Marshal.AllocHGlobal(Marshal.SizeOf<Native.Request>());
 try{Marshal.StructureToPtr(new Native.Request{Browser=1,Url=pointer},memory,false);typeof(Browser).GetMethod("Dispatch",flags)!.Invoke(browser,new object[]{new Native.CallbackMessage{Id=4503,Size=Marshal.SizeOf<Native.Request>(),Data=memory}});}finally{Marshal.FreeHGlobal(memory);Marshal.FreeCoTaskMem(pointer);}
}
foreach(var repo in new[]{"arntorius/ShorelandsMods---Comfort-Modpack","zerfl/ShorelandsMods","zerfl/ShorelandsBillboard"}){
 var url="https://github.com/"+repo;
 var command="ShorelandsCatalogue:github:"+Uri.EscapeDataString(url)+":12";
 var count=UnityEngine.Application.Opened.Count;
 Message(4508,command);Message(4508,command);
 Check(UnityEngine.Application.Opened.Count==count+1&&UnityEngine.Application.Opened.Last()==url,"one external handoff: "+repo);
 Check((bool)typeof(Browser).GetField("pageReady",flags)!.GetValue(browser)!,"overlay remains ready");
}
foreach(var url in new[]{"https://github.com.example.com/a/b","http://github.com/a/b","https://github.com:123/a/b","https://github.com@other.example/a/b","file:///test"})
 Check(!Layout.GitHubTitle("ShorelandsCatalogue:github:"+Uri.EscapeDataString(url)+":3",out _),"reject invalid origin");
const string download="https://cosmikoi-catalogue.netlify.app/downloads/ShorelandsCosmikoiAnalysis-0.3.1.zip";
int openBefore=UnityEngine.Application.Opened.Count;
Navigate(download);Check(Native.LastAllowed==false&&UnityEngine.Application.Opened.Last()==download,"same-origin ZIP downloads are handed to the default browser");
Check((bool)typeof(Browser).GetField("pageReady",flags)!.GetValue(browser)!,"handing off a ZIP keeps the catalogue and statue bridge ready");
Message(4521,download);Check(UnityEngine.Application.Opened.Count==openBefore+2&&UnityEngine.Application.Opened.Last()==download,"new-window download links work with the Steam HTML callback");
Navigate("https://cosmikoi-catalogue.netlify.app/?category=Wisps");Check(Native.LastAllowed==true,"regular catalogue navigation stays inside the game");
Check(Layout.DownloadRequest(download,"https://cosmikoi-catalogue.netlify.app")&&!Layout.DownloadRequest("https://other.test/downloads/a.zip","https://cosmikoi-catalogue.netlify.app")&&!Layout.DownloadRequest("file:///downloads/a.zip","https://cosmikoi-catalogue.netlify.app"),"download routing accepts only HTTPS files on the configured catalogue origin");
Message(4506,"https://cosmikoi-catalogue.netlify.app/");
string DownloadTitle(string url,uint sequence)=>"ShorelandsCatalogue:download:"+Uri.EscapeDataString(url)+":"+sequence;
int beforeBridge=UnityEngine.Application.Opened.Count;
var downloadTitle=DownloadTitle(download,1);
Message(4508,downloadTitle);Message(4508,downloadTitle);
Check(UnityEngine.Application.Opened.Count==beforeBridge+1&&UnityEngine.Application.Opened.Last()==download,"explicit download bridge opens the ZIP once without navigation");
Message(4508,DownloadTitle(download,2));
Check(UnityEngine.Application.Opened.Count==beforeBridge+2,"a fresh click can download the same ZIP again");
Message(4508,DownloadTitle("https://other.test/downloads/a.zip",3));
Message(4508,DownloadTitle("file:///downloads/a.zip",4));
Message(4508,DownloadTitle("https://cosmikoi-catalogue.netlify.app/admin",5));
Message(4508,"ShorelandsCatalogue:download:bad:serial");
Check(UnityEngine.Application.Opened.Count==beforeBridge+2,"download bridge rejects foreign, non-HTTPS and non-ZIP links");
browser.Reload();Message(4508,DownloadTitle(download,3));
Check(UnityEngine.Application.Opened.Count==beforeBridge+2,"download commands are ignored while the page is loading");
Message(4506,"https://cosmikoi-catalogue.netlify.app/");Message(4508,downloadTitle);
Check(UnityEngine.Application.Opened.Count==beforeBridge+3,"a reloaded page can reuse its first download sequence");
var backResults=new List<bool>();browser.BackHandled+=value=>backResults.Add(value);int beforeBack=Native.Scripts.Count;
Check(browser.RequestBack()&&Native.Scripts.Count==beforeBack+1,"back requests ask the loaded website before closing the overlay");string backScript=Native.Scripts.Last();
Check(browser.RequestBack()&&Native.Scripts.Count==beforeBack+1,"repeated back calls while waiting do not close two levels");
Message(4508,"ShorelandsCatalogue:back-root:999:1");Check(backResults.Count==0,"unrelated back replies cannot close the overlay");
Message(4508,"ShorelandsCatalogue:back-handled:1:1");Check(backResults.SequenceEqual(new[]{true}),"a handled detail back keeps the native overlay open");
Message(4508,"ShorelandsCatalogue:back-root:1:2");Check(backResults.Count==1,"duplicate back replies are ignored");
Check(browser.RequestBack(),"a second button press can ask for the next level");Message(4508,"ShorelandsCatalogue:back-root:1:3");Check(backResults.Count==1,"late replies from the previous press are ignored");Message(4508,"ShorelandsCatalogue:back-root:2:4");Check(backResults.SequenceEqual(new[]{true,false}),"only an explicit root reply requests closing the native overlay");
browser.RequestBack();browser.Hide();Message(4508,"ShorelandsCatalogue:back-root:3:5");Check(backResults.Count==2,"hiding the overlay cancels old replies before a later reopening");
browser.RequestBack();UnityEngine.Time.Now=3;Field("initialized",true);browser.Tick();Check(backResults.Last()&&browser.Status.Contains("timed out"),"a missing page reply keeps the overlay open and offers retry or X");
if(args.Length>=1)File.WriteAllText(args[0],backScript);
if(args.Length>=2)File.WriteAllText(args[1],Native.Scripts.First(script=>script.StartsWith("if(!window.__shorelandsBridge)")));
Console.WriteLine("ALL BROWSER REGRESSIONS PASSED");
