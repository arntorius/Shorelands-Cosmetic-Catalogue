using System;
using System.Runtime.InteropServices;
using System.Text;
namespace ShorelandsCatalogue
{
 internal static class Native
 {
  const string Dll="ShorelandsCatalogueSteam.dll";
  [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)]internal static extern IntPtr LoadLibraryExW(string path,IntPtr file,uint flags);
  [DllImport("kernel32")]internal static extern bool FreeLibrary(IntPtr module);
  [DllImport("user32",CharSet=CharSet.Unicode)]internal static extern int MessageBoxW(IntPtr owner,string text,string title,uint flags);
  [DllImport("user32")]internal static extern IntPtr GetActiveWindow();
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)][return:MarshalAs(UnmanagedType.I1)]internal static extern bool SteamAPI_InitSafe();
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_Shutdown();
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern int SteamAPI_GetHSteamPipe();
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr SteamAPI_SteamHTMLSurface_v005();
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ManualDispatch_Init();
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ManualDispatch_RunFrame(int pipe);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)][return:MarshalAs(UnmanagedType.I1)]internal static extern bool SteamAPI_ManualDispatch_GetNextCallback(int pipe,out CallbackMessage message);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ManualDispatch_FreeLastCallback(int pipe);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)][return:MarshalAs(UnmanagedType.I1)]internal static extern bool SteamAPI_ManualDispatch_GetAPICallResult(int pipe,ulong call,IntPtr result,int size,int expected,[MarshalAs(UnmanagedType.I1)]out bool failed);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)][return:MarshalAs(UnmanagedType.I1)]internal static extern bool SteamAPI_ISteamHTMLSurface_Init(IntPtr surface);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)][return:MarshalAs(UnmanagedType.I1)]internal static extern bool SteamAPI_ISteamHTMLSurface_Shutdown(IntPtr surface);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern ulong SteamAPI_ISteamHTMLSurface_CreateBrowser(IntPtr surface,[MarshalAs(UnmanagedType.LPUTF8Str)]string agent,[MarshalAs(UnmanagedType.LPUTF8Str)]string css);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_RemoveBrowser(IntPtr surface,uint browser);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_LoadURL(IntPtr surface,uint browser,[MarshalAs(UnmanagedType.LPUTF8Str)]string url,[MarshalAs(UnmanagedType.LPUTF8Str)]string post);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_ExecuteJavascript(IntPtr surface,uint browser,[MarshalAs(UnmanagedType.LPUTF8Str)]string script);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_SetSize(IntPtr surface,uint browser,uint width,uint height);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_Reload(IntPtr surface,uint browser);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_SetBackgroundMode(IntPtr surface,uint browser,[MarshalAs(UnmanagedType.I1)]bool background);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_SetKeyFocus(IntPtr surface,uint browser,[MarshalAs(UnmanagedType.I1)]bool focus);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_AllowStartRequest(IntPtr surface,uint browser,[MarshalAs(UnmanagedType.I1)]bool allowed);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_JSDialogResponse(IntPtr surface,uint browser,[MarshalAs(UnmanagedType.I1)]bool accepted);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_FileLoadDialogResponse(IntPtr surface,uint browser,IntPtr paths);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_MouseMove(IntPtr surface,uint browser,int x,int y);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_MouseDown(IntPtr surface,uint browser,int button);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_MouseUp(IntPtr surface,uint browser,int button);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_MouseWheel(IntPtr surface,uint browser,int delta);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_KeyDown(IntPtr surface,uint browser,uint key,int modifiers,[MarshalAs(UnmanagedType.I1)]bool system);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_KeyUp(IntPtr surface,uint browser,uint key,int modifiers);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_KeyChar(IntPtr surface,uint browser,uint character,int modifiers);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_CopyToClipboard(IntPtr surface,uint browser);
  [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]internal static extern void SteamAPI_ISteamHTMLSurface_PasteFromClipboard(IntPtr surface,uint browser);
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
