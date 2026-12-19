# Téléporte-moi ! · Atelier Windows V2

Double-cliquez sur [Lancer-Teleporte-moi.cmd](Lancer-Teleporte-moi.cmd) à la racine du clone compilé. Sur CODEX_VM, la build Release est prête. Le lanceur retrouve l’exécutable depuis son propre dossier. L’exécutable retrouve le document HTML à côté de lui.

**Essai en 30 secondes.** Attendez de voir les trois écrans. Sans cliquer, appuyez sur la touche `3` de la rangée haute AZERTY, sans Maj. Relâchez-la et marquez une pause. Un contour en pointillé apparaît à gauche du troisième écran. Tapez `D` pour déplacer l’Explorateur à droite sur le 3, puis `Z` pour revenir à gauche sur le 2. `Échap` revient en arrière. Fermez la fenêtre avec la croix ou `Alt+F4`.

La simulation reste ouverte après une action. Seuls les écrans et fenêtres dessinés dans le panneau changent. Les favoris créés disparaissent à la fermeture. Le défilement donne accès aux vues longues.

## Compiler depuis la racine du dépôt

Utilisez Windows avec le SDK .NET 10, le runtime .NET Desktop 10 et le runtime Microsoft Edge WebView2 Evergreen. Le SDK et la restauration NuGet ne servent qu’à la compilation. La première restauration nécessite un accès à NuGet ou un cache déjà rempli.

```powershell
dotnet build src\TeleporteMoi -c Release
.\Lancer-Teleporte-moi.cmd
```

La VM utilise le SDK .NET 10.0.404, Windows Desktop 10.0.15, le paquet Microsoft.Web.WebView2 1.0.4370.26 et le runtime WebView2 159.0.4402.55.

Le [projet WPF](src/TeleporteMoi/TeleporteMoi.csproj) copie le [document autonome](maquettes/v2/teleporte-moi-v2-autonome.html) tel quel. Ce fichier contient la simulation, les 19 icônes Lucide 1.8.0 et les notices ISC et MIT. L’atelier fonctionne localement sans serveur. WebView2 utilise un profil distinct sous `%LOCALAPPDATA%\TeleporteMoi\AtelierV2` et la navigation InPrivate.

## Rejouer les contrôles

Les tests demandent aussi Edge, Node.js 24 et Python 3 avec Pillow. Si Edge est ailleurs que dans son dossier standard, définissez `EDGE_EXE` avec le chemin de `msedge.exe`.

```powershell
node tests/atelier.mjs
```

Le script démarre deux instances de test isolées. Il utilise le protocole DevTools sur des ports locaux temporaires réservés à ces instances. Il contrôle les empreintes, les interactions et les rectangles réellement rendus, puis compare les captures PNG. Les fichiers de test restent dans `artifacts/`, exclu de Git. Ajoutez `--pause` pour garder les deux vues ouvertes jusqu’à Entrée. Les tests de frappe Windows et de relance se font séparément avec le lanceur.

Voir le [rapport TM-001](reports/TM-001_atelier_windows_v2.md) pour les résultats, les images et les points à confirmer.
