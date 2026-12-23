const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
const read=f=>fs.readFileSync(__dirname+'/../Plugin/www/'+f,'utf8');
const source=read('languages.js'),app=read('app.js'),html=read('index.html');
const ctx={localStorage:{getItem:()=>ctx.lang}};
const {messages,t,preferencesStore}=vm.runInNewContext(source+'\n;({messages,t,preferencesStore})',ctx);
const keys=[...app.matchAll(/\bt\('([^']+)'/g),...html.matchAll(/data-label="([^"]+)"/g)].map(m=>m[1]);
const raw=[...source.matchAll(/^\s*"([^"]+)":\[/gm)].map(m=>m[1]);
const dynamic=[...app.matchAll(/\bt\(([^()\n]{1,250}\?[^()\n]+)\)/g)].flatMap(m=>[...m[1].matchAll(/'([^']+)'/g)].map(x=>x[1]));
assert.equal(raw.length,new Set(raw).size,'Duplicate key');
for(const key of [...keys,...dynamic,'Steam getrennt','Prüfe','Angehalten ·'])assert.ok(Object.hasOwn(messages,key),key);
for(const [key,translations] of Object.entries(messages)){
 assert.equal(translations.length,3,key);
 for(const [index,lang] of ['de','en','ru','fr'].entries()){
  ctx.lang=lang;
  const text=t(key);
  assert.equal(text,index?translations[index-1]:key);
  assert.ok(text.trim()&&!/[�\u0000]/.test(text),key);
 }
}
assert.equal(t('constructor'),'constructor');
ctx.lang='invalid';assert.equal(t('Sprache'),'Sprache');
ctx.localStorage=null;
preferencesStore.setItem('am.language','en');
assert.equal(t('Einstellungen'),'Settings');
preferencesStore.removeItem('am.language');
assert.equal(t('Einstellungen'),'Einstellungen');
console.log(Object.keys(messages).length+' entries verified in de/en/ru/fr');

