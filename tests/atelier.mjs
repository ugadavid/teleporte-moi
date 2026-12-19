// Test de la build Release et du témoin. Les profils et ports sont propres à cet essai.
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { createHash } from 'node:crypto';
import { readFile, mkdir, mkdtemp } from 'node:fs/promises';
import { join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { connect } from './cdp.mjs';
import { scenarios } from './scenarios.mjs';
import { compare } from './vues.mjs';
import { probeClicks } from './premier-clic.mjs';

const root = fileURLToPath(new URL('../', import.meta.url));
const reference = process.argv.includes('--reference');
const installed = process.argv.includes('--installe');
assert(!(installed && reference));
const build = installed ? join(process.env.LOCALAPPDATA,'Programs/TeleporteMoi')
  : join(root, reference ? 'artifacts/TM-005/reference' : 'src/TeleporteMoi/bin/Release/net10.0-windows10.0.19041.0');
const refs = join(root, 'maquettes/v2');
const html = 'teleporte-moi-v2-autonome.html';
const original = await readFile(join(refs, 'teleporte-moi-v2.html'));
const witness = await readFile(join(refs, html));
const sha = data => createHash('sha256').update(data).digest('hex');
assert.equal(sha(original), '1fbce37bec0c5b4b340ca4ae034f76132b503a5d84114f372021e30bd8b25b48');
assert.equal(sha(witness), '5434a00d846ac82a71193b4dcb7942c91ef67aafd952779ee0833347aefee9da');
const block = witness.toString().split('<!-- Début du fragment V2 original -->\n')[1]
  .split('<!-- Fin du fragment V2 original -->')[0];
assert.equal(block, original.toString());
assert.deepEqual(await readFile(join(build, html)), witness);
console.log('OK · Empreintes, fragment et copie de sortie');

const out = join(root, installed ? 'artifacts/TM-006/simulation' : 'artifacts/TM-005/simulation');
await mkdir(out, { recursive: true });
const dir = await mkdtemp(join(out, 'profils-'));
const edgeProfile = join(dir, 'Edge');
const wvProfile = join(dir, 'WebView2');
const edgeUrl = pathToFileURL(join(refs, html)).href;
const appUrl = reference ? pathToFileURL(join(build, html)).href : 'https://atelier.invalid/';
const edgeExe = process.env.EDGE_EXE ??
  join(process.env['ProgramFiles(x86)'], 'Microsoft/Edge/Application/msedge.exe');
const debug = '--remote-debugging-port=0';
const edgeProcess = spawn(edgeExe, [
  '--user-data-dir=' + edgeProfile, debug, '--no-first-run', '--no-default-browser-check',
  '--disable-background-networking', '--window-position=0,0', '--window-size=608,820', '--app=' + edgeUrl
], { stdio: 'ignore' });
let edge, app, child;
try {
  edge = await connect(edgeProfile, edgeUrl);
  child = spawn(join(build, 'TeleporteMoi.exe'), ['--simulation'], {
    cwd: dir, stdio: 'ignore',
    env: { ...process.env, WEBVIEW2_USER_DATA_FOLDER: wvProfile, WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS: debug }
  });
  app = await connect(join(wvProfile, 'EBWebView'), appUrl);
  for (const page of [edge, app]) {
    const { product } = await page.send('Browser.getVersion');
    console.log(product, await page.evaluate('[innerWidth,innerHeight,devicePixelRatio,document.hasFocus()]'));
  }
  if (reference) {
    await scenarios(app);
    await compare(edge,app,out);
  } else {
    for (const page of [edge,app]) {
      await page.send('Emulation.setFocusEmulationEnabled',{enabled:true});
      await page.send('Emulation.setDeviceMetricsOverride',{width:640,height:660,deviceScaleFactor:1,mobile:false});
    }
    await scenarios(app);
    await probeClicks(edge,app);
  }
  if (process.argv.includes('--pause')) {
    console.log('Entrée pour terminer la recette.');
    await new Promise(resolve => process.stdin.once('data', resolve));
    process.stdin.pause();
  }
} finally {
  app?.close();
  if (child?.exitCode === null) child.kill();
  if (edge) {
    await edge.send('Browser.close').catch(() => {});
    edge.close();
  } else if (edgeProcess.exitCode === null) edgeProcess.kill();
}
