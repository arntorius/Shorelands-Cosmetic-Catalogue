using System;
namespace ShorelandsCatalogue
{
 public sealed class PointerButtons
 {
  readonly int?[] owners=new int?[3];
  public bool Any=>owners[0].HasValue||owners[1].HasValue||owners[2].HasValue;
  public bool Press(int pointer,int button)
  {
   if(button<0||button>=owners.Length||owners[button].HasValue)return false;
   if(Any&&!Owns(pointer))return false;
   owners[button]=pointer;return true;
  }
  public bool Release(int pointer,int button)
  {
   if(button<0||button>=owners.Length||owners[button]!=pointer)return false;
   owners[button]=null;return true;
  }
  public bool Owns(int pointer){foreach(var owner in owners)if(owner==pointer)return true;return false;}
  public bool Accepts(int pointer)=>!Any||Owns(pointer);
  public void Clear(Action<int> release){for(int i=0;i<owners.Length;i++)if(owners[i].HasValue){owners[i]=null;release(i);}}
 }
}
