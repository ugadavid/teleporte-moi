import assert from 'node:assert/strict';
import { keys, pointer, reset } from './actions.mjs';
import { sceneCheck } from './scenarios.mjs';

const destination = p => p.evaluate('document.querySelector(".monitor[aria-pressed=true]").dataset.go');
const noUndo = p => p.evaluate('document.querySelector(".undo").disabled');

async function prepare(page, preview = true) {
  await reset(page);
  await pointer(page, null);
  if (!preview) return;
  await keys(page, '>'.repeat(await page.evaluate('!!document.querySelector("#look")') ? 19 : 15));
  assert.equal(await page.evaluate('document.activeElement.dataset.go'), 'f');
  assert.equal(await page.evaluate('document.querySelector(".status").textContent'), 'Aperçu · Écran 2 · Normale');
  await sceneCheck(page)('folder', { folder:[2,8,8,66,78] });
  assert.equal(await noUndo(page), true);
}

// Observateur de test uniquement. La géométrie reste mesurable même si le dessin
// ne participe plus au ciblage du pointeur.
function observe(point) {
  const button = document.querySelector('.monitor[data-go="3"]');
  const chrome = button.querySelector('.win.web');
  const rect = chrome.getBoundingClientRect();
  const free = button.querySelector('.work').getBoundingClientRect();
  const bounds = {
    chrome:rect, tm001:button.getBoundingClientRect(), libre:free,
    trame:document.querySelector('.win.story').getBoundingClientRect()
  }[point];
  const x = bounds.x + bounds.width * (point === 'libre' ? .25 : .5);
  const y = bounds.y + bounds.height / 2;
  const target = document.elementFromPoint(x,y);
  const trace = window.clickTrace = { target:target.className, clicks:0 };
  document.addEventListener('pointerdown', e => {
    trace.down = e.target === target && e.isTrusted;
  }, true);
  document.addEventListener('focusout', () => {
    trace.redrawn = !chrome.isConnected;
    trace.detached = !target.isConnected;
  });
  document.addEventListener('pointerup', e => { trace.up = e.isTrusted; }, true);
  document.addEventListener('click', e => {
    if (e.target.closest('.monitor')) trace.clicks++;
  }, true);
  return { x, y, monitor:target.closest('.monitor')?.dataset.go,
    inside:x > rect.left + 5 && x < rect.right - 5 && y > rect.top + 5 && y < rect.bottom - 5 };
}

async function gesture(page, point, { cancel = false, before = '2' } = {}) {
  const { x, y, monitor, inside } = await page.evaluate('(' + observe + ')(' + JSON.stringify(point) + ')');
  assert.equal(monitor, point === 'trame' ? '1' : '3');
  if (point === 'chrome') assert.ok(inside);
  if (point === 'libre') assert.ok(!inside);
  const mouse = args => page.send('Input.dispatchMouseEvent', args);
  await mouse({ type:'mouseMoved', x, y });
  assert.equal(await destination(page), before);
  await mouse({ type:'mousePressed', x, y, button:'left', buttons:1, clickCount:1 });
  assert.equal(await destination(page), before, 'La sélection doit attendre le relâchement');
  assert.equal(await noUndo(page), true);
  const end = cancel ? { x:2, y:2 } : { x, y };
  if (cancel) await mouse({ type:'mouseMoved', ...end, button:'left', buttons:1 });
  await mouse({ type:'mouseReleased', ...end, button:'left', clickCount:1 });
  await pointer(page, null);
  const trace = await page.evaluate('window.clickTrace');
  assert.ok(trace.down && trace.up);
  return trace;
}

async function pending(page, screen) {
  assert.equal(await destination(page), String(screen));
  assert.equal(await page.evaluate('document.querySelector(".status").textContent'),
    'Écran ' + screen + ' · Choisis un placement');
  await sceneCheck(page)('folder', { pending:[screen,0,0,50,100] });
  assert.equal(await noUndo(page), true);
}

export async function firstClick(page, preview) {
  await prepare(page, preview);
  const trace = await gesture(page, 'chrome');
  assert.equal(trace.clicks, 1);
  await pending(page, 3);
}

export async function probeClicks(edge, app) {
  const results = [];
  for (const point of ['tm001','chrome']) {
    for (const page of [edge, app]) {
      await prepare(page);
      const trace = await gesture(page, point);
      const first = await destination(page);
      if (page === app && first === '3') await pending(page, 3);
      await gesture(page, point, { before:first });
      const result = [first, await destination(page)];
      console.log(point, page === app ? 'WebView2' : 'Edge', result, trace);
      if (page === app) results.push({ point, result, trace });
    }
  }
  // Le témoin peut évoluer avec Edge. Le contrat porte sur l’application.
  for (const { point, result, trace } of results) {
    assert.deepEqual(result, ['3','3'], point);
    assert.equal(trace.clicks, 1);
    assert.equal(trace.detached, false);
  }

  await firstClick(app, true);
  await keys(app, 'd');
  await sceneCheck(app)('folder', { folder:[3,50,0,50,100] });
  assert.equal(await noUndo(app), false);
  await keys(app, 'z');
  await sceneCheck(app)('folder');
  assert.equal(await noUndo(app), true);
  await firstClick(app, false);
  for (const [point, screen] of [['libre',3], ['trame',1]]) {
    await prepare(app);
    assert.equal((await gesture(app, point)).clicks, 1);
    await pending(app, screen);
  }
  await prepare(app);
  assert.equal((await gesture(app, 'chrome', { cancel:true })).clicks, 0);
  assert.equal(await destination(app), '2');
  await sceneCheck(app)('folder');
  assert.equal(await noUndo(app), true);

  await prepare(app, false);
  await keys(app, '>'.repeat(await app.evaluate('!!document.querySelector("#look")') ? 12 : 8));
  assert.equal(await app.evaluate('document.activeElement.dataset.go'), '3');
  const enter = { key:'Enter', code:'Enter', windowsVirtualKeyCode:13 };
  await app.send('Input.dispatchKeyEvent', { ...enter, type:'keyDown', text:'\r' });
  await app.send('Input.dispatchKeyEvent', { ...enter, type:'keyUp' });
  await pending(app, 3);
  console.log('OK · Premier clic, D/Z, clic direct, zone libre, TRAME, geste abandonné, Tab + Entrée');
}
