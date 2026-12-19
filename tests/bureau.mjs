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
const build = join(root, 'tests/Bureau.Tests/bin/Release/net10.0-windows');
const out = join(root, 'artifacts/TM-004/bureau');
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
    b.scrollWidth > b.clientWidth+1 || buttons.slice(i+1).some(c => intersects(b,c))).map(b => b.dataset.go);
}
async function check(p, id) {
  assert.deepEqual(await p.evaluate('('+controls+')()'), [],id);
  assert(await p.evaluate('document.documentElement.scrollWidth <= innerWidth && !document.querySelector("i[data-lucide],img")'));
  assert(await p.evaluate('document.querySelector(".version").offsetWidth>0'));
}
async function capture(p, id, width) {
  await p.evaluate('window.scrollTo(0,0)');
  await pause(180);
  await check(p,id);
  assert(await p.evaluate(name + '==="Orion" && ' + detail + '.includes("N° 2")'));
  const height = await p.evaluate('Math.ceil(document.querySelector("#tm-deux").getBoundingClientRect().height)');
  const { data } = await p.send('Page.captureScreenshot',{format:'png',captureBeyondViewport:true,
    fromSurface:true,clip:{x:0,y:0,width,height,scale:1}});
  await writeFile(join(out,id+'.png'),Buffer.from(data,'base64'));
}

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
    for (const width of [688,390,320]) {
      await p.send('Emulation.setDeviceMetricsOverride',{width,height:1550,deviceScaleFactor:1,mobile:false});
      for (const mode of ['clair','sombre']) {
        await p.send('Emulation.setEmulatedMedia',{features:[{name:'prefers-color-scheme',value:mode==='clair'?'light':'dark'}]});
        max = Math.max(max,await geometry(p,n));
        await check(p, mode+width);
        if (n === 3 && width !== 320) await capture(p,'carte-'+mode+'-'+width,width);
        if (n === 1 && width === 688 && mode === 'clair') await capture(p,'ecran-seul',width);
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
    console.log('OK ·',n,'écran(s), carte et liste, clair/sombre 688/390/320, écart maximal CSS',max.toFixed(4));
    if (n !== 3) continue;
    await p.send('Emulation.setDeviceMetricsOverride',{width:688,height:950,deviceScaleFactor:1,mobile:false});
    const before = await p.evaluate('Array.from(document.querySelectorAll(".win"),b=>b.style.cssText)');
    await keys(p,'3w');
    await pointer(p,'q');
    assert(await p.evaluate('!!document.querySelector(".monitor[data-go=\'3\'] .pending")'));
    await capture(p,'apercu',688);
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
    assert(await p.evaluate('!document.querySelector("img")'));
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
  for (const width of [688,390]) {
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
