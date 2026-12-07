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
Console.WriteLine("ALL 10 BROWSER REGRESSIONS PASSED");
