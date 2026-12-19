# Téléporte-moi ! · Atelier Windows V2

Double-cliquez sur [Lancer-Teleporte-moi.cmd](Lancer-Teleporte-moi.cmd) à la racine du clone compilé. Sur CODEX_VM, la build Release est prête. Attendez l’apparition des trois écrans fictifs. L’atelier reste ouvert après chaque placement.

## Rappeler et ranger le panneau

Utilisez **Alt gauche + ²**, la touche à gauche du `1` sur l’AZERTY français. Depuis une autre application, cet accord rappelle l’atelier. Au premier plan, il le réduit dans la barre des tâches. Relâchez les touches avant de saisir une commande. La sélection, le nom en cours de saisie, les favoris et les annulations restent disponibles.

**Deux essais rapides**

1. Depuis Bloc-notes, faites `Alt + ²`, relâchez, puis tapez successivement `3` sans Maj, `D` et `Z`. Le contour en pointillé apparaît sur le 3. L’Explorateur passe à droite sur le 3 puis revient à gauche sur le 2. Refaites `Alt + ²` pour ranger le panneau.
2. Depuis un accueil neuf, appuyez 15 fois sur Tab pour atteindre **Normal**. Cliquez une seule fois dans la miniature Chrome du 3. L’écran 3 doit être sélectionné immédiatement. L’Explorateur reste à gauche sur le 2 jusqu’au choix du placement.

`Échap` revient en arrière ou abandonne la sélection. La croix et `Alt+F4` quittent l’atelier, libèrent son raccourci et effacent les favoris de la session. Seule la fenêtre de l’atelier change réellement d’état. Les placements restent simulés.

### Choisir une autre combinaison

Fermez l’atelier, puis lancez cette commande depuis la racine du dépôt dans PowerShell pour utiliser **Alt + Q**.

```powershell
.\Lancer-Teleporte-moi.cmd --raccourci Alt+Q
```

Remplacez Q par une lettre de A à Z disponible sur votre clavier. Ce choix vaut pour ce lancement. Le double-clic sans option reprend `Alt+²`. Si vous changez de disposition, relancez l’atelier. Les deux touches `2` sont distinctes de `²`.

Si une combinaison est invalide ou déjà occupée, un message explique comment la changer. Validez avec Entrée et utilisez la barre des tâches. Une seconde instance ne reprend pas la combinaison de la première. Si Windows refuse la mise au premier plan, utilisez également la barre des tâches.

## Compiler depuis la racine du dépôt

Utilisez Windows avec le SDK .NET 10, le runtime .NET Desktop 10 et le runtime Microsoft Edge WebView2 Evergreen. Le SDK et la restauration NuGet ne servent qu’à la compilation. La première restauration nécessite un accès à NuGet ou un cache déjà rempli.

```powershell
dotnet build src\TeleporteMoi -c Release
.\Lancer-Teleporte-moi.cmd
```

La VM utilise le SDK .NET 10.0.404, Windows Desktop 10.0.15, le paquet Microsoft.Web.WebView2 1.0.4370.26 et le runtime WebView2 159.0.4402.55.

Le [projet WPF](src/TeleporteMoi/TeleporteMoi.csproj) copie le [document autonome](maquettes/v2/teleporte-moi-v2-autonome.html) tel quel. Ce fichier contient la simulation, les 19 icônes Lucide 1.8.0 et les notices ISC et MIT. Dans WebView2, une règle CSS de l’hôte confie le pointage au bouton de chaque écran pour que le remplacement des dessins ne perde plus le clic. L’atelier fonctionne localement sans serveur. WebView2 utilise un profil distinct sous `%LOCALAPPDATA%\TeleporteMoi\AtelierV2` et la navigation InPrivate.

## Rejouer les contrôles

Fermez les instances de l’atelier avant les tests. Ils demandent aussi Edge, Node.js 24 et Python 3 avec Pillow. Si Edge est ailleurs que dans son dossier standard, définissez `EDGE_EXE` avec le chemin de `msedge.exe`.

```powershell
python tests/clavier.py libre
node tests/atelier.mjs
python tests/clavier.py libre
```

Le script Node démarre deux instances de test isolées. Il utilise le protocole DevTools sur des ports locaux temporaires réservés à ces instances. Il contrôle les empreintes, les clics, les interactions et les rectangles réellement rendus, puis compare 43 paires de captures PNG. Les fichiers restent dans `artifacts/TM-002/`, exclu de Git. Ajoutez `--pause` pour garder les deux vues ouvertes jusqu’à Entrée.

La sonde Python vérifie la disponibilité de la combinaison par un essai d’inscription immédiatement libéré en cas de succès. Une fois le panneau ouvert avec le lanceur, utilisez `python tests/clavier.py occupe`. Pour l’alternative, ajoutez `--touche Q`. La sonde ne désigne pas le propriétaire de la combinaison. Vérifiez le rappel depuis Bloc-notes puis la libération après fermeture.

Voir le [rapport TM-002](reports/TM-002_premier_clic_et_raccourci_global.md) pour les résultats et le [rapport TM-001](reports/TM-001_atelier_windows_v2.md) pour l’état d’origine.
