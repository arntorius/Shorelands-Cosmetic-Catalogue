using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using System.Runtime.InteropServices;
using ReworkedCopium;
using ReworkedCopium.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
namespace ShorelandsCatalogue
{
 public sealed class CatalogueWindow : MonoBehaviour, IMenu
 {
  Browser browser;
  RectTransform panel,view;
  RawImage image;
  TextMeshProUGUI status;
  Texture2D texture;
  byte[] pixels;
  Keyboard subscribed;
  readonly List<KeyValuePair<Key,uint>> keys=new List<KeyValuePair<Key,uint>>();
  bool focused,sendWasEnabled;
  public static bool BrowserFocused {get;private set;}
  GameManager focusGame;
  Vector2 preferredSize;
  public bool IsOpen=>gameObject.activeSelf;
  internal void Build(Browser backend,TMP_FontAsset font)
  {
   browser=backend;browser.Paint+=OnPaint;browser.FocusChanged+=OnFocus;
   var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=250;
   gameObject.AddComponent<GraphicRaycaster>();
   panel=Child("CataloguePanel",transform);panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(.5f,.5f);
   preferredSize=new Vector2(Mathf.Min(1100,Screen.width*.78f),Mathf.Min(780,Screen.height*.8f));panel.sizeDelta=preferredSize;
   var background=panel.gameObject.AddComponent<Image>();background.color=new Color32(13,17,27,255);
   var bar=Child("Titlebar",panel);bar.anchorMin=new Vector2(0,1);bar.anchorMax=Vector2.one;bar.pivot=new Vector2(.5f,1);bar.sizeDelta=new Vector2(0,38);
   var barImage=bar.gameObject.AddComponent<Image>();barImage.color=new Color32(32,42,58,255);bar.gameObject.AddComponent<WindowDrag>().Target=panel;
   var title=Label("Title",bar,font,"Cosmikoi Catalogue",17);title.rectTransform.anchorMin=Vector2.zero;title.rectTransform.anchorMax=Vector2.one;title.rectTransform.offsetMin=new Vector2(12,0);title.rectTransform.offsetMax=new Vector2(-310,0);
   MakeButton("Reload",bar,font,80,-218,()=>browser.Reload());
   MakeButton("Open in browser",bar,font,130,-132,()=>Application.OpenURL(CataloguePlugin.HomeUrl));
   MakeButton("X",bar,font,32,-3,Close);
   view=Child("Browser",panel);view.anchorMin=Vector2.zero;view.anchorMax=Vector2.one;view.offsetMin=new Vector2(1,24);view.offsetMax=new Vector2(-1,-39);
   image=view.gameObject.AddComponent<RawImage>();image.color=Color.white;image.uvRect=new Rect(0,1,1,-1);
   var pointer=view.gameObject.AddComponent<BrowserPointer>();pointer.Window=this;
   status=Label("Status",panel,font,"Click inside the catalogue to type. Esc closes this window.",13);status.rectTransform.anchorMin=Vector2.zero;status.rectTransform.anchorMax=new Vector2(1,0);status.rectTransform.pivot=new Vector2(.5f,0);status.rectTransform.sizeDelta=new Vector2(-18,23);status.rectTransform.anchoredPosition=new Vector2(0,0);
   var resize=Child("Resize",panel);resize.anchorMin=resize.anchorMax=new Vector2(1,0);resize.pivot=new Vector2(1,0);resize.sizeDelta=new Vector2(18,18);var resizeImage=resize.gameObject.AddComponent<Image>();resizeImage.color=new Color32(112,127,144,255);resize.gameObject.AddComponent<WindowResize>().Target=panel;
   for(int i=0;i<26;i++)keys.Add(new KeyValuePair<Key,uint>(Key.A+i,(uint)(65+i)));
   var digits=new[]{Key.Digit0,Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.Digit9};for(int i=0;i<digits.Length;i++)keys.Add(new KeyValuePair<Key,uint>(digits[i],(uint)(48+i)));
   AddKey(Key.Backspace,8);AddKey(Key.Tab,9);AddKey(Key.Enter,13);AddKey(Key.Space,32);AddKey(Key.PageUp,33);AddKey(Key.PageDown,34);AddKey(Key.End,35);AddKey(Key.Home,36);AddKey(Key.LeftArrow,37);AddKey(Key.UpArrow,38);AddKey(Key.RightArrow,39);AddKey(Key.DownArrow,40);AddKey(Key.Delete,46);AddKey(Key.LeftShift,160);AddKey(Key.RightShift,161);AddKey(Key.LeftCtrl,162);AddKey(Key.RightCtrl,163);AddKey(Key.LeftAlt,164);AddKey(Key.RightAlt,165);
   gameObject.SetActive(false);
  }
  void AddKey(Key key,uint code){keys.Add(new KeyValuePair<Key,uint>(key,code));}
  internal static RectTransform Child(string name,Transform parent){var go=new GameObject(name,typeof(RectTransform));go.layer=parent.gameObject.layer;var r=(RectTransform)go.transform;r.SetParent(parent,false);return r;}
  internal static TextMeshProUGUI Label(string name,Transform parent,TMP_FontAsset font,string text,int size)
  {
   var r=Child(name,parent);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.fontSize=size;t.text=text;t.color=new Color32(234,239,246,255);t.alignment=TextAlignmentOptions.MidlineLeft;t.raycastTarget=false;t.richText=false;t.textWrappingMode=TextWrappingModes.NoWrap;t.overflowMode=TextOverflowModes.Ellipsis;return t;
  }
  void MakeButton(string text,Transform parent,TMP_FontAsset font,float width,float right,Action click)
  {
   var r=Child(text,parent);r.anchorMin=r.anchorMax=r.pivot=new Vector2(1,.5f);r.anchoredPosition=new Vector2(right,0);r.sizeDelta=new Vector2(width,28);
   var bg=r.gameObject.AddComponent<Image>();bg.color=new Color32(50,65,84,255);var button=r.gameObject.AddComponent<Button>();button.targetGraphic=bg;button.navigation=new Navigation{mode=Navigation.Mode.None};button.onClick.AddListener(()=>{SetFocus(false);click();});
   var label=Label("Text",r,font,text,13);label.alignment=TextAlignmentOptions.Center;label.rectTransform.anchorMin=Vector2.zero;label.rectTransform.anchorMax=Vector2.one;label.rectTransform.offsetMin=label.rectTransform.offsetMax=Vector2.zero;
  }
  public void Show()
  {
   gameObject.SetActive(true);EscapeMenus.Opened(this);ClampPanel();Canvas.ForceUpdateCanvases();SizeBrowser();browser.Open((uint)Mathf.Max(1,view.rect.width),(uint)Mathf.Max(1,view.rect.height));
  }
  public void Close(){SetFocus(false);if(browser!=null)browser.Hide();EscapeMenus.Closed(this);gameObject.SetActive(false);}
  void ClampPanel()
  {
   panel.sizeDelta=new Vector2(Mathf.Clamp(panel.sizeDelta.x,Mathf.Min(560,Screen.width-16),Mathf.Min(2300,Screen.width-16)),Mathf.Clamp(panel.sizeDelta.y,Mathf.Min(300,Screen.height-16),Mathf.Min(1500,Screen.height-16)));
   var half=panel.sizeDelta*.5f;var pos=panel.anchoredPosition;pos.x=Mathf.Clamp(pos.x,-Screen.width*.5f+half.x+4,Screen.width*.5f-half.x-4);pos.y=Mathf.Clamp(pos.y,-Screen.height*.5f+half.y+4,Screen.height*.5f-half.y-4);panel.anchoredPosition=pos;
  }
  void SizeBrowser(){if(browser==null)return;var w=(uint)Mathf.Clamp(Mathf.RoundToInt(view.rect.width),1,2560);var h=(uint)Mathf.Clamp(Mathf.RoundToInt(view.rect.height),1,1600);if(w!=browser.Width||h!=browser.Height)browser.Resize(w,h);}
  void Update()
  {
   ClampPanel();SizeBrowser();
   var keyboard=Keyboard.current;
   if(subscribed!=keyboard){if(subscribed!=null)subscribed.onTextInput-=OnText;subscribed=keyboard;if(subscribed!=null)subscribed.onTextInput+=OnText;}
   if(keyboard!=null&&keyboard.escapeKey.wasPressedThisFrame){typeof(SettingsMenu).GetField("escapeUsedOnFrame",BindingFlags.Static|BindingFlags.NonPublic)?.SetValue(null,Time.frameCount);Close();return;}
   var mouse=Mouse.current;
   if(mouse!=null)
   {
    var point=mouse.position.ReadValue();bool inside=RectTransformUtility.RectangleContainsScreenPoint(view,point,null);
    if(inside||mouse.leftButton.isPressed||mouse.rightButton.isPressed||mouse.middleButton.isPressed)MovePointer(point);else browser.Move(-1,-1);
    if(mouse.leftButton.wasPressedThisFrame&&!inside)SetFocus(false);
    if(mouse.leftButton.wasReleasedThisFrame)browser.Up(0);if(mouse.rightButton.wasReleasedThisFrame)browser.Up(1);if(mouse.middleButton.wasReleasedThisFrame)browser.Up(2);
   }
   if(focused&&keyboard!=null)
   {
    int modifiers=Modifiers();
    foreach(var pair in keys)
    {
     var key=keyboard[pair.Key];if(key.wasPressedThisFrame){if((modifiers&2)!=0&&pair.Key==Key.C)browser.Copy();else if((modifiers&2)!=0&&pair.Key==Key.V)browser.Paste();else browser.Key(pair.Value,modifiers,true);}
     if(key.wasReleasedThisFrame)browser.Key(pair.Value,modifiers,false);
    }
   }
   var text=browser.Status;if(text.Length==0)text=focused?"Catalogue input active. Esc closes this window.":"Click inside the catalogue to type. The game remains visible.";
   if(status.text!=text)status.text=text;
  }
  int Modifiers(){var k=Keyboard.current;if(k==null)return 0;return(k.altKey.isPressed?1:0)|(k.ctrlKey.isPressed?2:0)|(k.shiftKey.isPressed?4:0);}
  void OnText(char c){if(focused&&c>=32&&c!=127)browser.Character(c,Modifiers());}
  internal void MovePointer(Vector2 screen)
  {
   if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(view,screen,null,out var p))return;
   int x=Mathf.RoundToInt((p.x-view.rect.xMin)/view.rect.width*browser.Width);int y=Mathf.RoundToInt((view.rect.yMax-p.y)/view.rect.height*browser.Height);browser.Move(x,y);
  }
  internal void Press(int button,Vector2 point){if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(null);MovePointer(point);SetFocus(true);browser.Down(button);}
  internal void Scroll(float amount){browser.Wheel(Mathf.RoundToInt(amount*35));}
  void SetFocus(bool on){if(browser!=null)browser.Focus(on);else OnFocus(false);}
  void OnFocus(bool on)
  {
   if(focused==on)return;focused=on;BrowserFocused=on;
   if(on)
   {
    GameManager.BlockPlayerActions(this);focusGame=GameManager.Instance;
    if(focusGame!=null&&focusGame.inputSystem!=null){sendWasEnabled=focusGame.inputSystem.Chat.Send.enabled;focusGame.inputSystem.Chat.Send.Disable();}
   }
   else
   {
    GameManager.UnblockPlayerActions(this);
    if(focusGame!=null&&focusGame==GameManager.Instance){if(sendWasEnabled&&focusGame.inputSystem!=null)focusGame.inputSystem.Chat.Send.Enable();}
    focusGame=null;
    foreach(var key in keys)browser.Key(key.Value,0,false);
    browser.Up(0);browser.Up(1);browser.Up(2);
   }
  }
  internal void LoseFocus(){SetFocus(false);}
  void OnPaint(IntPtr pointer,uint width,uint height)
  {
   int size=checked((int)(width*height*4));
   if(texture==null||texture.width!=width||texture.height!=height){if(texture!=null)Destroy(texture);texture=new Texture2D((int)width,(int)height,TextureFormat.BGRA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};pixels=new byte[size];image.texture=texture;}
   Marshal.Copy(pointer,pixels,0,size);texture.LoadRawTextureData(pixels);texture.Apply(false,false);
  }
  void OnDisable(){OnFocus(false);EscapeMenus.Closed(this);if(subscribed!=null){subscribed.onTextInput-=OnText;subscribed=null;}}
  void OnDestroy(){OnFocus(false);EscapeMenus.Closed(this);if(browser!=null){browser.Paint-=OnPaint;browser.FocusChanged-=OnFocus;}if(texture!=null)Destroy(texture);}
 }
 [HarmonyPatch(typeof(GameManager),"TextFieldFocused")]
 internal static class CatalogueTypingPatch
 {
  [HarmonyPostfix]static void After(ref bool __result){__result|=CatalogueWindow.BrowserFocused;}
 }
 public sealed class BrowserPointer : MonoBehaviour,IPointerDownHandler,IScrollHandler
 {
  public CatalogueWindow Window;
  public void OnPointerDown(PointerEventData e){Window.Press(e.button==PointerEventData.InputButton.Left?0:e.button==PointerEventData.InputButton.Right?1:2,e.position);}
  public void OnScroll(PointerEventData e){Window.Scroll(e.scrollDelta.y);}
 }
 public sealed class WindowDrag : MonoBehaviour,IDragHandler
 {
  public RectTransform Target;
  public void OnDrag(PointerEventData e){Target.anchoredPosition+=e.delta;}
 }
 public sealed class WindowResize : MonoBehaviour,IDragHandler
 {
  public RectTransform Target;
  public void OnDrag(PointerEventData e){var delta=new Vector2(e.delta.x,-e.delta.y);Target.sizeDelta+=delta;Target.anchoredPosition+=e.delta*.5f;}
 }
}
