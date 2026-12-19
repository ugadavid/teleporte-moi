// Suite du fragment V2. Les données Windows n'entrent jamais dans du HTML.
const bridge = window.chrome.webview;
const disabled = 'Indisponible en lecture seule';
const families = [['b','Essentiels','columns-2'],['w','Quarts','grid-2x2'],['t','Tiers','columns-3']];
const writes = ['v','x','r','e','z','y','space'];
const pageSize = 9;
let desk = {screens:[], windows:[]}, revision = 0, busy = true, queue = [];
let list = false, page = 0, group = 'b', destination = null, preview = null;
const target = () => desk.windows.find(w => w.id === desk.target);
const pages = () => Math.max(1, Math.ceil(desk.windows.length / pageSize));
const say = message => $('.status').textContent = message;
const pressed = (element, value) => element.setAttribute('aria-pressed', String(value));
const previewScreen = () => destination ?? target()?.screen ?? desk.screens.find(s => s.primary)?.number ?? desk.screens[0]?.number;
const choice = k => groups[group].find(row => row[0] === k);
const currentPage = () => Math.max(0, Math.floor(desk.windows.indexOf(target()) / pageSize));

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

function showPreview(mode = preview) {
    const n = previewScreen(), item = choice(mode);
    const active = !!target() && !list && (destination !== null || !!item);
    screens.querySelector('.pending')?.remove();
    for (const s of desk.screens) {
        const selected = active && s.number === n;
        pressed(btn(s.number), selected);
        pressed(btn('screen'+s.number), selected);
        if (selected) {
            btn(n).querySelector('.reserve').innerHTML = '<span class="win pending" style="' +
                css(item ? item[3] : [0,0,100,100]) + '"></span>';
        }
    }
    const count = desk.windows.length;
    const info = count + (count === 1 ? ' fenêtre' : ' fenêtres') + (desk.incomplete ? ' · Relevé incomplet' : '');
    if (list) say(info + ' · Choisis un numéro ou Échap');
    else if (active) say('Aperçu · Écran ' + n + (item ? ' · ' + item[2] : '') + ' · Échap pour effacer');
    else if (!desk.screens.length) say('Bureau indisponible · F5 pour réessayer');
    else say(info + (target() ? ' · Cible en bleu · Placements en aperçu' : ' · A pour choisir'));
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
    const inactive = target() ? '' : 'disabled title="Choisis une fenêtre avec A"';
    pane.innerHTML = '<div class="tabs" role="group" aria-label="Familles de placements en aperçu">' +
        families.map(([k,label,ic]) => button(k, icon(ic)+label+keycap(k),'',
            'aria-pressed="' + (group===k) + '" ' + inactive)).join('') + '</div>' +
        '<div class="choices' + (group === 'w' ? ' four' : '') + '">' +
        groups[group].map(([k,label,,rect]) => button(k, mini(rect) +
            '<span class="keyline">' + label + keycap(k) + '</span>', 'mode', inactive)).join('') +
        '</div><div class="actions">' +
        button('space','<kbd>Espace</kbd>Garder la disposition','','disabled') +
        button('y',icon('star')+'Mémoriser '+keycap('y'),'','disabled') + '</div>';
    for (const k of ['space','y']) btn(k).title = disabled;
}
function render() {
    describe(btn('a'), target());
    btn('a').setAttribute('aria-expanded', String(list));
    drawMap();
    if (list) drawList(); else drawChoices();
    showPreview();
    icons();
}
function resetChoice() {
    list = false;
    destination = preview = null;
    group = 'b';
}
function request(type, id) {
    busy = true;
    bridge.postMessage({type, revision, id});
}
function activate(k, rowId) {
    if (busy) {
        // Pendant F5, le numéro d'une ligne visible peut changer de titulaire.
        // Conserver son identifiant ou ignorer le choix si elle disparaît.
        if (list && /^(item)?[1-9]$/.test(k)) {
            rowId ??= desk.windows[page * pageSize + Number(k.at(-1)) - 1]?.id;
            if (!rowId) return;
        }
        if (queue.length < 24) queue.push([k,rowId]);
        return;
    }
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
        if (list) pane.scrollIntoView({block:'nearest'}); else window.scrollTo(0,0);
        return;
    }
    if (list) {
        if (k === 'q' || k === 'd') {
            page = Math.max(0, Math.min(pages()-1, page + (k === 'q' ? -1 : 1)));
            drawList();
            icons();
            btn('item1')?.focus({preventScroll:true});
            pane.scrollIntoView({block:'nearest'});
        } else if (/^(item)?[1-9]$/.test(k)) {
            const row = rowId ? desk.windows.find(w => w.id === rowId)
                : desk.windows[page * pageSize + Number(k.at(-1)) - 1];
            if (row) request('select', row.id);
        }
        return;
    }
    if (!target()) return say('Choisis une fenêtre avec A');
    if (k.startsWith('screen')) k = k.slice(6);
    if (desk.screens.some(s => s.number === Number(k))) destination = Number(k);
    else if (Object.hasOwn(groups,k)) {
        group = k;
        preview = null;
        drawChoices();
        icons();
        btn(k).focus({preventScroll:true});
    } else if (choice(k)) preview = k;
    else return;
    showPreview();
}

root.addEventListener('click', e => {
    const b = e.target.closest('button[data-go]');
    if (b && !b.disabled) activate(b.dataset.go);
});
for (const event of ['pointerover','focusin','pointerout','focusout']) {
    pane.addEventListener(event, e => {
        if (busy || list || e.pointerType === 'touch') return;
        const b = e.target.closest('button.mode');
        if (!b || b.disabled || b.contains(e.relatedTarget)) return;
        showPreview(event === 'pointerover' || event === 'focusin' ? b.dataset.go : preview);
    });
}
document.addEventListener('keydown', e => {
    if (e.isComposing || e.defaultPrevented || e.altKey || e.ctrlKey || e.metaKey) return;
    let k = e.key.toLowerCase();
    if (/^(Digit|Numpad)[1-9]$/.test(e.code)) k = e.code.slice(-1);
    if (k === 'escape') k = 'esc';
    if (k === ' ') k = 'space';
    if (!writes.includes(k) && !['a','b','w','t','q','s','d','f','g','c','esc','f5'].includes(k)
        && !/^[1-9]$/.test(k)) return;
    e.preventDefault();
    if (!e.repeat) activate(k);
});
bridge.addEventListener('message', ({data:m}) => {
    if (m.revision < revision) return;
    if (m.type === 'loading') {
        if (m.recall) {
            if (revision) queue = [];
            resetChoice();
            desk = {screens:[], windows:[]};
            btn('a').removeAttribute('title');
            btn('a').setAttribute('aria-expanded','false');
            $('#tname').textContent = 'Lecture du bureau…';
            $('#tdetail').textContent = '';
            $('#tapp').replaceChildren();
            screens.replaceChildren();
            pane.replaceChildren();
            window.scrollTo(0,0);
        }
        busy = true;
        revision = m.revision;
        say('Lecture du bureau…');
        return;
    }
    if (m.revision !== revision) return;
    if (m.type === 'snapshot') {
        desk = m.data;
        page = Math.min(page, pages()-1);
        destination = preview = null;
    } else if (m.type === 'selected') {
        desk.target = m.id;
        resetChoice();
        window.scrollTo(0,0);
        btn('a').focus({preventScroll:true});
    } else return;
    busy = false;
    render();
    const waiting = queue;
    queue = [];
    for (const [k,rowId] of waiting) activate(k,rowId);
});
