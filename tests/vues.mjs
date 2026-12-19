import assert from 'node:assert/strict';
import { mkdir, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { execFileSync } from 'node:child_process';
import { setTimeout as pause } from 'node:timers/promises';
import { checkNoCode, reset, keys, pointer } from './actions.mjs';

const views = {
  accueil:'', destination:'3', quarts:'3w', tiers:'t', fenetres:'a',
  echange:'x', ordre:'e', favoris:'v', saisie:'y', focus:'>'.repeat(14)
};

function metrics() {
  const panel = document.querySelector('#tm-deux');
  const box = panel.getBoundingClientRect();
  const buttons = [...panel.querySelectorAll('button')];
  return {
    width: document.documentElement.clientWidth, height: Math.ceil(box.height),
    scale: devicePixelRatio, font: getComputedStyle(panel).fontSize,
    dark: matchMedia('(prefers-color-scheme: dark)').matches,
    active: document.activeElement.id || document.activeElement.dataset.go || document.activeElement.tagName,
    status: panel.querySelector('.status').textContent,
    icons: [...panel.querySelectorAll('svg[data-lucide]')].map(i => i.dataset.lucide),
    missing: panel.querySelectorAll('i[data-lucide],svg:empty').length,
    overflow: buttons.filter(b => b.scrollWidth > b.clientWidth + 1 ||
      b.getBoundingClientRect().right > box.right || b.getBoundingClientRect().left < box.left)
      .map(b => b.dataset.go),
    scrollX: document.documentElement.scrollWidth > document.documentElement.clientWidth,
    layout: buttons.map(b => {
      const r = b.getBoundingClientRect();
      return [b.dataset.go, r.x, r.y, r.width, r.height];
    })
  };
}

async function probe(page) {
  await page.send('Emulation.setFocusEmulationEnabled', { enabled:true });
  await checkNoCode(page);
  await keys(page, '3');
  assert.equal(await page.evaluate('document.querySelector(".monitor[aria-pressed=true]").dataset.go'), '3');
  await reset(page);
  // Quitter l’aperçu « Normal » par un clic au centre de la miniature Chrome.
  await keys(page, '>'.repeat(15));
  assert.equal(await page.evaluate('document.activeElement.dataset.go'), 'f');
  const dest = () => page.evaluate('document.querySelector(".monitor[aria-pressed=true]").dataset.go');
  await pointer(page, '3', true);
  const first = await dest();
  await pointer(page, '3', true);
  return [first, await dest()];
}

export async function compare(edge, app, out) {
  const pages = [edge, app];
  const both = fn => Promise.all(pages.map(fn));
  const dir = join(out, 'vues');
  await mkdir(dir, { recursive:true });
  const ids = [], icons = new Set();
  async function capture(id, width, height) {
    await both(async (p, index) => {
      const { data } = await p.send('Page.captureScreenshot', {
        format:'png', captureBeyondViewport:true, fromSurface:true,
        clip:{ x:0, y:0, width, height, scale:1 }
      });
      await writeFile(join(dir, id + (index ? '-wpf.png' : '-edge.png')), Buffer.from(data, 'base64'));
    });
    ids.push(id);
  }
  // Première paire sans émulation côté atelier. Aligner le témoin sur sa surface réelle.
  await both(reset);
  const [width, height] = await app.evaluate('[innerWidth,innerHeight]');
  await edge.send('Emulation.setDeviceMetricsOverride', { width, height, deviceScaleFactor:0, mobile:false });
  await both(p => pointer(p, null));
  await pause(200);
  const [witness, native] = await both(p => p.evaluate('(' + metrics.toString() + ')()'));
  assert.deepEqual(native, witness);
  for (const p of pages) {
    const { cssVisualViewport } = await p.send('Page.getLayoutMetrics');
    assert.equal(cssVisualViewport.scale, 1);
    assert.equal(cssVisualViewport.zoom, 1);
    assert.equal(await p.evaluate('performance.getEntriesByType("resource").length'), 0);
  }
  console.log('Accueil natif', width, height, '· document', native.height, '· zoom 100 %');
  await capture('natif-accueil', width, native.height);
  const probes = await both(probe);
  console.log('Destination après clics 1 et 2 en quittant un aperçu (Edge, WebView2)', probes);
  assert.deepEqual(probes[0], probes[1]);
  for (const [width, height] of [[688, 850], [390, 1050]]) {
    await both(p => p.send('Emulation.setDeviceMetricsOverride',
      { width, height, deviceScaleFactor:0, mobile:false }));
    for (const [theme, value] of [['clair','light'], ['sombre','dark']]) {
      await both(p => p.send('Emulation.setEmulatedMedia',
        { features:[{ name:'prefers-color-scheme', value }] }));
      for (const [view, sequence] of Object.entries(views)) {
        const id = [width, theme, view].join('-');
        await both(async p => {
          await reset(p);
          await pointer(p, null);
          await keys(p, sequence);
          if (view === 'saisie') {
            await p.send('Input.insertText', { text:'Écriture en duo 3' });
            await p.evaluate('document.querySelector("#tm-nom").select()');
          }
        });
        await pause(180); // transition de 120 ms dans la V2
        const [ref, actual] = await both(p => p.evaluate('(' + metrics.toString() + ')()'));
        assert.deepEqual(actual, ref, id);
        assert.equal(actual.width, width);
        assert.equal(actual.dark, value === 'dark');
        assert.equal(actual.font, '14px');
        assert.equal(actual.missing, 0);
        assert.equal(actual.scrollX, false);
        assert.ok(actual.height <= height, id);
        if (view === 'saisie') assert.equal(actual.active, 'tm-nom');
        if (view === 'focus') assert.equal(actual.active, 'd');
        if (actual.overflow.length) console.log(id, 'débordement commun', actual.overflow);
        for (const icon of actual.icons) icons.add(icon);
        await capture(id, width, actual.height);
      }
      console.log(width, theme, '· 10 vues comparées');
    }
  }
  console.log(icons.size, 'icônes Lucide');
  assert.equal(icons.size, 19);
  await both(async p => {
    await p.send('Emulation.clearDeviceMetricsOverride');
    await p.send('Emulation.setEmulatedMedia', { features:[] });
    await p.send('Emulation.setFocusEmulationEnabled', { enabled:false });
    await reset(p);
  });
  execFileSync('python', ['-X', 'utf8', fileURLToPath(new URL('pixels.py', import.meta.url)), ...ids], { stdio:'inherit' });
}
