/* Búsqueda y filtro solo visuales (filtran filas ya presentes en el navegador).
   No crean, editan ni eliminan datos de la base de datos. */
(function () {
  'use strict';
  function normalize(text) { return (text || '').normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLowerCase().trim(); }
  function update(id) {
    var table=document.getElementById(id);
    if(!table || !table.tBodies.length) return;
    var search=document.querySelector('[data-wh-search="'+id+'"]');
    var filter=document.querySelector('[data-wh-status="'+id+'"]');
    var query=normalize(search && search.value), status=normalize(filter && filter.value);
    var tbody=table.tBodies[0], rows=Array.prototype.slice.call(tbody.querySelectorAll('tr'));
    var visible=0;
    rows.forEach(function(row){
      if(row.classList.contains('wh-ap-no-match')) {row.remove();return;}
      if(row.querySelector('td[colspan]')) return;
      var okText=!query||normalize(row.textContent).includes(query);
      var badge=row.querySelector('.badge,.wh-ap-state');
      var okStatus=!status||(badge && normalize(badge.textContent).includes(status));
      row.hidden=!(okText&&okStatus);
      if(!row.hidden)visible++;
    });
    if(visible===0 && rows.some(function(r){return !r.querySelector('td[colspan]');})) {
      var tr=document.createElement('tr');tr.className='wh-ap-no-match';
      var td=document.createElement('td');td.colSpan=table.tHead ? table.tHead.rows[0].cells.length : 1;
      td.className='wh-ap-empty';td.textContent='No hay coincidencias con los filtros seleccionados.';
      tr.appendChild(td);tbody.appendChild(tr);
    }
  }
  document.addEventListener('DOMContentLoaded',function () {
    document.querySelectorAll('[data-wh-search], [data-wh-status]').forEach(function(el){
      el.addEventListener(el.tagName==='SELECT'?'change':'input',function(){update(el.getAttribute('data-wh-search')||el.getAttribute('data-wh-status'));});
    });
    document.querySelectorAll('[data-wh-clear]').forEach(function(btn){
      btn.addEventListener('click',function(){
        var id=btn.getAttribute('data-wh-clear');
        document.querySelectorAll('[data-wh-search="'+id+'"], [data-wh-status="'+id+'"]').forEach(function(el){el.value='';});
        update(id);
      });
    });
  });
})();
