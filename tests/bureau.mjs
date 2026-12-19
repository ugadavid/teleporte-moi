// Seul Bureau.Tests --demo peut être capturé. Aucun accès au bureau Windows.
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { mkdir, mkdtemp, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { setTimeout as pause } from 'node:timers/promises';
import { connect } from './cdp.mjs';
import { keys, pointer } from './actions.mjs';

const root = fileURLToPath(new URL('../', import.meta.url));
const build = join(root, 'tests/Bureau.Tests/bin/Release/net10.0-windows10.0.19041.0');
const out = join(root, 'artifacts/TM-005/bureau');
await mkdir(out, { recursive:true });
const literal = 'L’été « A & B » "<img src=x onerror=alert(1)>"';
const name = 'document.querySelector("#tname").textContent';
const detail = 'document.querySelector("#tdetail").textContent';
const loaded = '!!document.querySelector(".choices") && document.querySelector(".status").textContent.includes("12 fenêtres")';

async function until(page, expression) {
  for (let i = 0; i < 80; ++i) {
    if (await page.evaluate(expression)) return;
    await pause(40);
  }
  throw Error('Condition absente · ' + expression+' / '+await page.evaluate('document.querySelector(".status").textContent'));
}

// Valeurs attendues en pixels physiques depuis le coin supérieur gauche du bureau englobant.
const expected = {
  1: [[1920,1080], [[0,0,1920,1080]], [[0,0,1920,1040]], [[0,280,650,600]]],
  2: [[3520,1080], [[0,180,1600,900],[1600,0,1920,1080]],
      [[40,180,1560,900],[1600,0,1920,1040]], [[1250,280,350,600],[1600,280,650,600]]],
  3: [[4600,1920], [[0,700,1600,900],[1600,520,1920,1080],[3520,0,1080,1920]],
      [[40,700,1560,900],[1600,520,1920,1040],[3520,60,1080,1860]],
      [[1250,800,350,600],[1600,800,650,600]]]
};
async function geometry(p, count) {
  const [size, monitors, work, crossing] = expected[count];
  const actual = await p.evaluate('(() => {' +
    'const map = document.querySelector(".map").getBoundingClientRect();' +
    'const boxes = s => Array.from(document.querySelectorAll(s), el => {const r=el.getBoundingClientRect();' +
    'return [r.x-map.x,r.y-map.y,r.width,r.height]});' +
    'return {map:boxes(".map"),monitors:boxes(".screen"),work:boxes(".reserve"),' +
    'crossing:boxes(".win[data-window=\'2\']"),outlines:boxes(".outline"),' +
    'max:boxes(".win[data-window=\'4\']"),absent:boxes(".win[data-window=\'5\'],.win[data-window=\'6\']")}})()');
  const scale = actual.map[0][2] / size[0];
  let max = 0;
  for (const [k,v] of Object.entries({map:[[0,0,...size]],monitors,work,crossing,outlines:crossing,
      max:count === 3 ? [work[2]] : [],absent:[]})) {
    assert.equal(actual[k].length, v.length, k);
    v.flat().forEach((value,i) => {
      const diff = Math.abs(value*scale - actual[k].flat()[i]);
      assert(diff < 0.1, k+' '+i+' écart '+diff);
      max = Math.max(max,diff);
    });
  }
  return max;
}

function controls() {
  const buttons = Array.from(document.querySelectorAll('button'));
  const r = b => b.getBoundingClientRect();
  const intersects = (a,b) => Math.min(r(a).right,r(b).right)-Math.max(r(a).left,r(b).left) > 0.1 &&
      Math.min(r(a).bottom,r(b).bottom)-Math.max(r(a).top,r(b).top) > 0.1;
  return buttons.filter((b,i) => r(b).left < 0 || r(b).right > document.documentElement.clientWidth + 0.1 ||
    b.scrollWidth > b.clientWidth+1 || buttons.slice(i+1).some(c => intersects(b,c))).map(b => b.dataset.go || b.id || b.textContent);
}
async function check(p, id) {
  assert.deepEqual(await p.evaluate('('+controls+')()'), [],id);
  assert(await p.evaluate('document.documentElement.scrollWidth <= innerWidth && !document.querySelector("i[data-lucide]")'));
  assert(await p.evaluate('document.images.length===1 && document.querySelector(".mark img").naturalWidth===96'));
  assert(await p.evaluate('document.querySelector(".version").offsetWidth>0'));
}
async function capture(p, id, width, reduced = false) {
  await p.evaluate('window.scrollTo(0,0)');
  await pause(180);
  await check(p,id);
  assert(await p.evaluate(reduced
    ? name + '==="Éphémérides" && ' + detail + '.includes("N° 10 ")'
    : name + '==="Orion" && ' + detail + '.includes("N° 2 ")'));
  const height = await p.evaluate('Math.ceil(document.querySelector("#tm-deux").getBoundingClientRect().height)');
  const { data } = await p.send('Page.captureScreenshot',{format:'png',captureBeyondViewport:true,
    fromSurface:true,clip:{x:0,y:0,width,height,scale:1}});
  await writeFile(join(out,id+'.png'),Buffer.from(data,'base64'));
}

// F5 ne peut répondre qu'après la libération explicite du fournisseur de test.
async function rapid(scenario, sequence, wait, id, first = 2) {
  const profile = await mkdtemp(join(out,'file-'));
  const child = spawn(join(build,'Bureau.Tests.exe'),['--file',scenario],{
    cwd:profile,env:{...process.env, WEBVIEW2_USER_DATA_FOLDER:profile,
      WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS:'--remote-debugging-port=0'}
  });
  let p, log = '';
  child.stdout.on('data', chunk => { log += chunk.toString(); });
  try {
    p = await connect(join(profile,'EBWebView'),'https://atelier.invalid/');
    await p.send('Emulation.setFocusEmulationEnabled',{enabled:true});
    await until(p, loaded);
    await keys(p,'a'+first);
    await until(p,detail+'.includes("N° '+first+' ")');
    await keys(p,'a');
    await p.evaluate('window.snapshots=[]; chrome.webview.addEventListener("message",e=>{if(e.data.type==="snapshot")snapshots.push(e.data)})');
    const f5={key:'F5',code:'F5',windowsVirtualKeyCode:116};
    await p.send('Input.dispatchKeyEvent',{...f5,type:'rawKeyDown'});
    await p.send('Input.dispatchKeyEvent',{...f5,type:'keyUp'});
    await until(p, 'document.querySelector(".status").textContent.includes("Lecture")');
    for (let i=0; i<100 && !log.includes('pause'); ++i) await pause(10);
    assert(log.includes('pause'));
    if (!wait) await keys(p,sequence);
    if (scenario === 'aide') {
      await p.send('Input.dispatchKeyEvent',{type:'rawKeyDown',key:'F1',code:'F1',windowsVirtualKeyCode:112});
      await p.send('Input.dispatchKeyEvent',{type:'keyUp',key:'F1',code:'F1',windowsVirtualKeyCode:112});
      assert(await p.evaluate('!document.querySelector("#guide").hidden'));
      await keys(p,'3dzq ');
    }
    if (scenario === 'suspendu') {
      // Même événement que lors de la désactivation du panneau, avant la réponse tardive.
      await p.evaluate('chrome.webview.dispatchEvent(new MessageEvent("message",{data:{type:"suspend",context:1,loading:true}}))');
    }
    assert.equal(await p.evaluate('snapshots.length'),0);
    child.stdin.write('suite\n');
    await until(p,'snapshots.length>0');
    if (wait) await keys(p,sequence);
    const undo = sequence.endsWith('z');
    const refused = scenario === 'refus';
    const count = id ? (undo ? 4 : 3) : refused ? 2 : 1;
    await until(p,'snapshots.length>='+count);
    await pause(120);
    const trace = log.split('pause').at(-1).trim().split(/\r?\n/).filter(Boolean);
    const targets = await p.evaluate('snapshots.map(s=>s.data.target)');
    console.log(scenario,wait?'après F5':'pendant F5',sequence,'·',trace.join(', ')||'aucune demande','· cibles',targets);
    const expected = id ? ['select '+id,'move '+id,'write '+id] : refused ? ['select 10'] : [];
    if (id && undo) expected.push('move '+id,'write '+id);
    assert.deepEqual(trace,expected);
    assert.deepEqual(targets,[first,...Array(count-1).fill(id || first)]);
    if (id === 10) {
      const states = await p.evaluate('snapshots.map(s=>s.data.windows.find(w=>w.id===10))');
      assert.deepEqual(states.map(w=>w.state),['Réduite','Réduite','Normale','Réduite']);
      assert.deepEqual(states[2].parts,[{screen:2,box:{x:960,y:0,width:960,height:1040}}]);
      assert.deepEqual(states[3],states[0]);
      const rows = await p.evaluate('snapshots.map(s=>s.data.windows.find(w=>w.id===1))');
      rows.forEach(w=>assert.deepEqual(w,rows[0]));
      assert.deepEqual(await p.evaluate('snapshots.map(s=>s.data.controls.undo)'),[false,false,true,false]);
    }
  } finally {
    p?.close();
    if (child.exitCode === null) child.kill();
  }
}

await rapid('stable','d1dz',true,10);
await rapid('stable','d1dz',false,10);
await rapid('stable','d4d',false,null);
await rapid('stable','dq1d',false,1);
await rapid('inverse','1d',false,1);
await rapid('inverse','d1dz',false,10);
await rapid('fermee','d1d',false,null);
await rapid('refus','d1d',false,null);
await rapid('suspendu','d1dz',false,null);
await rapid('aide','d1dz',false,null);
if (process.argv.includes('--file')) process.exit(0);

for (const n of [1,2,3,10]) {
  const profile = await mkdtemp(join(out,'test-'));
  const child = spawn(join(build,'Bureau.Tests.exe'),['--demo',String(n)],{
    stdio:'ignore',cwd:profile,env:{...process.env, WEBVIEW2_USER_DATA_FOLDER:profile,
      WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS:'--remote-debugging-port=0'}
  });
  let p;
  try {
    p = await connect(join(profile,'EBWebView'),'https://atelier.invalid/');
    await p.send('Emulation.setFocusEmulationEnabled',{enabled:true});
    await until(p, loaded);
    assert.equal(await p.evaluate(name), 'Choisis une fenêtre avec A');
    assert.equal(await p.evaluate('document.querySelectorAll(".monitor").length'),n);
    assert(await p.evaluate('!document.documentElement.innerHTML.includes("Zenith Ice")'));
    await keys(p,'a2');
    await until(p,detail+'.includes("N° 2")');
    if (n === 10) {
      await pointer(p,'screen10',true);
      assert(await p.evaluate('!!document.querySelector(".monitor[data-go=\'10\'] .pending")'));
      console.log('OK · 10 écrans, accès au dernier');
      continue;
    }
    let max = 0;
    for (const width of [640,390,320]) {
      await p.send('Emulation.setDeviceMetricsOverride',{width,height:1550,deviceScaleFactor:1,mobile:false});
      for (const mode of ['clair','sombre']) {
        await p.send('Emulation.setEmulatedMedia',{features:[{name:'prefers-color-scheme',value:mode==='clair'?'light':'dark'}]});
        max = Math.max(max,await geometry(p,n));
        await check(p, mode+width);
        if (n === 3 && width !== 320) await capture(p,'carte-'+mode+'-'+width,width);
        if (n === 1 && width === 640 && mode === 'clair') await capture(p,'ecran-seul',width);
        await keys(p,'a');
        assert.equal(await p.evaluate('document.querySelector(".item[aria-pressed=true]").dataset.go'),'item2');
        assert.equal(await p.evaluate('document.querySelector("[data-go=item7] strong").textContent'),literal);
        assert.equal(await p.evaluate('document.querySelector("[data-go=item6] strong").textContent'),'Sans titre');
        await check(p,'liste '+mode+width);
        if (n === 3 && width !== 320) await capture(p,'liste-'+mode+'-'+width,width);
        await keys(p,'!');
        assert(await p.evaluate(detail+'.includes("N° 2")'));
      }
    }
    console.log('OK ·',n,'écran(s), carte et liste, clair/sombre 640/390/320, écart maximal CSS',max.toFixed(4));
    if (n !== 3) continue;
    await p.send('Emulation.setDeviceMetricsOverride',{width:640,height:950,deviceScaleFactor:1,mobile:false});
    const before = await p.evaluate('Array.from(document.querySelectorAll(".win"),b=>b.style.cssText)');
    await keys(p,'3w');
    await pointer(p,'q');
    assert(await p.evaluate('!!document.querySelector(".monitor[data-go=\'3\'] .pending")'));
    await capture(p,'apercu',640);
    await p.send('Emulation.clearDeviceMetricsOverride');
    assert.deepEqual(await p.evaluate('Array.from(document.querySelectorAll(".win:not(.pending)"),b=>b.style.cssText)'),before);
    await pointer(p,'2',true);
    assert(await p.evaluate('!!document.querySelector(".monitor[data-go=\'2\'] .pending")'));
    await keys(p,'!');
    assert(await p.evaluate('!document.querySelector(".pending")'));
    await keys(p,'xrevy');
    assert(await p.evaluate('document.querySelector(".status").textContent.includes("Indisponible")'));
    await pointer(p,'a',true);
    await pointer(p,'item1',true);
    await until(p,detail+'.includes("N° 1 ")');
    await keys(p,'adqd1');
    await until(p,name+'==="Éphémérides"');
    await keys(p,'aq7');
    await until(p,name+'==='+JSON.stringify(literal));
    assert(await p.evaluate('document.images.length===1 && document.images[0].matches(".mark img")'));
    await pointer(p,'f5',true);
    await keys(p,'a');
    await until(p,'!!document.querySelector(".list")');
    assert.equal(await p.evaluate(name),literal);
    await keys(p,'8');
    await until(p,name+'.length===411');
    await check(p,'titre long');
    await keys(p,'a6');
    await until(p,detail+'.includes("Hors écran")');
    await keys(p,'a5');
    await until(p,detail+'.includes("Réduite")');
    await keys(p,'a>');
    assert(await p.evaluate('document.activeElement.matches(".item:focus-visible")'));
    const enter = {key:'Enter',code:'Enter',windowsVirtualKeyCode:13};
    await p.send('Input.dispatchKeyEvent',{...enter,type:'keyDown',text:'\r'});
    await p.send('Input.dispatchKeyEvent',{...enter,type:'keyUp'});
    await until(p,detail+'.includes("N° 2")');
    await keys(p,'a');
    const f5 = {key:'F5',code:'F5',windowsVirtualKeyCode:116};
    await p.send('Input.dispatchKeyEvent',{...f5,type:'rawKeyDown'});
    await p.send('Input.dispatchKeyEvent',{...f5,type:'keyUp'});
    await keys(p,'1');
    await until(p,detail+'.includes("N° 1 ")');
    await keys(p,'a');
    assert.equal(await p.evaluate('document.querySelector(".item[aria-pressed=true]").dataset.go'),'item3');
    await keys(p,'!');
    await pointer(p,'f5',true);
    await until(p,loaded);
    await keys(p,'a2');
    await until(p,detail+'.includes("N° 2")');
    await moves(p);
    await reducedMoves(p);
    console.log('OK · clavier, focus, première frappe pendant F5, pages, clic unique, aperçu, commandes bloquées et titres');
  } finally {
    p?.close();
    if (child.exitCode === null) child.kill();
  }
}


async function moves(p) {
  const status = 'document.querySelector(".status").textContent';
  const undo = '!document.querySelector("[data-go=z]").disabled';
  const positions = 'Array.from(document.querySelectorAll(".win:not(.pending)"),b=>b.style.cssText)';
  const initial = await p.evaluate(positions);
  await p.evaluate('window.seen=[]; chrome.webview.addEventListener("message",e=>{if(e.data.type==="snapshot")seen.push(e.data)})');
  const expect = text => until(p,status+'.includes('+JSON.stringify(text)+')');
  const intact = async()=>assert.deepEqual(await p.evaluate(positions),initial);
  const from = await p.evaluate(detail);
  for (const width of [640,390]) {
    await p.send('Emulation.setDeviceMetricsOverride',{width,height:1450,deviceScaleFactor:1,mobile:false});
    for (const mode of ['clair','sombre']) {
      const suffix = '-'+mode+'-'+width;
      await p.send('Emulation.setEmulatedMedia',{features:[{name:'prefers-color-scheme',value:mode==='clair'?'light':'dark'}]});
      await keys(p,'!3');
      assert(!await p.evaluate(undo));
      await pointer(p,'d');
      await expect('Moitié droite');
      await capture(p,'avant'+suffix,width);
      await intact();
      const bounds = selector => p.evaluate('(() => {const r=document.querySelector('+JSON.stringify(selector)+').getBoundingClientRect();return [r.x,r.y,r.width,r.height]})()');
      const preview = await bounds('.pending');
      await pointer(p,'d',true);
      await expect('Placement vérifié');
      const visible = await bounds('.outline');
      assert.deepEqual(visible,preview);
      assert(await p.evaluate(undo));
      assert(await p.evaluate(detail+'.includes("Écran 3")'));
      await capture(p,'apres'+suffix,width);
      await pointer(p,'z',true);
      await expect('Position rétablie');
      assert(!await p.evaluate(undo));
      await intact();
      assert.equal(await p.evaluate(detail),from);
      await capture(p,'retour'+suffix,width);
    }
  }
  await p.evaluate('seen.length=0');
  await keys(p,'3dz');
  await until(p,'seen.length===2');
  await intact();
  assert.deepEqual(await p.evaluate('seen.map(e=>e.data.controls.undo)'),[true,false]);
  await keys(p,'3 z');
  await until(p,'seen.length===4');
  await intact();
  await keys(p,'d');
  await expect('Placement vérifié');
  await keys(p,'dz');
  await expect('déjà en place');
  await pause(700);
  assert(await p.evaluate(undo));
  assert.equal(await p.evaluate('seen.length'),6);
  await keys(p,'z');
  await expect('Position rétablie');
  await intact();
  const total = await p.evaluate('seen.length');
  await p.evaluate('(()=>{ const m=seen.at(-1), v={type:"move",context:m.context,revision:m.revision,id:m.data.target,screen:2,mode:"bd"}; for(const patch of [{id:1},{revision:0},{mode:"resize"},{x:0},{screen:0},{screen:9},{context:-1}])chrome.webview.postMessage({...v,...patch}) })()');
  await p.send('Input.dispatchKeyEvent',{type:'rawKeyDown',key:'d',code:'KeyD',windowsVirtualKeyCode:68,autoRepeat:true});
  await p.send('Input.dispatchKeyEvent',{type:'keyUp',key:'d',code:'KeyD',windowsVirtualKeyCode:68});
  await keys(p,'9d');
  await expect('absent');
  await pause(700);
  assert.equal(await p.evaluate('seen.length'),total);
  await intact();
  await keys(p,'!');
  await p.evaluate('document.querySelector(".mode[data-go=q]").focus()');
  await keys(p,'>');
  assert(await p.evaluate('document.activeElement.matches(".mode:focus-visible")'));
  await intact();
  await keys(p,'>');
  await expect('Moitié droite');
  const enter={key:'Enter',code:'Enter',windowsVirtualKeyCode:13};
  await p.send('Input.dispatchKeyEvent',{...enter,type:'keyDown',text:'\r'});
  await p.send('Input.dispatchKeyEvent',{...enter,type:'keyUp'});
  await expect('Placement vérifié');
  await keys(p,'z');
  await expect('Position rétablie');
  await intact();
  console.log('OK · aperçu = résultat, clic et Entrée, retour, séquences rapides, répétition, refus, messages périmés');
}

async function reducedMoves(p) {
  const expect = text => until(p,'document.querySelector(".status").textContent.includes('+JSON.stringify(text)+')');
  const asleep = async () => {
    assert(await p.evaluate(detail+'.includes("N° 10 · Écran 2 · Réduite")'));
    assert(await p.evaluate('!document.querySelector(".outline,[data-window=\\\"10\\\"]")'));
    assert(await p.evaluate('document.querySelector("[data-go=z]").disabled && !document.querySelector(".mode:disabled,.keep:disabled")'));
  };
  await keys(p,'ad1');
  await until(p,detail+'.includes("N° 10 ")');
  for (const width of [640,390]) {
    await p.send('Emulation.setDeviceMetricsOverride',{width,height:1450,deviceScaleFactor:1,mobile:false});
    for (const theme of ['clair','sombre']) {
      const shot = label => capture(p,label+'-'+theme+'-'+width,width,true);
      await p.send('Emulation.setEmulatedMedia',{features:[{name:'prefers-color-scheme',value:theme==='clair'?'light':'dark'}]});
      await keys(p,'a');
      assert.equal(await p.evaluate('document.querySelector(".item[aria-pressed=true]").dataset.go'),'item1');
      await shot('liste-2');
      await keys(p,'!');
      await expect('Espace pour rétablir');
      await asleep();
      await shot('aide');
      await keys(p,'3wtb');
      await pointer(p,'d');
      await expect('Moitié droite');
      await asleep();
      assert(await p.evaluate('!!document.querySelector(".pending")'));
      await shot('apercu-3');
      await pointer(p,'d',true);
      await expect('Placement vérifié');
      assert(await p.evaluate(detail+'.includes("Écran 3 · Normale") && !!document.querySelector(".outline")'));
      await shot('droite');
      await keys(p,'z');
      await expect('Retour vérifié');
      await asleep();
      await shot('retour-reduit');
    }
  }
  await p.evaluate('seen.length=0');
  await keys(p,'3 z');
  await until(p,'seen.length===2');
  await asleep();
  await keys(p,'dqzz');
  await until(p,'seen.length===6');
  await asleep();
  await p.send('Input.dispatchKeyEvent',{type:'rawKeyDown',key:'d',code:'KeyD',windowsVirtualKeyCode:68,autoRepeat:true});
  await p.send('Input.dispatchKeyEvent',{type:'keyUp',key:'d',code:'KeyD',windowsVirtualKeyCode:68});
  await keys(p,'9d');
  await expect('absent');
  await keys(p,'!');
  await p.evaluate('document.querySelector(".mode[data-go=q]").focus()');
  await keys(p,'>>');
  await expect('Moitié droite');
  assert(await p.evaluate('document.activeElement.matches(".mode:focus-visible")'));
  await asleep();
  assert.equal(await p.evaluate('seen.length'),6);
  const enter={key:'Enter',code:'Enter',windowsVirtualKeyCode:13};
  await p.send('Input.dispatchKeyEvent',{...enter,type:'keyDown',text:'\r'});
  await p.send('Input.dispatchKeyEvent',{...enter,type:'keyUp'});
  await until(p,detail+'.includes("Normale")');
  await keys(p,'z');
  await until(p,'seen.length===8');
  await asleep();
  await keys(p,'aq5');
  await until(p,detail+'.includes("N° 5 ")');
  await keys(p,' ');
  await until(p,detail+'.includes("Agrandie")');
  await keys(p,'z');
  await until(p,detail+'.includes("Réduite")');
  console.log('OK · réduite, page 2, aide, aperçu, premier clic, clavier, focus, Espace, Z, répétition et écran absent');
}
