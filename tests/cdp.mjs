// Client minimal pour les deux documents locaux de la recette (Node 24).
import { readFile } from 'node:fs/promises';
import { join } from 'node:path';
import { setTimeout as pause } from 'node:timers/promises';
import { once } from 'node:events';

export async function connect(profile, url) {
  const end = Date.now() + 20000;
  while (Date.now() < end) {
    await pause(150);
    const port = await readFile(join(profile, 'DevToolsActivePort'), 'utf8')
      .then(s => Number(s.split('\n')[0])).catch(() => 0);
    if (!port) continue;
    const pages = await fetch('http://127.0.0.1:' + port + '/json/list')
      .then(res => res.json()).catch(() => []);
    const target = pages.find(p => p.type === 'page' && p.url === url);
    if (!target) continue;
    const ws = new WebSocket(target.webSocketDebuggerUrl);
    await once(ws, 'open');
    let seq = 0;
    const pending = new Map();
    ws.onmessage = ({ data }) => {
      const { id, result, error } = JSON.parse(data);
      const request = pending.get(id);
      if (!request) return;
      clearTimeout(request.timer);
      pending.delete(id);
      if (error) request.reject(Error(error.message));
      else request.resolve(result);
    };
    function send(method, params = {}) {
      return new Promise((resolve, reject) => {
        const id = ++seq;
        const timer = setTimeout(() => reject(Error('Délai dépassé ' + method)), 10000);
        pending.set(id, { resolve, reject, timer });
        ws.send(JSON.stringify({ id, method, params }));
      });
    }
    async function evaluate(expression) {
      const res = await send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
      if (res.exceptionDetails) throw Error(res.exceptionDetails.exception?.description ?? expression);
      return res.result.value;
    }
    while (Date.now() < end) {
      if (await evaluate('document.readyState === "complete" && !!document.querySelector(".choices")')) {
        return { send, evaluate, close: () => ws.close() };
      }
      await pause(50);
    }
    ws.close();
  }
  throw Error('Document V2 introuvable dans le profil de test ' + profile);
}
