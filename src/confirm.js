function(token,encoded,total,free,extra,deposit){
 const id='koi-confirm-recipe'
 document.getElementById(id)?.remove()
 const dialog=document.createElement('dialog')
 dialog.id=id
 dialog.setAttribute('aria-labelledby','koi-confirm-title')
 dialog.style.cssText='width:min(520px,92vw);max-height:90vh;padding:22px;box-sizing:border-box;overflow:auto'
 dialog.innerHTML='<div class="eyebrow">COSMIKOI STATUE</div><h2 id="koi-confirm-title">Equip recipe?</h2><p></p><div style="max-height:32vh;overflow:auto;white-space:pre-wrap;line-height:1.75;padding:12px;background:#101622;border-radius:10px" tabindex="0"></div><p style="font-size:14px;color:#c0c9db"></p><div style="display:flex;gap:12px;position:sticky;bottom:0;background:var(--panel);padding:6px 0"><button autofocus style="flex:1;min-height:48px">Cancel</button><button class="primary" style="flex:1;margin:0;min-height:48px">Confirm</button></div>'
 const [cancel,confirm]=dialog.querySelectorAll('button')
 const [summary,note]=dialog.querySelectorAll('p')
 summary.textContent='Withdraw '+total+' CosmiKoi · '+(free-total)+' of '+free+' free slots will remain.'
 dialog.children[3].textContent=new TextDecoder().decode(Uint8Array.from(atob(encoded),c=>c.charCodeAt(0)))
 note.textContent=(extra?'Your current set stays equipped. Items of the same effect may change its colour or strength. ':'')+'Keep the statue open. Stopping leaves withdrawn items equipped.'
 if(deposit){
  dialog.querySelector('h2').textContent='Deposit all CosmiKoi?'
  summary.textContent='Return all '+total+' CosmiKoi from your backpack and hotbar to your statue, including any you equipped manually.'
  note.textContent='Keep your statue open. Stop cancels the remaining batches, not the one already sent.'
  confirm.textContent='Deposit all'
 }
 cancel.onclick=()=>dialog.close()
 dialog.onclose=()=>{
  dialog.remove()
  if(!confirm.disabled)document.title='KoiRecipe:cancel-'+token+':1'
 }
 confirm.onclick=()=>{
  if(!dialog.open||confirm.disabled)return
  confirm.disabled=true
  dialog.close()
  document.title='KoiRecipe:accept-'+token+':1'
 }
 document.body.append(dialog)
 dialog.showModal()
}
