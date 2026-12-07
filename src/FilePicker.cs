using System;
using System.Runtime.InteropServices;
using System.Text;
namespace ShorelandsCatalogue
{
 internal static class FilePicker
 {
  [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]sealed class OpenFile
  {
   internal int Size=Marshal.SizeOf<OpenFile>();internal IntPtr Owner=Native.GetActiveWindow(),Instance;
   [MarshalAs(UnmanagedType.LPWStr)]internal string Filter="Catalogue files\0*.csv;*.json\0All files\0*.*\0\0";
   internal IntPtr Custom;internal int CustomSize,FilterIndex=1;
   internal StringBuilder File=new StringBuilder(32768);internal int FileSize=32768;
   internal IntPtr TitleBuffer;internal int TitleSize;internal string InitialDirectory,Title="Import catalogue";
   internal int Flags=0x00080000|0x00001000|0x00000800|0x00000008;
   internal short FileOffset,ExtensionOffset;internal string DefaultExtension;internal IntPtr Data,Hook;internal string Template;internal IntPtr Reserved;internal int ReservedValue,ExtraFlags;
  }
  [DllImport("comdlg32.dll",CharSet=CharSet.Unicode,SetLastError=true)][return:MarshalAs(UnmanagedType.Bool)]static extern bool GetOpenFileNameW([In,Out]OpenFile dialog);
  internal static string Open(){var dialog=new OpenFile();return GetOpenFileNameW(dialog)?dialog.File.ToString():null;}
 }
}
