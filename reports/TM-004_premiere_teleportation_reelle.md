# TM-004 · Première téléportation réelle et retour avec Z

**19 décembre 2026 · CODEX_VM · GO pour recette sur VM**

Depuis Bloc-notes et l’Explorateur, **Alt gauche + ² → D → Z** a donné exactement la moitié droite puis le rectangle de départ. Le panneau a gardé le clavier. Les 14 placements ont également été mesurés sur une fenêtre WPF dédiée. La VM présente un seul écran. Le parcours à trois écrans est validé en synthétique uniquement.

[Essai d’une minute](../ATELIER.md#essai-dune-minute) · [Lanceur](../Lancer-Teleporte-moi.cmd) · [12 vues comparées côte à côte](TM-004/README.md) · [Mandat](../missions/TM-004_premiere_teleportation_reelle.md)

Le clone propre de [TM-003 validée](https://github.com/ugadavid/teleporte-moi/commit/0d58fb5e88e28cb9d3f3ddc07e0dd2f45f7d95b6) a avancé sur `main` jusqu’à [f9df111](https://github.com/ugadavid/teleporte-moi/commit/f9df111a5915a3dfb398d9053dc8f78f1484cc46). Les maquettes et les preuves antérieures sont inchangées. Build Release .NET 10 réussie, zéro avertissement et zéro erreur. Le lanceur existant transmet déjà toutes les options.

## Mesures Windows sur CODEX_VM

La [sonde indépendante](../tests/mesure.py) lit la zone de travail par `SystemParametersInfoW`, le cadre visible DWM, l’état agrandi et le rectangle normal Win32 des témoins. Elle n’utilise ni le calculateur de l’atelier ni les données de la page. Les valeurs sont **(x, y, largeur, hauteur)** en pixels physiques. Seuls des témoins créés pour l’essai ont été déplacés. Aucun contenu de document ou titre de session n’est repris ici.

Écran 1 920 × 1 080 à 100 %, zone de travail (0, 0, 1920, 1032). La moitié droite attendue commence à 960 et finit à 1920. Les fenêtres des deux applications étaient en état normal avant, pendant et après l’aller-retour.

| Témoin | Avant le rappel | D attendu | D mesuré | Z mesuré | Écart maximal D / Z |
| --- | --- | --- | --- | --- | --- |
| Bloc-notes, fichier vide | (57, 52, 1430, 748) | (960, 0, 960, 1032) | (960, 0, 960, 1032) | (57, 52, 1430, 748) | 0 / 0 px |
| Explorateur, dossier vide | (7, 303, 1251, 621) | (960, 0, 960, 1032) | (960, 0, 960, 1032) | (7, 303, 1251, 621) | 0 / 0 px |

Les cadres externes nécessaires à D étaient différents, (955, 0, 970, 1037) pour Bloc-notes et (953, 0, 974, 1039) pour l’Explorateur. Les deux cadres visibles coïncident. Le rappel seul conserve la géométrie. Le voisin ne bouge pas. Sur l’Explorateur, une seconde séquence avec **42 ms** entre l’envoi de D et celui de Z a également retrouvé le point de départ. Cette durée caractérise l’essai, pas une attente imposée.

### Les 14 placements réels

Le témoin WPF part de (121, 131, 521, 383). La [sonde](../tests/mesure.py) a relevé les résultats suivants, conformes aux divisions de la zone utile. Les coordonnées de chaque cellule désignent un cadre visible. Seul B → S est en état agrandi.

| Famille | Q | S | D | F | G | C |
| --- | --- | --- | --- | --- | --- | --- |
| B | (0, 0, 960, 1032) | (0, 0, 1920, 1032) | (960, 0, 960, 1032) | (121, 131, 521, 383) | — | (699, 324, 521, 383) |
| W | (0, 0, 960, 516) | (960, 0, 960, 516) | (0, 516, 960, 516) | (960, 516, 960, 516) | — | — |
| T | (0, 0, 640, 1032) | (640, 0, 640, 1032) | (1280, 0, 640, 1032) | (0, 0, 1280, 1032) | (640, 0, 1280, 1032) | — |

- **D → Q → Z → Z** retrouve la moitié droite puis (121, 131, 521, 383). Le panneau reste au premier plan.
- **Agrandie → D → Z** retrouve l’état agrandi et le rectangle externe de restauration (114, 131, 535, 390). Une restauration par le témoin lui-même redonne le cadre visible (121, 131, 521, 383).
- **Espace sur place** puis **3 → D** sans écran 3 conservent (640, 0, 1280, 1032). Le panneau annonce respectivement la disposition déjà satisfaite et l’écran absent.
- **Changement extérieur** par F7 dans le témoin, de x = 640 à x = 676. Z signale le changement, n’écrit rien et conserve x = 676.
- **Deux homonymes** dans un même processus. Rappel depuis le premier puis A et chiffre du second. Seul le second passe de (1167, 275, 521, 383) à (960, 0, 960, 1032). F5 puis Z le ramènent au départ. Le premier reste en (676, 0, 1280, 1032). Après fermeture du second entre relevé et D, le bandeau perd sa cible et le premier reste intact.
- **Raccourcis**. Le lancement manuel n’a pas de cible. Alt + ² reprend la bonne origine. Avec la build finale et `--raccourci Alt+Q`, D puis rangement, rappel depuis la même fenêtre et Z retrouvent exactement le rectangle initial. Les instances et témoins ont été fermés. Les deux raccourcis sont libres.

## Du geste à la vérification

[MainWindow](../src/TeleporteMoi/MainWindow.xaml.cs) identifie l’origine avant activation, comme dans TM-003. La [vue](../src/TeleporteMoi/Bureau.js) conserve les chiffres AZERTY et le pavé numérique. Q et D paginent dans la liste. Une légende ou un chiffre d’écran prépare la destination. Un numéro absent bloque le placement, sans substitution. Échap abandonne la préparation. La sélection et le rappel réinitialisent la famille. Le survol et le focus produisent un aperçu sans écriture.

La page locale vérifiée transmet des intentions fermées, jamais un handle, une commande Win32 ou un rectangle libre. L’hôte contrôle l’origine, les champs, la révision, le contexte d’activation, le numéro interne de la cible, le mode et l’écran. La file conserve les frappes pendant la lecture et la vérification. Perte du contexte et échec interrompent la suite différée. Un Z déjà en attente ne consomme donc pas une ancienne étape après un refus. Le passage en arrière-plan invalide le contexte. Les répétitions clavier et les doubles clics sont filtrés.

Le [fournisseur Windows](../src/TeleporteMoi/WindowsDesktop.cs) reprend les exclusions de TM-003. À chaque geste, il relit les écrans et vérifie la fenêtre, son processus, son heure de création, son thread, sa classe, sa visibilité, son bureau virtuel, son état et ses dimensions. Il écarte notamment les fenêtres réduites, hors écran, désactivées, sans cadre redimensionnable ou indisponibles. L’[exécuteur natif](../src/TeleporteMoi/WindowsPlacement.cs) recontrôle la cible et le premier plan au dernier moment. Aucune modification de style, injection de frappe, demande de fermeture ou d’activation d’une cible. Le seul raccourci global est le rappel.

### Géométrie

Le [calculateur commun](../src/TeleporteMoi/Layout.cs) produit les rectangles d’aperçu et d’action. Il rattache chaque fenêtre à l’écran de plus grande intersection, dans l’ordre de l’atelier en cas d’égalité. Les divisions arrondissent les frontières communes une seule fois par coordonnée. Espace transpose les deux bords de chaque axe proportionnellement aux zones de travail. Normal garde la référence du début de la série. Centrer garde les dimensions courantes ou restaurées, plafonnées à la zone disponible.

Les calculs sont en pixels écran physiques, avec manifeste PerMonitorV2. La carte projette les intersections en pourcentages CSS. Les unités WPF concernent l’enveloppe. Les écarts mesurés entre le cadre DWM et le cadre extérieur corrigent les quatre bords de [SetWindowPos](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-setwindowpos), avec interdiction d’activation et de changement d’ordre. Pour les transitions d’état, [SetWindowPlacement](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-setwindowplacement) utilise le rectangle normal de [WINDOWPLACEMENT](https://learn.microsoft.com/windows/win32/api/winuser/ns-winuser-windowplacement). La conversion applique le décalage entre les origines de l’écran et de la zone de travail. Le rectangle extérieur de restauration d’une fenêtre agrandie est conservé séparément. Les marges normales invisibles d’une fenêtre déjà agrandie sont estimées depuis les métriques du cadre au DPI de son écran.

Le travail se fait hors du fil WPF. Après une demande native, l’exécuteur observe jusqu’à 16 échantillons espacés de 25 ms et cherche une géométrie stabilisée. Une correction supplémentaire est possible lors d’une transition de DPI. Un relevé indépendant de l’exécuteur confirme le résultat. La tolérance de validation est **2 pixels au maximum par bord**, avec état identique et contrôle de la restauration en mode agrandi. Les mesures des deux applications usuelles ont donné zéro écart.

### Historique et limites de sécurité

La [transaction et les piles](../src/TeleporteMoi/Placement.cs) associent chaque étape à l’identité de la fenêtre, à la configuration des écrans et aux états avant et après. Une action sans changement ne crée aucune étape. L’annulation ne dépile qu’après vérification. Le changement de cible conserve les piles compatibles. Une différence extérieure invalide l’historique concerné.

En cas de résultat partiel stable, une seule tentative de retour est autorisée si la cible, ses mesures, les écrans et le premier plan sont toujours sûrs. Un résidu encore vérifiable reste annulable. Si les observations divergent, l’atelier demande un nouveau relevé. Il évite de corriger un déplacement dont il ne peut plus attribuer l’origine. Windows ne rend pas atomiques le dernier contrôle et l’appel natif. Une application qui réagit tardivement ou impose sa taille peut exiger F5. Le recyclage parfaitement identique d’une identité native entre deux observations reste une limite.

## Recette synthétique et fidélité

Le [banc .NET](../tests/Bureau.Tests/PlacementTests.cs) utilise le même calculateur, les mêmes piles et la même transaction avec un exécuteur en mémoire. Le fournisseur fictif simule également le premier plan, pour que le focus d’une autre application de la VM ne perturbe pas une mesure de rendu. Le fournisseur réel compare à chaque écriture le premier plan Windows avec le panneau.

- **1, 2 et 3 écrans**. Allers-retours sur les 14 placements et Espace, tailles impaires, coordonnées négatives, réserves en bas, à gauche et en haut, portrait, échelles 100, 125 et 150 %, fenêtre à cheval, suppression d’écran, perte du contexte, homonymes et référence normale après un quart.
- **Exemple indépendant**. Pour une zone principale de 1921 × 1041 et un portrait utile (1921, −458, 1081, 1860), 3 → D donne (2462, −458, 540, 1860). Depuis (−350, 280, 1000, 600), 3 → Espace donne (1724, 42, 563, 1072). Dans les deux cas Z retrouve le rectangle initial. Une fenêtre agrandie conserve aussi sa restauration transposée.
- **Échecs simulés**. Refus sans effet, correction d’un déplacement partiel, résidu avec Z disponible, annulation refusée suivie d’un nouvel essai. Les intentions périmées, l’écran et la cible invalides sont rejetés.
- **[WebView2](../tests/bureau.mjs)**. Clic unique, Tab et Entrée, survol, Échap, pagination, F5 pendant la sélection, touches rapprochées, répétition clavier injectée et messages de pont mal formés. Les tests comparent les rectangles dessinés et les attendus aux largeurs 688, 390 et 320 px en clair et sombre. Écarts maximaux respectifs des configurations à un, deux et trois écrans de 0,0221, 0,0252 et 0,0279 pixel CSS. Aucun chevauchement de commandes observé. La dixième légende reste accessible.
- **[Comparaisons côte à côte](TM-004/README.md)**. À 688 et 390 px dans les deux thèmes, le contour ambré de la moitié droite sur le portrait coïncide exactement avec le résultat bleu. Le bandeau suit la cible, Annuler devient actif puis inactif. Z retrouve les deux fragments initiaux. Les douze images sont exclusivement synthétiques.
- **[Simulation isolée](../tests/atelier.mjs)**. Le lancement `--simulation` ne construit ni inventaire, ni pont de déplacement, ni exécuteur Windows. Premier clic, 42 placements, six ordres, 18 choix après permutation, favoris et annulations réussis. Les 19 icônes sont présentes. **43 paires Edge / WebView2, 0 pixel différent sur 15 819 484**. Les 86 PNG sont identiques par SHA-256 à ceux de TM-003.

Les essais de maintien prolongé et de rangée AZERTY reposent sur les événements clavier du banc. Le premier clic sur tuile est contrôlé dans WebView2 avec données synthétiques. Le multi-écran physique, les transitions réelles de DPI, les fenêtres protégées et les comportements particuliers des applications restent à confirmer. Aucune validation matérielle multi-écrans n’est revendiquée.

## Remise

[Notice, commandes de compilation et tests reproductibles](../ATELIER.md#compiler-et-contrôler). Aucune donnée réelle de session, aucun binaire, profil ou journal dans les livrables. Aucun transfert vers Zenith Ice, aucune modification de l’hôte et aucune installation. **Arrêt à TM-004 pour la recette de David.**
