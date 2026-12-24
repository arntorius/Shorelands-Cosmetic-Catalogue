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
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
namespace ShorelandsCatalogue
{
 public sealed class CatalogueWindow : MonoBehaviour, IMenu
 {
  Browser browser;
  GameColourPicker colourPicker;
  TMP_FontAsset catalogueFont;
  RectTransform panel,view;
  RawImage image;
  TextMeshProUGUI status;
  Texture2D texture;
  byte[] pixels;
  Keyboard subscribed;
  InputAction outsideClick;
  InputSystemUIInputModule uiInput;
  readonly PointerButtons pointerButtons=new PointerButtons();
  readonly List<KeyValuePair<Key,uint>> keys=new List<KeyValuePair<Key,uint>>();
  bool focused,sendWasEnabled;int backFrame=-1;
  internal static int GameBackFrame=-1;
  public static bool BrowserFocused {get;private set;}
  GameManager focusGame;
  Vector2 preferredSize;
  public bool IsOpen=>gameObject.activeSelf;
  internal void Build(Browser backend,TMP_FontAsset font)
  {
   catalogueFont=font;browser=backend;browser.BackHandled+=OnBackHandled;browser.PickColourRequested+=BeginColourPick;browser.PickColourCancelled+=CancelColourPick;browser.Paint+=OnPaint;browser.FocusChanged+=OnFocus;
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
   MakeButton("X",bar,font,32,-3,ForceClose);
   view=Child("Browser",panel);view.anchorMin=Vector2.zero;view.anchorMax=Vector2.one;view.offsetMin=new Vector2(1,24);view.offsetMax=new Vector2(-1,-39);
   image=view.gameObject.AddComponent<RawImage>();image.color=Color.white;image.uvRect=new Rect(0,1,1,-1);
   var pointer=view.gameObject.AddComponent<BrowserPointer>();pointer.Window=this;
   status=Label("Status",panel,font,"Circle / Esc: back one level. Drag the corner to resize.",13);status.rectTransform.anchorMin=Vector2.zero;status.rectTransform.anchorMax=new Vector2(1,0);status.rectTransform.pivot=new Vector2(.5f,0);status.rectTransform.sizeDelta=new Vector2(-18,23);status.rectTransform.anchoredPosition=new Vector2(0,0);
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
  public void Close()
  {
   if(!IsOpen)return;EscapeMenus.Opened(this);if(backFrame==Time.frameCount)return;backFrame=Time.frameCount;
   typeof(SettingsMenu).GetField("escapeUsedOnFrame",BindingFlags.Static|BindingFlags.NonPublic)?.SetValue(null,Time.frameCount);
   if(colourPicker!=null&&colourPicker.gameObject.activeSelf){colourPicker.Cancel();return;}
   if(browser==null||!browser.RequestBack())ForceClose();
  }
  void OnBackHandled(bool handled){if(IsOpen&&!handled)ForceClose();}
  bool CanHandleBack()
  {
   if(GameBackFrame==Time.frameCount||typeof(SettingsMenu).GetField("escapeUsedOnFrame",BindingFlags.Static|BindingFlags.NonPublic)?.GetValue(null) is int used&&used==Time.frameCount)return false;
   var menus=typeof(EscapeMenus).GetField("open",BindingFlags.Static|BindingFlags.NonPublic)?.GetValue(null) as IList<IMenu>;return menus==null||menus.Count==0||ReferenceEquals(menus[menus.Count-1],this);
  }
  internal void ForceClose(){colourPicker?.Cancel();SetFocus(false);if(browser!=null)browser.Hide();EscapeMenus.Closed(this);gameObject.SetActive(false);}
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
   if(colourPicker!=null&&colourPicker.gameObject.activeSelf)
   {
    if(CanHandleBack()&&(keyboard!=null&&keyboard.escapeKey.wasPressedThisFrame||UnityEngine.InputSystem.Gamepad.current?.buttonEast.wasPressedThisFrame==true))
    {
     Close();
    }
    return;
   }
   if(subscribed!=keyboard){if(subscribed!=null)subscribed.onTextInput-=OnText;subscribed=keyboard;if(subscribed!=null)subscribed.onTextInput+=OnText;}
   if(CanHandleBack()&&(keyboard!=null&&keyboard.escapeKey.wasPressedThisFrame||Gamepad.current?.buttonEast.wasPressedThisFrame==true)){Close();return;}
   UpdateUiFocus();
   var selected=EventSystem.current?.currentSelectedGameObject;
   if(focused&&selected!=null&&!selected.transform.IsChildOf(transform))SetFocus(false);
   if(focused&&keyboard!=null)
   {
    int modifiers=Modifiers();
    foreach(var pair in keys)
    {
     var key=keyboard[pair.Key];if(key.wasPressedThisFrame){if((modifiers&2)!=0&&pair.Key==Key.C)browser.Copy();else if((modifiers&2)!=0&&pair.Key==Key.V)browser.Paste();else browser.Key(pair.Value,modifiers,true);}
     if(key.wasReleasedThisFrame)browser.Key(pair.Value,modifiers,false);
    }
   }
   var text=browser.Status;if(text.Length==0)text=focused?"Catalogue input active. Circle / Esc goes back one level.":"Click inside the catalogue to type. The game remains visible.";
   if(status.text!=text)status.text=text;
  }
  int Modifiers(){var k=Keyboard.current;if(k==null)return 0;return(k.altKey.isPressed?1:0)|(k.ctrlKey.isPressed?2:0)|(k.shiftKey.isPressed?4:0);}
  void OnText(char c){if(focused&&c>=32&&c!=127)browser.Character(c,Modifiers());}
  internal void MovePointer(Vector2 screen)
  {
   if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(view,screen,null,out var p))return;
   int x=Mathf.RoundToInt((p.x-view.rect.xMin)/view.rect.width*browser.Width);int y=Mathf.RoundToInt((view.rect.yMax-p.y)/view.rect.height*browser.Height);browser.Move(x,y);
  }
  void UpdateUiFocus()
  {
   var module=EventSystem.current?.currentInputModule as InputSystemUIInputModule;
   var action=module?.leftClick?.action;
   if(outsideClick==action)return;
   if(outsideClick!=null)outsideClick.performed-=OutsideClick;
   outsideClick=action;uiInput=module;
   if(outsideClick!=null)outsideClick.performed+=OutsideClick;
  }
  void OutsideClick(InputAction.CallbackContext context)
  {
   if(pointerButtons.Any||!focused||!context.ReadValueAsButton()||uiInput?.point?.action==null)return;
   if(!RectTransformUtility.RectangleContainsScreenPoint(panel,uiInput.point.action.ReadValue<Vector2>(),null))SetFocus(false);
  }
  internal void PointerMove(int pointer,Vector2 point){if(pointerButtons.Accepts(pointer))MovePointer(point);}
  internal void PointerExit(int pointer){if(!pointerButtons.Any)browser.Move(-1,-1);}
  internal void Press(int pointer,int button,Vector2 point)
  {
   if(!pointerButtons.Press(pointer,button))return;
   if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(null);
   MovePointer(point);SetFocus(true);browser.Down(button);
  }
  internal void Release(int pointer,int button,Vector2 point){if(!pointerButtons.Release(pointer,button))return;MovePointer(point);browser.Up(button);}
  void ReleasePointers(){pointerButtons.Clear(button=>browser?.Up(button));}

  internal void Scroll(int pointer,float amount){if(pointerButtons.Accepts(pointer))browser.Wheel(Mathf.RoundToInt(amount*35));}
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
    ReleasePointers();
    browser.Up(0);browser.Up(1);browser.Up(2);
   }
  }
  void BeginColourPick(int request)
  {
   if(!IsOpen||colourPicker!=null&&colourPicker.gameObject.activeSelf){browser.ColourPickResult(request,null,1);return;}
   SetFocus(false);ReleasePointers();panel.gameObject.SetActive(false);
   if(colourPicker==null)
   {
    var rect=Child("GameColourPicker",transform);rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
    colourPicker=rect.gameObject.AddComponent<GameColourPicker>();
   }
   colourPicker.transform.SetAsLastSibling();colourPicker.Begin(this,browser,catalogueFont,request);
  }
  void CancelColourPick(int request){if(colourPicker!=null&&colourPicker.Request==request)colourPicker.Cancel();}
  internal void EndColourPick(){if(panel!=null)panel.gameObject.SetActive(true);if(gameObject.activeInHierarchy)SetFocus(true);}
  internal void LoseFocus(){colourPicker?.Cancel();SetFocus(false);}
  void OnPaint(IntPtr pointer,uint width,uint height)
  {
   int size=checked((int)(width*height*4));
   if(texture==null||texture.width!=width||texture.height!=height){if(texture!=null)Destroy(texture);texture=new Texture2D((int)width,(int)height,TextureFormat.BGRA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};pixels=new byte[size];image.texture=texture;}
   Marshal.Copy(pointer,pixels,0,size);texture.LoadRawTextureData(pixels);texture.Apply(false,false);
  }
  void OnDisable(){colourPicker?.Cancel();ReleasePointers();if(outsideClick!=null)outsideClick.performed-=OutsideClick;outsideClick=null;uiInput=null;OnFocus(false);EscapeMenus.Closed(this);if(subscribed!=null){subscribed.onTextInput-=OnText;subscribed=null;}}
  void OnDestroy(){OnFocus(false);EscapeMenus.Closed(this);if(browser!=null){browser.BackHandled-=OnBackHandled;browser.PickColourRequested-=BeginColourPick;browser.PickColourCancelled-=CancelColourPick;browser.Paint-=OnPaint;browser.FocusChanged-=OnFocus;}if(texture!=null)Destroy(texture);}
 }
 [HarmonyPatch(typeof(EscapeMenus),"CloseTop")]
 internal static class CatalogueBackFramePatch
 {
  [HarmonyPostfix]static void After(bool __result){if(__result)CatalogueWindow.GameBackFrame=Time.frameCount;}
 }
 [HarmonyPatch(typeof(GameManager),"TextFieldFocused")]
 internal static class CatalogueTypingPatch
 {
  [HarmonyPostfix]static void After(ref bool __result){__result|=CatalogueWindow.BrowserFocused;}
 }
 public sealed class BrowserPointer : MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerMoveHandler,IPointerEnterHandler,IPointerExitHandler,IInitializePotentialDragHandler,IBeginDragHandler,IDragHandler,IEndDragHandler,IScrollHandler
 {
  public CatalogueWindow Window;
  static int Button(PointerEventData e)=>e.button==PointerEventData.InputButton.Left?0:e.button==PointerEventData.InputButton.Right?1:2;
  public void OnPointerDown(PointerEventData e){Window.Press(e.pointerId,Button(e),e.position);}
  public void OnPointerUp(PointerEventData e){Window.Release(e.pointerId,Button(e),e.position);}
  public void OnPointerMove(PointerEventData e){Window.PointerMove(e.pointerId,e.position);}
  public void OnPointerEnter(PointerEventData e){Window.PointerMove(e.pointerId,e.position);}
  public void OnPointerExit(PointerEventData e){Window.PointerExit(e.pointerId);}
  public void OnInitializePotentialDrag(PointerEventData e){e.useDragThreshold=false;}
  public void OnBeginDrag(PointerEventData e){Window.PointerMove(e.pointerId,e.position);}
  public void OnDrag(PointerEventData e){Window.PointerMove(e.pointerId,e.position);}
  public void OnEndDrag(PointerEventData e){Window.Release(e.pointerId,Button(e),e.position);}
  public void OnScroll(PointerEventData e){Window.PointerMove(e.pointerId,e.position);Window.Scroll(e.pointerId,e.scrollDelta.y);}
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
