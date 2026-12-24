const {chromium}=require(require('fs').existsSync(__dirname+'/bin/package/index.js')?'./bin/package':'playwright-core');
const assert=require('node:assert/strict');
const password=require('fs').readFileSync(0,'utf8').trim();
const url=process.argv[2]+'/EXAAchievementManager/';
const bot={Name:'Demo',Online:true,SteamId64:'76561198000000000'};
const game={Id:620,Name:'Portal 2',Minutes:245};
const library=[game,{Id:108710,Name:'Alan Wake',Minutes:120},{Id:730,Name:'Counter-Strike 2',Minutes:180}];
const pageOf=Items=>({Page:1,Size:20,Total:Items.length,Items});
const achievement={GlobalPercent:4.2,Api:'WIN',Name:'Ziel erreicht',Hidden:true,Unlocked:true,Description:'Beende das Spiel.',UnlockedUtc:'2020-12-01T10:00:00Z'};
const backup={Id:'a'.repeat(32),Kind:'manual',App:620,Utc:achievement.UnlockedUtc};
const event={App:620,Action:'favorite',Field:'favorite',Utc:achievement.UnlockedUtc,After:'true'};
const fixtures={
 Permissions:{SteamKit:true,Achievements:['WIN'],Statistics:['Anzahl','Ratio'],Reason:null},
 Bots:[bot], Dashboard:{AsOfUtc:'2026-12-23T12:00:00Z',Library:{Total:3,Played:3,Missing:0,Minutes:545,Top:[game,library[2],library[1]]},Activity:Array(30).fill(1),ManagedGames:1,FavoriteGames:1,BackupCount:1,LastBackupUtc:backup.Utc,RecentEvents:[event],RecentApps:[620]},
 Games:pageOf(library),620:game,Achievements:{Total:1,Unknown:0,Unlocked:1,Results:pageOf([achievement])},
 Statistics:pageOf([{Id:3,Name:'Anzahl',Value:10,Type:'Int32'},{Id:4,Name:'Ratio',Value:0.5,Type:'Float'}]),History:pageOf([event]),Backups:pageOf([backup]),
 Profiles:pageOf([{Name:'Test',Profile:{Filter:'hidden',Selection:['WIN']}}]),Local:pageOf([{Key:'profile:Test',Value:'{"Filter":"hidden","Selection":["WIN"]}'}])
};
(async()=>{
 const browser=await chromium.launch({channel:'msedge',headless:true});
 try {
  const page=await browser.newPage({viewport:{width:1366,height:900}});
  page.setDefaultTimeout(5000);
  const errors=[],ops=[];
  page.on('pageerror',e=>errors.push(e.message));
  page.on('console',e=>{if(e.type()==='error'&&!e.text().includes('401 (Unauthorized)'))errors.push(e.text().slice(0,160))});
  await page.addInitScript(()=>{localStorage.setItem('am.format','broken_id');localStorage.setItem('am.size','-1')});
  await page.goto(url);
  assert.match(await page.title(),/Exadious Achievement Manager/);
  await page.fill('#password',password);await page.click('#login button');
  await page.getByText('Dein Bot ist offline').waitFor();
  await page.screenshot({path:__dirname+'/bin/dashboard.png',fullPage:true});
  let waiting=[],verifying=0,running=false,paused=false,missStatus=false,missSettings=false;
  let publisher=false,transport='HTTP';
  await page.route('**/Api/EXAAchievementManager/**',async route=>{
   const req=route.request(),key=new URL(req.url()).pathname.split('/').pop();
   if(key==='Settings'&&missSettings){missSettings=false;return route.fulfill({status:503,json:{Success:false}})}
   if(key==='Settings')return route.fulfill({json:{Success:true,Result:{Transport:transport,Version:'1.1.0.0',Name:'Exadious Achievement Manager',SteamKit:publisher,SteamWrites:publisher}}});
   if(key==='Order'){
    assert.deepEqual(req.postDataJSON(),[]);
    return route.fulfill({json:{Success:true,Result:{Count:2,Order:['WIN','TWO','ONE'].map(Api=>({Api,Earliest:1,Latest:3}))}}});
   }
   if(req.url().includes('/Automatic/')){
    const data=req.postDataJSON();
    assert.equal(data.SteamId64,bot.SteamId64);
    const app=Number(new URL(req.url()).pathname.split('/').at(-3));
    assert.equal(data.Confirm,['start','resume','earlier','later','remove','stopQueue'].includes(key));
    if(key==='status'&&app!==620)return route.fulfill({json:{Success:true,Result:{App:0}}});
    if(key==='remove')waiting=waiting.filter(g=>g.App!==Number(data.Arguments[0]));
    if(key==='earlier'||key==='later')waiting.reverse();
    if(key==='status'&&missStatus){missStatus=false;return route.fulfill({status:503,json:{Success:false}})}
    if(key!=='status')ops.push([key,data]);
    if(key==='start'){assert.deepEqual(data.Arguments,['plan']);running=true;bot.AutomaticApp=620;if(app!==620)waiting.push({App:app,Name:library.find(g=>g.Id===app).Name,Seconds:720,Count:2})}
    if(key==='pause'){running=false;paused=true}
    if(key==='resume')verifying=2;
    if(key==='status'&&verifying&&!--verifying){running=true;paused=false}
    if(key==='stop')running=paused=false;
    const Result=key==='preview'?{BehindApp:running?620:0,Position:waiting.length+2,Ticket:'plan',Expires:'2030-01-01T10:00:00Z',Steps:[
     {Api:'TWO',Name:'Zweiter',Seconds:120},{Api:'ONE',Name:'Erster',Seconds:600}]}:
     {App:620,Waiting:waiting,Resuming:verifying>0,Next:running?'2030-01-01T10:00:00Z':null,ManualPause:paused&&bot.Online,Paused:paused,Queue:running||paused?[{Position:1,Name:"Zweiter",Api:"TWO",DelaySeconds:120,Earliest:"2030-01-01T10:00:00Z"},{Position:2,Name:"Erster",Api:"ONE",DelaySeconds:600,Earliest:"2030-01-01T10:10:00Z"}]:[],Running:running,Done:0,Total:2,Message:running?'Zweiter':'Gestoppt'};
    return route.fulfill({json:{Success:true,Result}});
   }
   let Result=fixtures[key]||library.find(g=>g.Id===Number(key));
   if(key==='Backups'&&new URL(req.url()).searchParams.has('inspect'))Result={...backup,Games:1,Fields:2,Events:4,Achievements:51,Unlocked:21,Unknown:0,Statistics:118};
   if(key==='Dashboard'&&new URL(req.url()).searchParams.get('app')==='620')
    Result={...Result,Progress:{Total:51,Unlocked:21,Unknown:1,Undated:2,Daily:Array.from({length:30},(_,i)=>i>=26?i-25:0)}};
   if(key==='Games'){
    const query=new URL(req.url()).searchParams.get('q')||'';
    Result=pageOf(library.filter(g=>g.Name.toLowerCase().includes(query.toLowerCase())));
   }
   if(req.method()==='POST'){
    const data=req.postDataJSON();
    assert.equal(data.SteamId64,bot.SteamId64);
    assert.equal(req.headers()['x-asfam-request'],'1');
    ops.push([key,data]);
    Result={Message:key==='restore'&&!data.Confirm?'1 lokale Änderung. ach restore '+backup.Id+' confirm':'Gespeichert'};
    if(['reset','unlock','setstat'].includes(key))Result={Ticket:'test-ticket',Message:'Testvorschau '+key};
   }
   if(!Result)errors.push('Unexpected route '+key);
   await route.fulfill({json:{Success:true,Result}});
  });
  await page.click('#refresh');
  await page.getByText('Willkommen, Demo').waitFor();
  assert.equal(await page.locator('.ring strong').innerText(),'3');
  assert.equal(await page.locator('.playRank [data-act=game]').count(),3);
  assert.equal(await page.locator('.periodChart:visible strong').innerText(),'7');
  await page.click('[data-period="30"]');
  assert.equal(await page.locator('.periodChart:visible strong').innerText(),'30');
  await page.click('[data-period="7"]');
  missSettings=true;
  await page.click('#refresh');
  await page.getByText('Verbindung wird wiederhergestellt …').waitFor();
  await page.getByText('Willkommen, Demo').waitFor();
  bot.Notices=['unlock','error'].map((Kind,i)=>({Id:String(i),Utc:backup.Utc,App:620,Kind,Detail:'<b>Test</b>'}));
  await page.click('#refresh');
  await page.waitForSelector('#bell b:visible');
  assert.equal(await page.innerText('#bell b'),'2');
  await page.click('#bell');
  assert.equal(await page.locator('#noticeList article.fresh').count(),2);
  assert.equal(await page.locator('#noticeList b').count(),0);
  await page.click('#important');
  assert.equal(await page.locator('#noticeList article').count(),1);
  await page.click('#markRead');
  await page.click('#closeInbox');
  await page.reload();
  await page.waitForSelector('.hero button');
  assert.equal(await page.isVisible('#bell b'),false);
  await page.click('.hero button');
  await page.fill('#q','Alan');
  await page.waitForFunction(()=>document.querySelectorAll('#gameResults [data-act=game]').length===1);
  assert.equal(await page.locator('#gameResults h3').innerText(),'Alan Wake');
  assert.equal(await page.evaluate(()=>document.activeElement.id),'q');
  assert.equal(await page.locator('#gameResults').getAttribute('data-layout'),'tiles');
  await page.click('[data-val=rows]');
  assert.equal(await page.locator('#gameResults').getAttribute('data-layout'),'rows');
  assert.equal(await page.locator('#gameResults h3').innerText(),'Alan Wake');
  await page.fill('#q','Portal');
  await page.waitForSelector('#gameResults [data-act=game][data-val="620"]');
  await page.click('[data-act=game][data-val="620"]');
  await page.waitForSelector('#cover img[data-game="620"]');
  await page.click('.achievementDetails summary');
  assert.match(await page.locator('.achievementDetails').innerText(),/4,2 %/);
  await page.selectOption('#rarity','rare');
  await page.waitForSelector('#visibility');
  await page.selectOption('#visibility','hidden');
  await page.waitForSelector('#scope');
  await page.selectOption('#scope','base');
  await page.waitForSelector('#sort');
  await page.selectOption('#sort','rare');
  await page.waitForSelector('#rarity');
  assert.equal(await page.inputValue('#rarity'),'rare');
  await page.click('[data-act=resetFilters]');
  await page.waitForSelector('#rarity');
  assert.equal(await page.inputValue('#rarity'),'all');
  await page.click('.entry input');
  assert.equal(await page.isDisabled('[data-act=reset]'),true);
  assert.equal(await page.isDisabled('[data-act=unlock]'),true);
  await page.click('[data-act=saveProfile]');await page.fill('#answer','Test');await page.click('#accept');
  await page.getByText('Profil speichern?').waitFor();await page.click('#accept');
  await page.waitForSelector('.entry');
  assert.deepEqual(ops[0],['profile',{SteamId64:bot.SteamId64,Arguments:['620','save','Test','all','WIN'],Confirm:false}]);
  publisher=true;
  await page.click('#refresh');
  await page.click('[data-act=reset]');
  await page.click('#cancel');
  assert.equal(ops.at(-1)[0],'reset');
  assert.deepEqual(ops.at(-1)[1].Arguments,['WIN']);
  await page.click('[data-act=reset]');
  await page.click('#accept');
  await page.waitForSelector('#frame:not([inert])');
  assert.equal(ops.at(-1)[0],'confirm');
  assert.deepEqual(ops.at(-1)[1].Arguments,['test-ticket']);
  const pair=['ONE','TWO'].map(Api=>({...achievement,Api,Unlocked:false,UnlockedUtc:null}));
  fixtures.Permissions.Achievements.push('ONE','TWO');
  fixtures.Achievements.Results=pageOf([achievement,...pair]);
  fixtures.Achievements.Total=3;
  await page.click('#refresh');
  await page.getByText(/HTTP überträgt IPC-Passwort/).waitFor();
  await page.check('input[value=ONE]');
  await page.check('input[value=TWO]');
  assert.equal(await page.isDisabled('[data-act=reset]'),true);
  await page.check('input[value=WIN]');
  assert.equal(await page.isDisabled('[data-act=unlock]'),true);
  await page.uncheck('input[value=WIN]');
  await page.click('[data-act=unlock]');
  await page.click('#cancel');
  assert.deepEqual(ops.at(-1),['unlock',{SteamId64:bot.SteamId64,Arguments:['ONE','TWO'],Confirm:false}]);
  await page.click('[data-act=clear]');
  await page.getByText(/Legit Game Unlock/).click();
  const beforeOrder=ops.length;
  await page.click('[data-act=order]');
  await page.waitForSelector('[data-act=nextUnlock]');
  assert.equal(ops.length,beforeOrder);
  await page.click('[data-act=nextUnlock]');
  await page.click('#cancel');
  assert.deepEqual(ops.at(-1),['unlock',{SteamId64:bot.SteamId64,Arguments:['TWO'],Confirm:false}]);
  await page.click('[data-act=autoPlan]');
  await page.getByText('Alle geplanten Erfolge freischalten?').waitFor();
  assert.match(await page.innerText('#details'),/Zweiter · nach 2 min.*\n.*Erster · nach 12 min/);
  await page.click('#cancel');
  assert.equal(ops.at(-1)[0],'preview');
  assert.equal(running,false);
  await page.click('[data-act=autoPlan]');
  await page.click('#accept');
  await page.waitForSelector('[data-act=stopAuto]');
  const starts=ops.length;
  missStatus=true;
  await page.click('#refresh');
  await page.waitForSelector('.statusError');
  await page.waitForSelector('[data-act=stopAuto]');
  assert.equal(ops.length,starts);
  assert.equal(running,true);
  assert.equal(await page.locator('.autoQueue li').count(),2);
  assert.match(await page.locator('.autoQueue li').first().innerText(),/Zweiter.*|TWO/);
  assert.match(await page.locator('.autoQueue li').last().innerText(),/Abstand 10 min/);
  await page.click('nav a[href="#automation"]');
  await page.waitForSelector('#stepClock');
  for(const item of library.slice(1)){
   await page.click('.waitingGames [data-act=go]');
   await page.click('[data-act=game][data-val="'+item.Id+'"]');
   await page.getByText(/Legit Game Unlock/).click();
   await page.fill('#orderIds','76561198000000001,76561198000000002');
   await page.click('[data-act=autoPlan]');
   await page.getByText('Automatische Freischaltungen einreihen?').waitFor();
   assert.match(await page.innerText('#details'),/Aktuelles Spiel · App 620/);
   await page.click('#accept');
   await page.waitForSelector('[data-act=stopQueue]');
  }
  assert.equal(await page.locator('[data-act=removeWaiting]').count(),2);
  await page.click('[data-act=earlier]');
  await page.waitForSelector('[data-act=removeWaiting][data-val="620/730"]');
  assert.equal(waiting[0].App,730);
  await page.click('[data-act=stopQueue]');
  await page.click('#cancel');
  for(const item of waiting.slice()){
   await page.click('[data-act=removeWaiting][data-val="620/'+item.App+'"]');
   await page.click('#accept');
   await page.waitForSelector('#frame:not([inert])');
  }
  assert.equal(waiting.length,0);
  assert.equal(running,true);
  await page.click('nav a[href="#games"]');
  await page.click('[data-act=game][data-val="620"]');
  await page.waitForSelector('[data-act=stopAuto]');
  await page.click('nav a[href="#automation"]');
  await page.waitForSelector('#stepClock');
  await page.waitForFunction(()=>document.querySelector('#stepProgress').value>0);
  assert.doesNotMatch(await page.locator('#currentGap').innerText(),/In 2 min$/);
  await page.click('[data-act=pauseAuto]');
  await page.waitForSelector('[data-act=resumeAuto]');
  assert.equal(paused,true);
  assert.equal(await page.locator('#stepClock').innerText(),'00:02:00');
  await page.click('[data-act=resumeAuto]');
  await page.click('#accept');
  await page.getByText('Steam-Status wird vor dem Fortsetzen geprüft …').waitFor();
  assert.equal(await page.locator('[data-act=resumeAuto]').count(),0);
  await page.waitForSelector('[data-act=pauseAuto]');
  assert.equal(running,true);
  await page.click('nav a[href="#achievements"]');
  await page.click('[data-act=stopAuto]');
  await page.waitForSelector('#frame:not([inert])');
  assert.equal(running,false);
  assert.equal(ops.at(-1)[0],'stop');
  paused=true;bot.Online=false;bot.AutomaticApp=620;
  await page.click('#refresh');
  await page.getByText('Pausiert · Fortsetzung nach Steam-Prüfung').waitFor();
  assert.match(await page.locator('.autoQueue li').last().innerText(),/Nach Fortsetzung in 12 min/);
  await page.click('[data-act=stopAuto]');
  await page.waitForSelector('#frame:not([inert])');
  assert.equal(paused,false);
  bot.Online=true;
  // Statistics use the protected transport fixture below.
  transport='HTTPS';await page.click('#refresh');await page.waitForSelector('.entry');
  for(const width of [1366,390]){
   await page.setViewportSize({width,height:850});
   for(const [route,selector] of Object.entries({dashboard:'progress',automation:'#autoStatus .card',bots:'[data-act=bot]',games:'[data-act=game]',achievements:'.entry',statistics:'[data-act=watch]',times:'[data-act=time]',history:'[data-act=undo]',backups:'[data-act=restore]',profiles:'[data-act=load]',settings:'#zone'})){
    if(width<900)await page.click('#menu');
    await page.click(`nav a[href="#${route}"]`);
    await page.waitForSelector(selector);
    if(route==='dashboard'){
     assert.equal(await page.locator('.ring strong').innerText(),'51');
     assert.equal(await page.locator('.periodChart:visible strong').innerText(),'10');
     await page.click('[data-period="30"]');
     assert.equal(await page.locator('.periodChart:visible .dayBar').count(),30);
     await page.locator('.periodChart:visible .dayBar').last().click();
     assert.match(await page.locator('.periodChart:visible .barValue').innerText(),/· 4$/);
     await page.click('[data-period="7"]');
     await page.locator('.hero').screenshot({path:`${__dirname}/bin/banner-${width}.png`,animations:'disabled'});
    }
    const overflow=await page.evaluate(()=>document.documentElement.scrollWidth-innerWidth);
    assert.equal(overflow,0,route+' overflow '+width);
    if(route==='games'){
     assert.equal(await page.locator('#gameResults').getAttribute('data-layout'),width===1366?'rows':'tiles');
     await page.click('[data-val=tiles]');
     assert.equal(await page.locator('[data-val=tiles]').getAttribute('aria-pressed'),'true');
     assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth-innerWidth),0);
     const cards=await page.locator('.libraryGame').evaluateAll(nodes=>nodes.map(el=>el.getBoundingClientRect().top));
     assert.equal(cards[0]===cards[1],width===1366);
     await page.waitForFunction(()=>[...document.querySelectorAll('#gameResults .game-art img')].filter(i=>i.naturalWidth>0).length===3);
     await page.screenshot({path:`${__dirname}/bin/games-${width}.png`,fullPage:true});
    }
    if(route==='dashboard'||route==='achievements'){
     await page.locator('#toast').waitFor({state:'hidden',timeout:7000});
     await page.screenshot({path:`${__dirname}/bin/${route}-${width}.png`,fullPage:true});
    }
    if(route==='history'){
     const download=page.waitForEvent('download');
     await page.click('[data-act=downloadPage]');
     const item=await download;
     assert.equal(item.suggestedFilename(),'history-1.json');
     assert.deepEqual(JSON.parse(await require('fs').promises.readFile(await item.path(),'utf8')),[event]);
    }
    if(route==='backups'){
     const before=ops.length;
     await page.selectOption('#journal-days','7');
     await page.waitForSelector('#journal-kind');
     await page.selectOption('#journal-kind','manual');
     await page.waitForSelector('#journal-days');
     assert.equal(await page.inputValue('#journal-days'),'7');
     await page.click('[data-act=resetJournal]');
     await page.click('[data-act=inspectBackup]');
     await page.waitForSelector('#modal[open]');
     assert.match(await page.innerText('#details'),/21 \/ 51/);
     await page.click('#accept');
     await page.click('[aria-label="Backup '+backup.Id+'"]');
     assert.equal(await page.innerText('#compareCount'),'1 / 2');
     await page.click('[data-act=clearCompare]');
     assert.equal(await page.innerText('#compareCount'),'0 / 2');
     assert.equal(ops.length,before);
     await page.click('[data-act=backup-delete]');
     await page.waitForSelector('#modal[open]');
     assert.ok((await page.innerText('#details')).includes(backup.Id));
     await page.click('#cancel');
     await page.waitForSelector('#frame:not([inert])');
     assert.equal(ops.length,before);
     await page.click('[data-act=backup-delete]');
     await page.click('#accept');
     await page.waitForSelector('#frame:not([inert])');
     assert.deepEqual(ops.at(-1),['backup-delete',{SteamId64:bot.SteamId64,Arguments:[backup.Id],Confirm:true}]);
     await page.click('[data-act=restore]');
     await page.waitForSelector('#modal[open]');
     assert.equal(ops.at(-1)[1].Confirm,false);
     await page.click(width===390?'#cancel':'#accept');
     await page.waitForSelector('#frame:not([inert])');
     assert.equal(ops.at(-1)[1].Confirm,width!==390);
    }
    if(route==='statistics'){
     await page.fill('input[data-stat="3"]','15');
     await page.fill('input[data-stat="4"]','1.25');
     await page.click('[data-act=setstat]');
     await page.click('#cancel');
     assert.equal(ops.at(-1)[0],'setstat');
     assert.deepEqual(ops.at(-1)[1].Arguments,['3','15','4','1.25']);
    }
    if(route==='settings'){
     assert.equal(await page.inputValue('#format'),'de-DE');
     assert.equal(await page.inputValue('#size'),'20');
     assert.equal(await page.locator('.swatches button').count(),14);
     await page.click('.swatches [data-palette="lagoon"]');
     assert.equal(await page.inputValue('#themeChoice'),'lagoon');
     await page.screenshot({path:`${__dirname}/bin/themes-${width}.png`,animations:"disabled",fullPage:true});
     for(const [language,label] of Object.entries({en:'Settings',ru:'Настройки',fr:'Paramètres',de:'Einstellungen'})){
      await page.selectOption('#language',language);
      await page.getByRole('heading',{name:label,exact:true}).waitFor();
      assert.equal(await page.getAttribute('html','lang'),language);
      assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
     }
     await page.selectOption('#themeChoice',width===390?'dark':'light');
     assert.equal(await page.locator('html').getAttribute('class')==='light',width!==390);
    }
    console.log(width,route,'OK');
   }
  }
  fixtures.Statistics={...pageOf([{Id:3,Name:'Anzahl',Value:null,Raw:null,DefaultValue:0,Type:'Int32',InitialValue:0,InitialSource:'ImplicitZero'}]),Notice:'Kein Wert übermittelt.',Diagnostics:'Player.GetUserStats · OK\nClientGetUserStats · 0 Einträge'};
  await page.click('#menu');
  await page.click('nav a[href="#statistics"]');
  await page.getByText('Startwert 0').waitFor();
  await page.getByText('Implizite Null').waitFor();
  await page.getByText('SteamKit2-Diagnose').click();
  await page.getByText(/ClientGetUserStats · 0 Einträge/).waitFor();
  assert.equal(await page.locator('[data-stat],[data-act=watch],[data-act=setstat]').count(),0);
  await page.click('#menu');
  await page.click('nav a[href="#games"]');
  await page.waitForSelector('[data-act=game]');
  fixtures.Statistics={...pageOf([]),Notice:'Das Steam-Schema enthält nur Achievements und keine separaten Statistikfelder.'};
  await page.click('#menu');
  await page.click('nav a[href="#statistics"]');
  await page.getByText(fixtures.Statistics.Notice).waitFor();
  fixtures.Achievements.Results.Items[0].StatusSource='StatsBits';
  fixtures.Achievements.Preview={Name:'Weckruf',Api:'ACH.SURVIVE_CONTAINER_RIDE',Total:51,Mapping:null};
  await page.click('#menu');
  await page.click('nav a[href="#achievements"]');
  await page.getByText('Aus Steam-Statistiken').waitFor();
  await page.getByText('Schreibfreie Vorschau · Weckruf').click();
  await page.getByText('Gesamtfortschritt 0 / 51 → 1 / 51').waitFor();
  const readOnly=page.locator('details').filter({hasText:'Schreibfreie Vorschau · Weckruf'});
  assert.equal(await readOnly.count(),1);
  assert.equal(await readOnly.locator('button,input').count(),0);
  assert.equal(await page.locator('details [data-act=order]').count(),1);
  await page.click('#menu');
  await page.click('nav a[href="#settings"]');
  const custom={home:'games',libraryLayout:'rows',period:'30',density:'compact',landscape:'hide',motion:'reduce',clockStyle:'12',zone:'utc',alerts:'off'};
  const before=ops.length;
  for(const [id,value] of Object.entries(custom))await page.selectOption('#'+id,value);
  assert.match(await page.innerText('#timePreview'),/UTC$/);
  await page.evaluate(()=>location.hash='');
  await page.waitForSelector('#gameResults[data-layout=rows]');
  await page.reload();
  await page.waitForSelector('#gameResults[data-layout=rows]');
  await page.click('#menu');
  await page.click('nav a[href="#dashboard"]');
  await page.waitForSelector('.periodChart[data-days="30"]:visible');
  assert.equal(await page.locator('.hero').evaluate(el=>getComputedStyle(el,'::before').display),'none');
  await page.click('#menu');
  await page.click('nav a[href="#settings"]');
  for(const [id,value] of Object.entries(custom))assert.equal(await page.inputValue('#'+id),value);
  await page.click('[data-act=resetPreferences]');
  await page.click('#cancel');
  assert.equal(await page.inputValue('#density'),'compact');
  await page.click('[data-act=resetPreferences]');
  await page.click('#accept');
  await page.waitForSelector('html[data-density=auto] #home');
  assert.equal(await page.inputValue('#home'),'dashboard');
  assert.equal(await page.inputValue('#period'),'7');
  assert.equal(await page.isVisible('#bell b'),false);
  assert.equal(ops.length,before);
  const unavailable='Failed to load resource: the server responded with a status of 503 (Service Unavailable)';
  assert.deepEqual(errors,[unavailable,unavailable]);
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
