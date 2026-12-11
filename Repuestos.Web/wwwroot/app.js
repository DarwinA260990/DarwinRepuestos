'use strict';
// El frontend y la API son aplicaciones independientes, comunicadas mediante HTTP/JSON.
const API = 'https://localhost:7123/api';
const $ = s => document.querySelector(s);
const money = n => new Intl.NumberFormat('es-DO', {style:'currency',currency:'DOP'}).format(n);
const date = s => new Date(s).toLocaleString('es-DO');
const esc = value => String(value ?? '').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
let state = {marcas:[],repuestos:[],clientes:[],ventas:[]};
let cart = [], editing = null, deleting = null;
const routes = {marcas:'Marcas',repuestos:'Repuestos',clientes:'Clientes',ventas:'Ventas'};
async function request(path, method='GET', body) {
  let response;
  try { response = await fetch(`${API}/${path}`, {method, headers:body ? {'Content-Type':'application/json'} : {}, body:body ? JSON.stringify(body) : undefined}); }
  catch { throw new Error('No se pudo conectar con la API. Mantén abierto el CMD de la API y visita https://localhost:7123/api/salud para comprobar el certificado.'); }
  if (response.status === 204) return null;
  const text = await response.text(); let data;
  try { data = JSON.parse(text); } catch { data = text; }
  if (!response.ok) throw new Error(typeof data === 'string' ? data : data.mensaje || (data.errors ? Object.values(data.errors).flat().join('\n') : data.title) || `Error ${response.status}`);
  return data;
}
function notice(message, failure=false) { $('#notice').textContent=message; $('#notice').classList.toggle('failure',failure); $('#notice').hidden=false; }
async function refresh() {
  const values = await Promise.all(Object.values(routes).map(route => request(route)));
  Object.keys(routes).forEach((key,i) => state[key]=values[i]);
  $('#connection').textContent='● API conectada'; render();
}
function table(headers, rows, empty='No hay registros todavía.') {
  return rows.length ? `<table><thead><tr>${headers.map(h=>`<th scope="col">${h}</th>`).join('')}</tr></thead><tbody>${rows.join('')}</tbody></table>` : `<p class="empty">${esc(empty)}</p>`;
}
function actions(kind,id) {return `<div class="actions"><button data-edit="${kind}" data-id="${id}">Editar</button><button class="delete" data-delete="${kind}" data-id="${id}">Eliminar</button></div>`;}
function salesTable(ventas) {return table(['Factura','Fecha','Cliente','Total',''],ventas.map(v=>`<tr><td><strong>#${v.id.toString().padStart(5,'0')}</strong></td><td>${esc(date(v.fecha))}</td><td>${esc(v.clienteNombre)}</td><td>${money(v.total)}</td><td><button data-invoice="${v.id}">Ver factura</button></td></tr>`));}
function render() {
  const query = $('#search-repuestos').value.toLowerCase();
  const products = state.repuestos.filter(r=>`${r.codigo} ${r.nombre} ${r.marcaNombre}`.toLowerCase().includes(query));
  $('#table-repuestos').innerHTML=table(['Código','Repuesto','Marca','Precio','Existencia','Acciones'],products.map(r=>`<tr><td>${esc(r.codigo)}</td><td><strong>${esc(r.nombre)}</strong></td><td>${esc(r.marcaNombre)}</td><td>${money(r.precio)}</td><td><span class="pill ${r.cantidad<=5?'low':''}">${r.cantidad} uds.</span></td><td>${actions('repuestos',r.id)}</td></tr>`));
  $('#table-marcas').innerHTML=table(['Nombre','Repuestos registrados','Acciones'],state.marcas.map(m=>`<tr><td><strong>${esc(m.nombre)}</strong></td><td>${state.repuestos.filter(r=>r.marcaId===m.id).length}</td><td>${actions('marcas',m.id)}</td></tr>`));
  const cq=$('#search-clientes').value.toLowerCase();
  $('#table-clientes').innerHTML=table(['Cliente','Documento','Teléfono','Dirección','Acciones'],state.clientes.filter(c=>`${c.nombre} ${c.documento}`.toLowerCase().includes(cq)).map(c=>`<tr><td><strong>${esc(c.nombre)}</strong></td><td>${esc(c.documento)}</td><td>${esc(c.telefono)}</td><td>${esc(c.direccion)}</td><td>${actions('clientes',c.id)}</td></tr>`));
  $('#table-ventas').innerHTML=salesTable(state.ventas);
  $('#recent-sales').innerHTML=salesTable(state.ventas.slice(0,5));
  $('#low-stock').innerHTML=table(['Código','Repuesto','Marca','Existencia'],state.repuestos.filter(r=>r.cantidad<=5).map(r=>`<tr><td>${esc(r.codigo)}</td><td>${esc(r.nombre)}</td><td>${esc(r.marcaNombre)}</td><td><span class="pill low">${r.cantidad} uds.</span></td></tr>`),'Todos los productos tienen más de 5 unidades.');
  const cards=[['Ventas registradas',state.ventas.length,'Facturas emitidas'],['Importe vendido',money(state.ventas.reduce((sum,v)=>sum+v.total,0)),'Total acumulado'],['Repuestos',state.repuestos.length,`${state.repuestos.reduce((sum,r)=>sum+r.cantidad,0)} unidades en inventario`],['Clientes',state.clientes.length,'Clientes registrados']];
  $('#metrics').innerHTML=cards.map(([label,value,note])=>`<div class="metric"><p>${label}</p><strong>${value}</strong><small>${note}</small></div>`).join('');
}
function page(name){document.querySelectorAll('.page').forEach(p=>p.hidden=p.id!==name);document.querySelectorAll('[data-page]').forEach(b=>b.classList.toggle('active',b.dataset.page===name));$('#page-title').textContent={inicio:'Resumen del negocio',repuestos:'Inventario de repuestos',marcas:'Marcas',clientes:'Clientes',ventas:'Ventas y facturas'}[name];$('#notice').hidden=true;}
const fields={marcas:[['nombre','Nombre','text',100]],repuestos:[['codigo','Código','text',50],['nombre','Nombre','text',150],['precio','Precio (RD$)','number'],['cantidad','Cantidad disponible','number'],['marcaId','Marca','select']],clientes:[['nombre','Nombre completo','text',100],['documento','Documento','text',30],['telefono','Teléfono','tel',25],['direccion','Dirección','text',250]]};
function openEdit(kind,id=null){
  if(kind==='repuestos'&&!state.marcas.length){notice('Primero registra una marca.',true);return;}
  const record=id ? state[kind].find(r=>r.id===id) : {};
  editing={kind,id};$('#edit-error').textContent='';$('#edit-title').textContent=`${id?'Editar':'Registrar'} ${ {marcas:'marca',repuestos:'repuesto',clientes:'cliente'}[kind]}`;
  $('#edit-fields').innerHTML=fields[kind].map(([key,label,type,max])=>`<label>${label}${type==='select'?`<select name="${key}" required>${state.marcas.map(m=>`<option value="${m.id}" ${record[key]===m.id?'selected':''}>${esc(m.nombre)}</option>`).join('')}</select>`:`<input name="${key}" type="${type}" value="${esc(record[key]??'')}" required ${max?`maxlength="${max}"`:''} ${type==='number'?`min="${key==='precio'?'0.01':'0'}" max="${key==='precio'?'9999999999999999.99':'2147483647'}" step="${key==='precio'?'0.01':'1'}"`:''}>`}</label>`).join('');
  $('#edit-dialog').showModal();
}
$('#edit-form').addEventListener('submit',async e=>{
  e.preventDefault();const button=e.submitter;button.disabled=true;
  const body=Object.fromEntries(new FormData(e.target));if(editing.id)body.id=editing.id;
  if(editing.kind==='repuestos')for(const key of ['precio','cantidad','marcaId'])body[key]=Number(body[key]);
  try{await request(routes[editing.kind]+(editing.id?`/${editing.id}`:''),editing.id?'PUT':'POST',body);$('#edit-dialog').close();await refresh();notice('Cambios guardados correctamente.');}catch(error){$('#edit-error').textContent=error.message;}finally{button.disabled=false;}
});
function openSale(){
  if(!state.clientes.length||!state.repuestos.some(r=>r.cantidad>0)){notice('Registra un cliente y un repuesto con existencia antes de crear una venta.',true);return;}
  cart=[];$('#sale-error').textContent='';$('#sale-client').innerHTML=state.clientes.map(c=>`<option value="${c.id}">${esc(c.nombre)} · ${esc(c.documento)}</option>`).join('');
  $('#sale-product').innerHTML=state.repuestos.filter(r=>r.cantidad>0).map(r=>`<option value="${r.id}">${esc(r.codigo)} · ${esc(r.nombre)} (${r.cantidad} uds.) · ${money(r.precio)}</option>`).join('');
  $('#sale-quantity').value=1;renderCart();$('#sale-dialog').showModal();
}
function renderCart(){
  $('#cart').innerHTML=table(['Repuesto','Cantidad','Precio','Subtotal',''],cart.map(line=>`<tr><td>${esc(line.nombre)}</td><td>${line.cantidad}</td><td>${money(line.precio)}</td><td>${money(line.cantidad*line.precio)}</td><td><button type="button" data-remove="${line.id}" aria-label="Quitar ${esc(line.nombre)}">Quitar</button></td></tr>`),'Agrega los repuestos de esta venta.');
  $('#cart-total').textContent=money(cart.reduce((sum,line)=>sum+line.cantidad*line.precio,0));$('#confirm-sale').disabled=!cart.length;
}
$('#add-line').onclick=()=>{
  const repuesto=state.repuestos.find(r=>r.id===Number($('#sale-product').value));const cantidad=Number($('#sale-quantity').value);const line=cart.find(l=>l.id===repuesto?.id);
  if(!repuesto||!Number.isInteger(cantidad)||cantidad<=0){$('#sale-error').textContent='Selecciona un repuesto y una cantidad entera positiva.';return;}
  if(cantidad+(line?.cantidad||0)>repuesto.cantidad){$('#sale-error').textContent='La cantidad supera la existencia disponible.';return;}
  if(line)line.cantidad+=cantidad;else cart.push({...repuesto,cantidad});$('#sale-error').textContent='';renderCart();
};
$('#sale-form').addEventListener('submit',async e=>{
  e.preventDefault();if(!cart.length)return;$('#confirm-sale').disabled=true;
  try{const venta=await request('Ventas','POST',{clienteId:Number($('#sale-client').value),detalles:cart.map(l=>({repuestoId:l.id,cantidad:l.cantidad}))});$('#sale-dialog').close();await refresh();showInvoice(venta);notice('Venta registrada. El inventario fue actualizado.');}catch(error){$('#sale-error').textContent=error.message;}finally{$('#confirm-sale').disabled=false;}
});
function showInvoice(v){
  $('#invoice').innerHTML=`<p class="eyebrow">COMPROBANTE DE VENTA</p><h2>Darwin Repuestos</h2><div class="invoice-meta"><strong>Factura #${v.id.toString().padStart(5,'0')}</strong><br>${esc(date(v.fecha))}</div><p><strong>${esc(v.clienteNombre)}</strong><br>Documento: ${esc(v.clienteDocumento)}<br>Teléfono: ${esc(v.clienteTelefono)}<br>${esc(v.clienteDireccion)}</p>${table(['Código / Descripción','Cant.','Precio','Importe'],v.detalles.map(d=>`<tr><td>${esc(d.codigo)}<br>${esc(d.nombre)}</td><td>${d.cantidad}</td><td>${money(d.precio)}</td><td>${money(d.subtotal)}</td></tr>`))}<p class="sale-total">Total de venta <strong>${money(v.total)}</strong></p><p class="invoice-note">Gracias por su compra. Comprobante académico de venta, sin numeración fiscal. Importe total sin impuestos ni descuentos adicionales.</p>`;
  $('#invoice-dialog').showModal();
}
$('#delete-form').addEventListener('submit',async e=>{e.preventDefault();e.submitter.disabled=true;try{await request(`${routes[deleting.kind]}/${deleting.id}`,'DELETE');$('#delete-dialog').close();await refresh();notice('Registro eliminado.');}catch(error){$('#delete-error').textContent=error.message;}finally{e.submitter.disabled=false;}});
document.addEventListener('click',async e=>{
 const b=e.target.closest('button');if(!b)return;
 if(b.classList.contains('close-dialog'))b.closest('dialog').close();
 if(b.dataset.page)page(b.dataset.page);
 if(b.dataset.new)openEdit(b.dataset.new);
 if(b.dataset.edit)openEdit(b.dataset.edit,Number(b.dataset.id));
 if(b.dataset.delete){deleting={kind:b.dataset.delete,id:Number(b.dataset.id)};const r=state[deleting.kind].find(r=>r.id===deleting.id);$('#delete-description').textContent=`¿Eliminar «${r.nombre}»? Esta acción no se puede deshacer.`;$('#delete-error').textContent='';$('#delete-dialog').showModal();}
 if(b.dataset.remove){cart=cart.filter(l=>l.id!==Number(b.dataset.remove));renderCart();}
 if(b.dataset.invoice){try{showInvoice(await request(`Ventas/${b.dataset.invoice}`));}catch(error){notice(error.message,true);}}
});
$('#search-repuestos').oninput=render;$('#search-clientes').oninput=render;
$('#start-sale').onclick=$('#new-sale').onclick=openSale;
$('#print-invoice').onclick=()=>window.print();
refresh().catch(error=>{$('#connection').textContent='API sin conexión';notice(error.message,true);});
