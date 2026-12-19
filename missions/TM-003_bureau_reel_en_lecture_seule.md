# TM-003 · Téléporte-moi ! découvre le bureau réel

**19 décembre 2026 · CODEX_VM · [ugadavid/teleporte-moi](https://github.com/ugadavid/teleporte-moi) · branche `main`**  
**Mandat** — Intégrer la découverte des écrans et fenêtres de la session Windows, leur représentation et la sélection d’une cible au clavier. **Lecture seule pour les écrans et les fenêtres des autres applications.**

Coucou Codex ❤️

**TM-002 est validée par David.** Il a confirmé le premier clic et le rappel avec `Alt + ²` sur son clavier. Il a aussi essayé avec succès `Alt + Q`. La rangée haute AZERTY sans Maj avait été validée dans TM-001. Conserve ces acquis.

Cette fois, David travaille dans Bloc-notes, appelle Téléporte-moi ! et reconnaît immédiatement **la bonne fenêtre de Bloc-notes**, y compris si deux fenêtres de la même application sont ouvertes. Il voit où elle se trouve et peut en choisir une autre avec `A`, sans souris. Quand il range le panneau, rien n’a bougé sur le bureau.

## 1. Point de départ et périmètre

Sur CODEX_VM, vérifie le dossier, le dépôt, `origin`, la branche, l’identité et les consignes applicables. Préserve les travaux locaux et synchronise `main` en avance rapide uniquement. Relis cette mission, le [rapport TM-002](../reports/TM-002_premier_clic_et_raccourci_global.md), la [notice](../ATELIER.md) et les [sources](../src/TeleporteMoi). Le [commit validé](https://github.com/ugadavid/teleporte-moi/commit/854b492e43ffaa1ddbfee229d8dbe0128298c49a) sert de témoin. Aucune réinitialisation du dépôt.

Deux parcours dans le même atelier WPF / WebView2, avec le même langage graphique et les mêmes commandes de base.

| Parcours | Comportement |
| --- | --- |
| [Lanceur habituel](../Lancer-Teleporte-moi.cmd) | Ouvre par défaut **Bureau réel · Lecture seule**. La carte et la liste proviennent exclusivement de Windows dans la session courante. |
| Même lanceur avec `--simulation` | Retrouve la V2 complète de TM-002, ses trois écrans, ses quatre fenêtres fictives et ses interactions. Aucun inventaire Windows dans ce parcours. |

Ce choix de lancement évite d’ajouter un réglage dans le panneau. Préserve `--raccourci Alt+Q` et les autres lettres compatibles dans les deux parcours, y compris combinés avec `--simulation`. Adapte le traitement des arguments en amont du [gestionnaire de raccourci](../src/TeleporteMoi/GlobalHotKey.cs), ainsi que le lancement des tests historiques. Un argument invalide doit rester explicite. Aucune obligation de lancer les deux modes simultanément.

**Limite absolue de TM-003** — Téléporte-moi ! peut continuer à activer, réduire ou restaurer sa propre fenêtre. Aucune commande ne doit activer, restaurer, réduire, déplacer, redimensionner, réordonner, fermer ou alimenter en frappes une autre fenêtre. N’implémente pas encore le moteur d’écriture. Aucune modification des écrans, du bureau virtuel, des paramètres Windows ou de l’hôte. Pas de service, d’élévation, de démarrage automatique, d’installateur ou de transfert vers une autre machine.

## 2. Reconnaître la fenêtre d’origine

C’est le critère décisif de la mission.

1. À la réception de `WM_HOTKEY`, distingue d’abord le geste qui **range** notre panneau de celui qui **le rappelle**. Pour le rappel, dans [TogglePanel](../src/TeleporteMoi/MainWindow.xaml.cs), lis [GetForegroundWindow](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getforegroundwindow) **avant** de restaurer `WindowState`, d’appeler `Activate()`, de rendre le focus à WebView2 ou d’attendre une opération asynchrone. Conserve aussitôt l’identité de la fenêtre d’origine. Un relevé après activation sélectionnerait notre propre panneau.
2. Affiche le panneau sans attendre une fenêtre tierce lente. Rapproche la cible capturée de l’inventaire par son identité native, jamais par son titre seul. Distingue fenêtre d’origine et cible courante. Une sélection par `A` change uniquement la cible interne. Rendre le focus au panneau ne doit pas l’écraser.
3. Chaque nouveau rappel depuis une application reprend le contexte de cette application. Une réduction ne remplace jamais la cible par Téléporte-moi ! Écarte les résultats d’un relevé ancien si deux rappels se succèdent rapidement.
4. Si la cible est nulle, exclue, fermée ou devenue ambiguë, affiche un état honnête, par exemple « Choisis une fenêtre avec A ». Au lancement manuel, ne devine pas la cible à partir de la première entrée ou du lanceur. N’applique pas une ancienne sélection à une fenêtre homonyme. Vérifie la validité de l’identité lors du choix et du rafraîchissement, notamment en cas de réutilisation d’un identifiant Windows.

L’inventaire est un **instantané** au lancement et à chaque rappel. Permets de l’actualiser au clavier, par exemple avec `F5`, en conservant la cible si elle existe encore. Aucune boucle de sondage permanente. Un rafraîchissement interne ne doit pas prendre notre panneau pour origine. Préserve la première frappe après le raccourci et évite qu’une réponse tardive annule la sélection de l’utilisateur.

## 3. Montrer le bureau que Windows expose

### Écrans

- Recense les écrans actifs de la session avec leur rectangle complet, zone de travail, écran principal, orientation déduite des dimensions, résolution et mise à l’échelle pertinente. Écarte les pseudo-écrans invisibles. Affiche les informations utiles sans charger le panneau. Rends la correspondance entre numéro, position et touche explicite et déterministe.
- Représente la disposition configurée dans Windows, y compris un écran placé à gauche de l’origine, au-dessus, décalé ou en portrait. Respecte les proportions, les vides et la réserve de la barre des tâches. Une numérotation propre à l’atelier doit être identifiable comme telle si elle diffère de celle des Paramètres Windows.
- **Un écran vu par la VM donne un écran dans le panneau.** N’invente jamais les trois écrans de la machine hôte. Déduis la carte des données reçues. Prends en charge au minimum les cas à un, deux et trois écrans, sans tronquer silencieusement les configurations plus larges.

### Fenêtres

- Inventorie les fenêtres applicatives pertinentes de premier niveau du bureau virtuel courant, dans un ordre cohérent avec leur empilement. Conserve les fenêtres réduites dans le sélecteur avec leur état. Écarte Téléporte-moi ! et ses auxiliaires, le fond du bureau, les barres des tâches, les fenêtres techniques invisibles, masquées par le compositeur ou d’un autre bureau. Documente les critères et les limites, notamment pour les dialogues, fenêtres sans titre ou inaccessibles. Évite de compter deux fois une même fenêtre.
- Identifie localement l’application et le titre utile, l’état normal, agrandi ou réduit, les limites visibles et l’écran de rattachement. Deux fenêtres du même programme, même avec le même titre, doivent rester distinguables. Prévois un libellé de repli lisible. Une fenêtre lente ou disparue ne doit pas bloquer toute la liste.
- Utilise un repère de coordonnées cohérent entre Win32, DWM, WPF et WebView2. Ne mélange pas pixels physiques, unités WPF et pixels CSS. Documente la prise en compte du DPI et des bordures. Projette chaque intersection d’une fenêtre à cheval sur deux écrans sur la bonne miniature, avec une seule entrée dans la liste. Rattache-la à l’écran de plus grande intersection, avec un départage déterministe. Une fenêtre réellement hors écran doit être signalée. Une fenêtre réduite ne doit pas devenir une fenêtre perdue à cause de ses coordonnées de minimisation.

Repères Microsoft utiles — [EnumDisplayMonitors](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-enumdisplaymonitors), [MONITORINFO](https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-monitorinfo), [EnumWindows](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-enumwindows), [bureau virtuel courant](https://learn.microsoft.com/en-us/windows/win32/api/shobjidl_core/nf-shobjidl_core-ivirtualdesktopmanager-iswindowoncurrentvirtualdesktop), [limites et DPI](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getwindowrect), [MonitorFromWindow](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-monitorfromwindow).

## 4. Garder la V2 et la main gauche au centre

**Graphisme et ergonomie ont exactement le même poids que le code. Aucune simplification graphique.** Les [deux références V2](../maquettes/v2) et les preuves antérieures restent intactes. Réutilise les composants, styles et interactions. Garde la hiérarchie du bandeau, les paysages, pictogrammes, cartes d’écrans, miniatures, contrastes, états, touches visibles, focus, thèmes et adaptations de largeur. Évite deux interfaces maintenues séparément. Préserve le correctif du premier clic.

- Dans le parcours réel, indique « Bureau réel · Lecture seule » de façon immédiatement perceptible. La cible se reconnaît dans le bandeau, dans la liste et par un contour distinct sur la carte, même lorsqu’elle est partiellement recouverte. Les miniatures sont des **dessins géométriques**, sans capture du contenu. Distingue sans ambiguïté la cible de l’éventuel écran de destination en aperçu.
- `A` ou un clic sur le bandeau ouvre la liste réelle. Conserve les chiffres directs de la rangée haute AZERTY sans Maj, le clic unique, le focus visible et `Échap` pour abandonner le choix sans modifier la cible. Rends toutes les entrées accessibles au clavier, y compris au-delà de neuf fenêtres, avec une solution utilisable de la main gauche et annoncée dans la vue. La sélection seule n’active jamais une application tierce.
- Les touches d’écran et les familles de placement peuvent donner un aperçu local explicitement identifié, réversible par `Échap`. L’aperçu ne modifie jamais les positions relevées. Ne présente jamais un déplacement fictif comme réalisé. Les commandes d’écriture non disponibles dans ce parcours restent visibles avec un état inactif explicite, y compris côté raccourcis. Aucun favori, ordre factice ou historique V2 ne doit contaminer le bureau réel. La simulation garde toutes ses fonctions.

### Données et isolation

Le dépôt est **public**. Limite la lecture aux métadonnées nécessaires du bureau courant. Aucune lecture des documents, capture d’écran des applications, collecte de frappes ou transmission réseau. L’inventaire et les titres réels restent en mémoire le temps utile. Aucun enregistrement dans les favoris, journaux, fichiers de test, caches applicatifs, rapports ou captures publiées.

Côté WebView2, transmets des données structurées au seul document local de confiance. Affiche les titres comme du texte, y compris les guillemets, accents et caractères HTML. Garde les identifiants natifs dans l’hôte et utilise des identifiants de sélection internes. N’expose aucune commande générique de pilotage Windows. Les preuves publiques doivent exclusivement utiliser des données synthétiques maîtrisées. Ne publie ni chemin personnel, identifiant système, secret, capture du bureau réel, profil ou binaire.

## 5. Recette ciblée

| Essai | Preuve attendue |
| --- | --- |
| Rappel réel depuis deux fenêtres de test du même programme, puis depuis une autre application | À chaque `Alt + ²`, la bonne fenêtre est désignée avant toute interaction dans le panneau. Alterner premier plan, arrière-plan, état réduit et rappels rapprochés. |
| Sélection et abandon | `A`, choix direct puis choix au-delà de neuf, clic unique et `Échap`. La cible interne suit la sélection. Aucun changement de position, d’état ou d’activation demandé aux fenêtres tierces. |
| Actualisation | Ouvrir, fermer ou déplacer manuellement une fenêtre de test entre deux relevés. Vérifier la mise à jour, les titres identiques, la disparition de la cible, le cas sans cible et l’absence de sélection arbitraire. |
| Géométrie | Comparer les rectangles calculés et réellement dessinés à des résultats attendus indépendants. Inclure un écran seul, deux écrans dont un à gauche, trois décalés dont un en portrait, DPI différents, barre des tâches, fenêtre à cheval, agrandie, réduite et hors écran. |
| Confidentialité et robustesse | Jeux fictifs avec titres longs, identiques, vides et caractères HTML. Contenu affiché littéralement, liste navigable, aucune fuite de données. Vérifier les exclusions et la tolérance aux fenêtres indisponibles. |
| Fidélité | Simulation TM-002 inchangée, dont premier clic, 42 placements, six ordres et 43 paires de référence. Inspecter aussi la nouvelle vue en clair et sombre, large et étroite, avec données synthétiques. Vérifier lisibilité, focus, cibles et absence de chevauchement des commandes. |
| Intégration Windows | Build Release, lanceur, `Alt + ²`, alternative `Alt + Q`, réduction et rappel, première frappe, fermeture et libération du raccourci. Contrôler que les chemins de lecture n’appellent aucune opération d’écriture sur une fenêtre tierce. |

Distingue les observations dans l’exécutable sur CODEX_VM, les tests de géométrie synthétiques et ce qui reste à confirmer sur une configuration physique. Injecte les jeux multi-écrans au même endroit que les données du fournisseur Windows pour éprouver le même rendu. Une VM mono-écran peut obtenir un **GO pour recette sur VM** si la lecture réelle fonctionne et si les autres cas sont éprouvés et étiquetés comme simulés. Aucun faux GO matériel. Ne reconfigure pas Hyper-V pour obtenir ces preuves.

## 6. Remise et arrêt

1. Laisse la build Release prête sur CODEX_VM. Actualise [ATELIER.md](../ATELIER.md), le lanceur si nécessaire et les tests reproductibles. Donne à David en privé le lien cliquable du lanceur et un essai d’une minute depuis deux fenêtres de test. Vérifie que le raccourci n’est plus détenu par une instance de test.
2. Rédige `reports/TM-003_bureau_reel_en_lecture_seule.md`. Décris la capture avant activation, les filtres, le calcul géométrique, les choix d’interface, la preuve de lecture seule, les résultats séparés par origine, les comparaisons graphiques, les limites et le verdict **GO pour recette sur VM**, **PARTIEL** ou **NO-GO**. Préserve les originaux et l’historique. Les données de développement sont jetables, sans migration.
3. **Même en cas de résultat partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, puis pousse sur `origin/main` sans forcer. Vérifie que le SHA est présent sur la branche distante et que les livrables sont consultables sur GitHub. Transmets le SHA vérifié et le lien direct du rapport. En cas d’échec du push, indique le SHA local et le blocage exact.
4. **Arrêt à TM-003 pour la recette de David.** Aucun déplacement réel ni lancement de TM-004. Bonne mission ! ❤️
