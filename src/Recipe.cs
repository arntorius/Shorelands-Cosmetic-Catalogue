using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Mirror;
using ReworkedCopium;
using ReworkedCopium.Inventory;
using ReworkedCopium.Messages;
using ReworkedCopium.NPC;
using ReworkedCopium.Player;
using UnityEngine;
namespace ShorelandsCatalogue
{
 internal sealed class Recipe
 {
  readonly Browser browser;
  static readonly System.Reflection.FieldInfo hotbar=AccessTools.Field(typeof(PlayerModel),"PlayerHotbar");
  static int FreeSlots(){
   var p=PlayerModel.LocalPlayer;
   var bar=hotbar?.GetValue(p) as IInventory;
   IInventory bag=p.stoneInventory;
   if(bar==null)throw new InvalidOperationException();
   return (bag.IsCompatibleWith(ItemCategory.Stone)?bag.EmptySlots():0)+(bar.IsCompatibleWith(ItemCategory.Stone)?bar.EmptySlots():0);
  }
  static readonly System.Reflection.FieldInfo view=AccessTools.Field(typeof(OtherstoneStatueMenu),"viewOnly");
  static readonly System.Reflection.MethodInfo near=AccessTools.Method(typeof(OtherStoneStatue),"IsNearAny");
  readonly Queue<int> queue=new Queue<int>();
  Dictionary<int,int> stored,carried;
  string owner;
  bool pending,stopping;
  double sent,next;
  int total,batchSize;
  bool deposit;
  string request,confirmation;
  int[] proposed;
  double expires;
  void ClearProposal(){
   if(confirmation!=null)browser.DismissRecipe();
   confirmation=null;proposed=null;
  }
  static int Count(Dictionary<int,int> d,int id)=>d.TryGetValue(id,out var n)?n:0;
  static bool Equal(Dictionary<int,int> a,Dictionary<int,int> b)=>a.All(x=>Count(b,x.Key)==x.Value)&&b.All(x=>Count(a,x.Key)==x.Value);
  public Recipe(Browser ui){browser=ui;ui.BuilderRequest+=value=>{if(value.StartsWith("cancel-",StringComparison.Ordinal)){if(value=="cancel-"+confirmation)ClearProposal();}else if(value=="stop")stopping=true;else if(queue.Count==0&&request==null)request=value;};}
  static bool Read(out Dictionary<int,int> bank,out Dictionary<int,int> active,out string player){
   bank=active=null;player=null;
   var p=PlayerModel.LocalPlayer;var statue=OtherstoneStatueMenu.Instance;
   if(!NetworkClient.isConnected||p==null||p.stoneInventory==null||string.IsNullOrEmpty(p.stoneInventory.OwnerID)||PlayerWallet.LocalWallet==null||PlayerWallet.LocalWallet.Otherstones==null||ServerItemManager.Instance==null||statue==null||!statue.isActiveAndEnabled||!statue.gameObject.activeInHierarchy||view==null||(bool)view.GetValue(statue)||near==null||!(bool)near.Invoke(null,new object[]{p.transform.position}))return false;
   player=p.stoneInventory.OwnerID;
   bank=PlayerWallet.LocalWallet.Otherstones.GroupBy(x=>x).ToDictionary(g=>g.Key,g=>g.Count());
   active=p.GetItems(ItemCategory.Stone).Where(x=>x.item.itemId==9999&&x.item.quantity>0).GroupBy(x=>x.item.meta).ToDictionary(g=>g.Key,g=>g.Sum(x=>(int)x.item.quantity));
   return true;
  }
  void Send(string msg,bool busy=false){
   browser.BuilderReply(msg,busy,stored==null?"null":"{"+string.Join(",",stored.Keys.Union(carried.Keys).Where(i=>i>0).Select(id=>"\""+id+"\":"+(Count(stored,id)+Count(carried,id))))+"}");
  }
  void End(string msg){
   ClearProposal();queue.Clear();pending=stopping=false;owner=null;stored=carried=null;request=null;
   Send(msg);
  }
  public void Tick(){
   if(confirmation!=null&&(!browser.InBuilder||Time.realtimeSinceStartupAsDouble>expires))ClearProposal();
   if(request==null&&queue.Count==0)return;
   try{Advance();}catch(Exception){End("Stopped. Check the statue and your inventory.");}
  }
  void Advance(){
   var now=Time.realtimeSinceStartupAsDouble;
   if(!browser.InBuilder){End("Stopped.");return;}
   if(now<next)return;
   next=now+.2;
   if(!Read(out var bank,out var active,out var player)){End("Open your own statue nearby and try again.");return;}
   if(request!=null){
    string msg=request;request=null;stopping=false;
    if(msg.StartsWith("accept-",StringComparison.Ordinal)){
     if(confirmation==null||msg!="accept-"+confirmation)return;
     var accepted=proposed;
     ClearProposal();
     if(player!=owner||!Equal(bank,stored)||!Equal(active,carried)||(!deposit&&FreeSlots()<accepted.Length)){
      End("Inventory changed. Sync again. Nothing was moved.");return;
     }
     foreach(var item in accepted)queue.Enqueue(item);
     Send(deposit?"Depositing. Stay at your statue.":"Equipping. Stay at your statue.",true);return;
    }
    ClearProposal();
    owner=player;stored=bank;carried=active;
    deposit=msg=="deposit";
    if(deposit){
     total=active.Values.Sum();
     if(total==0){Send("No CosmiKoi to deposit.");return;}
     if(total>23||active.Keys.Any(i=>i<=0)){End("Check your CosmiKoi inventory.");return;}
     proposed=active.SelectMany(t=>Enumerable.Repeat(t.Key,t.Value)).ToArray();
     var summary=string.Join("\n",active.Select(t=>t.Value+" × "+Database.GetCosmiKoi(t.Key).name+" (#"+t.Key+")"));
     confirmation=Guid.NewGuid().ToString("N");expires=now+120;
     browser.ConfirmRecipe(confirmation,summary,total,0,false,true);
     return;
    }
    if(msg=="sync"){Send("Statue and inventory synced.");return;}
    if(msg.Length>150){End("Invalid recipe.");return;}
    var tokens=msg.Split(',');
    if(tokens.Length>23||tokens.Any(t=>!int.TryParse(t,out int n)||n<1||n>100000)){End("Invalid recipe.");return;}
    var ids=tokens.Select(int.Parse).ToArray();
    var wanted=ids.GroupBy(i=>i).ToDictionary(g=>g.Key,g=>g.Count());
    if(wanted.Any(t=>t.Value>4)){End("Maximum four copies per cosmetic.");return;}
    var missing=wanted.Select(t=>new {id=t.Key,qty=t.Value-Count(active,t.Key)-Count(bank,t.Key)}).Where(t=>t.qty>0).ToArray();
    if(missing.Length>0){Send("Missing: "+string.Join(", ",missing.Select(t=>t.qty+" x #"+t.id))+". Nothing was moved.");return;}

    var plan=wanted.SelectMany(t=>Enumerable.Repeat(t.Key,Math.Max(0,t.Value-Count(active,t.Key)))).ToArray();
    total=plan.Length;
    if(total==0){Send("Recipe already equipped.");return;}
    int free=FreeSlots();
    if(total>free){Send("Need "+total+" free slots, but only "+free+" available. Nothing was moved.");return;}
    var list=string.Join("\n",plan.GroupBy(i=>i).Select(g=>g.Count()+" × "+Database.GetCosmiKoi(g.Key).name+" (#"+g.Key+")"));
    proposed=plan;
    confirmation=Guid.NewGuid().ToString("N");expires=now+120;
    browser.ConfirmRecipe(confirmation,list,total,free,active.Any(t=>Count(wanted,t.Key)<t.Value));
    return;
   }
   if(player!=owner){End("Player changed. Stopped.");return;}
   if(!Equal(bank,stored)||!Equal(active,carried)){
    if(!pending||now-sent>20)End("Inventory changed or timed out. Check your items. No retry sent.");
    return;
   }
   if(pending){
    pending=false;
    for(int i=0;i<batchSize;i++)queue.Dequeue();
    if(deposit){
     if(queue.Count==0||stopping){
      OtherstoneStatueMenu.Instance.Init(PlayerWallet.LocalWallet.Otherstones);
      Send(queue.Count==0?"Deposited all "+total+" CosmiKoi.":"Stopped. Deposited "+(total-queue.Count)+" of "+total+".");
      queue.Clear();stopping=false;return;
     }
     Send("Deposited "+(total-queue.Count)+" of "+total+".",true);next=now+1.2;return;
    }
    if(queue.Count==0||stopping){
     OtherstoneStatueMenu.Instance.Init(PlayerWallet.LocalWallet.Otherstones);
     Send(queue.Count==0?"Recipe equipped.":"Stopped. Withdrawn items remain equipped.");queue.Clear();stopping=false;return;
    }
    Send("Equipped "+(total-queue.Count)+" of "+total+".",true);
   }
   if(stopping){
    if(deposit){queue.Clear();stopping=false;OtherstoneStatueMenu.Instance.Init(PlayerWallet.LocalWallet.Otherstones);Send("Stopped. Remaining CosmiKoi stay equipped.");}
    else End("Stopped. Withdrawn items remain equipped.");
    return;
   }
   if(now-sent<1.2)return;
   if(deposit){
    var slots=PlayerModel.LocalPlayer.GetItems(ItemCategory.Stone).Where(x=>x.item.itemId==9999&&x.item.quantity>0).ToList();
    if(slots.Any(x=>x.index<0||string.IsNullOrEmpty(x.storageId)||x.item.quantity!=1)||slots.Select(x=>(x.storageId,x.index)).Distinct().Count()!=slots.Count||!Equal(slots.GroupBy(x=>x.item.meta).ToDictionary(g=>g.Key,g=>g.Count()),active)){
     End("Cannot verify CosmiKoi slots. Check your inventory.");return;
    }
    var batch=new List<NetworkStorageItem>();
    foreach(int key in queue.Take(10)){
     int at=slots.FindIndex(x=>x.item.meta==key);
     if(at<0){End("Inventory changed. Check your items.");return;}
     var slot=slots[at];slots.RemoveAt(at);slot.item=slot.item.SetQuantity(1);batch.Add(slot);
    }
    foreach(var slot in batch){
     int key=slot.item.meta;
     stored[key]=Count(stored,key)+1;carried[key]--;
    }
    batchSize=batch.Count;pending=true;sent=now;
    ServerItemManager.DepositStones(batch);return;
   }
   batchSize=1;
   var id=queue.Peek();
   if(Count(bank,id)<1||!PlayerModel.LocalPlayer.HasRoomFor(new NetworkItem{itemId=9999,quantity=1,meta=id})){End("No room or missing cosmetic. Check your inventory.");return;}
   stored[id]--;carried[id]=Count(carried,id)+1;
   pending=true;sent=now;
   ServerItemManager.RedeemStone(id);
  }
 }
}
