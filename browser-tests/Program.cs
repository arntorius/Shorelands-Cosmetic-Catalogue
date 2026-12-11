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
Console.WriteLine("ALL 14 BROWSER REGRESSIONS PASSED");
