import assert from 'node:assert/strict';
import { setTimeout as pause } from 'node:timers/promises';

export async function reset(page) {
  // La navigation recrée le document, y compris les variables privées de la V2.
  await page.evaluate('window.beforeReload = true');
  await page.send('Page.reload', { ignoreCache: true });
  for (let i = 0; i < 100; ++i) {
    await pause(30);
    const mounted = await page.evaluate('!window.beforeReload && document.readyState==="complete" && '+
      '!!document.querySelector(".choices") && (!document.querySelector("#look") || document.querySelector("#tm-deux").hasAttribute("data-ready"))').catch(() => false);
    if (mounted) {
      // Page.reload remplace le contrôleur de saisie CDP. Attendre la nouvelle surface.
      if (await page.evaluate('!!document.querySelector("#look")'))
        await page.evaluate('new Promise(resolve=>requestAnimationFrame(()=>requestAnimationFrame(()=>resolve(true))))');
      return;
    }
  }
  throw Error('Accueil absent après rechargement');
}

const numbers = ' &é"\'(-è_ç';
const special = {
  ' ': [' ', 'Space', 32], '!': ['Escape', 'Escape', 27],
  '+': ['Enter', 'Enter', 13], '>': ['Tab', 'Tab', 9]
};
export async function keys(page, sequence) {
  for (const k of sequence) {
    const [key, code, windowsVirtualKeyCode] = special[k] ?? (/[1-9]/.test(k)
      ? [numbers[k], 'Digit' + k, k.charCodeAt(0)]
      : [k, 'Key' + ({ z:'W', w:'Z', q:'A', a:'Q' }[k] ?? k.toUpperCase()), k.toUpperCase().charCodeAt(0)]);
    const args = { key, code, windowsVirtualKeyCode, modifiers: 0 };
    await page.send('Input.dispatchKeyEvent', { ...args, type:'rawKeyDown' });
    await page.send('Input.dispatchKeyEvent', { ...args, type:'keyUp' });
  }
}

export async function pointer(page, go, click = false) {
  const pos = go ? await page.evaluate('(() => {const b=document.querySelector(' +
    JSON.stringify('[data-go="' + go + '"]') + '); b.scrollIntoView({block:"nearest"});' +
    'const r=b.getBoundingClientRect();return {x:r.x+r.width/2,y:r.y+r.height/2}})()') : { x: 2, y: 2 };
  await page.send('Input.dispatchMouseEvent', { ...pos, type:'mouseMoved' });
  if (click) {
    for (const type of ['mousePressed', 'mouseReleased']) {
      await page.send('Input.dispatchMouseEvent', { ...pos, type, button:'left', clickCount:1 });
    }
    await pointer(page, null);
  }
}

export async function checkNoCode(page) {
  await reset(page);
  await page.send('Input.dispatchKeyEvent', { type:'rawKeyDown', key:'"', code:'', modifiers:0 });
  await page.send('Input.dispatchKeyEvent', { type:'keyUp', key:'"', code:'', modifiers:0 });
  assert.equal(await page.evaluate('document.querySelector(".monitor[aria-pressed=true]").dataset.go'), '2');
}
