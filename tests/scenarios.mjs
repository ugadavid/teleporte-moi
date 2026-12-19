import assert from 'node:assert/strict';
import { setTimeout as pause } from 'node:timers/promises';
import { reset, keys, pointer } from './actions.mjs';

const left = [0,0,50,100], right = [50,0,50,100], full = [0,0,100,100];
const normal = [10,8,72,84], third = 100/3;
const expected = {
  b: { q:left, s:full, d:right, f:[8,8,66,78], c:[25,0,50,100] },
  w: { q:[0,0,50,50], s:[50,0,50,50], d:[0,50,50,50], f:[50,50,50,50] },
  t: { q:[0,0,third,100], s:[third,0,third,100], d:[2*third,0,third,100],
       f:[0,0,2*third,100], g:[third,0,2*third,100] }
};

// Mesurer les miniatures rendues par rapport à leur zone de travail, hors barre du bas.
function scene() {
  const result = {};
  for (const win of document.querySelectorAll('.work .win')) {
    const work = win.parentElement, a = work.getBoundingClientRect(), b = win.getBoundingClientRect();
    const id = win.classList[1];
    if (id in result) throw Error('Miniature en double ' + id);
    result[id] = [+work.dataset.m, (b.x-a.x)*100/a.width, (b.y-a.y)*100/a.height,
      b.width*100/a.width, b.height*100/a.height];
    if (win.classList.contains('chosen')) result.active = id;
  }
  return result;
}

export function sceneCheck(page) {
  const start = { folder:[2,...left], story:[1,...normal], web:[3,...right] };
  return async function check(active, changes = {}) {
    const actual = await page.evaluate('(' + scene.toString() + ')()');
    const target = { ...start, ...changes };
    assert.equal(actual.active, active);
    delete actual.active;
    assert.deepEqual(Object.keys(actual).sort(), Object.keys(target).sort());
    for (const [id, rect] of Object.entries(target)) {
      assert.equal(actual[id][0], rect[0]);
      rect.slice(1).forEach((v, i) => assert.ok(Math.abs(actual[id][i+1]-v) < 0.05,
        id + ' mesuré ' + actual[id] + ' attendu ' + rect));
    }
  };
}

export async function scenarios(page) {
  const floating = await page.evaluate('!!document.querySelector("#look")');
  const check = sceneCheck(page);
  const read = page.evaluate;
  const type = seq => keys(page, seq);
  const click = id => pointer(page, id, true);
  const disabled = id => read('document.querySelector("[data-go=' + id + ']").disabled');
  const names = () => read('[...document.querySelectorAll(".favrow strong")].map(b=>b.textContent)');
  const initialNames = ['Lecture au centre', 'Rédaction en duo'];

  await check('folder');
  assert.equal(await disabled('z'), true);
  assert.equal(await read('document.querySelector(".rescue").textContent'), '1');
  assert.ok(await read('document.querySelector(".palette").getBoundingClientRect().bottom <= innerHeight'));
  await type('3');
  await check('folder', { pending:[3,...left] });
  assert.equal(await disabled('z'), true);
  await pause(1600);
  await type('d');
  await check('folder', { folder:[3,...right] });
  await pause(1100);
  await type('z');
  await check('folder');
  console.log('OK · Accueil, Digit3 sans Maj, pauses, D, Z');

  let count = 0;
  for (const m of [1,2,3]) {
    for (const [group, modes] of Object.entries(expected)) {
      for (const [key, rect] of Object.entries(modes)) {
        await reset(page);
        await type(m + group + key);
        try { await check('folder', { folder:[m,...rect] }); }
        catch(error) {
          console.log('Échec',m,group,key,await read('[document.activeElement.tagName,document.activeElement.dataset.go,document.querySelector(".status").textContent,document.hasFocus(),document.readyState]'));
          throw error;
        }
        assert.equal(await read('document.querySelector(".mode[aria-pressed=true]").dataset.go'), key);
        count++;
      }
    }
  }
  assert.equal(count, 42);
  await reset(page);
  await type('wfb2c');
  await check('folder', { folder:[2,25,25,50,50] });
  console.log('OK · 42/42 placements et centrage après un quart');

  await reset(page);
  await type('3 ');
  await check('folder', { folder:[3,...left] });
  await type('1!');
  await check('folder', { folder:[3,...left] });
  await type('z');
  await check('folder');
  assert.equal(await disabled('z'), true);

  await reset(page);
  await type('a2');
  await check('story');
  await type('x1');
  await check('story', { folder:[1,...normal], story:[2,...left] });
  await type('z');
  await check('story');
  await reset(page);
  await type('1r');
  await check('note', { note:[1,24,16,52,68] });
  assert.equal(await disabled('r'), true);
  assert.equal(await read('document.querySelector(".rescue").textContent'), '0');
  await type('z');
  await check('folder');
  assert.equal(await disabled('r'), false);
  assert.equal(await read('document.querySelector(".rescue").textContent'), '1');
  await type('a4');
  assert.equal(await read('document.querySelector("#tdetail").textContent'), 'Bloc-notes · Hors écran');
  assert.equal(await disabled('x'), true);
  assert.equal(await disabled('add'), true);
  console.log('OK · Espace, abandon, échange, récupération et annulations');

  for (const [i, order] of ['123','132','213','231','312','321'].entries()) {
    await reset(page);
    await type('e' + (i+1));
    assert.equal(await read('[...document.querySelectorAll(".monitor")].map(b=>b.dataset.go).join("")'), order);
    await check('folder');
    for (const m of order) {
      await type(m + 'd');
      await check('folder', { folder:[+m,...right] });
      await type('z');
      await check('folder');
    }
  }
  console.log('OK · 6/6 ordres et 18/18 choix après permutation');

  await reset(page);
  await type('v');
  assert.deepEqual(await names(), initialNames);
  await type('2');
  await check('story', { folder:[2,...expected.t.d], story:[2,...expected.t.f], web:[3,...full] });
  await type('z');
  await check('folder');
  await type('v1');
  await check('folder', { folder:[2,...expected.t.s] });
  await type('z');
  await check('folder');

  for (const desk of [false,true]) {
    await reset(page);
    await type('3dy');
    const name = desk ? 'Bureau été 3' : 'Écran Q z 42';
    assert.equal(await read('document.activeElement.id'), 'tm-nom');
    await page.send('Input.insertText', { text:name });
    if (desk) await click('desk');
    assert.equal(await read('document.querySelector("#tm-nom").value'), name);
    await check('folder', { folder:[3,...right] });
    await type('+');
    assert.deepEqual(await names(), [...initialNames,name]);
    await type('!1sa2v3');
    if (desk) await check('folder', { folder:[3,...right] });
    else await check('story', { folder:[1,...full], story:[3,...right] });
    await type('v');
    await click('del2');
    assert.deepEqual(await names(), initialNames);
  }
  await reset(page);
  await type('y!');
  assert.deepEqual(await names(), initialNames);
  await type('!');
  await check('folder');
  await type('y');
  await page.send('Input.insertText', { text:'   ' });
  await type('+');
  assert.equal(await read('document.querySelector(".status").textContent'), 'Donne un nom au favori');
  await type('!!');
  await click('add');
  await click('submit');
  assert.equal((await names()).length, 3);
  if (floating) await page.send('Emulation.setDeviceMetricsOverride',{width:640,height:475,deviceScaleFactor:1,mobile:false});
  const scroller = floating ? 'document.querySelector(".scroll")' : 'document.documentElement';
  assert.ok(await read(scroller+'.scrollHeight > '+scroller+'.clientHeight'));
  await page.send('Input.dispatchMouseEvent', { type:'mouseWheel', x:200, y:320, deltaY:800, deltaX:0 });
  await pause(350);
  assert.ok(await read(scroller+'.scrollTop > 0 && document.querySelector(".bar").getBoundingClientRect().bottom <= innerHeight'));
  await page.send('Input.dispatchMouseEvent', { type:'mouseWheel', x:200, y:320, deltaY:-800, deltaX:0 });
  await pause(350);
  assert.equal(await read(scroller+'.scrollTop'), 0);
  if (floating) await page.send('Emulation.setDeviceMetricsOverride',{width:640,height:660,deviceScaleFactor:1,mobile:false});
  console.log('OK · Deux favoris initiaux, création, rappel, suppression, retour');

  await reset(page);
  await pointer(page, 'd');
  await check('folder', { folder:[2,...right] });
  await pointer(page, null);
  await check('folder');
  assert.equal(await disabled('z'), true);
  await type('>');
  assert.equal(await read('document.activeElement.dataset.go'), 'v');
  await type('>'.repeat(floating?17:13));
  assert.equal(await read('document.activeElement.dataset.go'), 'd');
  await check('folder', { folder:[2,...right] });
  await type('>');
  assert.equal(await disabled('z'), true);
  await reset(page);
  await click('3');
  await check('folder', { pending:[3,...left] });
  await click('d');
  await check('folder', { folder:[3,...right] });
  await click('s');
  await check('folder', { folder:[3,...full] });
  await type('z');
  await check('folder', { folder:[3,...right] });
  await type('z');
  await check('folder');
  assert.equal(await disabled('z'), true);
  console.log('OK · Survol, Tab, aperçus, clics et historique');
}
