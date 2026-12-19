# Téléporte-moi ! · Atelier Windows · Panneau flottant

Double-cliquez sur [Lancer-Teleporte-moi.cmd](Lancer-Teleporte-moi.cmd) à la racine du clone compilé. Sur CODEX_VM, la build Release est prête. Attendez l’apparition du panneau **Bureau réel**. Le premier relevé affiche les écrans et les fenêtres de votre session, sans choisir de cible.

## Essai d’une minute

1. Lancez l’atelier. Ouvrez un Bloc-notes de test, laissez-le actif et appuyez sur **Alt gauche + ²** (à gauche du 1 sur AZERTY français). Vérifiez son titre en haut de la carte.
2. Appuyez sur **F2**, choisissez **Sombre** avec **Q** ou **D**, puis faites **Tab** une fois. Sur le curseur, maintenez **D** pour laisser apparaître le Bloc-notes derrière le panneau. Le Bloc-notes doit rester immobile.
3. Faites **Échap**, puis **D**. Le Bloc-notes occupe la moitié droite. **Z** lui rend sa place. **S** agrandit la cible, puis **Z** la rétablit.
4. Appuyez sur **F1**, puis **2** sans Maj. Parcourez les raccourcis avec **S** et **W**, puis faites **Échap**. **F2**, **C**, **Échap** recentrent le panneau. **Alt + ²** le range.
5. Pour retrouver les réglages initiaux, rappelez l’atelier, ouvrez **F2**, choisissez **Réinitialiser**, puis **Terminé**.

## Panneau, apparence et aide

Faites glisser le titre pour déplacer le panneau. Le haut reste en place si l’espace disponible le permet. Sur un écran court, utilisez Tab ou la molette pour parcourir le contenu. La croix et **Alt + F4** quittent l’atelier. Le signe **−** le réduit dans la barre des tâches et conserve le raccourci.

- **F2 · Apparence** ouvre directement le thème courant. **Q / D** parcourent Système, Clair et Sombre. **Tab** avance jusqu’au curseur (trois fois depuis Système, une fois depuis Sombre). **Q / D** ou les flèches changent la transparence du seul fond par pas de 1 %, de 0 à 34 %. **C** recentre le panneau.
- **F1 · Aide** ouvre Présentation. **1 / 2 / 3 / 4** donnent accès à Présentation, Raccourcis, Version et Outils. **Q / D** passent d’une rubrique à l’autre. **W / S** font défiler le texte vers le haut ou le bas. Les flèches et les touches de page fonctionnent aussi.
- **Échap** revient au panneau. Ces deux vues gardent les commandes de placement inactives. Pour poursuivre une préparation, utilisez Échap. Un rappel depuis une autre application choisit la nouvelle cible.

Le premier lancement suit la préférence des applications Windows avec un fond opaque. Les modifications s’appliquent immédiatement aux deux modes de Téléporte-moi ! Seuls le thème et le pourcentage sont enregistrés dans `%LOCALAPPDATA%\TeleporteMoi\apparence.json`. Un réglage absent ou invalide rétablit les valeurs initiales. Aucun réglage de Windows ne change.

## Lire le panneau

Les placements agissent immédiatement sur la seule cible sélectionnée, sans confirmation. Le bleu suit sa position observée. Le pointillé ambré indique un aperçu. Survolez une tuile ou donnez-lui le focus pour prévisualiser. Retirez le pointeur pour effacer cet aperçu. Un clic unique, Entrée sur la tuile ou sa touche exécute le placement.

| Geste | Effet dans le panneau |
| --- | --- |
| Alt + ² | Réduit le panneau actif. Depuis une autre application, le rappelle avec la fenêtre d’origine et la famille Essentiels. |
| A ou clic sur la carte de la cible | Ouvre ou referme la liste. Une ligne bleue repère la cible. Le contour pointillé indique le focus. |
| 1 à 9 dans la liste | Choisit une ligne de la page, rangée haute sans Maj ou pavé numérique. « N° » identifie la fenêtre dans la session, même en cas d’homonymie. |
| Q / D dans la liste | Page précédente / suivante. Tab et Entrée ou un clic fonctionnent aussi. Échap abandonne le choix. |
| Chiffre d’écran ou clic sur la carte | Prépare la destination sans déplacer. Par défaut, le placement utilise l’écran de la cible. Au-delà de neuf écrans, utilisez Tab et Entrée sur les légendes. |
| B / W / T | Choisit une famille de placements, sans action sur la fenêtre. |
| Espace | Garde la disposition relative sur l’écran choisi. Rétablit une fenêtre réduite en taille normale ou agrandie. Sur place, une fenêtre déjà visible reste inchangée. |
| Échap | Abandonne la liste ou efface la préparation et revient aux Essentiels. |
| Z ou Annuler | Revient d’un pas sur la cible courante. Le retour au départ réduit remet la fenêtre dans la barre des tâches avec ses paramètres de restauration. Chaque fenêtre a son historique de session. |
| F5 ou Actualiser | Relit le bureau sans déplacer. Un changement extérieur de géométrie ou d’écrans invalide les retours devenus incompatibles. |
| Alt + F4 ou croix | Ferme l’atelier, oublie les historiques et libère son raccourci. Les déplacements réalisés restent en place. |

| Famille | Q | S | D | F | G | C |
| --- | --- | --- | --- | --- | --- | --- |
| B · Essentiels | Moitié gauche | Agrandir | Moitié droite | Normal | — | Centrer |
| W · Quarts | Haut gauche | Haut droit | Bas gauche | Bas droit | — | — |
| T · Tiers | Tiers gauche | Tiers central | Tiers droit | Deux tiers gauche | Deux tiers droit | — |

**Normal** reprend la position normale du début de la série. **Centrer** conserve les dimensions actuelles dans la limite de la zone utile. Depuis une fenêtre agrandie ou réduite, il prend les dimensions de restauration.

La numérotation de l’atelier suit les positions de gauche à droite puis de haut en bas à abscisse égale. Elle peut différer des Paramètres Windows. Une fenêtre à cheval peut apparaître sur plusieurs écrans avec une seule ligne dans la liste. Elle est rattachée à l’écran qui en contient la plus grande partie. Un écran demandé absent bloque le placement jusqu’à un choix valide ou Échap.

**Une fenêtre réduite reste dans la barre des tâches** pendant la sélection, F5 et les aperçus. Seul un placement ou Espace la rétablit. Aucun contour bleu sur la carte avant le réveil. Un écran inconnu, une restauration incertaine ou hors écran peuvent bloquer le placement.

Vous pouvez continuer de taper pendant **F5**. Dans la liste, **D**, **1**, **D** choisit la première ligne de la page suivante, puis place cette fenêtre à droite. Si la liste change d’ordre, le choix suit l’identité de départ. Si la ligne est vide ou disparaît, l’action en attente est abandonnée.

Si une application refuse une taille, relisez le bandeau et la carte. Un retour reste proposé si un déplacement partiel peut être annulé. En cas de doute, utilisez F5 ou A. Les favoris, la mémorisation, les échanges, la récupération et l’ordre personnalisé sont indisponibles en mode réel.

L’atelier ne lit pas le contenu des documents. Les titres restent locaux. Pour partager une capture, utilisez exclusivement la simulation ou le banc synthétique.

## Simulation et raccourci alternatif

Fermez l’atelier avant de changer de parcours. Depuis la racine dans PowerShell, choisissez une des commandes suivantes.

```powershell
.\Lancer-Teleporte-moi.cmd --simulation
.\Lancer-Teleporte-moi.cmd --raccourci Alt+Q
.\Lancer-Teleporte-moi.cmd --simulation --raccourci Alt+Q
```

La simulation conserve les trois écrans fictifs, les quatre fenêtres et toutes les interactions de TM-002. Elle ne lit pas le bureau. Essayez **3**, **D**, **Z** pour placer puis ramener l’Explorateur. Le rappel conserve la sélection, la saisie, les favoris et les annulations de cette session.

Remplacez Q par une lettre de A à Z disponible. Le choix vaut pour ce lancement. Le double-clic sans option reprend le bureau réel et Alt + ². Si vous changez de disposition, relancez l’atelier. Les deux touches 2 sont distinctes de ².

Si une combinaison est invalide ou occupée, un message explique comment la changer. Validez avec Entrée et utilisez la barre des tâches. Une seconde instance ne reprend pas la combinaison de la première. Si Windows refuse la mise au premier plan, utilisez également la barre des tâches.

## Compiler et contrôler

Utilisez Windows avec le SDK .NET 10, le runtime .NET Desktop 10 et WebView2 Evergreen. La première restauration nécessite un accès à NuGet ou un cache déjà rempli. Sur la VM, le SDK est en version 10.0.404, Windows Desktop en 10.0.15, le paquet Microsoft.Web.WebView2 en 1.0.4370.26 et le runtime WebView2 en 159.0.4402.55.

```powershell
dotnet build src\TeleporteMoi -c Release
.\Lancer-Teleporte-moi.cmd
```

Le [projet WPF](src/TeleporteMoi/TeleporteMoi.csproj) copie le [document autonome](maquettes/v2/teleporte-moi-v2-autonome.html) tel quel. Le panneau réutilise le corps de la V2 et ses icônes Lucide avec leurs notices. Le bandeau, l’aide et les réglages sont intégrés aux ressources WPF. Le contrôle de composition demande la cible Windows 10.0.19041.0 du SDK. WebView2 utilise un profil distinct sous `%LOCALAPPDATA%\TeleporteMoi\AtelierV2` et la navigation InPrivate. Aucun serveur à lancer.

Fermez l’atelier pour les tests. Ils demandent aussi Edge, Node.js 24 et Python 3 avec Tk et Pillow. Si nécessaire, définissez `EDGE_EXE` avec le chemin de Edge.

```powershell
dotnet build tests\Bureau.Tests -c Release
dotnet run --project tests\Bureau.Tests -c Release --no-build
python tests/clavier.py libre
node tests/palette.mjs --v3
node tests/palette.mjs --natif
python -X utf8 tests/contraste.py
node tests/palette.mjs --vues
node tests/bureau.mjs
node tests/atelier.mjs
python tests/clavier.py libre
python tests/clavier.py libre --touche Q
```

Le [banc .NET](tests/Bureau.Tests/Program.cs) contrôle les identités, les projections, les déplacements et les limites de la palette. [palette.mjs](tests/palette.mjs) ouvre la maquette puis, lors des appels suivants, le banc natif et les vues synthétiques. Le test natif demande la géométrie de la VM à 100 % et le premier plan libre. Un aplat de test entoure la fenêtre entière. Le cadrage est refusé si une autre fenêtre le recouvre. L’option `--gestes` permet d’essayer le glisser, la réduction, le rappel **Alt + Q** et la fermeture. Saisissez `fin` dans la console ensuite.

[bureau.mjs](tests/bureau.mjs) utilise un fournisseur synthétique. Ajoutez `--file` pour isoler les frappes pendant un relevé suspendu. [atelier.mjs](tests/atelier.mjs) lance la Release en simulation. Les ports de diagnostic temporaires sont réservés aux profils de test. Les sorties restent sous `artifacts/TM-005/`, exclu de Git. Ne branchez pas ces outils de capture sur une session réelle.

Pour refaire la comparaison historique avec la V2 dans un dossier de test neuf, exécutez les commandes suivantes depuis la racine. Elles n’écrasent ni la Release courante ni les anciennes preuves.

```powershell
New-Item -ItemType Directory -Force artifacts/TM-005
git archive --format=zip --output=artifacts/TM-005/base.zip 17f1332 src maquettes
Expand-Archive -LiteralPath artifacts/TM-005/base.zip -DestinationPath artifacts/TM-005/base
dotnet build artifacts/TM-005/base/src/TeleporteMoi -c Release --output artifacts/TM-005/reference
node tests/palette.mjs --avant
node tests/atelier.mjs --reference
```

Pour refaire l’essai d’homonymie, utilisez cette commande dans une autre console, puis rappelez l’atelier depuis chacune des deux fenêtres de test. **F6** dans chaque témoin alterne son titre initial et un titre commun. **F7** décale ce témoin de 36 unités WPF. **F8** l’agrandit ou le restaure. **F9** le réduit. Pour tester le premier inventaire, réduisez les deux témoins avant de lancer l’atelier, dont un après F8. Pour provoquer un refus de taille sur la VM, appuyez sur **F11** dans le premier témoin en taille normale, puis sur **F9**. Sa largeur minimale de 1 100 unités dépasse la moitié de la zone de travail. Sélectionnez-le avec A et essayez D. Fermez les témoins après le test.

```powershell
dotnet run --project tests\Bureau.Tests -c Release --no-build -- --fenetres
```

Pour les mesures sur VM mono-écran, créez un fichier vide `TM004a-Notes.txt` et un dossier vide `TM004-Dossier` dans une zone de test. Utilisez deux fenêtres dédiées de Bloc-notes et de l’Explorateur. Depuis une autre console, `python tests/mesure.py` affiche uniquement les rectangles visibles et normaux des témoins, leur état, le retour agrandi, le rattachement au principal, le premier plan du panneau et la zone de travail. `--serie` suit les deux témoins WPF pendant une minute. La sonde n’envoie aucune commande aux applications.

La sonde clavier essaie d’inscrire puis libère aussitôt la combinaison. Une fois le panneau chargé, utilisez `python tests/clavier.py occupe` ou ajoutez `--touche Q` pour l’alternative. La sonde ne désigne pas le propriétaire de la combinaison.

Voir le [rapport TM-005](reports/TM-005_panneau_flottant_apparence_et_aide.md), les [comparaisons visuelles](reports/TM-005/README.md), le [rapport TM-004a](reports/TM-004a_fenetres_reduites_et_selection_rapide.md), le [rapport TM-004](reports/TM-004_premiere_teleportation_reelle.md), le [rapport TM-003](reports/TM-003_bureau_reel_en_lecture_seule.md), le [rapport TM-002](reports/TM-002_premier_clic_et_raccourci_global.md) et le [rapport TM-001](reports/TM-001_atelier_windows_v2.md).
