# TM-001 · La V2 dans sa première fenêtre Windows

**GO pour recette sur VM** · 19 décembre 2026 · CODEX_VM · `main`

L’atelier est compilé et prêt pour David. Les **42 placements** donnent les rectangles attendus. Les **41 paires de captures** Edge et WebView2 ont les mêmes pixels. La recette permettra de confirmer la touche physique `3` sans Maj et d’arbitrer le premier clic perdu sur une miniature après un aperçu au clavier. Ce dernier comportement est aussi présent dans le témoin.

[Notice et essai de 30 secondes](../ATELIER.md) · [Lanceur](../Lancer-Teleporte-moi.cmd) · [Projet WPF](../src/TeleporteMoi) · [Contrôles](../tests) · [Mission](../missions/TM-001_atelier_windows_v2.md)

![Accueil du panneau dans WebView2](TM-001/natif-accueil-wpf.png)

## Ce que David peut essayer

Dans l’atelier au premier plan, taper successivement `3`, `D`, `Z`, en laissant une pause entre les touches. Sur le troisième écran fictif, le contour de destination apparaît à gauche, puis l’Explorateur recouvre Chrome à droite. L’annulation le remet à gauche sur le 2. Le panneau reste ouvert.

L’application conserve les trois écrans simulés et les données de la V2. WPF dimensionne sa propre fenêtre dans la zone de travail disponible, rend le focus à WebView2 et le libère à la fermeture. Aucune énumération des écrans ou fenêtres du système, aucune détection de la fenêtre active de Windows, aucun raccourci global, service ou démarrage automatique. Aucune distribution de binaire.

## Référence et reproduction

Le clone était propre sur `main`. Après contrôle d’`origin` et de l’identité Git, l’avance rapide a amené le dépôt de `29c74a0` à `c31a486`. Les fichiers d’origine sont inchangés. Le [fragment](../maquettes/v2/teleporte-moi-v2.html) correspond octet pour octet au bloc entre les délimiteurs du [document autonome](../maquettes/v2/teleporte-moi-v2-autonome.html). Les deux SHA-256 sont conformes à la mission. La copie de sortie est identique au document autonome, notices Lucide et Feather incluses.

```powershell
git pull --ff-only origin main
dotnet build src\TeleporteMoi -c Release
dotnet build src\TeleporteMoi -c Release --no-restore
node tests/atelier.mjs
.\Lancer-Teleporte-moi.cmd
```

Les deux compilations ont donné **0 erreur et 0 avertissement**. La suite a terminé avec le code 0. Les essais ont utilisé Windows 11 Pro 26H2, SDK .NET 10.0.404 et runtime Desktop 10.0.15, paquet Microsoft.Web.WebView2 1.0.4370.26, Edge et runtime WebView2 159.0.4402.55, Node.js 24.22.2, Python 3.13.17 et Pillow 13.0.0.

Le lanceur et l’exécutable fonctionnent depuis un autre répertoire. La page locale ne charge aucune ressource externe. Le contrôle des entrées de ressources à l’accueil donne zéro dans les deux moteurs. Le lanceur normal n’ouvre aucun port de test. L’essai avec la carte réseau désactivée est **non vérifié**. Les profils dédiés, les sorties de compilation et les mesures de travail restent hors Git.

## Parcours Windows

- **Lancement et clavier.** La fenêtre relancée avait directement le focus dans le document. La première frappe `3` du pavé numérique, puis `D` et `Z` avec pauses ont fonctionné sans clic. Le parcours avec le chiffre obtenu par Maj sur la rangée haute a également réussi.
- **AZERTY français.** Sur la rangée haute sans Maj, l’outil d’entrée Windows transmet bien le guillemet mais laisse `KeyboardEvent.code` vide. La destination reste sur le 2 dans Edge et dans l’atelier. Avec `key` égal au guillemet, `code=Digit3` et aucun modificateur, le protocole DevTools produit l’aperçu attendu dans les deux vues. Le parcours complet réussit dans WebView2 avec des pauses de 1,6 s et 1,1 s. La frappe **matérielle** sans Maj de bout en bout reste **non vérifiée**. C’est le premier essai à faire par David. Aucun remappage ajouté.
- **Premier plan.** Après `W` dans l’atelier, `T` envoyé au témoin Edge a ouvert les tiers uniquement dans Edge. Au retour, l’atelier affichait encore les quarts et a reçu `F` sans clic dans le panneau. Le retour par `V` a également fonctionné.
- **Saisie et durée de vie.** `Y`, saisie de « éz 3 » au clavier AZERTY et Entrée ont créé le troisième favori sans déclencher de commande. Après `Alt+F4`, le processus de l’atelier s’est terminé. À la relance avec le même profil isolé, `V` ne montrait que « Lecture au centre » et « Rédaction en duo ».

## Contrôles dans la build Release

La [suite fonctionnelle](../tests/scenarios.mjs) recharge le document entre scénarios indépendants. Les touches et événements de pointeur sont envoyés à la page de l’exécutable par le protocole DevTools. Les mesures portent sur les rectangles visibles rapportés à la surface utile de chaque miniature. La tolérance est de 0,05 point de pourcentage par coordonnée ou dimension. Les observations Windows ci-dessus complètent ces tests dirigés.

| Parcours | Résultat observé |
| --- | --- |
| `B`, `W`, `T` sur les trois écrans | **15/15** essentiels, **12/12** quarts, **15/15** tiers et deux tiers. Centrer conserve la taille, y compris après un quart. |
| `3`, Espace, `1`, Échap | Moitié gauche conservée sur le 3. La sélection du 1 disparaît, sans entrée d’historique supplémentaire. |
| `A 2 X 1 Z` | TRAME et l’Explorateur échangent écran, position et dimensions. Une annulation restaure les deux et laisse TRAME active, comme avant l’échange. |
| `1 R Z` | Bloc-notes centré sur le 1, rectangle (24, 16, 52, 68) en %. Compteur 1 → 0 → 1 et récupération désactivée puis rétablie. |
| `E`, choix d’un ordre | **6/6** permutations, dont 3–1–2 par `5`. Les fenêtres gardent leur numéro. **18/18** choix de destination après permutation. |
| `V 2 Z` | TRAME aux deux tiers gauches du 2, Explorateur au tiers droit, Chrome agrandi sur le 3. Retour complet par une seule annulation. Le premier favori a aussi été vérifié. |
| `Y`, placement puis bureau | Création, rappel et suppression des deux types. Placement réutilisé sur TRAME. Vérification du nom vide, des accents, des espaces, des chiffres, d’Entrée et d’Échap. |
| Survol, Tab, clics et historique | Aperçu sans déplacement durable ni historique. Focus visible, deux placements au clic puis deux annulations. La molette rend la barre du bas accessible et permet de remonter. |

### Point d’ergonomie à arbitrer dans la V2

Depuis un accueil neuf, avancer avec Tab jusqu’à **Normal** (15 frappes), puis cliquer au centre de la miniature Chrome sur le 3. Le premier clic met fin à l’aperçu mais la destination reste sur le 2. Le second sélectionne le 3. Le résultat est **2 puis 3 dans les deux moteurs**. Lors de la perte de focus, le dessin de la miniature est remplacé entre l’appui et le relâchement. Le clic direct depuis l’accueil fonctionne. Le [test comparatif](../tests/vues.mjs) reproduit ce cas. Le témoin et son comportement ont été conservés.

## Comparaison graphique

Le document autonome dans Edge et l’application compilée ont été ouverts côte à côte dans deux profils isolés. Les captures proviennent uniquement des surfaces HTML. Elles excluent le bureau, la barre de titre et le profil. Le panneau de départ occupe 645 px de haut. La hauteur de la fenêtre a été réduite de 730 à 686 unités WPF pour supprimer la bande vide sous le panneau. La surface utile est de **688 × 647 px**, sans défilement à l’accueil.

La première paire utilise l’atelier à sa taille native et le témoin aligné dessus. Pour les 40 autres, le protocole DevTools fixe les mêmes dimensions CSS dans chaque moteur, **688 × 850** puis **390 × 1 050**, avec thèmes clair et sombre émulés. Les captures sont limitées à la hauteur du document. Échelle Windows et zoom à 100 %, rapport de pixels de 1, texte de base de 14 px avec la même pile Segoe UI. Autres échelles Windows **non vérifiées**.

Le [comparateur RVB](../tests/pixels.py) donne **0 pixel différent sur 14 931 964**. Les positions et dimensions des boutons coïncident. Les 19 icônes Lucide sont présentes au fil des vues, sans emplacement vide ni débordement horizontal détecté. La revue des images confirme les paysages, les miniatures, les contours, les touches, le focus et la lisibilité. Aucune divergence visuelle persistante observée dans ces conditions.

| Vue | Largeur CSS | Témoin | Atelier |
| --- | ---: | --- | --- |
| Accueil natif · clair | 688 | [Edge](TM-001/natif-accueil-edge.png) | [WebView2](TM-001/natif-accueil-wpf.png) |
| Destination 3 · clair | 688 | [Edge](TM-001/688-clair-destination-edge.png) | [WebView2](TM-001/688-clair-destination-wpf.png) |
| Quarts · sombre | 688 | [Edge](TM-001/688-sombre-quarts-edge.png) | [WebView2](TM-001/688-sombre-quarts-wpf.png) |
| Tiers · clair | 688 | [Edge](TM-001/688-clair-tiers-edge.png) | [WebView2](TM-001/688-clair-tiers-wpf.png) |
| Fenêtres · sombre | 688 | [Edge](TM-001/688-sombre-fenetres-edge.png) | [WebView2](TM-001/688-sombre-fenetres-wpf.png) |
| Échange · clair | 688 | [Edge](TM-001/688-clair-echange-edge.png) | [WebView2](TM-001/688-clair-echange-wpf.png) |
| Ordre · sombre | 390 | [Edge](TM-001/390-sombre-ordre-edge.png) | [WebView2](TM-001/390-sombre-ordre-wpf.png) |
| Favoris · clair | 390 | [Edge](TM-001/390-clair-favoris-edge.png) | [WebView2](TM-001/390-clair-favoris-wpf.png) |
| Saisie · sombre | 390 | [Edge](TM-001/390-sombre-saisie-edge.png) | [WebView2](TM-001/390-sombre-saisie-wpf.png) |
| Focus sur Droite · clair | 688 | [Edge](TM-001/688-clair-focus-edge.png) | [WebView2](TM-001/688-clair-focus-wpf.png) |

Les 41 paires restent sur la VM sous `artifacts/vues/`. Les dix paires ci-dessus sont les extraits publiés. La validation d’usage revient à David. Arrêt à TM-001.
