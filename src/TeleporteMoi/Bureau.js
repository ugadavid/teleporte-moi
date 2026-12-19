// Suite du fragment V2. Les données Windows n'entrent jamais dans du HTML.
const bridge = window.chrome.webview;
const disabled = 'Indisponible · Placement et annulation uniquement';
const families = [['b','Essentiels','columns-2'],['w','Quarts','grid-2x2'],['t','Tiers','columns-3']];
const writes = ['v','x','r','e','y'];
const pageSize = 9;
let desk = {screens:[], windows:[]}, revision = 0, busy = true, queue = [];
let list = false, page = 0, group = 'b', destination = null;
let context = 0, message = '', refreshing = false, focusKey = null;
const target = () => desk.windows.find(w => w.id === desk.target);
const pages = () => Math.max(1, Math.ceil(desk.windows.length / pageSize));
const say = message => $('.status').textContent = message;
const pressed = (element, value) => element.setAttribute('aria-pressed', String(value));
const previewScreen = () => destination ?? target()?.screen;
const choice = k => groups[group].find(row => row[0] === k);
const currentPage = () => Math.max(0, Math.floor(desk.windows.indexOf(target()) / pageSize));
root.addEventListener('tools', () => { queue = []; focusKey = null; });

$('.bar').insertBefore(document.createRange().createContextualFragment(
    button('f5','Actualiser <kbd>F5</kbd>', 'plain')), btn('esc'));
for (const k of writes) {
    if (btn(k)) {
        btn(k).disabled = true;
        btn(k).title = disabled;
    }
}

function theme(w) {
    if (!w) return ['note','monitor'];
    if (w.app === 'Explorateur') return ['folder','folder-open'];
    if (['Edge','Chrome','Firefox'].includes(w.app)) return ['web','globe'];
    return w.app === 'Bloc-notes' ? ['note','notebook-pen'] : ['story','feather'];
}
function describe(element, w) {
    const [type, symbol] = theme(w);
    const logo = element.querySelector('.app');
    logo.className = 'app ' + type;
    logo.innerHTML = icon(symbol);
    const title = element.querySelector('strong'), detail = element.querySelector('small');
    title.textContent = w ? w.title : 'Choisis une fenêtre avec A';
    const where = w?.screen ? ' · Écran ' + w.screen : '';
    detail.textContent = w ? w.app + ' · N° ' + w.id + where + ' · ' + w.state :
        (desk.windows.length ? 'Aucune cible sélectionnée' : 'Aucune fenêtre disponible');
    element.title = title.textContent + '\n' + detail.textContent;
}

// Une seule échelle pour tout le bureau. Les sous-rectangles sont déjà locaux.
function ratio(box, parent) {
    return css([box.x * 100 / parent.width, box.y * 100 / parent.height,
        box.width * 100 / parent.width, box.height * 100 / parent.height]);
}
function drawMap() {
    const all = desk.screens;
    screens.replaceChildren();
    if (!all.length) return;
    const minX = Math.min(...all.map(s => s.bounds.x)), minY = Math.min(...all.map(s => s.bounds.y));
    const width = Math.max(...all.map(s => s.bounds.x + s.bounds.width)) - minX;
    const height = Math.max(...all.map(s => s.bounds.y + s.bounds.height)) - minY;
    const map = document.createElement('div'), labels = document.createElement('div');
    map.className = 'map';
    map.style.aspectRatio = width + '/' + height;
    map.style.width = 'min(100%,' + (width * 168 / height) + 'px)';
    labels.className = 'labels';
    screens.append(map, labels);
    for (const {number:n, bounds:b, work, primary, scale, orientation} of all) {
        const label = 'Écran ' + n + (primary ? ' · Principal' : '');
        const size = b.width + ' × ' + b.height + (scale ? ' · ' + scale + ' %' : '');
        const info = label + ' · ' + orientation + ' · ' + size + '\nZone de travail ' + work.width + ' × ' + work.height;
        const key = n <= 9 ? keycap(String(n)) : String(n);
        const area = ratio({...b, x:b.x-minX, y:b.y-minY}, {width,height});
        const bits = [], outlines = [];
        for (const w of [...desk.windows].reverse()) {
            const part = w.parts.find(p => p.screen === n);
            if (!part) continue;
            const style = ' data-window="' + w.id + '" style="' + ratio(part.box,b) + '"';
            bits.push('<span class="win ' + theme(w)[0] + '"' + style + '></span>');
            if (w.id === desk.target) outlines.push('<span class="outline"' + style + '></span>');
        }
        const reserve = '<span class="reserve" style="' + ratio(work,b) + '"></span>';
        const content = '<span class="screen" aria-hidden="true"><span class="work">' +
            bits.join('') + reserve + outlines.join('') + '<span class="number">' + n + '</span></span></span>';
        map.insertAdjacentHTML('beforeend', button(n, content, 'monitor', 'tabindex="-1" style="' + area + '"'));
        const caption = '<span class="keyline">' + key + (primary ? 'Principal' : orientation) +
            '</span><span class="dim">' + b.width + ' × ' + b.height +
            (scale ? '<span class="density"><span class="dot"> · </span>' + scale + ' %</span>' : '') + '</span>';
        labels.insertAdjacentHTML('beforeend', button('screen'+n, caption, 'label'));
        for (const b of [map.lastChild, labels.lastChild]) {
            b.title = info;
            b.setAttribute('aria-label', info + ' · Aperçu');
        }
    }
}

function showPreview(key) {
    const n = previewScreen(), item = choice(key);
    const enabled = target() && !list && !desk.controls.reason;
    const active = enabled && (destination !== null || !!item || key === 'space');
    screens.querySelectorAll('.pending').forEach(p => p.remove());
    for (const s of desk.screens) {
        const selected = !!active && s.number === n;
        pressed(btn(s.number), selected);
        pressed(btn('screen'+s.number), selected);
    }
    const count = desk.windows.length;
    const info = count + (count === 1 ? ' fenêtre' : ' fenêtres') + (desk.incomplete ? ' · Relevé incomplet' : '');
    if (list) return say(info + ' · Choisis un numéro ou Échap');
    if (desk.controls.reason) return say(desk.controls.reason);
    if (active) {
        if (!desk.screens.some(s => s.number === n)) return say('Écran ' + n + ' absent · Choisis un écran ou Échap');
        const mode = item ? group + key : 'space';
        for (const part of desk.controls.previews[n+'-'+mode] ?? []) {
            const b = desk.screens[part.screen-1].bounds;
            btn(part.screen).querySelector('.work').insertAdjacentHTML('beforeend',
                '<span class="win pending" style="' + ratio(part.box,b) + '"></span>');
        }
        return say('Aperçu · Écran ' + n + ' · ' + (item ? item[2] : 'Garder la disposition'));
    }
    if (message) return say(message);
    if (target()?.state === 'Réduite') return say('Fenêtre réduite · Espace pour rétablir ou choisis un placement');
    if (!desk.screens.length) return say('Bureau indisponible · F5 pour réessayer');
    say(info + (target() ? ' · Cible en bleu · Choisis un placement' : ' · A pour choisir'));
}

function drawList() {
    const rows = desk.windows.slice(page * pageSize, (page + 1) * pageSize);
    const nav = pages() > 1 ? '<div class="row pager">' +
        button('q',keycap('q')+'Précédente','plain', page === 0 ? 'disabled' : '') +
        '<span class="dim">Page ' + (page + 1) + ' / ' + pages() + '</span>' +
        button('d','Suivante'+keycap('d'),'plain', page + 1 === pages() ? 'disabled' : '') + '</div>' : '';
    pane.innerHTML = nav + '<div class="list">' + rows.map((w,i) => button('item'+(i+1),
        keycap(String(i+1)) + '<span class="app"></span><span class="copy"><strong></strong><small></small></span>',
        'item', 'aria-pressed="' + (w.id === desk.target) + '"')).join('') + '</div>';
    rows.forEach((w,i) => describe(btn('item'+(i+1)), w));
}

function drawChoices() {
    const inactive = target() && !desk.controls.reason ? '' : 'disabled';
    pane.innerHTML = '<div class="tabs" role="group" aria-label="Familles de placements">' +
        families.map(([k,label,ic]) => button(k, icon(ic)+label+keycap(k),'',
            'aria-pressed="' + (group===k) + '" ' + inactive)).join('') + '</div>' +
        '<div class="choices' + (group === 'w' ? ' four' : '') + '">' +
        groups[group].map(([k,label,,rect]) => button(k, mini(rect) +
            '<span class="keyline">' + label + keycap(k) + '</span>', 'mode', inactive)).join('') +
        '</div><div class="actions">' +
        button('space','<kbd>Espace</kbd>Garder la disposition','keep',inactive) +
        button('y',icon('star')+'Mémoriser '+keycap('y'),'','disabled') + '</div>';
    btn('y').title = disabled;
}
function render() {
    describe(btn('a'), target());
    btn('a').setAttribute('aria-expanded', String(list));
    btn('z').disabled = list || !desk.controls.undo;
    drawMap();
    if (list) drawList(); else drawChoices();
    showPreview();
    icons();
}
function resetChoice() {
    list = false;
    destination = null;
    group = 'b';
}
function request(type, fields = {}) {
    busy = true;
    refreshing = type === 'refresh';
    bridge.postMessage({type, revision, context, ...fields});
}

const rowKey = k => /^(item)?[1-9]$/.test(k);
const nextPage = (index,k) => Math.max(0, Math.min(pages()-1, index + (k === 'q' ? -1 : 1)));

// Avant de remplacer la liste, interpréter les gestes en attente sur l'ancien ordre.
// Le premier choix termine ce contexte. Les touches suivantes attendent sa confirmation.
function bindSelection() {
    let open = list, index = page;
    for (const command of queue) {
        const k = command.key;
        if (k === 'esc') open = false;
        else if (k === 'a') {
            open = !open;
            index = currentPage();
        } else if (open && (k === 'q' || k === 'd')) index = nextPage(index,k);
        else if (open && rowKey(k)) {
            if (command.id === undefined)
                command.id = desk.windows[index * pageSize + Number(k.at(-1)) - 1]?.id ?? null;
            break;
        }
    }
}
function execute(mode) {
    if (desk.controls.reason) return say(desk.controls.reason);
    if (!desk.screens.some(s => s.number === previewScreen())) {
        queue = [];
        return showPreview();
    }
    if (mode === 'z' && !desk.controls.undo) return say('Aucun déplacement à annuler');
    focusKey = document.activeElement.matches('.mode:focus-visible,.keep:focus-visible')
        ? document.activeElement.dataset.go : null;
    request('move', {id:desk.target, mode, screen:previewScreen()});
    say(mode === 'z' ? 'Retour en cours…' : 'Vérification du placement…');
}
function activate(k, rowId) {
    if (busy) {
        if (queue.length < 24) queue.push({key:k});
        return;
    }
    if (rowId !== undefined && (!list || rowId === null)) {
        queue = [];
        return say('Ligne absente · Choisis une fenêtre');
    }
    message = '';
    if (k === 'f5') return request('refresh');
    if (writes.includes(k)) return say(disabled);
    if (k === 'esc' || k === 'a') {
        const open = !list && k === 'a';
        resetChoice();
        list = open;
        page = currentPage();
        render();
        if (list) (btn('item1') ?? btn('a')).focus({preventScroll:true});
        else btn('a').focus({preventScroll:true});
        if (list) document.activeElement.scrollIntoView({block:'nearest'}); else $('.scroll').scrollTop = 0;
        return;
    }
    if (list) {
        if (k === 'q' || k === 'd') {
            page = nextPage(page,k);
            drawList();
            icons();
            btn('item1')?.focus({preventScroll:true});
            document.activeElement.scrollIntoView({block:'nearest'});
        } else if (rowKey(k)) {
            const row = rowId ? desk.windows.find(w => w.id === rowId)
                : desk.windows[page * pageSize + Number(k.at(-1)) - 1];
            if (row) request('select', {id:row.id});
            else { queue = []; say('Fenêtre absente · F5 pour actualiser'); }
        }
        return;
    }
    if (!target()) return say('Choisis une fenêtre avec A');
    if (k.startsWith('screen')) k = k.slice(6);
    if (/^[1-9][0-9]*$/.test(k)) destination = Number(k);
    else if (desk.controls.reason) return say(desk.controls.reason);
    else if (k === 'space' || k === 'z') return execute(k);
    else if (Object.hasOwn(groups,k)) {
        group = k;
        drawChoices();
        icons();
        btn(k).focus();
    } else if (choice(k)) return execute(group + k);
    else return;
    showPreview();
}

root.addEventListener('click', e => {
    const b = e.target.closest('button[data-go]');
    if (!b || b.disabled || e.detail > 1 || (busy && b !== btn('a'))) return;
    activate(b.dataset.go);
});
for (const event of ['pointerover','focusin','pointerout','focusout']) {
    pane.addEventListener(event, e => {
        if (busy || list || e.pointerType === 'touch') return;
        const b = e.target.closest('button.mode,button.keep');
        if (!b || b.disabled || b.contains(e.relatedTarget)) return;
        showPreview(event === 'pointerover' || event === 'focusin' ? b.dataset.go : undefined);
    });
}
document.addEventListener('keydown', e => {
    if (e.isComposing || e.defaultPrevented || e.altKey || e.ctrlKey || e.metaKey) return;
    if (e.key === 'Enter' && e.repeat) { e.preventDefault(); return; }
    let k = e.key.toLowerCase();
    if (/^(Digit|Numpad)[1-9]$/.test(e.code)) k = e.code.slice(-1);
    if (k === 'escape') k = 'esc';
    if (k === ' ') k = 'space';
    if (!writes.includes(k) && !['a','b','w','t','q','s','d','f','g','c','esc','f5','space','z'].includes(k)
        && !/^[1-9]$/.test(k)) return;
    e.preventDefault();
    if (!e.repeat) activate(k);
});
bridge.addEventListener('message', ({data:m}) => {
    if (!['suspend','loading','snapshot'].includes(m.type)) return;
    if (m.context < context) return;
    context = m.context;
    if (m.type === 'suspend') {
        queue = [];
        refreshing = false;
        destination = null;
        focusKey = null;
        if (!m.loading && desk.controls) busy = false;
        if (!busy) showPreview();
        return;
    }
    if (m.revision < revision) return;
    if (m.type === 'loading') {
        if (m.recall) {
            if (revision) queue = [];
            refreshing = false;
            resetChoice();
            desk = {screens:[], windows:[]};
            btn('a').removeAttribute('title');
            btn('a').setAttribute('aria-expanded','false');
            $('#tname').textContent = 'Lecture du bureau…';
            $('#tdetail').textContent = '';
            $('#tapp').replaceChildren();
            screens.replaceChildren();
            pane.replaceChildren();
            $('.scroll').scrollTop = 0;
        }
        busy = true;
        revision = m.revision;
        say('Lecture du bureau…');
        return;
    }
    if (m.type !== 'snapshot') return;
    revision = m.revision;
    if (refreshing && m.success) bindSelection();
    refreshing = false;
    const absent = destination !== null && !desk.screens.some(s => s.number === destination);
    desk = m.data;
    page = Math.min(page, pages()-1);
    if (!absent) destination = null;
    message = m.message ?? '';
    if (!m.success) queue = [];
    if (m.selected) {
        resetChoice();
        if (!root.hasAttribute('data-tools')) {
            $('.scroll').scrollTop = 0;
            btn('a').focus({preventScroll:true});
        }
    }
    render();
    if (focusKey) btn(focusKey)?.focus();
    focusKey = null;
    busy = false;
    // Une seule file. Un refus vide aussi la suite, une demande asynchrone
    // interrompt le rejeu jusqu'à l'accusé de réception de l'hôte.
    while (!busy && queue.length) {
        const {key,id} = queue.shift();
        activate(key,id);
    }
});
