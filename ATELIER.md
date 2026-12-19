# Téléporte-moi ! · Atelier Windows V2

Double-cliquez sur [Lancer-Teleporte-moi.cmd](Lancer-Teleporte-moi.cmd) à la racine du clone compilé. Sur CODEX_VM, la build Release est prête. Attendez l’apparition du panneau **Bureau réel · Lecture seule**. Le premier relevé affiche les écrans et les fenêtres de votre session, sans choisir de cible.

## Essai d’une minute

1. Ouvrez deux **fenêtres** de Bloc-notes, par exemple « Orion » et « Lyre ». Deux onglets d’une même fenêtre partagent une seule entrée.
2. Placez-vous dans la première. Faites **Alt gauche + ²** (la touche à gauche du 1 sur AZERTY français), puis relâchez. Vérifiez le titre dans le bandeau et le contour bleu sur la carte.
3. Refaites **Alt + ²** pour ranger le panneau. Passez à la seconde fenêtre et rappelez-le. Le titre doit suivre. En cas d’homonymie, regardez le numéro après « N° ».
4. Appuyez sur **A**, puis sur le chiffre de la première fenêtre, sans Maj. Seule la cible du panneau change. Faites **A**, **Échap**, puis **F5**. La sélection doit rester la même tant que la fenêtre existe.
5. Essayez **1**, **W**, **Q** pour prévisualiser le quart supérieur gauche. **Échap** efface le tracé ambré. Rangez le panneau et vérifiez que les fenêtres n’ont pas bougé.

## Lire le panneau

| Geste | Effet en lecture seule |
| --- | --- |
| Alt + ² | Au premier plan, réduit le panneau. Depuis une autre application, le rappelle et reprend la fenêtre d’origine si elle est identifiable. |
| A ou clic sur le bandeau | Ouvre ou referme la liste. La cible a un fond bleu. Le focus clavier a un contour en pointillé. |
| 1 à 9 dans la liste | Choisit la ligne portant cette touche sur la page courante. Le numéro de session après « N° » reste attaché à la fenêtre entre les relevés. |
| Q / D dans la liste | Page précédente / suivante. Tab et Entrée ou un clic fonctionnent aussi. Échap abandonne le choix. |
| F5 ou Actualiser | Relit le bureau sans prendre le panneau pour cible. Une fenêtre fermée disparaît. Il n’y a pas de surveillance continue. |
| Chiffre d’écran, puis B / W / T et touche du placement | Aperçu des essentiels, quarts ou tiers. Les positions relevées restent intactes. Au-delà de neuf écrans, utilisez Tab et Entrée sur les légendes. |
| Alt + F4 ou croix | Ferme l’atelier et libère son raccourci. |

L’atelier numérote les écrans de gauche à droite, puis de haut en bas à abscisse égale. Ces numéros peuvent différer de ceux des Paramètres Windows. Survolez une légende pour voir la zone de travail. Une fenêtre à cheval peut apparaître sur plusieurs écrans avec une seule ligne dans la liste. Une fenêtre réduite ou hors écran reste sélectionnable sans miniature visible.

Le bandeau indique l’application, le numéro de session, l’écran de rattachement s’il est connu et l’état. Le titre est consultable au survol. Les commandes grisées sont indisponibles en lecture seule. La carte est dessinée à partir des dimensions. Les titres restent locaux et ne doivent pas apparaître dans les captures partagées.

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

Le [banc .NET](tests/Bureau.Tests/Program.cs) contrôle les identités et les projections. [bureau.mjs](tests/bureau.mjs) lance uniquement le fournisseur synthétique du banc pour tester la nouvelle vue. [atelier.mjs](tests/atelier.mjs) lance explicitement la simulation et son témoin Edge pour comparer 43 paires de captures. Ces deux scripts réservent des ports de diagnostic temporaires aux seuls profils de test. Les sorties restent sous `artifacts/TM-003/`, exclu de Git. Ne branchez pas ces outils de capture sur une session réelle.

Pour refaire l’essai d’homonymie, utilisez cette commande dans une autre console, puis rappelez l’atelier depuis chacune des deux fenêtres de test. **F6** dans chaque témoin alterne son titre initial et un titre commun. Fermez les témoins après le test.

```powershell
dotnet run --project tests\Bureau.Tests -c Release --no-build -- --fenetres
```

La sonde Python essaie d’inscrire puis libère aussitôt la combinaison. Une fois le panneau chargé, utilisez `python tests/clavier.py occupe` ou ajoutez `--touche Q` pour l’alternative. La sonde ne désigne pas le propriétaire de la combinaison.

Voir le [rapport TM-003](reports/TM-003_bureau_reel_en_lecture_seule.md), le [rapport TM-002](reports/TM-002_premier_clic_et_raccourci_global.md) et le [rapport TM-001](reports/TM-001_atelier_windows_v2.md).
