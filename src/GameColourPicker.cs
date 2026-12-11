using System;
using System.Collections;
using System.Collections.Generic;
using ReworkedCopium;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
namespace ShorelandsCatalogue
{
 public sealed class GameColourPicker : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
 {
  CatalogueWindow owner;
  Browser browser;
  Canvas canvas;
  int request,pointer;
  internal int Request=>request;
  bool activeRequest,armed,capturing,canvasHidden,canvasWasEnabled;
  readonly List<Graphic> hiddenGraphics=new List<Graphic>();
  internal void Begin(CatalogueWindow window,Browser backend,TMP_FontAsset font,int id)
  {
   owner=window;browser=backend;request=id;activeRequest=true;armed=false;capturing=false;
   if(GetComponent<Image>()==null)
   {
    var image=gameObject.AddComponent<Image>();image.color=new Color(0,0,0,0);image.raycastTarget=true;
    var label=CatalogueWindow.Label("Instructions",transform,font,"Pick a colour: click in the game. Right-click, Esc or controller Back cancels.",17);
    label.alignment=TextAlignmentOptions.Center;label.rectTransform.anchorMin=new Vector2(0,1);label.rectTransform.anchorMax=Vector2.one;label.rectTransform.pivot=new Vector2(.5f,1);label.rectTransform.sizeDelta=new Vector2(-24,48);label.rectTransform.anchoredPosition=new Vector2(0,-10);
   }
   gameObject.SetActive(true);GameManager.BlockPlayerActions(this);
  }
  public void OnPointerDown(PointerEventData e)
  {
   if(!activeRequest||capturing)return;
   if(e.button==PointerEventData.InputButton.Right){Cancel();return;}
   if(e.button==PointerEventData.InputButton.Left){armed=true;pointer=e.pointerId;}
  }
  public void OnPointerUp(PointerEventData e)
  {
   if(!activeRequest||capturing||!armed||e.pointerId!=pointer||e.button!=PointerEventData.InputButton.Left)return;
   armed=false;capturing=true;StartCoroutine(Capture(e.position));
  }
  IEnumerator Capture(Vector2 position)
  {
   string hex=null;int code=2;Texture2D texture=null;
   canvas=owner.GetComponent<Canvas>();canvasWasEnabled=canvas.enabled;canvas.enabled=false;canvasHidden=true;
   if(CursorUI.Instance!=null)foreach(var graphic in CursorUI.Instance.GetComponentsInChildren<Graphic>(true))Hide(graphic);
   foreach(var cursor in Resources.FindObjectsOfTypeAll<VirtualMouseInput>())if(cursor.gameObject.scene.IsValid())Hide(cursor.cursorGraphic);
   yield return new WaitForEndOfFrame();
   try
   {
    if(!Application.isFocused)code=1;
    else
    {
     texture=ScreenCapture.CaptureScreenshotAsTexture();
     if(texture!=null)
     {
      var x=Mathf.Clamp(Mathf.FloorToInt(position.x/Mathf.Max(1,Screen.width)*texture.width),0,texture.width-1);
      var y=Mathf.Clamp(Mathf.FloorToInt(position.y/Mathf.Max(1,Screen.height)*texture.height),0,texture.height-1);
      Color32 colour=texture.GetPixel(x,y);hex="#"+colour.r.ToString("X2")+colour.g.ToString("X2")+colour.b.ToString("X2");code=0;
     }
    }
   }
   catch(Exception e){Debug.LogWarning("Catalogue colour sampling failed: "+e.GetType().Name);}
   finally{if(texture!=null)Destroy(texture);RestoreRendering();}
   Complete(hex,code);
  }
  void Hide(Graphic graphic){if(graphic!=null&&graphic.enabled&&!hiddenGraphics.Contains(graphic)){hiddenGraphics.Add(graphic);graphic.enabled=false;}}
  void RestoreRendering()
  {
   if(canvasHidden&&canvas!=null)canvas.enabled=canvasWasEnabled;
   canvasHidden=false;
   foreach(var graphic in hiddenGraphics)if(graphic!=null)graphic.enabled=true;
   hiddenGraphics.Clear();
  }
  internal void Cancel(){if(!activeRequest)return;StopAllCoroutines();RestoreRendering();Complete(null,1);}
  void Complete(string hex,int code)
  {
   if(!activeRequest)return;activeRequest=false;armed=false;capturing=false;GameManager.UnblockPlayerActions(this);
   browser?.ColourPickResult(request,hex,code);gameObject.SetActive(false);owner?.EndColourPick();
  }
  void OnDisable(){if(activeRequest)Cancel();else{RestoreRendering();GameManager.UnblockPlayerActions(this);}}
  void OnDestroy(){RestoreRendering();GameManager.UnblockPlayerActions(this);}
 }
}
