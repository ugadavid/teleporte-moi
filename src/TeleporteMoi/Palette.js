// Le bandeau est commun aux deux modes. Seul l'hôte connaît les réglages sur disque.
(() => {
const {theme,amount,info} = /*SETTINGS*/;
const bridge = chrome.webview;
const post = (type,data={}) => bridge.postMessage({type,...data});
const $ = s => document.querySelector(s);
const root = $('#tm-deux'), top = $('.top'), tools = $('.tmb');
const startup = $('#startup'), login = $('#login'), background = $('#background');
const prefs = $('#prefs'), guide = $('#guide'), lecture = $('#lecture');
const slider = $('#slider'), look = $('#look'), help = $('#help');
const themes = [...prefs.querySelectorAll('[data-theme]')];
const tabs = [...guide.querySelectorAll('nav button')];
const original = [$('.body'),$('.bar'),$('.star')];
let shown = null, last, scroll, section = 0, shortcut = 'Indisponible', available = false;

function size() {
    const buttons = tools.getBoundingClientRect();
    const header = top.getBoundingClientRect();
    let height = 2+header.height+$('.contents').getBoundingClientRect().height+$('.bar').getBoundingClientRect().height;
    if (shown===startup) { login.focus(); post('startup'); }
    else if (shown===guide) {
        // Mesurer le texte indépendamment de la hauteur laissée par la vue précédente.
        // Sur écran court, le texte défile entre les rubriques et le retour.
        const fixed = height-lecture.getBoundingClientRect().height;
        const available = Math.max(64,Math.min(350,Math.floor(innerHeight-fixed)));
        lecture.style.maxHeight = available+'px';
        height = fixed+Math.min(350,lecture.scrollHeight);
    }
    post('size',{
        height:Math.ceil(height),
        left:Math.floor(buttons.left),top:Math.floor(buttons.top),header:Math.ceil(header.bottom)
    });
}
const observer = new ResizeObserver(size);
for (const el of [top,tools,$('.contents'),$('.bar')]) observer.observe(el);
window.addEventListener('resize',size);

function paint(theme,amount,save=true) {
    document.documentElement.style.colorScheme = theme==='auto'?'light dark':theme;
    root.style.setProperty('--glass',(100-amount)+'%');
    root.toggleAttribute('data-glass',amount>0);
    slider.value = amount;
    $('#value').textContent = amount+' %';
    slider.setAttribute('aria-valuetext',amount+' % de transparence');
    themes.forEach(b => b.setAttribute('aria-pressed',String(b.dataset.theme===theme)));
    if (save) post('settings',{theme,amount});
}
slider.max = info.maximum;
paint(theme,amount,false);
themes.forEach(b => b.onclick = () => paint(b.dataset.theme,slider.valueAsNumber));
slider.oninput = () => paint($('#schemes [aria-pressed=true]').dataset.theme,slider.valueAsNumber);
$('#reset').onclick = () => paint('auto',0);
$('#center').onclick = () => post('center');
$('#minimize').onclick = () => post('hide');
$('#quit').onclick = () => post('hide');
$('#options').onclick = () => open(startup);
for (const box of [login,background])
    box.onchange = () => post('startup',{choice:box.id,enabled:box.checked});

const sim = info.simulation;
const rows = items => '<dl>'+items.map(([a,b])=>'<div><dt>'+a+'</dt><dd>'+b+'</dd></div>').join('')+'</dl>';
const shortcuts = items => rows(items.map(([a,b])=>['<kbd>'+a+'</kbd>',b]));
function article() {
    const recall = available ? shortcut : shortcut+' · indisponible';
    switch (section) {
    case 0:
        return '<h3>Une fenêtre, un écran, une touche</h3>'+
          '<p>Pilotez vos fenêtres d’une seule main, sans quitter le clavier.</p>'+
          (sim?'<p>Vous êtes en simulation. Les trois écrans et les quatre fenêtres sont fictifs. Votre bureau reste intact.</p>':
            '<p>Au lancement, aucune fenêtre n’est choisie. '+(available?'Depuis une application, tapez <kbd>'+shortcut+'</kbd> et relâchez. Le panneau retient la fenêtre active avant de prendre le clavier.':'Rappel indisponible. Cliquez sur le renard ou relancez l’application.')+'</p>')+
          '<h3>Essayez en trois gestes</h3><p>① <kbd>A</kbd> puis le chiffre de la ligne choisit la fenêtre. ② Gardez son écran ou tapez <kbd>3</kbd> si vous avez trois écrans. ③ Tapez <kbd>D</kbd> pour la moitié droite. <kbd>Z</kbd> annule.</p>'+
          '<p>Sur un seul écran, <kbd>Q</kbd> puis <kbd>D</kbd> permettent de comparer gauche et droite. Survolez une tuile ou donnez-lui le focus pour prévisualiser sans déplacer.</p>'+
          (sim?'<p>Le bleu désigne le choix actif et le pointillé ambré, la destination préparée. Les numéros accompagnent les écrans quand vous changez leur ordre. Les fenêtres réduites se testent dans le mode réel.</p>':
            '<h3>Lire la carte</h3><p>Le contour bleu suit la fenêtre visible. Le pointillé ambré indique un aperçu. L’atelier numérote les écrans de gauche à droite, puis de haut en bas à position horizontale égale. Ces numéros peuvent différer de ceux de Windows.</p>'+
            '<p>Une fenêtre réduite reste dans la barre des tâches jusqu’au placement. <kbd>Espace</kbd> la rétablit, <kbd>Z</kbd> la réduit à nouveau. Chaque fenêtre garde son historique pendant la session.</p>'+
            '<p>Écran absent, cible fermée, déplacée ou taille imposée ? Lisez le message et utilisez <kbd>F5</kbd> ou <kbd>A</kbd>. Si un déplacement partiel subsiste, essayez <kbd>Z</kbd> quand Annuler est disponible.</p>')+
          '<h3>Le renard près de l’horloge</h3><p>Les boutons − et × masquent le panneau. Cliquez sur le renard, parfois sous le chevron des icônes masquées, ou relancez Téléporte-moi ! depuis le menu Démarrer. Choisissez alors une fenêtre avec <kbd>A</kbd>. Clic droit puis Quitter ou <kbd>Alt + F4</kbd> dans le panneau pour quitter complètement.</p>'+
          '<p><kbd>F3</kbd> ouvre les préférences. Pour démarrer discrètement à la connexion, cochez les deux cases avec Espace, Tab, Espace puis revenez par Échap. Décochez la première pour désactiver le lancement automatique.</p>'+
          '<p><kbd>F2</kbd> règle le thème et le fond. Dans Apparence, <kbd>C</kbd> recentre le panneau.</p>';
    case 1:
        return '<h3>Rappeler et choisir</h3>'+shortcuts([
          [recall,available?'Ranger le panneau actif ou le rappeler.':'Cliquer sur le renard ou relancer l’application.'],
          ['A','Ouvrir ou fermer la liste. Choisir la ligne avec les chiffres AZERTY sans Maj ou le pavé numérique.'],
          ...(sim?[]:[['Q / D','Dans la liste, page précédente ou suivante. Le numéro de session reste attaché à la fenêtre.'],
            ['F5','Actualiser la carte et la liste.']]),
          [sim?'1 à 3':'1 à 9','Hors liste, préparer un écran. Un clic sur sa légende fonctionne aussi.']])+
          '<h3>Placer</h3>'+shortcuts([
          ['B','Essentiels · Q moitié gauche, S agrandir, D moitié droite, F taille normale, C centrer.'],
          ['W','Quarts · Q haut gauche, S haut droit, D bas gauche, F bas droit.'],
          ['T','Tiers · Q gauche, S centre, D droite, F deux tiers à gauche, G deux tiers à droite.'],
          ['Espace','Garder la disposition sur l’écran choisi.'+(sim?'':' Rétablir une fenêtre réduite.')],
          ['Z','Annuler la dernière étape.'+(sim?'':' L’historique suit la cible.')],
          ['Tab / Entrée','Parcourir les commandes et valider la tuile.']])+
          '<h3>Panneau</h3>'+shortcuts([
          ['F1 / F2','Aide / Apparence. Q et D parcourent les rubriques ou les thèmes. Dans l’aide, 1 à 4 ouvrent une rubrique, W et S font défiler.'],
          ['Tab','Atteindre le curseur. Q et D ou les flèches changent le pourcentage. C recentre le panneau.'],
          ['Échap','Revenir de la vue active ou abandonner la préparation.'],
          ['F3','Préférences de démarrage. Espace change la case et Tab passe à la suivante.'],
          ['Alt + F4','Quitter complètement et libérer le raccourci, comme Quitter dans le menu du renard.']])+
          '<p>Les boutons − et × masquent le panneau. '+
          (available?'<kbd>'+shortcut+'</kbd> masque le panneau actif et permet de le rappeler.':
            'Rappel indisponible. Cliquez sur le renard ou relancez l’application.')+'</p>'+
          '<h3>Simulation uniquement</h3><p>'+(sim?'Commandes disponibles sur les fenêtres fictives.':'Ces commandes sont désactivées sur le bureau réel. ')+
          ' V favoris, Y mémoriser, X échanger, R récupérer, E ordre des écrans.'+(sim?' F5 et la pagination de la liste sont réservés au bureau réel.':'')+'</p>';
    case 2:
        return '<h3>'+info.name+'</h3>'+rows([
          ['Version',info.version],['Construction',info.date],['Édition',info.edition],
          ['Mode',sim?'Simulation locale':'Bureau réel · Déplacement'],
          ...(info.revision?[['Révision',info.revision]]:[])])+
          '<p>Le thème et la transparence sont enregistrés sur cet ordinateur. Les choix de fenêtres et les annulations restent en mémoire jusqu’à la fermeture.</p>';
    case 3:
        return '<h3>Dans cette version</h3>'+rows([
          ['.NET <small>'+info.dotnet+'</small>','Exécute le code C# de l’application.'],
          ['WPF <small>'+(info.wpf??'')+'</small>','Héberge la palette flottante et compose son fond.'],
          ['WebView2<small>SDK '+info.sdk+'</small>','Relie WPF au panneau par un contrôle de composition.'],
          ['Microsoft Edge<small>WebView2 '+info.runtime+'</small>','Moteur installé qui affiche la page locale.'],
          ['Win32 et DWM','Fenêtre et raccourci global. En mode réel, lecture des écrans et des cadres, puis placement par Windows.'],
          ['HTML, CSS et JavaScript','Interface, thèmes, aide, aperçus et commandes au clavier.'],
          ['Lucide <small>1.8.0</small>','Pictogrammes de Lucide Icons and Contributors (ISC), dont des dessins issus de Feather par Cole Bemis (MIT). Notices incluses dans le document local.']])+
          '<p>.NET et WPF sont distribués sous licence MIT. WebView2 utilise les conditions de licence Microsoft.</p>';
    }
}
function select(index) {
    section = index;
    tabs.forEach((b,i)=>b.setAttribute('aria-pressed',String(i===index)));
    lecture.innerHTML = article();
    lecture.scrollTop = 0;
    if (shown===guide) requestAnimationFrame(size);
}
tabs.forEach((b,i)=>b.onclick=()=>select(i));
function open(next,recall=false) {
    if (!recall && next === shown) next = null;
    const previous = shown;
    if (!shown && next) {
        last = document.activeElement;
        scroll = $('.scroll').scrollTop;
    }
    shown = next;
    if (!recall) post('tools',{open:!!shown});
    root.toggleAttribute('data-tools',!!shown);
    if (shown) root.dispatchEvent(new Event('tools'));
    original.forEach(el=>el.hidden=!!shown);
    prefs.hidden = shown!==prefs;
    startup.hidden = shown!==startup;
    guide.hidden = shown!==guide;
    look.setAttribute('aria-expanded',String(shown===prefs));
    help.setAttribute('aria-expanded',String(shown===guide));
    $('.scroll').scrollTop = 0;
    if (shown===guide) { select(0); tabs[0].focus(); }
    else if (shown===prefs) $('#schemes [aria-pressed=true]').focus();
    else if (previous && !recall) {
        $('.scroll').scrollTop = scroll;
        const previousButton = last?.isConnected && last!==document.body ? last :
            (last?.dataset.go ? $('[data-go="'+last.dataset.go+'"]') : null);
        (previousButton && !previousButton.disabled ? previousButton : previous===guide?help:look).focus();
    }
}
look.onclick = ()=>open(prefs);
help.onclick = ()=>open(guide);
document.querySelectorAll('.finish').forEach(b=>b.onclick=()=>open(null));
bridge.addEventListener('message',({data:m})=>{
    if (m.type==='shortcut') {
        root.setAttribute('data-ready','');
        shortcut = m.label ?? 'Raccourci';
        available = m.available;
        const warning = $('#warning');
        warning.textContent = !m.tray ? 'Renard indisponible · Le panneau reste dans la barre des tâches. Alt + F4 pour quitter.' :
            available ? '' : shortcut+' indisponible · Cliquez sur le renard ou relancez avec --raccourci Alt+Q après avoir quitté.';
        warning.hidden = !warning.textContent;
        if (shown===guide) select(section);
    }
    if (m.type==='startup') {
        login.checked = m.data.login;
        background.checked = m.data.background;
        $('#saved').textContent = m.data.notice;
    }
    if (m.type==='view') {
        open(({prefs,guide,startup})[m.page] ?? null,true);
        for (const code of m.keys) {
            const key = code.startsWith('Digit') ? code.slice(-1) : code;
            document.dispatchEvent(new KeyboardEvent('keydown',{key,code,cancelable:true}));
        }
    }
    if (m.type==='unsaved') $('#unsaved').textContent = 'Réglage temporaire · Enregistrement impossible';
    if ((m.type==='recall'||m.type==='loading'&&m.recall) && shown) open(null,true);
});

// Intercepter avant les raccourcis des deux moteurs. Ne rien placer dans la file.
document.addEventListener('keydown',e=>{
    if (e.altKey || e.ctrlKey || e.metaKey || e.isComposing) return;
    if (['F1','F2','F3'].includes(e.key)) {
        e.preventDefault();
        e.stopImmediatePropagation();
        if (!e.repeat) open(e.key==='F1'?guide:e.key==='F2'?prefs:startup);
        return;
    }
    if (!shown) {
        if (e.key===' ' && tools.contains(e.target)) e.stopImmediatePropagation();
        return;
    }
    e.stopImmediatePropagation();
    const k = e.key.toLowerCase();
    if (['Tab','Enter',' '].includes(e.key)) {
        if (e.repeat && e.key!=='Tab') e.preventDefault();
        return;
    }
    if (shown===prefs && e.target===slider &&
        (k.startsWith('arrow') || ['home','end','pageup','pagedown'].includes(k))) return;
    if (shown===guide && ['arrowup','arrowdown','pageup','pagedown','home','end'].includes(k)) {
        lecture.focus();
        return;
    }
    e.preventDefault();
    if (k==='escape') { if (!e.repeat) open(null); return; }
    if (shown===startup) return;
    if (shown===prefs && k==='c') return post('center');
    if (shown===prefs && e.target===slider && ['q','d'].includes(k)) {
        slider.valueAsNumber += k==='d'?1:-1;
        slider.oninput();
        return;
    }
    if (shown===guide && ['w','s'].includes(k)) {
        lecture.scrollBy(0,k==='s'?65:-65);
        return;
    }
    const group = shown===guide?tabs:themes;
    let index = group.findIndex(b=>b.getAttribute('aria-pressed')==='true');
    if (shown===guide && /^(Digit|Numpad)[1-4]$/.test(e.code)) index = Number(e.code.at(-1))-1;
    else if (['q','d','arrowright','arrowleft'].includes(k))
        index = (index+group.length+(['d','arrowright'].includes(k)?1:-1))%group.length;
    else return;
    group[index].focus();
    group[index].click();
},true);
})();
