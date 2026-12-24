using System;
using System.Runtime.InteropServices;
using System.Text;
namespace ShorelandsCatalogue
{
 internal static class Native
 {
  internal static readonly System.Collections.Generic.List<string> Scripts=new System.Collections.Generic.List<string>();
  const string Dll="ShorelandsCatalogueSteam.dll";
  internal static IntPtr LoadLibraryExW(string path,IntPtr file,uint flags){return default;}
  internal static bool FreeLibrary(IntPtr module){return default;}
  internal static int MessageBoxW(IntPtr owner,string text,string title,uint flags){return default;}
  internal static IntPtr GetActiveWindow(){return default;}
  internal static bool SteamAPI_InitSafe(){return default;}
  internal static void SteamAPI_Shutdown(){}
  internal static int SteamAPI_GetHSteamPipe(){return default;}
  internal static IntPtr SteamAPI_SteamHTMLSurface_v005(){return default;}
  internal static void SteamAPI_ManualDispatch_Init(){}
  internal static void SteamAPI_ManualDispatch_RunFrame(int pipe){}
  internal static bool SteamAPI_ManualDispatch_GetNextCallback(int pipe,out CallbackMessage message){message=default;return default;}
  internal static void SteamAPI_ManualDispatch_FreeLastCallback(int pipe){}
  internal static bool SteamAPI_ManualDispatch_GetAPICallResult(int pipe,ulong call,IntPtr result,int size,int expected,out bool failed){failed=default;return default;}
  internal static bool SteamAPI_ISteamHTMLSurface_Init(IntPtr surface){return default;}
  internal static bool SteamAPI_ISteamHTMLSurface_Shutdown(IntPtr surface){return default;}
  internal static ulong SteamAPI_ISteamHTMLSurface_CreateBrowser(IntPtr surface,string agent,string css){return default;}
  internal static void SteamAPI_ISteamHTMLSurface_RemoveBrowser(IntPtr surface,uint browser){}
  internal static void SteamAPI_ISteamHTMLSurface_LoadURL(IntPtr surface,uint browser,string url,string post){}
  internal static void SteamAPI_ISteamHTMLSurface_ExecuteJavascript(IntPtr surface,uint browser,string script){Scripts.Add(script);}
  internal static void SteamAPI_ISteamHTMLSurface_SetSize(IntPtr surface,uint browser,uint width,uint height){}
  internal static void SteamAPI_ISteamHTMLSurface_Reload(IntPtr surface,uint browser){}
  internal static void SteamAPI_ISteamHTMLSurface_SetBackgroundMode(IntPtr surface,uint browser,bool background){}
  internal static void SteamAPI_ISteamHTMLSurface_SetKeyFocus(IntPtr surface,uint browser,bool focus){}
  internal static bool? LastAllowed;internal static void SteamAPI_ISteamHTMLSurface_AllowStartRequest(IntPtr surface,uint browser,bool allowed){LastAllowed=allowed;}
  internal static void SteamAPI_ISteamHTMLSurface_JSDialogResponse(IntPtr surface,uint browser,bool accepted){}
  internal static void SteamAPI_ISteamHTMLSurface_FileLoadDialogResponse(IntPtr surface,uint browser,IntPtr paths){}
  internal static void SteamAPI_ISteamHTMLSurface_MouseMove(IntPtr surface,uint browser,int x,int y){}
  internal static void SteamAPI_ISteamHTMLSurface_MouseDown(IntPtr surface,uint browser,int button){}
  internal static void SteamAPI_ISteamHTMLSurface_MouseUp(IntPtr surface,uint browser,int button){}
  internal static void SteamAPI_ISteamHTMLSurface_MouseWheel(IntPtr surface,uint browser,int delta){}
  internal static void SteamAPI_ISteamHTMLSurface_KeyDown(IntPtr surface,uint browser,uint key,int modifiers,bool system){}
  internal static void SteamAPI_ISteamHTMLSurface_KeyUp(IntPtr surface,uint browser,uint key,int modifiers){}
  internal static void SteamAPI_ISteamHTMLSurface_KeyChar(IntPtr surface,uint browser,uint character,int modifiers){}
  internal static void SteamAPI_ISteamHTMLSurface_CopyToClipboard(IntPtr surface,uint browser){}
  internal static void SteamAPI_ISteamHTMLSurface_PasteFromClipboard(IntPtr surface,uint browser){}
  [StructLayout(LayoutKind.Sequential,Pack=8)]internal struct CallbackMessage{internal int User,Id;internal IntPtr Data;internal int Size;}
  [StructLayout(LayoutKind.Sequential,Pack=8)]internal struct CallComplete{internal ulong Call;internal int Callback,Size;}
  [StructLayout(LayoutKind.Sequential,Pack=8)]internal struct Paint{internal uint Browser;internal IntPtr Bgra;internal uint Width,Height,X,Y,UpdateWidth,UpdateHeight,ScrollX,ScrollY;internal float Scale;internal uint Serial;}
  [StructLayout(LayoutKind.Sequential,Pack=8)]internal struct Request{internal uint Browser;internal IntPtr Url,Target,Post;[MarshalAs(UnmanagedType.I1)]internal bool Redirect;}
  [StructLayout(LayoutKind.Sequential,Pack=8)]internal struct TextMessage{internal uint Browser;internal IntPtr Text;}
  internal static string Text(IntPtr pointer)
  {
   if(pointer==IntPtr.Zero)return "";
   int length=0;while(length<16384&&Marshal.ReadByte(pointer,length)!=0)length++;
   var bytes=new byte[length];Marshal.Copy(pointer,bytes,0,length);return Encoding.UTF8.GetString(bytes);
  }
 }
}
namespace UnityEngine{internal static class Time{internal static double Now;internal static double realtimeSinceStartupAsDouble=>Now;}internal static class Application{internal static readonly System.Collections.Generic.List<string> Opened=new System.Collections.Generic.List<string>();internal static void OpenURL(string address){Opened.Add(address);}}}
namespace ShorelandsCatalogue{internal static class FilePicker{internal static string Open()=>null;}}
