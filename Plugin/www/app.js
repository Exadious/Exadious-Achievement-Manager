'use strict';
const $=s=>document.querySelector(s), main=$('#main');
const paths={
 tiles:'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z',
 rows:'M3 5h2m4 0h12M3 12h2m4 0h12M3 19h2m4 0h12',
 cup:'M7 3h10v7a5 5 0 0 1-10 0zM7 5H3q0 7 5 7m9-7h4q0 7-5 7m-4 3v5m-5 1h10',
 dashboard:'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z',
 bot:'M5 7h14q2 0 2 2v9q0 2-2 2H5q-2 0-2-2V9q0-2 2-2M12 7V3H9M8 12v2m8-2v2M1 12v3m22-3v3',
 games:'M7 6h10q3 0 4 5l1 6q0 5-6-1H8q-6 6-6 1l1-6q1-5 4-5M6 11h4m-2-2v4m7-1h.1m2-2h.1',
 chart:'M4 20V10m8 10V4m8 16v-7',
 clock:'M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0M12 7v5l3 2',
 history:'M3 11a9 9 0 1 1 2 7M3 5v6h6m3-4v5l4 2',
 save:'M3 6q0-4 9-4t9 4-9 4-9-4v12q0 4 9 4t9-4V6M3 12q0 4 9 4t9-4',
 user:'M16 8a4 4 0 1 1-8 0 4 4 0 1 1 8 0M4 21q0-6 8-6t8 6',
 settings:'M3 6h5m5 0h8M3 12h10m5 0h3M3 18h3m5 0h10M8 4h5v4H8zm5 6h5v4h-5zm-7 6h5v4H6z',
 menu:'M3 6h18M3 12h18M3 18h18',refresh:'M20 10a8 8 0 1 0-2 8m2-14v6h-6',
 bell:'M5 10a7 7 0 1 1 14 0v4l2 3H3l2-3zM10 20q2 3 4 0',
 sun:'M17 12a5 5 0 1 1-10 0 5 5 0 1 1 10 0M12 1v2m0 18v2M1 12h2m18 0h2M4 4l2 2m12 12 2 2M4 20l2-2M18 6l2-2',
 star:'M12 2l3 6 7 1-5 5 1 7-6-3-6 3 1-7-5-5 7-1z',arrow:'M4 12h16m-6-6 6 6-6 6',
 search:'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0m-2 5 6 6'
};
const icon=(k,fill=false)=>`<svg aria-hidden="true" viewBox="0 0 24 24" fill="${fill?'currentColor':'none'}" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round"><path d="${paths[k]}"/></svg>`;
let pages,groups,filters,eventName;
function navigation(){
pages={dashboard:[t('Dashboard'),'dashboard'],bots:[t('Bots'),'bot'],automation:[t('Automatisierung'),'clock'],games:[t('Spiele'),'games'],achievements:[t('Achievements'),'cup'],statistics:[t('Statistiken'),'chart'],times:[t('Zeitverwaltung'),'clock'],history:[t('Verlauf'),'history'],backups:[t('Backups'),'save'],profiles:[t('Profile'),'user'],settings:[t('Einstellungen'),'settings']};
groups={dashboard:t('Übersicht'),games:t('Bibliothek'),history:t('Verwaltung')};
filters={all:t('Alle'),unlocked:t('Freigeschaltet'),locked:t('Gesperrt'),hidden:t('Versteckt'),visible:t('Sichtbar'),unknown:t('Unbekannt'),favorites:t('Favoriten')};
 eventName={'backup-delete':t('Backup gelöscht.'),'backup-expired':t('Backup abgelaufen'),auto:t('Automatische Sicherung'),manual:t('Manuelles Backup'),favorite:t('Favorit'),watch:t('Beobachtung'),time:t('Zeitnotiz'),profile:t('Profil'),archive:t('Archiv'),import:t('Import'),export:t('Export')};
 $('nav').innerHTML=Object.entries(pages).map(([k,[title,i]])=>`${groups[k]?`<label>${groups[k]}</label>`:''}<a href="#${k}">${icon(i)}${title}</a>`).join('');
}
const esc=x=>String(x??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const symbol=k=>`<span class="symbol">${icon(k)}</span>`;
document.querySelectorAll('[data-icon]').forEach(el=>el.innerHTML=icon(el.dataset.icon));
let sort='default';
const defaults=()=>({rarity:'all',visibility:'all',scope:'all'});
let facets=defaults();
function advancedFilters(data){
 const field=(id,title,choices)=>`<label>${t(title)}${select(id,choices,facets[id],t(title))}</label>`;
 return `<div class="facets">
 ${field('rarity','Globale Freischaltquote',{all:t('Alle'),ultra:'< 1 %',rare:'1 – < 10 %',normal:'10 – < 50 %',common:'≥ 50 %',missing:t('Unbekannt')})}
 ${field('visibility','Sichtbarkeit',{all:t('Alle'),visible:t('Sichtbar'),hidden:t('Versteckt')})}
 ${field('scope','Inhalt',{all:t('Alle'),base:t('Ohne DLC-Zuordnung'),dlc:'DLC'})}
 ${btn('resetFilters',t('Filter zurücksetzen'))}</div>
 <small>${data.Results.Total} / ${data.Total} ${t('Achievements')} · ${data.HasRates===false?t('Globale Quoten nicht verfügbar'):t('Globale Freischaltquote')+' · Steam'}</small>`;
}
function achievementDetails(a){
 const percent=a.GlobalPercent,known=Number.isFinite(percent);
 const rate=known?percent.toLocaleString(language(),{maximumFractionDigits:4})+' %':t('Unbekannt');
 const item=(key,value)=>`<div><dt>${esc(key)}</dt><dd>${esc(value)}</dd></div>`;
 return `<details class="achievementDetails"><summary>${t('Details')} · ${t('Globale Freischaltquote')} <strong>${rate}</strong></summary>
 ${known?`<progress max="100" value="${percent}" aria-label="${t('Globale Freischaltquote')}"></progress>`:''}
 <dl>${item('API-ID',a.Api)}${item(t('Sichtbarkeit'),a.Hidden?t('Versteckt'):t('Sichtbar'))}
 ${item(t('Inhalt'),a.Dlc?'DLC '+a.Dlc:t('Ohne DLC-Zuordnung'))}
 ${item(t('Freischaltzeit'),a.UnlockedUtc?date(a.UnlockedUtc):'–')}
 ${item(t('Statusquelle'),a.StatusSource||t('Unbekannt'))}
 ${item(t('Favorit'),local['achievement:'+a.Api]?'★':'–')}</dl></details>`;
}
let password='',bots=[],bot,game,settings,screen,page=1,q='',filter='',selected=new Set(),compare=new Set(),request,writing=false,toastTimer,local={};
const preference=(id,options,fallback)=>{
 const value=preferencesStore.getItem('am.'+id);
 return Object.hasOwn(options,value)?value:fallback;
};
const sizes={10:10,20:20,50:50,100:100};
const formats={'de-DE':'31.12.2026','en-GB':'31/12/2026','en-US':'12/31/2026'};
const size=()=>Number(preference('size',sizes,'20'));
const select=(id,opts,val,label)=>`<select id="${id}" aria-label="${label}">${Object.entries(opts).map(([v,n])=>`<option value="${esc(v)}"${v===val?' selected':''}>${esc(n)}</option>`).join('')}</select>`;
const btn=(a,label,v='',cls='')=>`<button class="${cls}" data-act="${a}" data-val="${esc(v)}">${label}</button>`;
const go=(where,label)=>btn('go',label+icon('arrow'),where,'link');
function clockOptions(){
 const mode=preferencesStore.getItem('am.clockStyle');
 return mode==='24'?{hourCycle:'h23'}:mode==='12'?{hourCycle:'h12'}:{};
}
const date=v=>v?new Date(v).toLocaleString(preference('format',formats,'de-DE'),{dateStyle:'medium',timeStyle:'short',...clockOptions(),timeZone:preferencesStore.getItem('am.zone')==='utc'?'UTC':undefined})+(preferencesStore.getItem('am.zone')==='utc'?' UTC':''):'–';
const empty=(title,text,action='',i='games')=>`<div class="empty">${symbol(i)}<h2>${esc(title)}</h2><p>${esc(text)}</p>${action}</div>`;
const hero=(tag,title,sub,action)=>`<section class="hero"><div><span class="eyebrow">${esc(tag)}</span><h2>${esc(title)}</h2><p>${esc(sub)}</p>${action}</div></section>`;
const heading=(desc='',tools='')=>`<div class="row between"><div><h1>${pages[screen][0]}</h1>${desc?`<p>${esc(desc)}</p>`:''}</div>${tools}</div>`;
function toast(text){clearTimeout(toastTimer);$('#toast').textContent=text;$('#toast').hidden=false;toastTimer=setTimeout(()=>$('#toast').hidden=true,5500)}
function ask(title,details,initial=null,accept=t('Bestätigen')){
 return new Promise(resolve=>{
  const modal=$('#modal'), input=$('#answer');
  $('#question').textContent=title;$('#details').textContent=details;$('#accept').textContent=accept;
  input.hidden=initial===null;input.value=initial??'';input.required=!input.hidden;
  $('#form').onsubmit=e=>{e.preventDefault();modal.close('yes')};
  $('#cancel').onclick=()=>modal.close('no');
  modal.returnValue='';modal.onclose=()=>resolve(modal.returnValue==='yes'?(initial===null?true:input.value.trim()):null);
  modal.showModal();(input.hidden?$('#cancel'):input).focus();
 });
}
const api=new URL('../Api/EXAAchievementManager/',location.href);
const clientVersion='1.1.0';
let connectionTimer,connectionFailures=0,renderFailed=false;
function transient(e){
 return e.name==='TimeoutError'||e instanceof TypeError||[408,429,500,502,503,504].includes(e.status);
}
function monitor(delay=15000){
 clearTimeout(connectionTimer);
 connectionTimer=setTimeout(checkConnection,delay);
}
function connectionLost(){
 $('#connection').textContent=t('Verbindung wird wiederhergestellt …');
 $('#led').classList.remove('on');
 monitor(Math.min(30000,2000*2**Math.min(4,connectionFailures++)));
}
async function checkConnection(){
 const context=request;
 if($('#login'))return;
 if(writing||!context){monitor(2000);return}
 try{
  const signal=AbortSignal.any([context.signal,AbortSignal.timeout(10000)]);
  const [info,list]=await Promise.all([call('Settings',signal),call('Bots',signal)]);
  if(context!==request||writing){monitor(2000);return}
  const current=list.find(b=>b.Name===bot?.Name);
  const changed=renderFailed||!settings||settings.Version!==info.Version||
   current?.Online!==bot?.Online||current?.SteamId64!==bot?.SteamId64||
   current?.AutomaticApp!==bot?.AutomaticApp||current?.ScheduleReadFailed!==bot?.ScheduleReadFailed||list.length!==bots.length;
  connectionFailures=0;
  if(changed){await render(true);return}
  receiveNotices(current);
  status();
  monitor();
 }catch(e){
  if(context!==request)return;
  if(e.status===401){password='';login(t('ASF verlangt eine Anmeldung.'));return}
  if(transient(e))connectionLost();else monitor();
 }
}
window.addEventListener('online',()=>{if(!$('#login'))monitor(0)});
async function call(path,signal,body){
 if(!body)signal=signal?AbortSignal.any([signal,AbortSignal.timeout(60000)]):AbortSignal.timeout(60000);
 const headers={Accept:'application/json'};
 if(password)headers.Authentication=password;
 if(body)Object.assign(headers,{'X-ASFAM-Request':'1','Content-Type':'application/json'});
 const res=await fetch(new URL(path,api),{headers,signal,cache:'no-store',redirect:'error',method:body?'POST':'GET',body:body?JSON.stringify(body):undefined});
 const data=await res.json().catch(()=>null);
 if(res.status===413)throw Error(t('Die Auswahl überschreitet das IPC-Limit von 64 KiB. Bitte verkleinern.'));
 if(!res.ok||!data?.Success)throw Object.assign(new Error(statusText(data?.Message)||`${t('ASF antwortet mit HTTP')} ${res.status}.`),{status:res.status});
 return data.Result;
}
const base=()=>`Bots/${encodeURIComponent(bot.Name)}/`;
const get=path=>call(base()+path,request.signal);
const gamePath=()=>`Games/${game.Id}/`;
function changeBot(b){
 if(bot?.Name!==b?.Name||bot?.SteamId64!==b?.SteamId64){
  game=null;selected.clear();achievementStates.clear();compare.clear();page=1;q=filter='';
 }
 bot=b;
 receiveNotices(b);
}
function status(){
 $('#bot').innerHTML=bots.length?bots.map(b=>`<option ${b===bot?'selected':''} value="${esc(b.Name)}">${esc(b.Name)}${b.Online?'':' · '+t('offline')}</option>`).join(''):`<option>${t('Kein Bot')}</option>`;
 $('#bot').disabled=!bots.length;
 $('#title').textContent=game?.Name||t('Spiel wählen');
 const cover=$('#cover');
 if(cover.dataset.id!==String(game?.Id)){
  cover.dataset.id=String(game?.Id);
  cover.innerHTML=game?art(game):icon('games');
 }
 $('#led').classList.toggle('on',!!settings);
 $('#version').textContent=settings?'v'+settings.Version.replace(/\.0$/,''):'';
 $('#connection').textContent=settings?t('ASF verbunden'):t('IPC getrennt');
 $('#updateClient').hidden=!settings||settings.Version.replace(/\.0$/,'')===clientVersion;
 $('#updateClient').textContent=t('Neue Version laden');
}
function navigate(where){
 if(location.hash==='#'+where)render(true);else location.hash=where;
}
function menu(open){$('#rail').classList.toggle('open',open);$('#shade').hidden=!open}
const palettes={
 dark:['Amethyst','0e1018','171a26','1e2231','b9a2ff','7951e6','302747'],
 light:['Pearl','f4f5fa','ffffff','eff0fa','6644c0','6943c7','ebe4ff'],
 ember:['Ember','1e191b','302426','403632','ffb590','a34733','532e27'],
 crimson:['Crimson','131728','1e263e','303952','ff9c93','b51c3a','51182a'],
 apricot:['Apricot','fff1db','fff9f0','f6d8c4','006f70','007678','fbc691'],
 twilight:['Twilight','101f31','172e49','294461','efb8db','91567e','423959'],
 sage:['Sage','e1ebdf','fff6e8','f5ddce','345f61','47675a','bddbd6'],
 polar:['Polar','06111a','0e1e2c','203346','c0d0d5','415a70','304358'],
 lagoon:['Lagoon','04181f','082c35','0d414a','72e2e4','006f76','10565e'],
 glacier:['Glacier','d6eeff','f1f8ff','c1ddfa','114476','184e89','a6ccef'],
 graphite:['Graphite','101d26','192934','2b3d4b','d0d6d5','496071','354a56'],
 plum:['Plum','1b061f','301342','4b2653','ffd6ca','984c70','613554'],
 dusk:['Dusk','161e40','212f55','32436c','eeb8d8','86527b','4a4065'],
 fjord:['Fjord','102329','19353d','2c4853','cbd6de','426775','3b5660']
};
const bright=['light','apricot','sage','glacier'];
const palette=()=>Object.hasOwn(palettes,preferencesStore.getItem('am.theme'))?preferencesStore.getItem('am.theme'):'dark';
function theme(){
 const key=palette(),root=document.documentElement;
 root.classList.toggle('light',bright.includes(key));
 root.dataset.palette=key;
 for(const id of ['density','motion','landscape'])root.dataset[id]=preferencesStore.getItem('am.'+id)||'auto';
 document.documentElement.lang=language();
 for(const el of document.querySelectorAll('[data-label]'))el.setAttribute('aria-label',t(el.dataset.label));
 $('#game').title=t('Spiel wählen');
 $('#cancel').textContent=t('Abbrechen');
}
function swatches(){
 return '<div class="swatches">'+Object.entries(palettes).map(([id,[name]])=>
 `<button type="button" data-palette="${id}" aria-pressed="${id===palette()}"><span aria-hidden="true"></span>${name}</button>`).join('')+'</div>';
}
function login(reason){
 clearTimeout(connectionTimer);
 request?.abort();
 settings=null;bots=[];changeBot(null);status();
 main.innerHTML=hero('ArchiSteamFarm','Exadious Achievement Manager',t('Melde dich mit dem IPC-Passwort dieser ASF-Instanz an.'),'')+
 `<form id="login" class="card stack"><h2>${t('Mit ASF verbinden')}</h2><p>${esc(reason)}</p><label for="password">${t('IPC-Passwort')}</label><div class="row"><input class="grow" id="password" type="password" autocomplete="off" required><button class="primary">${t('Verbinden')}</button></div><small>${t('Das Passwort bleibt nur im Speicher dieses Tabs.')}</small></form>`;
 $('#login').onsubmit=e=>{e.preventDefault();password=$('#password').value;render(true)};$('#password').focus();
}
async function render(sync=false){
 cancelSearch();
 if(writing)return;
 clearTimeout(connectionTimer);
 request?.abort();const current=request=new AbortController();
 const route=location.hash.slice(1)||preference('home',homePages(),'dashboard');
 if(sync||screen!==route){journal={days:'0',scope:'all',kind:'all'};journalPage=[];page=1;q=filter='';facets=defaults()}
 screen=Object.hasOwn(pages,route)?route:'dashboard';
 document.title=pages[screen][0]+' · Exadious Achievement Manager';
 document.querySelectorAll('nav a').forEach(a=>a.classList.toggle('active',a.hash==='#'+screen));
 menu(false);main.innerHTML=heading()+`<div class="row muted spin">${icon('refresh')} ${t('Daten werden geladen …')}</div>`;
 try{
  if(sync||!settings){
   settings=await call('Settings',current.signal);
   bots=await call('Bots',current.signal);
   changeBot(bots.find(b=>b.Name===bot?.Name)||bots.find(b=>b.Online)||bots[0]);
  }
  status();
  let view;
  if(screen==='settings')view=preferences();
  else if(screen==='bots')view=botList();
  else if(screen==='dashboard')view=await dashboard();
  else if(screen==='automation')view=heading(bot?.Name,btn('reload',icon('refresh')+t('Aktualisieren')))+'<div id="autoStatus"></div>';
  else if(!bot?.Online)view=heading()+'<div id="autoStatus"></div>'+empty(t('Kein aktiver Bot'),t('Wähle einen bei Steam angemeldeten Bot aus.'),go('bots',t('Bots anzeigen')),'bot');
  else if(!game&&['achievements','statistics','times','profiles'].includes(screen))view=heading()+empty(t('Spiel auswählen'),t('Öffne zuerst ein Spiel aus deiner Bibliothek.'),go('games',t('Zur Bibliothek')));
  else view=await content();
  if(current===request){renderFailed=false;connectionFailures=0;monitor();main.innerHTML=view;if($('#count'))updateSteamControls();if($('#autoStatus'))autoStatus()}
 }catch(e){
  if(current!==request)return;
  if(e.status===401){login(password?t('Das Passwort wurde abgelehnt.'):t('ASF verlangt eine Anmeldung.'));password='';return}
  if(sync){settings=null;status()}
  renderFailed=transient(e)||e.status===409;
  if(renderFailed)connectionLost();else monitor();
  main.innerHTML=heading()+empty(t('Daten nicht verfügbar'),e.message,btn('reload',t('Erneut versuchen')),'refresh');
 }
}
function botList(){
 return heading(`${bots.filter(b=>b.Online).length} ${t('von')} ${bots.length} ${t('Bots online')}`)+(!bots.length?empty(t('Keine Bots geladen'),t('Lege in ASF eine Bot-Konfiguration an.'),btn('reload',t('Neu laden')),'bot'):
 `<div class="grid">${bots.map(b=>`<section class="stack card"><div class="row">${symbol('bot')}<div class="grow"><h3>${esc(b.Name)}</h3><small>${esc(b.SteamId64||t('Keine SteamID verfügbar'))}</small></div><span class="badge ${b.Online?'ok':''}">${b.Online?'Online':'Offline'}</span></div>${btn('bot',b===bot?t('Zum Dashboard'):t('Auswählen'),b.Name,b===bot?'primary':'')}</section>`).join('')}</div>`);
}
let journal={days:'0',scope:'all',kind:'all'},journalPage=[];
function journalQuery(p){
 p.set('filter',filter||'latest');
 p.set('days',journal.days);
 p.set('kind',journal.kind);
 if(journal.scope==='current'&&game)p.set('app',game.Id);
 else p.set('scope',journal.scope);
}
function journalControls(r,history){
 journalPage=r.Items;
 const summary=r.Summary;
 const scopes={all:t('Alle'),bot:t('Bot lokal'),game:t('Spiele')};
 if(game)scopes.current=game.Name;
 const kinds=history?{steam:'Steam',local:t('Lokal'),linked:t('Mit verfügbarem Backup'),changes:t('Nur Änderungen')}:
 {manual:t('Manuelles Backup'),auto:t('Automatische Sicherung'),'steam-before':t('Vor Steam-Änderung'),import:t('Import')};
 const field=(id,label,opts)=>`<label>${t(label)}${select('journal-'+id,opts,journal[id],t(label))}</label>`;
 return `<section class="card stack journal">
 ${summary?`<div class="row"><strong>${history?t('Verlauf'):t('Backups')} · ${summary.Stored}${history?'':' / '+summary.Limit}</strong>
 ${badge('Steam · '+summary.Steam)}${history?badge(t('Fehler')+' · '+summary.Errors):''}
 ${summary.PendingCleanup?badge(t('Ausstehende Dateilöschungen')+' · '+summary.PendingCleanup):''}</div>`:''}
 ${search({latest:t('Neueste zuerst'),oldest:t('Älteste zuerst'),...(history?{errors:t('Nur Fehler')}:{})})}
 <div class="facets">${field('days','Zeitraum',{0:t('Alle'),1:'24 h',7:'7 '+t('Tage'),30:'30 '+t('Tage'),90:'90 '+t('Tage')})}
 ${field('scope','Umfang',scopes)}${field('kind','Typ',{all:t('Alle'),...kinds})}
 ${btn('resetJournal',t('Filter zurücksetzen'))}</div>
 <div class="row between"><small>${r.Total} ${t('Treffer')}</small>
 ${history?(r.Items.length?btn('downloadPage',t('Seite als JSON')):''):`<div class="row"><small id="compareCount">${compare.size} / 2</small>${btn('clearCompare',t('Leeren'))}${btn('compare',t('Zwei vergleichen'))}</div>`}</div></section>`;
}
async function inspectBackup(id){
 const b=await get('Backups?inspect='+encodeURIComponent(id));
 const lines=[bot.Name+' · '+date(b.Utc),b.Id,b.App?'App '+b.App+' '+(b.GameName||''):t('Bot lokal'),
  t('Lokal verwaltet')+' · '+b.Games+' '+t('Spiele')+' · '+b.Fields+' '+t('Felder'),t('Verlauf')+' · '+b.Events];
 if(b.Achievements!=null)lines.push(progressLabel({Total:b.Achievements,Unlocked:b.Unlocked,Unknown:b.Unknown}),t('Statistiken')+' · '+b.Statistics);
 lines.push('',t('Wiederherstellungen ändern nur lokale Daten.'));
 await ask(t('Backup geprüft'),lines.join('\n'),null,t('Schließen'));
}
const eventRow=(h,detail=false)=>`<div class="row">${symbol(h.Error?'history':h.Action==='auto'||h.Action==='manual'?'save':'clock')}<div class="grow"><h3>${esc(Object.hasOwn(eventName,h.Action)?eventName[h.Action]:h.Action)} ${h.App?' · '+esc(h.App):''}</h3><small>${esc(date(h.Utc))} · ${esc(h.Field)}</small>${detail&&h.BackupId?`<div class="row"><code>${esc(h.BackupId)}</code>${h.HasBackup?btn('inspectBackup',t('Backup prüfen'),h.BackupId):badge(t('Backup nicht verfügbar'))}</div>`:''}${h.Error?`<p class="error">${esc(h.Error)}</p>`:detail&&h.Before!==h.After?`<p>${esc(h.Before??'–')} → ${esc(h.After??'–')}</p>`:''}</div></div>`;
const numberText=value=>value.toLocaleString(language(),{maximumFractionDigits:1});
let chartDays=preferencesStore.getItem('am.period')==='30'?30:7;
function breakdown(d){
 const a=d.Progress||d.Library;
 if(!a)return empty(t('Daten nicht verfügbar'),t('Steam-Status nicht verfügbar'));
 const first=d.Progress?a.Unlocked:a.Played, unknown=d.Progress?a.Unknown:a.Missing;
 const labels=d.Progress?['Freigeschaltet','Gesperrt','Unbekannt']:['Gespielt','Nicht gespielt','Unbekannt'];
 const groups=[first,a.Total-first-unknown,unknown];
 let offset=0;
 const arcs=groups.map((count,i)=>{
  const length=a.Total?100*count/a.Total:0;
  const arc=length?`<circle class="part${i}" cx="60" cy="60" r="51" pathLength="100" stroke-dasharray="${length} 100" stroke-dashoffset="${-offset}"/>`:'';
  offset+=length;
  return arc;
 }).join('');
 return `<section class="card distribution"><h2>${t(d.Progress?'Spielfortschritt':'Steam-Bibliothek')}</h2>
 <div class="distributionBody"><div class="ring"><svg aria-hidden="true" viewBox="0 0 120 120"><circle cx="60" cy="60" r="51"/>${arcs}</svg>
 <strong>${numberText(a.Total)}</strong><small>${t(d.Progress?'Achievements':'Spiele')}</small></div>
 <dl>${labels.map((key,i)=>`<div><dt><i class="part${i}"></i>${t(key)}</dt><dd>${numberText(groups[i])}</dd></div>`).join('')}</dl></div></section>`;
}
function calendarChart(d,days){
 const values=(d.Progress?.Daily||d.Activity).slice(-days);
 const max=Math.max(1,...values),total=values.reduce((sum,n)=>sum+n,0);
 const day=i=>new Date(Date.parse(d.AsOfUtc)-(days-1-i)*86400000).toLocaleDateString(language(),{day:'numeric',month:'short',timeZone:'UTC'});
 return `<div class="periodChart" data-days="${days}" ${days===chartDays?'':'hidden'}>
 <div class="row"><strong>${numberText(total)}</strong><small>${day(0)} – ${day(days-1)} · UTC</small></div>
 <div class="dayBars">${values.map((n,i)=>`<button type="button" class="dayBar" aria-label="${esc(day(i))} · ${n}" title="${esc(day(i))} · ${n}">
 <svg viewBox="0 0 10 100" preserveAspectRatio="none" aria-hidden="true"><rect y="${100-100*n/max}" width="10" height="${100*n/max}"/></svg>
 <span>${days===7||i%7===0?new Date(Date.parse(d.AsOfUtc)-(days-1-i)*86400000).getUTCDate():''}</span></button>`).join('')}</div>
 <small class="barValue" aria-live="polite">${total?t('Tag auswählen'):t('Keine Einträge')}</small></div>`;
}
function insights(d){
 if(!d)return '';
 const games=d.Library?.Top||[];
 return `<div class="split insights">${breakdown(d)}
 <section class="card timeline"><div class="row between"><h2>${t(d.Progress?'Freischaltungen':'Lokale Ereignisse')}</h2>
 <div class="librarySwitch">${[7,30].map(days=>`<button data-period="${days}" aria-pressed="${chartDays===days}">${days} ${t('Tage')}</button>`).join('')}</div></div>
 ${[7,30].map(days=>calendarChart(d,days)).join('')}
 ${d.Progress?.Undated?`<small>${t('Ohne Zeitstempel')} · ${d.Progress.Undated}</small>`:''}</section></div>
 ${games.length?`<section class="card playRank"><div class="row between"><h2>${t('Meistgespielt')}</h2>${go('games',t('Zur Bibliothek'))}</div>
 ${games.map(g=>`<button data-act="game" data-val="${g.Id}">${art(g)}<span>${esc(g.Name)}</span><progress aria-label="${esc(g.Name)}" value="${g.Minutes}" max="${games[0].Minutes}"></progress><b>${numberText(g.Minutes/60)} ${t('Std.')}</b></button>`).join('')}</section>`:''}`;
}
main.addEventListener('click',e=>{
 const button=e.target.closest('[data-period]');
 if(!button)return;
 chartDays=Number(button.dataset.period);
 main.querySelectorAll('[data-period]').forEach(x=>x.setAttribute('aria-pressed',String(x===button)));
 main.querySelectorAll('.periodChart').forEach(x=>x.hidden=Number(x.dataset.days)!==chartDays);
});
function dayInfo(e){
 const bar=e.target.closest('.dayBar');
 if(bar)bar.closest('.periodChart').querySelector('.barValue').textContent=bar.title;
}
for(const type of ['focusin','pointerover','click'])main.addEventListener(type,dayInfo);
async function dashboard(){
 const d=bot?.Online?await get('Dashboard'+(game?'?app='+game.Id:'')):null;
 let banner;
 if(d?.Progress&&game){
  const a=d.Progress;
  const pct=a.Total&&!a.Unknown?Math.floor(a.Unlocked*100/a.Total):null;
  banner=hero(t('Spielfortschritt'),game.Name,`${progressLabel(a)}${pct!==null?' · '+pct+' %':''}`,
  (pct===null?'':`<progress value="${pct}" max="100"></progress>`)+go('achievements',t('Achievements öffnen')));
 }else banner=hero(d?t('Steam-Bibliothek'):'ArchiSteamFarm',d?`${t('Willkommen')}, ${bot.Name}`:bot?t('Dein Bot ist offline'):t('Kein Bot verbunden'),
 d?t('Wähle ein Spiel, um deinen Fortschritt zu sehen.'):t('Für Spieldaten muss ein ASF-Bot bei Steam angemeldet sein.'),d?go('games',t('Spiel auswählen')):go('bots',t('Bots anzeigen')));
 const stat=(k,title,value,sub)=>`<div class="stat"><label>${symbol(k)}${title}</label><strong>${esc(value??'–')}</strong><small>${esc(sub)}</small></div>`;
 return heading(t('Deine Übersicht'),btn('reload',icon('refresh')+t('Aktualisieren')))+banner+(d&&game&&!d.Progress?`<p>${t('Steam-Status nicht verfügbar')} · ${esc(game.Name)}</p>`:'')+
 `<div class="stats">${stat('games',t('Spiele'),d?.Library?numberText(d.Library.Total):'–',d?numberText(d.ManagedGames)+' · '+t('Lokal verwaltet'):t('Steam-Bibliothek'))}${stat('clock',t('Spielzeit'),d?.Library?numberText(d.Library.Minutes/60):'–',t('Std.')+' · '+t('Steam-Bibliothek'))}${stat('star',t('Favoriten'),d?.FavoriteGames,t('Markierte Spiele'))}${stat('save',t('Backups'),d?.BackupCount,d?.LastBackupUtc?date(d.LastBackupUtc):t('Lokale Sicherungen'))}</div>
 ${insights(d)}<div id="autoStatus"></div>
 ${d?.OlderBackups?`<p>${t('Ältere Backups bis zur nächsten Sicherung')}: ${d.OlderBackups}</p>`:''}
 ${d?.PendingCleanup?`<p class="error">${t('Ausstehende Dateilöschungen')}: ${d.PendingCleanup}</p>`:''}
 <div class="split"><section class="card"><div class="row between"><h2>${t('Zuletzt bearbeitet')}</h2>${go('games',t('Spiele'))}</div><div class="list">${d?.RecentApps.length?d.RecentApps.map(id=>`<div class="row">${art({Id:id})}<b class="grow">App ${id}</b>${btn('game',t('Öffnen'),id)}</div>`).join(''):`<p>${t('Noch keine bearbeiteten Spiele verfügbar.')}</p>`}</div></section>
 <section class="card"><div class="row between"><h2>${t('Letzte Änderungen')}</h2>${go('history',t('Verlauf'))}</div><div class="list">${d?.RecentEvents.length?d.RecentEvents.slice(0,5).map(e=>eventRow(e)).join(''):`<p>${t('Hier erscheinen deine lokalen Änderungen.')}</p>`}</div></section></div>`;
}
function homePages(){return Object.fromEntries(['dashboard','games','automation','bots','history'].map(k=>[k,pages[k][0]]))}
function preferences(){
 const field=(title,id,opts,def)=>`<div class="row between"><strong>${title}</strong>${select(id,opts,preference(id,opts,def),title)}</div>`;
 return heading(t('Darstellung auf diesem Gerät'))+`${preferencesStore.temporary?'<p role="status">'+t('Browserspeicher nicht verfügbar. Änderungen gelten nur in diesem Tab.')+'</p>':''}<div class="preferences">
 <section class="card list appearance"><h2>${t('Darstellung')}</h2>
 ${field(t('Abstände'),'density',{auto:t('Standard'),compact:t('Kompakt')},'auto')}
 ${field(t('Bewegung'),'motion',{auto:t('Systemvorgabe'),reduce:t('Reduziert')},'auto')}
 ${field(t('Bergmotiv'),'landscape',{auto:t('Anzeigen'),hide:t('Ausblenden')},'auto')}
 ${field(t('Sprache'),'language',{de:'Deutsch',en:'English',ru:'Русский',fr:'Français'},language())}${field(t('Farbschema'),'themeChoice',Object.fromEntries(Object.entries(palettes).map(([id,[name]])=>[id,name])),palette())}${swatches()}
 </section><section class="card list"><h2>${t('Zeit und Hinweise')}</h2>${field(t('Kurzmeldungen'),'alerts',{all:t('Alle'),important:t('Nur wichtige'),off:t('Aus')},'all')}${field(t('Zeitzone'),'zone',{local:t('Lokal'),utc:'UTC'},'local')}${field(t('Datumsformat'),'format',formats,'de-DE')}${field(t('Uhrzeit'),'clockStyle',{auto:t('Automatisch'),'24':'18:30','12':'6:30 PM'},'auto')}
 <output id="timePreview">${esc(date(new Date()))}</output></section>
 <section class="card list"><h2>${t('Navigation und Ansichten')}</h2>
 ${field(t('Startseite'),'home',homePages(),'dashboard')}
 ${field(t('Bibliothek'),'libraryLayout',{tiles:t('Kacheln'),rows:t('Liste')},'tiles')}
 ${field(t('Diagrammzeitraum'),'period',{7:'7 '+t('Tage'),30:'30 '+t('Tage')},'7')}
 ${field(t('Einträge pro Seite'),'size',sizes,'20')}</section>
 </div><div class="row end">${btn('resetPreferences',t('Einstellungen zurücksetzen'))}</div>
 <div class="card stack"><h2>${t('ASF-Verbindung')}</h2><p>${esc(settings.Name)} · ${esc(settings.Version)} · ${esc(location.host)}</p><p>${t('ASF erkennt')} ${esc(settings.Transport||t('unbekannten Transport'))}. ${settings.Transport==="HTTP"?t('Achievements über HTTP verfügbar. IPC-Passwort und Befehle werden unverschlüsselt übertragen.'):""}</p><p>${settings.SteamKit?t('SteamKit (experimentell) · Freigabe je Spiel und Feld.'):settings.SteamWrites?t('Publisher-Modus · Freigabe je Bot, Spiel und Feld.'):t('Steam-Zugriff nur lesend.')} ${t('Bot-Protokollierung')} ${settings.LogBotEvents?t('aktiv'):t('inaktiv')}.</p><div class="row">${btn('logout',t('IPC-Passwort vergessen'))}${btn('reload',t('Verbindung prüfen'))}</div></div>`;
}
const search=(opts=null)=>`<form class="search" id="search"><input id="q" value="${esc(q)}" placeholder="${t('Suchen …')}" aria-label="${t('Suche')}" maxlength="200">${opts?select('filter',opts,filter,t('Filter oder Sortierung')):''}${screen==='achievements'?select('sort',{default:t('Steam-Reihenfolge'),name:t('Name A–Z'),time:t('Neueste zuerst'),rare:t('Seltenste zuerst'),common:t('Häufigste zuerst'),api:'API-ID'},sort,t('Sortierung')):''}<button>${icon('search')}${t('Suchen')}</button></form>`;
const pager=r=>`<div class="row between"><small>${r.Total} ${t('Einträge · Seite')} ${page} / ${Math.max(1,Math.ceil(r.Total/size()))}</small><div class="row">${page>1?btn('page',t('Zurück'),page-1):''}${page*size()<r.Total?btn('page',t('Weiter'),page+1):''}</div></div>`;
const badge=s=>`<span class="badge">${esc(s)}</span>`;
const list=(r,fn)=>r.Items.length?`<section class="card list">${r.Items.map(fn).join('')}</section>`:empty(t('Keine Einträge'),t('Für diese Ansicht sind keine Daten vorhanden.'),'','search');
const params=()=>new URLSearchParams({q,page,size:size()});
async function all(path){
 const items=[],active=request;
 for(let n=1;n<=200;n++){
  active.signal.throwIfAborted();
  const r=await get(path+(path.includes('?')?'&':'?')+'size=100&page='+n);
  const batch=r.Results||r;
  items.push(...batch.Items);
  if(items.length>=batch.Total)return items;
 }
 throw Error(t('Zu viele Einträge. Bitte die Suche eingrenzen.'));
}
const favorite=(key,val)=>btn('favorite',icon('star',!!local[key])+(local[key]?t('Entfernen'):t('Favorit')),val,local[key]?'star':'');
function achievement(a){
 achievementStates.set(a.Api,a.Unlocked);
 const hash=a.Unlocked?a.Icon:a.GrayIcon||a.Icon;
 const image=/^[a-f0-9]{40}\.(jpg|png)$/i.test(hash)?`<img loading="lazy" src="https://cdn.cloudflare.steamstatic.com/steamcommunity/public/images/apps/${game.Id}/${hash}" alt="">`:symbol('cup');
 return `<article class="entry"><input type="checkbox" aria-label="${esc(a.Api)} ${t('markieren')}" value="${esc(a.Api)}" ${selected.has(a.Api)?'checked':''}>${image}<div class="grow"><h3>${esc(a.Name||a.Api)}</h3><code>${esc(a.Api)}</code><p>${esc(a.Description)}</p><div class="row"><small class="${a.Unlocked?'ok':''}">${a.Unlocked===null?t('Unbekannt'):a.Unlocked?t('Freigeschaltet'):t('Gesperrt')} ${a.UnlockedUtc?esc(date(a.UnlockedUtc)):''}</small>${a.StatusSource==='GetAchievementsProgress'?badge(t('Aus Gesamtfortschritt')):a.StatusSource==='StatsBits'?badge(t('Aus Steam-Statistiken')):''}${a.Hidden?badge(t('Versteckt')):''}${a.Dlc?badge('DLC '+a.Dlc):''}</div>${achievementDetails(a)}</div>${favorite('achievement:'+a.Api,a.Api)}</article>`;
}
function bitPreview(p){
 if(!p)return '';
 return `<details class="card"><summary>${t('Schreibfreie Vorschau')} · ${esc(p.Name)}</summary>
 <p>${esc(p.Api)} · ${t('Gesperrt')} → ${t('freigeschaltet')} (${t('Simulation')})</p>
 <p>${t('Gesamtfortschritt')} 0 / ${esc(p.Total)} → 1 / ${esc(p.Total)}</p>
 <p class="diagnostics">${esc(p.Mapping||t('Keine vollständige, eindeutige Bitzuordnung. Nur Fortschrittsvorschau.'))}</p>
 <small>${t('Kein bestätigter Rohwert. Unbekannte Bits bleiben offen. Diese Vorschau erzeugt keinen Steam-Auftrag.')}</small></details>`;
}
function progressLabel(a){
 if(!a.Total)return t('Keine Achievement-Definitionen');
 if(a.Unknown===a.Total)return a.Total+' '+t('Achievements')+' · '+t('Steam-Status nicht verfügbar');
 return a.Unlocked+' / '+a.Total+(' '+t('freigeschaltet'))+(a.Unknown?' · '+a.Unknown+(' '+t('unbekannt')):'');
}
function art(g){
 const id=Number(g.Id);
 const hash=/^[a-f0-9]{40}$/i.test(g.IconHash)?g.IconHash:'';
 return `<span class="game-art"><span>${esc(g.Name?.slice(0,2).toUpperCase()||id)}</span><img loading="lazy" decoding="async" referrerpolicy="no-referrer" alt="" data-game="${id}" data-hash="${hash}" src="https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/${id}/header.jpg"></span>`;
}
document.addEventListener('error',event=>{
 const img=event.target;
 if(!img.matches?.('img[data-game]'))return;
 const {game:id,hash}=img.dataset;
 if(!img.dataset.attempt){
  img.dataset.attempt='cdn';
  img.src=`https://cdn.cloudflare.steamstatic.com/steam/apps/${id}/header.jpg`;
 }else if(img.dataset.attempt==='cdn'&&hash){
  img.dataset.attempt='icon';
  img.className='game-icon';
  img.src=`https://cdn.cloudflare.steamstatic.com/steamcommunity/public/images/apps/${id}/${hash}.jpg`;
 }else img.remove();
},true);
const libraryLayout=()=>preferencesStore.getItem('am.libraryLayout')==='rows'?'rows':'tiles';
function layoutButtons(){
 return '<div class="librarySwitch" role="group" aria-label="'+t('Bibliotheksansicht')+'">'+
 ['tiles','rows'].map(mode=>`<button data-act="layout" data-val="${mode}" aria-pressed="${libraryLayout()===mode}">${icon(mode)}${mode==='tiles'?t('Kacheln'):t('Liste')}</button>`).join('')+'</div>';
}
function libraryResults(r){
 return `<small role="status">${r.Total.toLocaleString(language())} ${t('Spiele')}</small>`+list(r,gameRow)+pager(r);
}
function gameRow(g){
 return `<div class="row libraryGame${g.Id===game?.Id?' currentGame':''}">${art(g)}<div class="grow"><h3>${esc(g.Name)}</h3><small>App ${g.Id} · ${g.Minutes==null?t('Spielzeit unbekannt'):(g.Minutes/60).toLocaleString(language(),{maximumFractionDigits:1})+(' '+t('Std.'))}${g.HasDlc?(' · '+t('DLC verfügbar')):''}</small></div><button class="${g.Id===game?.Id?'primary':''}" data-act="game" data-val="${g.Id}" aria-label="${esc(g.Name)} · ${t('Öffnen')}">${g.Id===game?.Id?t('Aktiv'):t('Öffnen')}${icon('arrow')}</button></div>`;
}
let permissions;
const achievementStates=new Map();

const autoRequest=(action,args=[],app=game.Id)=>call(base()+'Games/'+app+'/Automatic/'+action,
 action==='status'?AbortSignal.any([request.signal,AbortSignal.timeout(10000)]):undefined,
 {SteamId64:bot.SteamId64,Arguments:args,Confirm:['start','resume','stopQueue','remove','earlier','later'].includes(action)});
const durationText=s=>[Math.floor(s/3600)+(' '+t('h')),Math.floor(s%3600/60)+(' '+t('min')),s%60+(' '+t('s'))].filter(x=>!x.startsWith('0 ')).join(' ')||'0 '+t('s');
const gameTitles=new Map();
const noticeLabels={started:'Automatik gestartet',queued:'Spiel eingereiht',paused:'Automatik unterbrochen',manual:'Manuell pausiert',resumed:'Automatik fortgesetzt',stopped:'Manuell gestoppt',unlock:'Achievement freigeschaltet',earned:'Bereits freigeschaltet',complete:'Automatik abgeschlossen',error:'Automatik fehlgeschlagen'};
const important=n=>['error','paused','complete'].includes(n.Kind);
function statusText(value){
 if(!value)return '';
 const retry=value.match(/^Steam nicht erreichbar · erneute Prüfung in (\d+) s$/);
 if(retry)return t('Steam nicht erreichbar · erneute Prüfung in')+' '+retry[1]+' '+t('s');
 for(const prefix of ['Steam getrennt','Prüfe','Angehalten ·'])
  if(value.startsWith(prefix+' '))return t(prefix)+' '+t(value.slice(prefix.length+1));
 return t(value);
}
const noticeDetail=n=>['error','paused','manual'].includes(n.Kind)?statusText(n.Detail):n.Detail;
const headline=n=>t(noticeLabels[n.Kind]||'Automatik')+' · '+(gameTitles.get(n.App)||'App '+n.App);
let notices=[],readKey='',readId='',onlyImportant=false;
function unreadCount(){
 const index=notices.findIndex(n=>n.Id===readId);
 return notices.length-index-1;
}
function receiveNotices(b){
 const key=b?'am.read.'+JSON.stringify([b.Name,b.SteamId64]):'';
 const changed=key!==readKey;
 if(changed){
  $('#inbox').close();
  readKey=key;readId=preferencesStore.getItem(key)||'';onlyImportant=false;
 }
 if(!changed&&b?.ScheduleReadFailed)return;
 const previous=notices.at(-1)?.Id;
 notices=b?.Notices||[];
 updateBell();
 if(!changed&&previous===notices.at(-1)?.Id)return;
 if($('#inbox').open){drawNotices();return}
 const mode=preferencesStore.getItem('am.alerts')||'all';
 if(changed||mode==='off'||!notices.length)return;
 const fresh=notices.slice(notices.findIndex(n=>n.Id===previous)+1);
 const latest=fresh.findLast(important)||(mode==='all'&&fresh.at(-1));
 if(latest)toast(headline(latest)+(latest.Detail?' · '+noticeDetail(latest):''));
}
function updateBell(){
 const count=unreadCount(),badge=$('#bell b');
 badge.hidden=!count;badge.textContent=count;
 $('#bell').setAttribute('aria-label',t('Benachrichtigungen')+' ('+count+')');
}
function drawNotices(){
 const count=unreadCount();
 $('#noticeList').innerHTML=notices.slice().reverse().map((n,i)=>onlyImportant&&!important(n)?'':
  `<article class="${i<count?'fresh':''} ${n.Kind==='error'?'failed':''}"><strong>${esc(headline(n))}</strong><small>${esc(date(n.Utc))}</small>${esc(noticeDetail(n))}</article>`).join('')||'<p>'+t('Keine Meldungen')+'</p>';
 $('#markRead').disabled=!count;
 $('#important').setAttribute('aria-pressed',String(onlyImportant));
}
$('#bell').onclick=()=>{
 const box=$('#inbox');
 box.innerHTML=`<div class="row between"><h2 id="inboxTitle">${t('Benachrichtigungen')}</h2><button id="closeInbox" aria-label="${t('Schließen')}">×</button></div>
 <small>${esc(bot?.Name)} · ${t('Automatik')}</small>
 <div class="row"><button id="important">${t('Nur wichtige')}</button><button id="markRead">${t('Alle als gelesen markieren')}</button></div><div id="noticeList"></div>`;
 $('#closeInbox').onclick=()=>box.close();
 $('#important').onclick=()=>{onlyImportant=!onlyImportant;drawNotices()};
 $('#markRead').onclick=()=>{
  readId=notices.at(-1).Id;
  preferencesStore.setItem(readKey,readId);updateBell();drawNotices();
 };
 drawNotices();box.showModal();
};
function autoIcon(app,item){
 return /^[a-f0-9]{40}\.(jpg|png)$/i.test(item.Icon)?`<img class="stepIcon" loading="lazy" alt="" referrerpolicy="no-referrer" src="https://cdn.cloudflare.steamstatic.com/steamcommunity/public/images/apps/${Number(app)}/${item.Icon}">`:'';
}
function tickStep(){
 const el=$('#stepClock');
 if(!el)return;
 const seconds=Math.max(0,+el.dataset.delay-(el.dataset.start?Math.floor((performance.now()-Number(el.dataset.start))/1000):0));
 el.textContent=[Math.floor(seconds/3600),Math.floor(seconds/60)%60,seconds%60].map(n=>String(n).padStart(2,'0')).join(':');
 const bar=$('#stepProgress');
 bar.value=Math.max(0,bar.max-seconds);
 const gap=$('#currentGap');
 if(gap&&el.dataset.start)gap.textContent=seconds?t('In')+' '+durationText(seconds):t('Überprüfung läuft');
}
setInterval(tickStep,1000);
function stepPanel(s){
 const item=s.Queue?.[0];
 if(!item||(!s.Next&&!s.Paused))return '';
 const last=s.Queue.at(-1);
 return `<div class="stepCard"><div class="row between"><strong>${esc(item.Name)}</strong><time id="stepClock" data-delay="${item.DelaySeconds}" data-start="${s.Paused?'':performance.now()}"></time></div>
 <progress id="stepProgress" aria-label="${t('Wartezeit')}" max="${item.IntervalSeconds||item.DelaySeconds||1}" value="0"></progress>
 <small>${t(s.Waiting?.length?'Spielende (geschätzt)':'Voraussichtliches Ende')} · ${s.Paused?t('Nach Fortsetzung in')+' '+durationText(s.Queue.reduce((a,b)=>a+b.DelaySeconds,0)):date(last.Earliest)}</small></div>`;
}
function records(s){
 const completed=s.Completed||[],pauses=s.Interruptions||[];
 return (s.Done?`<details id="finished"><summary>${t('Bestätigte Schritte')} · ${s.Done}</summary>
 ${s.Done>completed.length?`<p>${s.Done-completed.length} · ${t('Ohne ältere Details')}</p>`:''}
 ${completed.map(x=>`<div class="row">${autoIcon(s.App,x)}<strong class="grow">${esc(x.Name)}</strong><small>${x.AlreadyUnlocked?t('Bereits freigeschaltet'):t('bestätigt')} · ${date(x.CheckedAt)}</small></div>`).join('')}</details>`:'')+
 (pauses.length?`<details id="interruptions"><summary>${t('Unterbrechungen')} · ${pauses.length}</summary>${pauses.map(x=>`<p>${date(x.At)} · ${esc(statusText(x.Reason))}</p>`).join('')}</details>`:'');
}
function queuePanel(status){
 const items=status.Queue;
 if(!items?.length)return '';
 let elapsed=0;
 const rows=items.map((item,i)=>{
  elapsed+=item.DelaySeconds;
  const when=status.Resuming||(!status.Paused&&!item.Earliest)?t('Überprüfung läuft'):status.Paused?(t('Nach Fortsetzung in')+' ')+durationText(elapsed):(t('Frühestens')+' ')+date(item.Earliest);
  const gap=i?(t('Abstand')+' ')+durationText(item.DelaySeconds):status.Resuming||(!status.Next&&!status.Paused)?t('Überprüfung läuft'):status.Paused?t('Pausiert'):item.DelaySeconds?(t('In')+' ')+durationText(item.DelaySeconds):t('Überprüfung läuft');
  return `<li><b>${item.Position}</b><div>${autoIcon(status.App,item)}<strong>${esc(item.Name)}</strong><small>${esc(item.Api)}</small></div><div>${esc(when)}<small${i===0?' id="currentGap"':''}>${esc(gap)}</small></div></li>`;
 }).join('');
 return `<details class="autoQueue" ${screen==='dashboard'?'':'open'}><summary>${t('Warteschlange')} · ${items.length} ${t('ausstehend')}</summary><ol tabindex="0" aria-label="${t('Geplante Achievements')}" start="${items[0].Position}">${rows}</ol></details>`;
}
function waitingPanel(status){
 const games=status.Waiting||[];
 if(screen!=='automation'||(!games.length&&!status.Running&&!status.Paused))return '';
 return `<section class="waitingGames stack"><div class="row between"><h3>${t('Weitere Spiele')} · ${games.length}</h3>
 ${bot.Online?go('games',t('Spiel hinzufügen')):''}</div>
 <small>${t(status.Running||status.Paused?'Spiel öffnen und unter Achievements den Zeitplan prüfen und bestätigen.':'Warteschlange angehalten. Vor einer Neuplanung leeren.')}</small>
 ${games.map((g,i)=>{
  const key=status.App+'/'+g.App;
  return `<div class="row"><b>${i+2}</b>${art({Id:g.App,Name:g.Name})}<div class="grow"><h3>${esc(g.Name)}</h3><small>App ${g.App} · ${g.Count} ${t('Achievements')} · ${durationText(g.Seconds)}</small></div>
  ${i?btn('earlier',t('Nach oben'),key):''}${i+1<games.length?btn('later',t('Nach unten'),key):''}${btn('removeWaiting',t('Entfernen'),key)}</div>`;
 }).join('')}</section>`;
}
function autoPanel(status){
 if(!status?.App)return '';
 const name=gameTitles.get(status.App)||'App '+status.App;
 return `<div class="card stack"><div class="row">${art({Id:status.App,Name:name})}<div class="grow"><h2 data-plan-title>${esc(name)}</h2>${esc(bot.Name)} ${status.GameTotal?' · '+(status.GameTotal-status.Total+status.Done)+' / '+status.GameTotal+' '+t('freigeschaltet'):''}</div>${screen==='automation'?'':go('automation',t('Automatisierung'))}</div>
 <strong>${t('Automatik')} · App ${status.App} · ${status.Done} / ${status.Total} ${t('bestätigt')}</strong>
 <progress max="${status.Total}" value="${status.Done}"></progress>
 ${status.Resuming?`<strong role="status">${t('Steam-Status wird vor dem Fortsetzen geprüft …')}</strong>`:status.Paused?`<strong>${status.ManualPause?t('Manuell pausiert'):t('Pausiert · Fortsetzung nach Steam-Prüfung')}</strong>`:''}
 <span>${status.Resuming&&status.Message===status.PauseReason?'':esc(status.Next?status.Message:statusText(status.Message))}${status.Next?(' · '+t('frühestens')+' ')+esc(date(status.Next)):''}</span>
 ${status.PauseReason?`<small>${t('Letzte Pause')} · ${esc(statusText(status.PauseReason))} · ${status.PausedAt?esc(date(status.PausedAt)):t('Beginn unbekannt')}${status.ResumedAt?(' '+t('bis')+' ')+esc(date(status.ResumedAt)):''}</small>`:''}
 ${status.EndedAt?`<small>${t('Beendet am')} ${esc(date(status.EndedAt))}</small>`:''}
 ${status.Resuming?'':stepPanel(status)}
 <div class="row">
 ${bot?.Online&&status.Running&&status.Next?btn('pauseAuto',t('Pausieren'),status.App,'primary'):''}
 ${bot?.Online&&status.ManualPause&&!status.Resuming?btn('resumeAuto',t('Fortsetzen'),status.App,'primary'):''}
 ${status.Waiting?.length?btn('stopQueue',t('Gesamte Warteschlange stoppen'),status.App,'error'):status.Running||status.Paused?btn('stopAuto',t('Automatik stoppen'),status.App):''}</div>
 ${waitingPanel(status)}
 ${queuePanel(status)}${records(status)}</div>`;
}
async function autoStatus(attempt=0){
 const target=$('#autoStatus');
 if(target&&bot?.ScheduleReadFailed){target.textContent=t('Zeitplan nicht lesbar. Speicher und ASF-Protokoll prüfen.');return}
 const app=screen==='achievements'?game?.Id:bot?.AutomaticApp||game?.Id;
 const noJob=screen==='automation'?empty(t('Kein Zeitplan'),t('Öffne zuerst ein Spiel aus deiner Bibliothek.'),go('games',t('Zur Bibliothek'))):'';
 if(!target)return;
 if(!bot?.SteamId64||!app){target.innerHTML=noJob;return}
 try{
  const s=await autoRequest('status',[],app);
  if(!target.isConnected)return;
  const previous=target.dataset.completed;
  target.dataset.completed=String(s.Done);
  const old=target.querySelector('.autoQueue'),scroll=old?.querySelector('ol').scrollTop;
  const focus=old?.contains(document.activeElement)?document.activeElement.tagName:null;
  const opened=[...target.querySelectorAll('details[id][open]')].map(x=>x.id);
  if(game?.Id===app)gameTitles.set(app,game.Name);

  target.innerHTML=s.App===app?autoPanel(s):noJob;
  tickStep();
  for(const id of opened){const el=target.querySelector('#'+id);if(el)el.open=true}
  if(s.App===app&&bot.Online&&!gameTitles.has(app))get('Games/'+app).then(g=>{
   gameTitles.set(app,g.Name);
   const title=target.querySelector('[data-plan-title]');
   if(title)title.textContent=g.Name;
  }).catch(()=>{});
  const queue=target.querySelector('.autoQueue');
  if(old&&queue){
   queue.open=old.open;
   queue.querySelector('ol').scrollTop=scroll;
   if(focus)queue.querySelector(focus)?.focus({preventScroll:true});
  }
  if(screen==='achievements' && previous!==undefined && previous!==String(s.Done) && !writing && !selected.size){await render();return}
  if(s.Running||s.Paused){
   const delay=s.Resuming||s.Running&&!s.Next?2000:s.Next?Math.min(15000,Math.max(1000,(s.Queue?.[0]?.DelaySeconds??15)*1000)):15000;
   setTimeout(()=>{if(target.isConnected)autoStatus()},delay);
  }
 }catch(e){
  if(!target.isConnected)return;
  if(e.status===401){password='';login(t('ASF verlangt eine Anmeldung.'));return}
  let notice=target.querySelector('.statusError');
  if(!notice){notice=document.createElement('p');notice.className='error statusError';target.prepend(notice)}
  notice.textContent=t('Auftragsstatus nicht verfügbar.')+' '+e.message;
  if(transient(e)||e.status===409){
   notice.textContent+=' '+t('Verbindung wird wiederhergestellt …');
   setTimeout(()=>{if(target.isConnected)autoStatus(attempt+1)},Math.min(30000,2000*2**Math.min(4,attempt)));
  }
 }
}
function orderControls(){
 return `<details class="card"><summary>Legit Game Unlock · ${t('Reihenfolge vergleichen')}</summary>
 <div class="stack"><p>${t('Vergleicht Zeitstempel vollständiger 100-%-Profile. Der mittlere Rang ist eine Empfehlung. Optionale und Koop-Erfolge können abweichen.')}</p>
 <label>${t('2–5 öffentliche SteamID64 mit Komma trennen')}${game.Id===620?(' '+t('oder leer lassen für zwei mitgelieferte Portal-2-Verläufe')):''}
 <input id="orderIds" maxlength="120" autocomplete="off"></label>
 <div class="row">${btn('order',t('Reihenfolge anzeigen'))}${permissions.SteamKit?btn('autoPlan',t('Automatischen Zeitplan prüfen'),'','primary'):''}</div>
 <small>${t('Automatik umfasst alle noch gesperrten Erfolge. ASF arbeitet nach einmaliger Bestätigung auch bei geschlossenem Tab weiter. Keine Spielzeiterfassung durch diese Funktion.')}</small>
 <div id="orderRows" aria-live="polite"></div></div></details>`;
}
async function showOrder(){
 const output=$('#orderRows'), ids=$('#orderIds').value.trim().split(/[,;\s]+/).filter(Boolean);
 const path=gamePath(), signal=request.signal;
 output.textContent=t('Vergleiche vollständige Profile …');
 try {
  const plan=await call(base()+path+'Order',signal,ids);
  signal.throwIfAborted();
  const rows=await all(path+'Achievements?filter=all');
  signal.throwIfAborted();
  const byId=new Map(rows.map(a=>[a.Api,a]));
  if(plan.Order.length!==rows.length||plan.Order.some(x=>!byId.has(x.Api)))throw Error(t('Vergleich passt nicht zum aktuellen Spielschema.'));
  const next=plan.Order.find(x=>byId.get(x.Api).Unlocked!==true);
  const ready=next&&byId.get(next.Api).Unlocked===false&&permissions.Achievements.includes(next.Api)&&!permissions.Reason;
  output.innerHTML=`<strong>${plan.Count} ${t('vollständige Profile')} · ${rows.length} ${t('Achievements')}</strong>
   <p>${!next?t('Alle Erfolge sind freigeschaltet.'):(t('Nächster Schritt:')+' ')+esc(byId.get(next.Api).Name)+(ready?'':' · '+t('Status unbekannt oder keine Schreibfreigabe. Kein Schritt wird übersprungen.'))}</p>
   ${ready?btn('nextUnlock',t('Nächste Freischaltung prüfen'),next.Api,'primary'):''}
   <ol class="unlock-order">${plan.Order.map(x=>{
    const a=byId.get(x.Api);
    return `<li>${esc(a.Name)} · ${t('Rang')} ${x.Earliest}–${x.Latest} · ${a.Unlocked===true?t('frei'):a.Unlocked===false?t('gesperrt'):t('unbekannt')}</li>`;
   }).join('')}</ol><small>${t('Die Einzelaktion prüft nur den nächsten Erfolg. Deine manuelle Auswahl bleibt davon getrennt.')}</small>`;
 }catch(e){output.textContent=e.message;throw e}
}
function steamControls(){
 const reason=permissions.Reason||(!permissions.Achievements.length?t('Keine Achievements zur Änderung freigegeben.'):'');
 return `<div class="card stack"><h3>${t('Steam-Änderungen')}${permissions.SteamKit?(' · '+t('SteamKit (experimentell)')):''}</h3><small>${esc(reason||t('Freigegebene IDs auswählen. Vor dem Senden werden alle Änderungen zur Bestätigung angezeigt.'))}</small>
 ${permissions.FirstUnlockStatus?`<p>${esc(permissions.FirstUnlockStatus)}</p>`:''}
 ${settings.Transport==="HTTP"?`<small>${t('HTTP überträgt IPC-Passwort und Befehle unverschlüsselt. Nur in vertrauenswürdigen Netzen verwenden.')}</small>`:""}<small id="selectionHint" role="status"></small>
 <div class="row"><button data-act="unlock" disabled>${t('Auswahl freischalten')}</button><button data-act="reset" disabled>${t('Auswahl zurücksetzen')}</button></div></div>`;
}
function updateSteamControls(){
 const ids=[...selected], states=ids.map(id=>achievementStates.get(id));
 const blocked=ids.filter(id=>!permissions.Achievements.includes(id));
 const locked=states.includes(false), unlocked=states.includes(true);
 const reason=permissions.Reason?'':!ids.length?t('Wähle bis zu 100 Achievements mit demselben Status.'):
  ids.length>100?t('Höchstens 100 Achievements pro Vorschau.'):
  blocked.length?blocked.length+' '+t('ohne Schreibfreigabe, z. B.')+' '+blocked[0]:
  states.includes(null)?t('Die Auswahl enthält unbekannte Zustände.'):
  locked&&unlocked?t('Gesperrte und freigeschaltete Achievements getrennt auswählen.'):'';
 $('#selectionHint').textContent=reason||(!permissions.Reason?ids.length+(' '+t('ausgewählt · Steam-Status wird vor der Bestätigung geprüft.')):'');
 const disabled=!!reason||!!permissions.Reason;
 $('[data-act=unlock]').disabled=disabled||unlocked;
 $('[data-act=reset]').disabled=disabled||locked||!!permissions.FirstUnlockOnly;
}
async function content(){
 const p=params(), folder=game?gamePath():'';
 if(screen==='games'){
  p.set('sort',filter||'name');
  const r=await get('Games?'+p);
  return heading((t('Steam-Bibliothek von')+' ')+bot.Name,layoutButtons())+search({name:t('Name A–Z'),time:t('Spielzeit'),favorites:t('Favoriten')})+`<div class="stack" id="gameResults" data-layout="${libraryLayout()}">`+libraryResults(r)+'</div>';
 }
 if(screen==='history'){
  journalQuery(p);
  const r=await get('History?'+p);
  return heading(t('Lokale Änderungen und Fehler'),`<div class="row">${btn('undo',t('Rückgängig'))}${btn('history-export',t('Gesamten Verlauf exportieren'))}</div>`)+journalControls(r,true)+list(r,h=>eventRow(h,true))+pager(r);
 }
 if(screen==='backups'){
  journalQuery(p);
  const r=await get('Backups?'+p);
  return heading(t('Wiederherstellungen ändern nur lokale Daten.')+' '+t('Die 20 neuesten Backups pro Bot und Konto bleiben erhalten. Ältere werden beim Sichern gelöscht.'),btn('backup',t('Bot sichern'),'','primary'))+
  `<div class="row">${game?btn('backup',t('Spiel sichern'),game.Id):''}${btn('archive',t('ZIP-Archiv'))}${btn('import',t('import.json einlesen'))}</div>`+journalControls(r,false)+
  list(r,b=>`<div class="row"><input type="checkbox" aria-label="Backup ${esc(b.Id)}" value="${esc(b.Id)}" ${compare.has(b.Id)?'checked':''}><div class="grow"><h3>${b.App?'App '+b.App:t('Bot lokal')} · ${esc(b.Kind==='steam-before'?t('Vor Steam-Änderung'):eventName[b.Kind]||b.Kind)}</h3>${b.Oldest?badge(t('Nächste automatische Löschung')):''}<small>${esc(date(b.Utc))}</small><br><code>${esc(b.Id)}</code></div>${btn('inspectBackup',t('Backup prüfen'),b.Id)}${btn('export',t('Export'),b.Id)}${btn('restore',t('Wiederherstellen'),b.Id)}${btn('backup-delete',t('Löschen'),b.Id,'error')}</div>`)+pager(r);
 }
 local=Object.fromEntries((await all(folder+'Local')).map(x=>[x.Key,x.Value]));
 const head=heading(game.Name+' · App '+game.Id,favorite('favorite',''));
 if(screen==='achievements'||screen==='statistics'){
  try {
   permissions=await get(folder+'Permissions');
   if(!settings.SteamWrites)permissions={Reason:permissions.Reason||t('Nur Lesen · Keine aktive Steam-Freigabe.'),Achievements:[],Statistics:[]};
  }catch(e){
   if(e.name==='AbortError'||e.status===401)throw e;
   permissions={Reason:(t('Nur Lesen')+' · ')+e.message,Achievements:[],Statistics:[]};
  }
 }
 if(screen==='achievements'){
  p.set('filter',filter||'all');p.set('sort',sort);for(const [k,v] of Object.entries(facets))p.set(k,v);
  const a=await get(folder+'Achievements?'+p), r=a.Results;
  return head+`<div class="row between"><strong>${progressLabel(a)}</strong>${go('profiles',t('Profile'))}</div>`+bitPreview(a.Preview)+search(filters)+advancedFilters(a)+
  `<div class="row">${btn('all',t('Alle Treffer'))}${btn('invert',t('Seite umkehren'))}${btn('clear',t('Leeren'))}${btn('saveProfile',t('Profil speichern'),'','primary')}<small id="count">${selected.size} ${t('gewählt')}</small></div>`+'<div id="autoStatus"></div>'+steamControls()+orderControls()+list(r,achievement)+pager(r);
 }
 if(screen==='statistics'){
  const r=await get(folder+'Statistics?'+p);
  const reported=s=>s.Raw!=null||s.Value!=null;
  const allowed=s=>reported(s)&&(s.Type==='Int32'||(permissions.SteamKit&&s.Type==='Float'))&&permissions.Statistics.includes(s.Name);
  const edits=r.Items.some(allowed);
  const diagnostic=r.Diagnostics?`<details class="card"><summary>${t('SteamKit2-Diagnose')}</summary><pre class="diagnostics">${esc(r.Diagnostics)}</pre></details>`:'';
  if(r.Notice&&!r.Total&&!q)return head+diagnostic+empty(t('Keine separaten Werte'),r.Notice,go("achievements",t('Achievements ansehen')),"chart");
  return head+search()+diagnostic+(r.Notice?`<p>${esc(r.Notice)}</p>`:'')+`<div class="row between"><small>${esc(permissions.Reason||(settings.Transport==='HTTP'?t('Statistikänderungen erfordern HTTPS oder Loopback.'):'')||(permissions.SteamKit?t('SteamKit (experimentell) · Int32 und Float. Leere Felder bleiben unverändert.'):t('Ganzzahlige Zielwerte eingeben. Leere Felder bleiben unverändert.')))}</small>${edits?btn('setstat',t('Änderungen prüfen'),'','primary'):''}</div>`+
   list(r,s=>`<div class="row"><div class="grow"><h3>${esc(s.Name)}</h3><small>#${s.Id} · ${esc(s.Type)} · ${!reported(s)?t('Kein Kontowert'):allowed(s)?t('Bearbeitbar'):t('Nur Lesen')}</small></div>
   ${reported(s)?`<strong>${esc(s.Value??'0x'+s.Raw.toString(16))}</strong>`:s.InitialValue!=null?
    `<div class="stack"><strong>${t('Startwert')} ${esc(s.InitialValue)}</strong><small>${s.InitialSource==='Schema'?t('Aus Spielschema'):t('Implizite Null')}</small></div>`:badge(t('Standard')+': '+(s.DefaultValue??'–'))}
   ${allowed(s)?`<input type="number" ${s.Type==='Float'?'step="any"':permissions.SteamKit?'min="-2147483648" max="2147483647" step="1"':'min="0" max="2147483647" step="1"'} placeholder="${t('Neuer Wert')}" data-stat="${s.Id}" aria-label="${t('Neuer Wert')} · ${esc(s.Name)}">`:''}
   ${reported(s)||local['watch:'+s.Id]?btn('watch',local['watch:'+s.Id]?t('Vorgemerkt'):t('Vormerken'),s.Id):''}</div>`)+pager(r);
 }
 if(screen==='times'){
  const a=await get(folder+'Achievements?'+p);
  return head+`<p>${t('Steam-Zeiten bleiben unverändert. Notizen werden separat in UTC gespeichert.')}</p>`+search()+list(a.Results,x=>`<div class="row"><div class="grow"><h3>${esc(x.Name||x.Api)}</h3><small>Steam · ${esc(date(x.UnlockedUtc))}</small><p>${t('Lokal')} · ${esc(date(local['time:'+x.Api]))}</p></div>${btn('time',t('Zeit notieren'),x.Api)}${local['time:'+x.Api]?btn('removeTime',t('Löschen'),x.Api):''}</div>`)+pager(a.Results);
 }
 const r=await get(folder+'Profiles?'+p);
 return head+go('achievements',t('Auswahl zusammenstellen'))+search()+list(r,x=>`<div class="row"><div class="grow"><h3>${esc(x.Name)}</h3><small>${esc(filters[x.Profile.Filter]||x.Profile.Filter)} · ${x.Profile.Selection.length} ${t('ausgewählt')}</small></div>${btn('load',t('Öffnen'),x.Name)}${btn('rename',t('Umbenennen'),x.Name)}${btn('delete',t('Löschen'),x.Name)}</div>`)+pager(r);
}
async function operate(action,args=[],confirm=false){
 const result=await call(base()+'Operations/'+action,undefined,{SteamId64:bot.SteamId64,Arguments:args.map(String),Confirm:confirm});
 return result.Message;
}
async function perform(action,v){
 const id=game?.Id;
 const profileName=async(old='')=>{
  const name=await ask(t('Profilname'),t('1–48 Zeichen, Buchstaben A–Z, Ziffern, _ oder -'),old);
  if(name&&!/^[a-zA-Z0-9_-]{1,48}$/.test(name))throw Error(t('Ungültiger Profilname.'));
  return name;
 };
 switch(action){
  case 'pauseAuto':
   await autoRequest('pause',[],Number(v));
   return t('Manuell pausiert');
  case 'resumeAuto':
   if(!await ask(t('Fortsetzen'),bot.Name+' · App '+v+' · '+t('Steam-Freischaltungen fortsetzen?')))break;
   await autoRequest('resume',[],Number(v));
   return t('Überprüfung läuft');
  case 'earlier':case 'later':case 'removeWaiting':{
   const [head,target]=v.split('/');
   if(action==='removeWaiting'&&!await ask(t('Spiel aus Warteschlange entfernen?'),bot.Name+' · App '+target))break;
   await autoRequest(action==='removeWaiting'?'remove':action,[target],Number(head));
   return t('Warteschlange aktualisiert');
  }
  case 'stopQueue':
   if(!await ask(t('Gesamte Warteschlange stoppen'),bot.Name+' · '+t('Der aktuelle Auftrag und alle wartenden Spiele werden beendet.')))break;
   return (await autoRequest('stopQueue',[],Number(v))).Message;
  case 'stopAuto':{
   const s=await autoRequest('stop',[],Number(v));
   return s.Message;
  }
  case 'autoPlan':{
   const ids=$('#orderIds').value.trim().split(/[,;\s]+/).filter(Boolean);
   const p=await autoRequest('preview',ids);
   let elapsed=0;
   const lines=p.Steps.map((step,i)=>{
    elapsed+=step.Seconds;
    return (i+1)+'. '+step.Name+(' · '+t('nach')+' ')+durationText(elapsed)+' ('+step.Api+')';
   });
   const info=[bot.Name+' · '+bot.SteamId64+' · '+game.Name+' ('+id+')',
    p.Steps.length+(' '+t('echte Steam-Freischaltungen über mindestens')+' ')+durationText(elapsed)+'.',
    t('ASF läuft auch bei geschlossenem Tab weiter. Bei Trennung oder ASF-Neustart wird der Plan nach der Anmeldung automatisch fortgesetzt. Ein manueller Stopp beendet ihn dauerhaft.'),
    (t('Vorschau gültig bis')+' ')+date(p.Expires),'',...lines].join('\n');
   const queued=!!p.BehindApp;
   const note=queued?t('Position')+' '+p.Position+' · '+t('Aktuelles Spiel')+' · App '+p.BehindApp+'\n'+t('Die Wartezeit beginnt nach Abschluss der vorherigen Spiele.')+'\n\n':'';
   if(!await ask(t(queued?'Automatische Freischaltungen einreihen?':'Alle geplanten Erfolge freischalten?'),note+info,null,t(queued?'Einreihen':'Automatik starten')))break;
   const status=await autoRequest('start',[p.Ticket]);
   bot.AutomaticApp=status.App;
   if(queued){toast(t('Warteschlange aktualisiert'));return navigate('automation')}
   return (t('Automatik')+' · ')+statusText(status.Message);
  }
  case 'nextUnlock':case 'unlock':case 'reset':case 'setstat':{
   const next=action==='nextUnlock';
   if(next)action='unlock';
   const args=next?[v]:action==='setstat'?[...main.querySelectorAll('[data-stat]')].filter(x=>x.value!=='').flatMap(x=>[x.dataset.stat,x.value]):[...selected];
   if(!args.length)throw Error(t('Keine Änderungen ausgewählt.'));
   const send=(op,values)=>call(base()+gamePath()+'Steam/'+op,undefined,{SteamId64:bot.SteamId64,Arguments:values,Confirm:op==='confirm'});
   const preview=await send(action,args);
   if(!preview.Ticket)throw Error(t('Keine gültige Vorschau.'));
   if(!await ask(t('Steam wirklich ändern?'),preview.Message,null,t('Jetzt ändern')))break;
   try{
    const result=await send('confirm',[preview.Ticket]);
    if(next)selected.delete(v);else if(action!=='setstat')selected.clear();
    return result.Message;
   }catch(e){
    await ask(t('Ergebnis prüfen'),e.message+'\n'+t('Bitte vor einem weiteren Versuch den Steam-Status und den Verlauf prüfen.'),null,t('Schließen'));
    return t('Daten werden erneut geladen.');
   }
  }
  case 'favorite':{
   const on=local[v?'achievement:'+v:'favorite']?'off':'on';
   return operate('favorite',v?[id,v,on]:[id,on]);
  }
  case 'watch':return operate('watch',[id,v,local['watch:'+v]?'off':'on']);
  case 'time':{
   const time=await ask(t('Lokale Zeitnotiz'),v+' · UTC, '+t('Beispiel')+' 2026-01-31T12:00:00Z',local['time:'+v]||new Date().toISOString().slice(0,19)+'Z');
   if(time)return operate('time',[id,v,time]);break;
  }
  case 'removeTime':if(await ask(t('Zeitnotiz löschen?'),v))return operate('time',[id,v,'off']);break;
  case 'saveProfile':{
   if(selected.size>5000)throw Error(t('Pro Profil können höchstens 5000 IDs gespeichert werden.'));
   const name=await profileName();
   if(name&&await ask(t('Profil speichern?'),`${game.Name} · ${name}\n${t('Filter')}: ${filters[filter||'all']}\n${selected.size} ${t('Achievements')}\n${[...selected].join(', ')}`))
    return operate('profile',[id,'save',name,filter||'all',...selected]);
   break;
  }
  case 'rename':{
   const name=await profileName(v);if(name)return operate('profile',[id,'rename',v,name]);break;
  }
  case 'delete':if(await ask(t('Profil löschen?'),v))return operate('profile',[id,'delete',v],true);break;
  case 'backup-delete':{
   if(!await ask(t('Backup dauerhaft löschen?'),bot.Name+' · '+v+'\n'+t('Dieses Backup steht danach auch für „Rückgängig“ nicht mehr zur Verfügung. Steam bleibt unverändert.'),null,t('Löschen')))break;
   await operate(action,[v],true);
   compare.delete(v);
   if(page>1&&main.querySelectorAll('[data-act="backup-delete"]').length===1)page--;
   return t('Backup gelöscht.');
  }
  case 'backup':return operate(action,v?[v]:[]);
  case 'export':return operate(action,[v]);
  case 'history-export':case 'archive':return operate(action);
  case 'import':if(await ask(t('Backup importieren?'),t('ASF liest import.json aus dem Botordner. Die Sicherung wird zunächst nur registriert.')))return operate(action,[],true);break;
  case 'compare':
   if(compare.size!==2)throw Error(t('Wähle zwei Sicherungen mit gleichem Umfang.'));
   await ask(t('Vergleich'),await operate('compare',[...compare]),null,t('Schließen'));break;
  case 'restore':case 'undo':{
   const preview=await operate(action,v?[v]:[]);
   const target=preview.match(/(?:undo|restore) ([0-9a-f]{32}) confirm$/)?.[1];
   if(!target)throw Error(t('Keine gültige Wiederherstellungsvorschau.'));
   if(await ask(t('Lokale Änderungen bestätigen'),preview.replace(/ach (undo|restore) [0-9a-f]{32} confirm$/,'')))return operate(action,[target],true);
   break;
  }
 }
}
function tick(){
 main.querySelectorAll('input[type=checkbox]').forEach(x=>x.checked=selected.has(x.value));
 if($('#count'))$('#count').textContent=selected.size+(' '+t('gewählt'));
 updateSteamControls();
}
async function handle(action,v){
 switch(action){
  case 'inspectBackup':return inspectBackup(v);
  case 'resetJournal':journal={days:'0',scope:'all',kind:'all'};q=filter='';page=1;return render();
  case 'clearCompare':compare.clear();main.querySelectorAll('input[type=checkbox]').forEach(x=>x.checked=false);$('#compareCount').textContent='0 / 2';return;
  case 'downloadPage':{
   const link=document.createElement('a');
   link.href=URL.createObjectURL(new Blob([JSON.stringify(journalPage,null,2)],{type:'application/json'}));
   link.download='history-'+page+'.json';link.click();setTimeout(()=>URL.revokeObjectURL(link.href),30000);return;
  }
  case 'order':return showOrder();
  case 'go':return navigate(v);
  case 'bot':changeBot(bots.find(b=>b.Name===v));return navigate('dashboard');
  case 'reload':return render(true);
  case 'resetPreferences':{
   if(!await ask(t('Einstellungen zurücksetzen?'),t('Nur die Darstellung und Ansichten in diesem Browser werden zurückgesetzt. Automatik und Lesestand bleiben erhalten.')))return;
   for(const id of ['theme','density','motion','landscape','language','alerts','zone','format','clockStyle','home','libraryLayout','period','size'])preferencesStore.removeItem('am.'+id);
   chartDays=7;navigation();theme();updateBell();return render();
  }
  case 'logout':password='';return login(t('Gib dein IPC-Passwort ein.'));
  case 'page':page=Number(v);window.scrollTo(0,0);return render();
  case 'layout':{
   preferencesStore.setItem('am.libraryLayout',v);
   $('#gameResults').dataset.layout=v;
   for(const button of main.querySelectorAll('[data-act=layout]'))button.setAttribute('aria-pressed',String(button.dataset.val===v));
   return;
  }
  case 'game':{
   const g=await get('Games/'+v);
   if(game?.Id!==g.Id){selected.clear();achievementStates.clear()}
   game=g;return navigate('achievements');
  }
  case 'load':{
   const saved=JSON.parse(local['profile:'+v]);
   selected=new Set(saved.Selection);
   screen='achievements';facets=defaults();page=1;q='';filter=Object.hasOwn(filters,saved.Filter)?saved.Filter:'all';
   return navigate('achievements');
  }
  case 'clear':selected.clear();return tick();
  case 'invert':main.querySelectorAll('input[type=checkbox]').forEach(x=>x.checked?selected.delete(x.value):selected.add(x.value));return tick();
  case 'resetFilters':facets=defaults();sort='default';q=filter='';page=1;return render();
  case 'all':{
   const rows=await all(gamePath()+'Achievements?'+new URLSearchParams({filter:filter||'all',q,sort,...facets}));
   rows.forEach(x=>{selected.add(x.Api);achievementStates.set(x.Api,x.Unlocked)});return tick();
  }
 }
 writing=true;
 $('#frame').inert=$('#rail').inert=true;
 let message;
 try{
  message=await perform(action,v);
 }finally{
  writing=false;$('#frame').inert=$('#rail').inert=false;
  if(location.hash.slice(1)!==screen&&location.hash)render();
 }
 if(message){
  if(['archive','history-export','export'].includes(action))await ask(t('Im ASF-Botordner gespeichert'),message,null,'OK');
  else toast(message);
  await render();
 }
}
main.addEventListener('click',e=>{
 const button=e.target.closest('[data-act]');
 if(!button||writing)return;
 button.disabled=true;
 handle(button.dataset.act,button.dataset.val).catch(e=>{
  if(e.name==='AbortError')return;
  if(e.status===401){password='';login(t('Bitte erneut anmelden.'))}else toast(e.message);
 }).finally(()=>button.disabled=false);
});
let typing,liveQuery;
function cancelSearch(){
 clearTimeout(typing);
 liveQuery?.abort();
 liveQuery=null;
}
main.addEventListener('input',e=>{
 const input=e.target;
 if(screen!=='games'||input.id!=='q')return;
 cancelSearch();
 const target=$('#gameResults');
 target.setAttribute('aria-busy','true');
 if(e.isComposing)return;
 typing=setTimeout(async()=>{
  const active=liveQuery=new AbortController();
  q=input.value.trim();page=1;
  const query=params();query.set('sort',filter||'name');
  try{
   const r=await call(base()+'Games?'+query,active.signal);
   if(active===liveQuery)target.innerHTML=libraryResults(r);
  }catch(err){
   if(active!==liveQuery)return;
   if(err.status===401){password='';login(t('ASF verlangt eine Anmeldung.'));return}
   target.innerHTML=empty(t('Daten nicht verfügbar'),err.message,btn('reload',t('Erneut versuchen')),'refresh');
  }finally{if(active===liveQuery)target.removeAttribute('aria-busy')}
 },180);
});
main.addEventListener('click',e=>{
 const pick=e.target.closest('button[data-palette]');
 if(pick){$('#themeChoice').value=pick.dataset.palette;$('#themeChoice').dispatchEvent(new Event('change',{bubbles:true}))}
});
main.addEventListener('submit',e=>{
 e.preventDefault();
 if(e.target.id!=='search')return;
 q=$('#q').value.trim();filter=$('#filter')?.value||'';page=1;render();
});
main.addEventListener('change',e=>{
 const x=e.target;
 if(x.type==='checkbox'){
  const group=screen==='backups'?compare:selected;
  if(group===compare&&x.checked&&compare.size>=2){x.checked=false;toast(t('Wähle zwei Sicherungen mit gleichem Umfang.'));return}
  if(x.checked)group.add(x.value);else group.delete(x.value);
  if(group===selected)tick();else $('#compareCount').textContent=compare.size+' / 2';
 }else if(x.id==='sort'){sort=x.value;$('#search').requestSubmit()}
 else if(x.id.startsWith('journal-')){journal[x.id.slice(8)]=x.value;$('#search').requestSubmit()}
 else if(Object.hasOwn(facets,x.id)){facets[x.id]=x.value;$('#search').requestSubmit()}
 else if(x.id==='filter')$('#search').requestSubmit();
 else if(screen==='settings'){
  preferencesStore.setItem('am.'+(x.id==='themeChoice'?'theme':x.id),x.value);theme();
  if(x.id==='period')chartDays=Number(x.value);
  if($('#timePreview'))$('#timePreview').textContent=date(new Date());
  if(x.id==='language'){navigation();updateBell();render()}
  if(x.id==='themeChoice')document.querySelectorAll('.swatches button').forEach(b=>b.setAttribute('aria-pressed',String(b.dataset.palette===palette())));
 }
});
$('#bot').onchange=e=>{changeBot(bots.find(b=>b.Name===e.target.value));navigate('dashboard')};
$('#game').onclick=()=>navigate('games');
$('#menu').onclick=()=>menu(true);$('#shade').onclick=()=>menu(false);
$('nav').onclick=()=>menu(false);
$('#refresh').onclick=()=>render(true);
$('#updateClient').onclick=()=>location.reload();
$('#theme').onclick=()=>{
 preferencesStore.setItem('am.theme',bright.includes(palette())?'dark':'light');theme();
 if(screen==='settings')render();
};
window.addEventListener('hashchange',()=>{window.scrollTo(0,0);render()});
window.addEventListener('keydown',e=>{if(e.key==='Escape')menu(false)});
navigation();theme();render(true);

