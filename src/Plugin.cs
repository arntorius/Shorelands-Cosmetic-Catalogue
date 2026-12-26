using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using ReworkedCopium;
using ReworkedCopium.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace ShorelandsCatalogue
{
 [BepInPlugin("com.arntorius.shorelands.catalogue","Shorelands Catalogue","0.4.0")]
 public sealed class CataloguePlugin:BaseUnityPlugin
 {
  internal static CataloguePlugin Instance;
  static readonly FieldInfo StatueSearch=AccessTools.Field(typeof(OtherstoneStatueMenu),"searchField");
  static readonly FieldInfo StatueCounts=AccessTools.Field(typeof(OtherstoneStatueMenu),"counts");
  ConfigEntry<string> address;
  Browser browser;Recipe recipe;
  CatalogueWindow window;
  Button menu;
  GameObject hud;
  Texture2D iconTexture;
  Sprite icon;
  Harmony harmony;
  double nextScan;
  bool warnedSpace,warnedBuild,applyingStatueSelection;
  internal static string HomeUrl {get;private set;}="https://cosmikoi-catalogue.netlify.app";
  void Awake()
  {
   Instance=this;
   address=Config.Bind("Catalogue","Website","https://cosmikoi-catalogue.netlify.app");
   if(!Uri.TryCreate(address.Value,UriKind.Absolute,out var url)||url.Scheme!="https"||url.UserInfo.Length!=0){Logger.LogWarning("Invalid catalogue website; using the default HTTPS address.");HomeUrl="https://cosmikoi-catalogue.netlify.app";}else HomeUrl=url.AbsoluteUri;
   browser=new Browser(Path.GetDirectoryName(Info.Location),HomeUrl,message=>Logger.LogWarning(message));
   browser.CosmeticSelected+=FindAtStatue;recipe=new Recipe(browser);
   harmony=new Harmony("com.arntorius.shorelands.catalogue");harmony.PatchAll(typeof(CataloguePlugin).Assembly);
   Logger.LogInfo("Catalogue test mod loaded. Waiting for the game HUD.");
  }
  void Update()
  {
   if(browser==null)return;
   browser.Tick();recipe?.Tick();
   var now=Time.realtimeSinceStartupAsDouble;
   if(now<nextScan)return;nextScan=now+.5;
   try
   {
    if(menu==null||hud==null||window==null){DestroyUi();TryBuild();}
    if(menu==null||hud==null)return;
    if(!menu.gameObject.activeInHierarchy){hud.SetActive(false);if(window!=null&&window.IsOpen)window.ForceClose();return;}
    PositionButton();
   }
   catch(Exception e){if(!warnedBuild){Logger.LogWarning("Catalogue HUD could not be built: "+e.GetType().Name+": "+e.Message);warnedBuild=true;}DestroyUi();}
  }
  void TryBuild()
  {
   menu=Resources.FindObjectsOfTypeAll<Button>().FirstOrDefault(button=>button.gameObject.scene.IsValid()&&button.gameObject.activeInHierarchy&&button.targetGraphic is Image&&Enumerable.Range(0,button.onClick.GetPersistentEventCount()).Any(index=>button.onClick.GetPersistentTarget(index) is SettingsMenu&&button.onClick.GetPersistentMethodName(index)=="Toggle"));
   if(menu==null)return;
   var font=Resources.FindObjectsOfTypeAll<TMP_FontAsset>().FirstOrDefault(asset=>asset.name=="VioPixelText SDF")??Resources.FindObjectsOfTypeAll<TMP_FontAsset>().FirstOrDefault();
   if(font==null){menu=null;return;}
   hud=UnityEngine.Object.Instantiate(menu.gameObject,menu.transform.parent,false);hud.name="CosmikoiCatalogueButton";
   foreach(Transform child in hud.transform)Destroy(child.gameObject);
   var button=hud.GetComponent<Button>();button.onClick=new Button.ButtonClickedEvent();button.navigation=new Navigation{mode=Navigation.Mode.None};
   var tip=hud.GetComponent<TooltipTrigger>();if(tip!=null){tip.header="";tip.content="Cosmikoi effect catalogue";}
   using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("catalogue.png"))
   {
    var bytes=new byte[stream.Length];for(int copied=0;copied<bytes.Length;){var n=stream.Read(bytes,copied,bytes.Length-copied);if(n==0)throw new EndOfStreamException();copied+=n;}
    iconTexture=new Texture2D(2,2,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};iconTexture.LoadImage(bytes);icon=Sprite.Create(iconTexture,new Rect(0,0,iconTexture.width,iconTexture.height),new Vector2(.5f,.5f),32);
   }
   var art=CatalogueWindow.Child("CatalogueIcon",hud.transform);art.anchorMin=art.anchorMax=new Vector2(.5f,.5f);art.sizeDelta=new Vector2(16,14);var picture=art.gameObject.AddComponent<Image>();picture.sprite=icon;picture.raycastTarget=false;
   var root=new GameObject("CosmikoiCatalogueWindow",typeof(RectTransform));window=root.AddComponent<CatalogueWindow>();window.Build(browser,font);
   button.onClick.AddListener(()=>{if(window.IsOpen)window.ForceClose();else window.Show();if(UnityEngine.EventSystems.EventSystem.current!=null)UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);});
   warnedBuild=false;PositionButton();Logger.LogInfo("Catalogue button added to the top-right HUD.");
  }
  static Box Bounds(RectTransform transform,Transform parent)
  {
   var corners=new Vector3[4];transform.GetWorldCorners(corners);var min=new Vector2(float.PositiveInfinity,float.PositiveInfinity);var max=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
   foreach(var corner in corners){var local=parent.InverseTransformPoint(corner);min=Vector2.Min(min,local);max=Vector2.Max(max,local);}return new Box(min.x,min.y,max.x-min.x,max.y-min.y);
  }
  void PositionButton()
  {
   var parent=menu.transform.parent;var menuRect=(RectTransform)menu.transform;var reference=Bounds(menuRect,parent);var canvas=menu.GetComponentInParent<Canvas>();
   if(canvas==null){hud.SetActive(false);return;}
   var occupied=new List<Box>();
   foreach(var button in Resources.FindObjectsOfTypeAll<Button>())
   {
    if(button==null||button.gameObject==hud||button.transform.IsChildOf(hud.transform)||!button.gameObject.scene.IsValid()||!button.gameObject.activeInHierarchy||!(button.transform is RectTransform rect))continue;
    if(window!=null&&button.transform.IsChildOf(window.transform))continue;
    var box=Bounds(rect,parent);
    if(box.H>reference.H*3||box.W>reference.W*8)continue;
    occupied.Add(box);
   }
   var allowed=Bounds((RectTransform)canvas.rootCanvas.transform,parent);
   bool found=Layout.FreePosition(reference,occupied,allowed,out var offset);
   hud.SetActive(found);
   if(found){hud.transform.localPosition=menu.transform.localPosition+new Vector3(offset,0,0);warnedSpace=false;}
   else if(!warnedSpace){Logger.LogWarning("No free slot beside the top-right HUD buttons. The catalogue button is hidden until a slot is available.");warnedSpace=true;}
  }
  internal void SelectFromStatue(int id){if(!applyingStatueSelection)browser?.ShowCosmetic(id);}
  void FindAtStatue(int id)
  {
   try
   {
    var statue=OtherstoneStatueMenu.Instance;
    if(statue==null||!statue.isActiveAndEnabled)statue=Resources.FindObjectsOfTypeAll<OtherstoneStatueMenu>().FirstOrDefault(candidate=>candidate.gameObject.scene.IsValid()&&candidate.isActiveAndEnabled);
    if(statue==null){browser.StatueResult(1);return;}
    var search=StatueSearch?.GetValue(statue) as TMP_InputField;
    if(search==null){browser.StatueResult(3);return;}
    var counts=StatueCounts?.GetValue(statue) as Dictionary<int,int>;
    bool available=counts!=null&&counts.ContainsKey(id);
    applyingStatueSelection=true;
    try
    {
     search.text="#"+id.ToString(System.Globalization.CultureInfo.InvariantCulture);
     statue.OnStoneSelected(available?id:-1);
    }
    finally{applyingStatueSelection=false;}
    browser.StatueResult(available?0:2);
   }
   catch(Exception e){Logger.LogWarning("Catalogue statue search: "+e.GetType().Name+": "+e.Message);browser.StatueResult(3);}
  }
  void OnApplicationFocus(bool focused){if(!focused&&window!=null)window.LoseFocus();}
  void DestroyUi()
  {
   if(window!=null){window.ForceClose();Destroy(window.gameObject);window=null;}
   if(hud!=null)Destroy(hud);if(icon!=null)Destroy(icon);if(iconTexture!=null)Destroy(iconTexture);
   hud=null;icon=null;iconTexture=null;menu=null;
  }
  void OnDestroy(){Instance=null;DestroyUi();browser?.Dispose();browser=null;harmony?.UnpatchSelf();}
 }
 [HarmonyPatch(typeof(OtherstoneStatueMenu),"OnStoneSelected")]
 internal static class StatueSelectionPatch
 {
  static void Postfix(int __0)
  {
   try{CataloguePlugin.Instance?.SelectFromStatue(__0);}catch(Exception e){Debug.LogWarning("Catalogue selection could not be synchronized: "+e.GetType().Name);}
  }
 }
}
