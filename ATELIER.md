# Téléporte-moi ! · Atelier Windows V2

Double-cliquez sur [Lancer-Teleporte-moi.cmd](Lancer-Teleporte-moi.cmd) à la racine du clone compilé. Sur CODEX_VM, la build Release est prête. Attendez l’apparition du panneau **Bureau réel · Déplacement**. Le premier relevé affiche les écrans et les fenêtres de votre session, sans choisir de cible.

## Essai d’une minute

1. Ouvrez une fenêtre de Bloc-notes en taille normale. Placez-la librement sur l’écran de la VM.
2. Depuis Bloc-notes, faites **Alt gauche + ²** (la touche à gauche du 1 sur AZERTY français), puis relâchez. Le bandeau doit désigner cette fenêtre. Vérifiez le contour bleu sur la carte.
3. Appuyez sur **D**. Bloc-notes occupe la moitié droite de la zone de travail et le panneau garde le clavier. **Z** doit rendre à Bloc-notes sa position et ses dimensions de départ.
4. Essayez **D**, **Q**, **Z**, **Z** sans pause imposée. Vous devez retrouver à nouveau le point de départ.
5. Avec un seul écran, essayez **3**, **D**. Le panneau signale l’écran absent et la fenêtre reste immobile. **Échap** efface cette préparation. Refaites **Alt + ²** pour ranger le panneau.

## Lire le panneau

Les placements agissent immédiatement sur la seule cible sélectionnée, sans confirmation. Le bleu suit sa position observée. Le pointillé ambré indique un aperçu. Survolez une tuile ou donnez-lui le focus pour prévisualiser. Retirez le pointeur pour effacer cet aperçu. Un clic unique, Entrée sur la tuile ou sa touche exécute le placement.

| Geste | Effet dans le panneau |
| --- | --- |
| Alt + ² | Réduit le panneau actif. Depuis une autre application, le rappelle avec la fenêtre d’origine et la famille Essentiels. |
| A ou clic sur le bandeau | Ouvre ou referme la liste. Une ligne bleue repère la cible. Le contour pointillé indique le focus. |
| 1 à 9 dans la liste | Choisit une ligne de la page, rangée haute sans Maj ou pavé numérique. « N° » identifie la fenêtre dans la session, même en cas d’homonymie. |
| Q / D dans la liste | Page précédente / suivante. Tab et Entrée ou un clic fonctionnent aussi. Échap abandonne le choix. |
| Chiffre d’écran ou clic sur la carte | Prépare la destination sans déplacer. Par défaut, le placement utilise l’écran de la cible. Au-delà de neuf écrans, utilisez Tab et Entrée sur les légendes. |
| B / W / T | Choisit une famille de placements, sans action sur la fenêtre. |
| Espace | Garde la disposition relative sur l’écran choisi. Sur le même écran, rien ne change. |
| Échap | Abandonne la liste ou efface la préparation et revient aux Essentiels. |
| Z ou Annuler | Revient d’un pas sur la cible courante. Chaque fenêtre a son historique de session. |
| F5 ou Actualiser | Relit le bureau sans déplacer. Un changement extérieur de géométrie ou d’écrans invalide les retours devenus incompatibles. |
| Alt + F4 ou croix | Ferme l’atelier, oublie les historiques et libère son raccourci. Les déplacements réalisés restent en place. |

| Famille | Q | S | D | F | G | C |
| --- | --- | --- | --- | --- | --- | --- |
| B · Essentiels | Moitié gauche | Agrandir | Moitié droite | Normal | — | Centrer |
| W · Quarts | Haut gauche | Haut droit | Bas gauche | Bas droit | — | — |
| T · Tiers | Tiers gauche | Tiers central | Tiers droit | Deux tiers gauche | Deux tiers droit | — |

**Normal** reprend la position normale du début de la série. **Centrer** conserve les dimensions actuelles dans la limite de la zone utile. Depuis une fenêtre agrandie, il prend les dimensions de restauration.

La numérotation de l’atelier suit les positions de gauche à droite puis de haut en bas à abscisse égale. Elle peut différer des Paramètres Windows. Une fenêtre à cheval peut apparaître sur plusieurs écrans avec une seule ligne dans la liste. Elle est rattachée à l’écran qui en contient la plus grande partie. Un écran demandé absent bloque le placement jusqu’à un choix valide ou Échap.

Une fenêtre réduite ou hors écran reste identifiable. Rétablissez-la vous-même avant de la rappeler. Si une application refuse une taille, relisez le bandeau et la carte. Un retour reste proposé si un déplacement partiel peut être annulé. En cas de doute, utilisez F5 ou A. Les favoris, la mémorisation, les échanges, la récupération et l’ordre personnalisé sont indisponibles en mode réel.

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

Le [projet WPF](src/TeleporteMoi/TeleporteMoi.csproj) copie le [document autonome](maquettes/v2/teleporte-moi-v2-autonome.html) tel quel. L’atelier utilise son graphisme et ses 19 icônes Lucide avec leurs notices. WebView2 utilise un profil distinct sous `%LOCALAPPDATA%\TeleporteMoi\AtelierV2` et la navigation InPrivate. Aucun serveur à lancer.

Fermez l’atelier pour les tests. Ils demandent aussi Edge, Node.js 24 et Python 3 avec Pillow. Si nécessaire, définissez `EDGE_EXE` avec le chemin de Edge.

```powershell
dotnet build tests\Bureau.Tests -c Release
dotnet run --project tests\Bureau.Tests -c Release --no-build
python tests/clavier.py libre
node tests/bureau.mjs
node tests/atelier.mjs
python tests/clavier.py libre
python tests/clavier.py libre --touche Q
```

Le [banc .NET](tests/Bureau.Tests/Program.cs) contrôle les identités et les projections. [bureau.mjs](tests/bureau.mjs) lance uniquement le fournisseur synthétique du banc pour tester la nouvelle vue. [atelier.mjs](tests/atelier.mjs) lance explicitement la simulation et son témoin Edge pour comparer 43 paires de captures. Ces deux scripts réservent des ports de diagnostic temporaires aux seuls profils de test. Les sorties restent sous `artifacts/TM-004/`, exclu de Git. Ne branchez pas ces outils de capture sur une session réelle.

Pour refaire l’essai d’homonymie, utilisez cette commande dans une autre console, puis rappelez l’atelier depuis chacune des deux fenêtres de test. **F6** dans chaque témoin alterne son titre initial et un titre commun. **F7** décale ce témoin de 36 unités WPF. **F8** l’agrandit ou le restaure. Fermez les témoins après le test.

```powershell
dotnet run --project tests\Bureau.Tests -c Release --no-build -- --fenetres
```

Pour les mesures sur VM mono-écran, créez un fichier vide `TM004-Notes.txt` et un dossier vide `TM004-Dossier` dans une zone de test. Utilisez deux fenêtres dédiées de Bloc-notes et de l’Explorateur. Depuis une autre console, `python tests/mesure.py` affiche uniquement les rectangles des témoins, leur état et la zone de travail. `--serie` suit les deux témoins WPF pendant une minute. La sonde n’envoie aucune commande aux applications.

La sonde clavier essaie d’inscrire puis libère aussitôt la combinaison. Une fois le panneau chargé, utilisez `python tests/clavier.py occupe` ou ajoutez `--touche Q` pour l’alternative. La sonde ne désigne pas le propriétaire de la combinaison.

Voir le [rapport TM-004](reports/TM-004_premiere_teleportation_reelle.md), le [rapport TM-003](reports/TM-003_bureau_reel_en_lecture_seule.md), le [rapport TM-002](reports/TM-002_premier_clic_et_raccourci_global.md) et le [rapport TM-001](reports/TM-001_atelier_windows_v2.md).
