using System;
using System.Collections.Generic;
namespace ShorelandsCatalogue
{
 public struct Box
 {
  public float X,Y,W,H;
  public Box(float x,float y,float w,float h){X=x;Y=y;W=w;H=h;}
  public bool Overlaps(Box other,float gap){return X < other.X+other.W+gap && X+W+gap > other.X && Y < other.Y+other.H+gap && Y+H+gap > other.Y;}
 }
 public static class Layout
 {
  public static bool FreePosition(Box menu,IList<Box> occupied,Box bounds,out float offset)
  {
   offset=0;
   if(menu.W<=0||menu.H<=0)return false;
   for(int slot=1;slot<=64;slot++)
   {
    var x=menu.X-slot*(menu.W+3);
    var box=new Box(x,menu.Y,menu.W,menu.H);
    if(x<bounds.X||x+box.W>bounds.X+bounds.W)continue;
    bool blocked=false;
    foreach(var other in occupied)if(box.Overlaps(other,1)){blocked=true;break;}
    if(!blocked){offset=x-menu.X;return true;}
   }
   return false;
  }
  public static bool AllowedUrl(string address,string home)
  {
   if(address=="about:blank")return true;
   if(!Uri.TryCreate(address,UriKind.Absolute,out var uri)||!Uri.TryCreate(home,UriKind.Absolute,out var origin))return false;
   return uri.Scheme==Uri.UriSchemeHttps && uri.UserInfo.Length==0 && uri.Host.Equals(origin.Host,StringComparison.OrdinalIgnoreCase) && uri.Port==origin.Port;
  }
  public static bool DownloadRequest(string address,string home)
  {
   if(!AllowedUrl(address,home)||!Uri.TryCreate(address,UriKind.Absolute,out var uri)||uri.UserInfo.Length!=0)return false;
   return uri.AbsolutePath.StartsWith("/downloads/",StringComparison.Ordinal)&&uri.AbsolutePath.EndsWith(".zip",StringComparison.OrdinalIgnoreCase);
  }
  public static bool DownloadTitle(string title,string home,out string address)
  {
   if(!ReadAddressTitle(title,"ShorelandsCatalogue:download:",out address))return false;
   if(DownloadRequest(address,home))return true;
   address=null;return false;
  }
  public static bool GitHubTitle(string title,out string address)
  {
   if(!ReadAddressTitle(title,"ShorelandsCatalogue:github:",out address))return false;
   if(Uri.TryCreate(address,UriKind.Absolute,out var uri)&&uri.Scheme==Uri.UriSchemeHttps&&uri.IsDefaultPort&&uri.UserInfo.Length==0&&uri.Host.Equals("github.com",StringComparison.OrdinalIgnoreCase)&&address.StartsWith("https://github.com/",StringComparison.OrdinalIgnoreCase)){
    address=uri.AbsoluteUri;return true;
   }
   address=null;return false;
  }
  static bool ReadAddressTitle(string title,string prefix,out string address)
  {
   address=null;
   if(title==null||title.Length>4096||!title.StartsWith(prefix,StringComparison.Ordinal))return false;
   var split=title.LastIndexOf(':');
   if(split<=prefix.Length||split==title.Length-1||title.Length-split-1>10)return false;
   var sequence=title.Substring(split+1);
   foreach(var c in sequence)if(c<'0'||c>'9')return false;
   if(!uint.TryParse(sequence,out var serial))return false;
   string decoded;
   try{decoded=Uri.UnescapeDataString(title.Substring(prefix.Length,split-prefix.Length));}catch(UriFormatException){return false;}
   address=decoded;return true;
  }
  public static bool CosmeticRequest(string address,string home,out int id)
  {
   id=-1;
   const string prefix="/__shorelands_catalogue__/select/";
   if(!AllowedUrl(address,home)||!Uri.TryCreate(address,UriKind.Absolute,out var uri)||uri.Query.Length!=0||uri.Fragment.Length!=0||!uri.AbsolutePath.StartsWith(prefix,StringComparison.Ordinal))return false;
   var value=uri.AbsolutePath.Substring(prefix.Length);
   if(value.Length==0||value.Length>10)return false;
   foreach(var c in value)if(c<'0'||c>'9')return false;
   return int.TryParse(value,out id)&&id>=0;
  }
  public static bool CosmeticTitle(string title,out int id)=>SequencedTitle(title,"ShorelandsCatalogue:select:",out id);
  public static bool BackHandledTitle(string title,out int request)=>SequencedTitle(title,"ShorelandsCatalogue:back-handled:",out request);
  public static bool BackRootTitle(string title,out int request)=>SequencedTitle(title,"ShorelandsCatalogue:back-root:",out request);
  public static bool ColourRequestTitle(string title,out int request)=>SequencedTitle(title,"ShorelandsCatalogue:pick-colour:",out request);
  public static bool ColourCancelTitle(string title,out int request)=>SequencedTitle(title,"ShorelandsCatalogue:cancel-colour:",out request);
  static bool SequencedTitle(string title,string prefix,out int id)
  {
   id=-1;
   if(title==null||!title.StartsWith(prefix,StringComparison.Ordinal))return false;
   var parts=title.Substring(prefix.Length).Split(':');
   if(parts.Length!=2||parts[0].Length==0||parts[0].Length>10||parts[1].Length==0||parts[1].Length>10)return false;
   foreach(var part in parts)foreach(var c in part)if(c<'0'||c>'9')return false;
   return int.TryParse(parts[0],out id)&&id>=0&&uint.TryParse(parts[1],out var serial);
  }
  public static bool ValidColour(string hex)
  {
   if(hex==null||hex.Length!=7||hex[0]!='#')return false;
   for(int i=1;i<hex.Length;i++)if(!(hex[i]>='0'&&hex[i]<='9'||hex[i]>='A'&&hex[i]<='F'||hex[i]>='a'&&hex[i]<='f'))return false;
   return true;
  }
  public static bool ValidSize(uint width,uint height){return width>0&&height>0&&width<=2560&&height<=1600&&(long)width*height*4<=16777216;}
 }
}
