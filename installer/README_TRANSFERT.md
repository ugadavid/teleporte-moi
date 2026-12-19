# Téléporte-moi ! · alpha-0.1.6 · Édition personnelle

## Avant de lancer

Copiez manuellement le dossier complet `TeleporteMoi-alpha-0.1.6-ZI` sur Zenith Ice. Il contient l’installateur, le manifeste, cette notice et les sommes SHA-256. Dans PowerShell ouvert dans la copie, comparez le premier résultat à la valeur communiquée séparément par Codex, puis vérifiez les trois fichiers.

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath '.\TeleporteMoi Setup.exe' | Format-List Hash
Get-Content -LiteralPath .\SHA256SUMS.txt | ForEach-Object {
    $hash, $name = $_ -split '  ', 2
    if ((Get-FileHash -Algorithm SHA256 -LiteralPath $name).Hash -ne $hash) { throw "Écart pour $name" }
    "OK · $name"
}
```

En cas d’écart, arrêtez-vous et vérifiez la copie. Le paquet personnel est **non signé**. Respectez les protections de Windows. Si le lancement est bloqué, relevez le message et arrêtez l’essai.

## Installer et lancer

Sur Windows 11 x64, fermez toute instance précédente, puis ouvrez **TeleporteMoi Setup.exe**. L’installation française concerne le compte courant. Le raccourci Bureau est facultatif. .NET 10 et WPF sont inclus. Si le runtime Microsoft Edge WebView2 Evergreen manque, installez la [version x64 officielle](https://developer.microsoft.com/microsoft-edge/webview2/#download) et relancez le Setup.

Dans le menu Démarrer, ouvrez **Téléporte-moi !**. Au départ, le mode Bureau réel n’impose aucune cible. **F1 → 3** affiche la version et la révision courte à comparer à `sourceRevision` du manifeste.

## Première minute sur trois écrans

1. Sur l’écran de départ, ouvrez un Bloc-notes vide en taille normale. Appuyez sur **Alt gauche + ²** (à gauche du 1). Vérifiez la cible et les trois écrans. Leur numérotation peut différer de celle de Windows.
2. Choisissez un autre écran, par exemple **3** sans Maj, puis **D**. Seul le Bloc-notes doit rejoindre sa moitié droite. **Z** doit lui rendre son écran, sa taille et sa position de départ.
3. Essayez **2 → Q → Z** en adaptant les numéros. Vérifiez la barre des tâches et les différences d’échelle. Réduisez le témoin, ouvrez le panneau et essayez **A → numéro de ligne → écran → Espace → Z**. Le retour doit le réduire à nouveau.
4. Essayez **F2 → C** pour recentrer et les thèmes sur vos fonds habituels. **Échap** revient au panneau. **F1 → 2** montre vos raccourcis. Réduisez avec le rappel, puis rappelez depuis une autre fenêtre témoin.

Si un écran manque ou si le retour est incohérent, suspendez les essais sur les fenêtres de travail et notez la séquence avec le témoin.

## Rappel, fermeture et retrait

Le bouton − du bandeau réduit le panneau dans la barre des tâches. **Alt + ²** réduit le panneau actif et le rappelle depuis une autre application tant qu’il tourne et que le raccourci est disponible. En cas de conflit, utilisez la barre des tâches. Fermez l’instance avant d’essayer un autre rappel dans PowerShell.

```powershell
& "$env:LOCALAPPDATA\Programs\TeleporteMoi\TeleporteMoi.exe" --raccourci Alt+Q
```

Le choix vaut pour ce lancement. L’option `--simulation` utilise uniquement des fenêtres fictives. La croix et **Alt + F4** quittent l’application et libèrent le raccourci. Les déplacements effectués restent en place.

Pour retirer le programme, fermez-le puis ouvrez **Paramètres → Applications → Applications installées → Téléporte-moi ! → Désinstaller**. Le thème et le pourcentage restent dans `%LOCALAPPDATA%\TeleporteMoi\apparence.json`. Le profil local WebView2 dans `%LOCALAPPDATA%\TeleporteMoi\AtelierV2` et le runtime partagé restent sur le poste. L’historique des déplacements disparaît à la fermeture.
