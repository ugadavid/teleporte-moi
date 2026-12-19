// Essais du bandeau sur la V3 et les profils WebView2 de recette uniquement.
import {spawn} from 'node:child_process';
import {createInterface} from 'node:readline';
import assert from 'node:assert/strict';
import {mkdir,mkdtemp,writeFile,readFile} from 'node:fs/promises';
import {join} from 'node:path';
import {fileURLToPath,pathToFileURL} from 'node:url';
import {setTimeout as pause} from 'node:timers/promises';
import {connect} from './cdp.mjs';
import {keys,pointer} from './actions.mjs';

const root=fileURLToPath(new URL('../',import.meta.url));
const dir=join(root,'artifacts/TM-005');
await mkdir(dir,{recursive:true});
const profile=await mkdtemp(join(dir,'profil-'));
const sel=s=>'document.querySelector('+JSON.stringify(s)+')';
async function key(p,k,vk) {
  const cmd={key:k,code:k,windowsVirtualKeyCode:vk};
  await p.send('Input.dispatchKeyEvent',{type:'rawKeyDown',...cmd});
  await p.send('Input.dispatchKeyEvent',{type:'keyUp',...cmd});
}
const f1=p=>key(p,'F1',112), f2=p=>key(p,'F2',113);
async function click(p,s){
  const pt=await p.evaluate('(()=>{let b='+sel(s)+';b.scrollIntoView({block:"nearest"});let r=b.getBoundingClientRect();return {x:r.x+r.width/2,y:r.y+r.height/2}})()');
  for(const type of ['mousePressed','mouseReleased'])
    await p.send('Input.dispatchMouseEvent',{...pt,type,button:'left',clickCount:1});
  await pointer(p,null);
}
async function shot(p,name){
  await pause(240);
  const clip=await p.evaluate('(()=>{const r=document.querySelector(".palette").getBoundingClientRect();return {x:r.x,y:r.y,width:r.width,height:Math.ceil(r.height),scale:1}})()');
  const {data}=await p.send('Page.captureScreenshot',{format:'png',clip:name.startsWith('v3')?undefined:clip});
  await writeFile(join(dir,name+'.png'),Buffer.from(data,'base64'));
}
async function mock(){
  const url=pathToFileURL(join(root,'maquettes/v3/Teleporte-moi-V3.html')).href;
  const edge=spawn(process.env.EDGE_EXE??join(process.env['ProgramFiles(x86)'],'Microsoft/Edge/Application/msedge.exe'),
    ['--user-data-dir='+profile,'--remote-debugging-port=0','--no-first-run','--no-default-browser-check','--disable-background-networking','--app='+url],{stdio:'ignore'});
  let p;
  try {
    p=await connect(profile,url);
    await p.send('Emulation.setDeviceMetricsOverride',{width:720,height:740,deviceScaleFactor:1,mobile:false});
    await shot(p,'v3');
    await f2(p);
    await click(p,'[data-theme=dark]');
    await click(p,'#slider');
    await keys(p,'d');
    assert.equal(await p.evaluate('document.documentElement.style.colorScheme'),'dark');
    console.log('V3 · F2 Sombre et curseur',await p.evaluate('document.querySelector("#value").textContent'));
    await shot(p,'v3-apparence');
    await f1(p);
    assert(await p.evaluate('!document.querySelector("#guide").hidden'));
    await shot(p,'v3-aide');
    console.log('V3 · F1',await p.evaluate('[...document.querySelectorAll("nav button")].map(b=>b.textContent)'));
  } finally {
    if(p){await p.send('Browser.close').catch(()=>{});p.close()}
    else edge.kill();
  }
}
if(process.argv.includes('--v3')) await mock();

async function native(before){
  const bg=spawn('python',['-X','utf8',join(root,'tests/fond.py')],{stdio:['pipe','pipe','inherit']});
  const lines=createInterface({input:bg.stdout})[Symbol.asyncIterator]();
  const exchange=async command=>{
    if(command) bg.stdin.write(command+'\n');
    const line=(await lines.next()).value;
    if(!line||line.startsWith('refus')) throw Error(line||'Témoin absent');
    console.log(line);
  };
  let child,p;
  try {
    await exchange();
    const prefix=before?join(dir,'reference'):join(root,'tests/Bureau.Tests/bin/Release/net10.0-windows10.0.19041.0');
    const exe=before?'TeleporteMoi.exe':'Bureau.Tests.exe';
    const manual=process.argv.includes('--gestes');
    child=spawn(join(prefix,exe),before?['--simulation']:['--palette',manual?'--agrandir':'--cycle'],{cwd:profile,env:{...process.env,
      WEBVIEW2_USER_DATA_FOLDER:profile,WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS:'--remote-debugging-port=0'},stdio:['pipe','inherit','inherit']});
    p=await connect(join(profile,'EBWebView'),before?pathToFileURL(join(prefix,'teleporte-moi-v2-autonome.html')).href:'https://atelier.invalid/');
    const photo=async name=>{
      await pause(450);
      await exchange('photo '+child.pid+' '+name);
    };
    await pointer(p,null);
    await pause(350);
    if(!manual)await photo(before?'avant':'apres');
    if(manual){
      console.log('Glisser le bandeau, réduire et rappeler le panneau. Mesurer avec tests/mesure.py puis saisir fin.');
      for await (const line of createInterface({input:process.stdin})) {
        if(line==='fin')break;
        if (line==='photo') await photo('rappel');
        if (line==='max') await photo('agrandissement');
      }
      process.stdin.pause();
    } else if(!before) {
      child.stdin.write('agrandir\n');
      await photo('agrandissement');
      child.stdin.write('reduire\n');
      await pause(500);
      child.stdin.write('restaurer\n');
      await photo('rappel');
      await glass(p,photo,exchange);
    }
  } finally {
    p?.close();
    if(child?.exitCode===null) child.kill();
    bg.stdin.end('fin\n');
  }
}
if(process.argv.includes('--avant'))await native(true);
if(process.argv.includes('--natif')||process.argv.includes('--gestes'))await native(false);

async function glass(p,photo,exchange){
  console.log(await p.evaluate('[innerWidth,innerHeight,document.hasFocus(),document.querySelector("#value").textContent]'));
  for(const amount of [0,17,34]){
    await f2(p);
    await click(p,'[data-theme=dark]');
    await click(p,'#slider');
    await key(p,'Home',36);
    await keys(p,'d'.repeat(amount));
    assert.equal(await p.evaluate(sel('#slider')+'.valueAsNumber'),amount);
    await keys(p,'!');
    await p.evaluate('document.activeElement.blur()');
    await pointer(p,null);
    for(const [color,hex] of [['noir','#000000'],['blanc','#ffffff']]){
      await exchange('fond '+hex);
      await photo('fond-'+amount+'-'+color);
    }
  }
  await exchange('fond #6282a8');
  await f2(p);
  await photo('apparence');
  await f1(p);
  for(let n=1;n<=4;n++){
    await keys(p,String(n));
    await photo('aide-'+n);
  }
  console.log(await p.evaluate(sel('#lecture')+'.innerText'));
}

async function until(p,expression){
  for(let i=0;i<80;i++){
    if(await p.evaluate(expression))return;
    await pause(40);
  }
  throw Error('Condition absente '+expression);
}
async function run(args,action){
  const child=spawn(join(root,'tests/Bureau.Tests/bin/Release/net10.0-windows10.0.19041.0/Bureau.Tests.exe'),args,
    {cwd:profile,env:{...process.env, WEBVIEW2_USER_DATA_FOLDER:profile,
      WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS:'--remote-debugging-port=0'}});
  let p;
  try {
    p=await connect(join(profile,'EBWebView'),'https://atelier.invalid/');
    await p.send('Emulation.setFocusEmulationEnabled',{enabled:true});
    await action(p);
    await click(p,'#quit');
    await pause(250);
    assert.equal(child.exitCode,null);
  } finally {
    p?.close();
    if(child.exitCode===null)child.kill();
  }
}
function layout(){
  const visible = [...document.querySelectorAll('button:not([disabled]),#slider')].filter(b=>b.offsetWidth>0);
  const clipped = visible.filter(b=>{
    const r=b.getBoundingClientRect();
    return r.x<0||r.right>innerWidth+.5||b.scrollWidth>b.clientWidth+1;
  });
  const invalid = [...document.querySelectorAll('.scroll,.palette,#lecture')].filter(b=>b.scrollWidth>b.clientWidth+1);
  const exit=document.querySelector('#quit').getBoundingClientRect();
  return [...invalid,...clipped].map(b=>b.id||b.dataset.go||b.className).concat(exit.bottom>innerHeight?['fermer']:[]);
}
async function views(p){
  const snapshot = async name=>{
    await pause(150);
    assert.deepEqual(await p.evaluate('('+layout+')()'),[],name);
    await shot(p,name);
  };
  const measure=async(width,height,deviceScaleFactor=1)=>{
    await p.send('Emulation.setDeviceMetricsOverride',{width,height,deviceScaleFactor,mobile:false});
  };
  const choice=sel('#schemes [aria-pressed=true]')+'.dataset.theme';
  await p.evaluate('window.seen=[]; chrome.webview.addEventListener("message",e=>{if(e.data.type==="snapshot")seen.push(e.data)})');
  await keys(p,'a2');
  await until(p,sel('#tdetail')+'.textContent.includes("N° 2")');
  await keys(p,'3w');
  await p.evaluate('document.querySelector(".mode[data-go=q]").focus()');
  await f2(p);
  assert.equal(await p.evaluate(choice),'auto');
  const media=async value=>{
    await p.send('Emulation.setEmulatedMedia',{features:[{name:'prefers-color-scheme',value}]});
    await pause(100);
    return p.evaluate('getComputedStyle(document.querySelector(".palette")).color');
  };
  const dark=await media('dark'), light=await media('light');
  assert.notEqual(dark,light);
  await click(p,'[data-theme=dark]');
  assert.equal(await media('light'),dark);
  await keys(p,'>');
  assert(await p.evaluate('document.activeElement.id==="slider"'));
  await keys(p,'dqdd');
  await key(p,'ArrowLeft',37);
  assert.equal(await p.evaluate(sel('#slider')+'.valueAsNumber'),1);
  await keys(p,'!');
  assert.equal(await p.evaluate('document.activeElement.dataset.go'),'q');
  assert(await p.evaluate('!!document.querySelector(".monitor[data-go=\\\"3\\\"] .pending")'));
  await keys(p,'dz');
  await until(p,'seen.length===3');
  assert.deepEqual(await p.evaluate('seen.map(m=>m.data.target)'),[2,2,2]);
  assert.deepEqual(await p.evaluate('seen[1].data.windows.find(w=>w.id===2).parts[0].box'),{x:0,y:990,width:540,height:930});
  await keys(p,'ad');
  await until(p,sel('.pager')+'.textContent.includes("2 / 2")');
  const focus=await p.evaluate('document.activeElement.dataset.go');
  await f1(p);
  assert.equal(await p.evaluate(sel('#lecture p')+'.textContent'),'Pilotez vos fenêtres d’une seule main, sans quitter le clavier.');
  await keys(p,'2');
  const shortcuts=await p.evaluate(sel('#lecture')+'.textContent');
  assert(shortcuts.includes('Alt + ²') && shortcuts.includes('F5') && shortcuts.includes('tiers'));
  assert(shortcuts.includes('Les boutons − et × masquent le panneau. Alt + ² masque le panneau actif'));
  assert(!await p.evaluate('[...document.querySelectorAll("#lecture kbd")].some(b=>b.textContent==="−")'));
  // Simuler le diagnostic de l'hôte sans réserver le raccourci d'une autre application.
  for (const available of [false,true]) {
    await p.evaluate('chrome.webview.dispatchEvent(new MessageEvent("message",{data:{type:"shortcut",tray:true,label:"Alt + ²",available:'+available+'}}))');
    assert.equal(await p.evaluate(sel('#lecture')+'.textContent.includes("Alt + ² · indisponible")'),!available);
    assert.equal(await p.evaluate(sel('#lecture')+'.textContent.includes("Cliquez sur le renard ou relancez l’application.")'),!available);
  }
  await keys(p,'d1zq ');
  await key(p,'F5',116);
  await key(p,'Enter',13);
  await f2(p);
  await keys(p,'3zdq ');
  await click(p,'#options');
  assert.equal(await p.evaluate('document.activeElement.id'),'login');
  await keys(p,' > ');
  await until(p,'document.querySelector("#login").checked && document.querySelector("#background").checked');
  await keys(p,'3zdq');
  await key(p,'F5',116);
  await key(p,'F3',114);
  await key(p,'F3',114);
  await key(p,'F5',116);
  await f1(p);
  await keys(p,'!');
  assert.equal(await p.evaluate('document.activeElement.dataset.go'),focus);
  assert(await p.evaluate(sel('.pager')+'.textContent.includes("2 / 2")'));
  await pause(500);
  assert.equal(await p.evaluate('seen.length'),3);
  await keys(p,'!');
  await key(p,'F5',116);
  await until(p,'seen.length===4');
  console.log('OK · Système simulé, Sombre forcé, curseur, retour du focus, famille W, écran 3, liste page 2 et isolation');
  for(const [width,height,scale] of [[640,870,1],[390,950,1],[390,430,1.5],[320,340,2]]){
    await measure(width,height,scale);
    for(const theme of ['light','dark']){
      const id=(theme==='light'?'clair-':'sombre-')+width+'-'+height;
      await f2(p);
      await click(p,'#reset');
      await click(p,'[data-theme='+theme+']');
      assert.equal(await media(theme==='light'?'dark':'light'),theme==='light'?light:dark);
      await snapshot('reglage-'+id);
      await key(p,'F3',114);
      await snapshot('preferences-'+id);
      await f2(p);
      await click(p,'#prefs .finish');
      await snapshot('panneau-'+id);
      await click(p,'#help');
      await keys(p,'2');
      await snapshot('guide-'+id);
      await keys(p,'sss');
      assert(await p.evaluate(sel('#lecture')+'.scrollTop>0'));
      await keys(p,'3');
      assert(await p.evaluate(sel('#lecture')+'.textContent.includes("Bureau réel")'));
      await keys(p,'4');
      assert(await p.evaluate(sel('#lecture')+'.textContent.includes("WebView2")'));
      await keys(p,'!');
    }
    console.log('OK · bandeau, commandes et aide',width,height,scale);
  }
  await p.send('Emulation.clearDeviceMetricsOverride');
  await f2(p);
  await click(p,'[data-theme=dark]');
  await keys(p,'>ddd');
  await until(p,sel('#value')+'.textContent==="3 %"');
}
async function persistence(){
  const settings=join(profile,'apparence.json');
  await run(['--demo','3'],views);
  assert.deepEqual(JSON.parse(await readFile(settings,'utf8')),{theme:'dark',amount:3});
  await run(['--palette'],async p=>{
    assert.equal(await p.evaluate('document.documentElement.style.colorScheme'),'dark');
    await f1(p);
    await keys(p,'2');
    assert(await p.evaluate(sel('#lecture')+'.textContent.includes("Alt + Q")'));
    await keys(p,'3');
    console.log(await p.evaluate(sel('#lecture')+'.innerText'));
    assert(await p.evaluate(sel('#lecture')+'.textContent.includes("Simulation locale")'));
    await f2(p);
    assert.equal(await p.evaluate(sel('#value')+'.textContent'),'3 %');
    await click(p,'#reset');
    assert.equal(await p.evaluate(sel('#value')+'.textContent'),'0 %');
  });
  assert.deepEqual(JSON.parse(await readFile(settings,'utf8')),{theme:'auto',amount:0});
  await writeFile(settings,'{"theme":"dark","amount":101}');
  await run(['--palette'],async p=>{
    assert.equal(await p.evaluate('document.documentElement.style.colorScheme'),'light dark');
    assert.equal(await p.evaluate(sel('#value')+'.textContent'),'0 %');
  });
  console.log('OK · relecture, Alt + Q, réinitialisation et entrée hors bornes');
}
if(process.argv.includes('--vues'))await persistence();
