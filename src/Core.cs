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
  public static bool CosmeticTitle(string title,out int id)
  {
   id=-1;
   const string prefix="ShorelandsCatalogue:select:";
   if(title==null||!title.StartsWith(prefix,StringComparison.Ordinal))return false;
   var parts=title.Substring(prefix.Length).Split(':');
   if(parts.Length!=2||parts[0].Length==0||parts[0].Length>10||parts[1].Length==0||parts[1].Length>10)return false;
   foreach(var part in parts)foreach(var c in part)if(c<'0'||c>'9')return false;
   return int.TryParse(parts[0],out id)&&id>=0&&uint.TryParse(parts[1],out var serial);
  }
  public static bool ValidSize(uint width,uint height){return width>0&&height>0&&width<=2560&&height<=1600&&(long)width*height*4<=16777216;}
 }
}
