// Deux processus --simulation successifs sur le même témoin, jamais sur le bureau réel.
// Exécuter --avant puis --apres sur un profil de recette Système à 0 %.
import assert from 'node:assert/strict';
import {spawn} from 'node:child_process';
import {mkdtemp, mkdir, writeFile, readFile} from 'node:fs/promises';
import {tmpdir} from 'node:os';
import {join} from 'node:path';
import {createInterface} from 'node:readline';
import {setTimeout as pause} from 'node:timers/promises';
import {fileURLToPath} from 'node:url';
import {connect} from './cdp.mjs';
import {keys,pointer} from './actions.mjs';

const root=fileURLToPath(new URL('../',import.meta.url));
const dir=join(root,'artifacts/TM-007');
await mkdir(dir,{recursive:true});
const before=process.argv.includes('--avant');
assert(before!==process.argv.includes('--apres'));
const settings=join(process.env.LOCALAPPDATA,'TeleporteMoi',before?'':'Simulation','apparence.json');
try {
  assert.deepEqual(JSON.parse(await readFile(settings,'utf8')),{theme:'auto',amount:0});
} catch(e) { if(e.code!=='ENOENT')throw e }
const bg=spawn('python',['-X','utf8',join(root,'tests/fond.py'),'--livraison',
  ...(process.argv.includes('--pointeur')?['--pointeur']:[])],{stdio:['pipe','pipe','inherit']});
const lines=createInterface({input:bg.stdout})[Symbol.asyncIterator]();
const ack=async()=>{
  const line=(await lines.next()).value;
  if (!line || line.startsWith('refus')) throw Error(line || 'Témoin absent');
  console.log(line);
};
async function capture(version,exe){

  const user=await mkdtemp(join(dir,'profil-'));
  const child=spawn(exe,['--simulation','--raccourci','Alt+Q'],{cwd:tmpdir(),stdio:'ignore',env:{
    ...process.env, WEBVIEW2_USER_DATA_FOLDER:user, WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS:'--remote-debugging-port=0'
  }});
  let p;
  try {
    p=await connect(join(user,'EBWebView'),'https://atelier.invalid/');
    const get=p.evaluate;
    const article=()=>get('document.querySelector("#lecture").innerText');
    const press=async(key,vk,code=key)=>{
      for(const type of ['rawKeyDown','keyUp'])await p.send('Input.dispatchKeyEvent',{type,key,code,windowsVirtualKeyCode:vk});
    };
    const f1=()=>press('F1',112);
    const photo=async id=>{
      await pause(500);
      bg.stdin.write('photo '+child.pid+' '+version+'-'+id+'\n');
      await ack();
    };
    for(let i=0;i<60&&!await get('document.querySelector("#tm-deux").hasAttribute("data-ready")');i++)await pause(50);
    assert(await get('document.querySelector(".version").textContent.includes("Simulation")'));
    if(process.argv.includes('--cadre')) await pause(25000);
    for(let i=0;i<120&&!await get('document.hasFocus()');i++)await pause(150);
    assert.equal(await get('document.querySelector("#minimize").getAttribute("aria-label")'),before?'Réduire':'Masquer le panneau');
    await pointer(p,null);
    for(const [mode,theme] of [['light','clair'],['dark','sombre']]){
      await p.send('Emulation.setEmulatedMedia',{features:[{name:'prefers-color-scheme',value:mode}]});
      await get('document.activeElement.blur()');
      const body=await get('document.querySelector(".palette").innerText');
      await press('-',189,'Minus');
      await press('-',109,'NumpadSubtract');
      assert.equal(await get('document.querySelector(".palette").innerText'),body);
      await photo('panneau-'+theme);
      if(!before) {
        await press('F3',114);
        await photo('f3-'+theme);
        await keys(p,'!');
        await get('document.activeElement.blur()');
      }
      await f1();
      await keys(p,'1');
      assert.equal(await get('document.querySelector("#lecture p").textContent')===
        'Pilotez vos fenêtres d’une seule main, sans quitter le clavier.',true);
      await photo('presentation-'+theme);
      await keys(p,'2');
      assert((await article()).includes('Alt + Q'));
      assert.equal(await get('[...document.querySelectorAll("#lecture kbd")].some(b=>b.textContent==="−")'),false);
      if(!before){
        const text=await article();
        assert(text.includes('Les boutons − et × masquent le panneau.'));
        assert(text.includes('Alt + Q masque le panneau actif'));
      }
      await keys(p,'ssssssssssssssssssss');
      assert(await get('document.querySelector("#lecture").scrollTop>0'));
      await photo('raccourcis-'+theme);
      await keys(p,'3');
      const text=await article();
      assert(text.includes('Simulation locale') && text.includes(before?'alpha-0.1.6':'alpha-0.1.6.1'));
      if (!before) assert(text.includes('Personnelle'));
      if(theme==='sombre')await photo('version');
      await keys(p,'4');
      assert((await article()).includes('WebView2'));
      await keys(p,'!');
    }
    await p.send('Emulation.setDeviceMetricsOverride',{width:390,height:540,deviceScaleFactor:1,mobile:false});
    await f1();
    await keys(p,'2'+'s'.repeat(26));
    await pause(300);
    assert(await get('[...document.querySelectorAll(".palette,#lecture,.scroll")].every(e=>e.scrollWidth<=e.clientWidth+1)'));
    assert(await get('document.querySelector("#quit").getBoundingClientRect().bottom<=innerHeight'));
    const clip=await get('(()=>{const b=document.querySelector(".palette").getBoundingClientRect();return {x:b.x,y:b.y,width:b.width,height:Math.ceil(b.height),scale:1}})()');
    const {data}=await p.send('Page.captureScreenshot',{format:'png',clip});
    await writeFile(join(dir,version+'-etroit.png'),Buffer.from(data,'base64'));
    await p.send('Emulation.clearDeviceMetricsOverride');
    await keys(p,'!');
    await get('document.querySelector("#quit").click()');
    await pause(500);
    if(before) {
      for(let i=0;i<60&&child.exitCode===null;i++)await pause(50);
      assert.equal(child.exitCode,0);
    } else assert.equal(child.exitCode,null);
  } finally {
    p?.close();
    if(child.exitCode===null)child.kill();
  }
}
try {
  await ack();
  await capture(before?'tm006':'alpha',join(process.env.LOCALAPPDATA,'Programs/TeleporteMoi/TeleporteMoi.exe'));
} finally { bg.stdin.end('fin\n'); }
