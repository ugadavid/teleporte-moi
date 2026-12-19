# TM-007 · Le renard en images

[Rapport de qualification](../TM-007_renard_demarrage_et_zone_de_notification.md) · [Maquette approuvée](../../installer/Renard/TeleporteMoi-Apercu.png) · [Notice](../../ATELIER.md)

Les captures du panneau utilisent la simulation livrée ou le fournisseur fictif du banc. Les preuves de l’assistant montrent sa zone cliente. Les gestes sur les fenêtres Windows réelles sont consignés dans le rapport sans capture du bureau.

## Assistant français installé à 100 %

| Bienvenue | Option Bureau |
| --- | --- |
| ![Portail et texte d’accueil](assistant-accueil.png) | ![Portrait et option décochée](assistant-options.png) |
| **Progression** | **Fin** |
| ![Extraction en cours](assistant-progression.png) | ![Fin avec les commandes du renard](assistant-fin.png) |

Les variantes [portail](../../installer/Renard/Assistant/Portail-150.png) et [portrait](../../installer/Renard/Assistant/Renard-150.png) à 150 % ont été examinées séparément. La VM est restée à 100 %. Les commandes, les polices et la barre de progression sont celles d’Inno et de Windows. La planche montre deux formats de page, l’assistant réel conserve ses dimensions en cours d’installation.

## Panneau de simulation installé avant et après

| alpha-0.1.6 | alpha-0.1.6.1 |
| --- | --- |
| ![Clair avant](tm006-panneau-clair.png) | ![Clair avec le renard](alpha-panneau-clair.png) |
| ![Sombre avant](tm006-panneau-sombre.png) | ![Sombre avec le renard](alpha-panneau-sombre.png) |

Sur les PNG natifs de 688 × 643, le rectangle des écarts commence en (36, 33) et se termine avant (78, 75). Il comprend l’ombre de l’ancienne tuile. Les deux thèmes comptent chacun 1 534 pixels différents. Aucun changement détecté en dehors de ce rectangle sur ces deux vues.

## Apparence, préférences et aide

| Apparence avec accès F3 | Préférences à 150 % |
| --- | --- |
| ![F2 sur données synthétiques](apparence.png) | ![F3 à 390 × 430 CSS, échelle émulée](preferences-150.png) |
| **F3 clair** | **F3 sombre** |
| ![Premier focus clair](alpha-f3-clair.png) | ![Premier focus sombre](alpha-f3-sombre.png) |
| **Raccourcis** | **Fabrication** |
| ![Rappel alternatif dans F1](alpha-raccourcis-clair.png) | ![Version et SHA court dans F1](alpha-version.png) |

Les deux premières images proviennent du banc de mise en page WebView2 sur données synthétiques. Les suivantes sont celles de la simulation installée. La mention « Essai temporaire » y signale l’isolation des réglages. [Vue étroite de l’aide](alpha-etroit.png) à 390 × 540 CSS.

## Shell Windows et menu

![Icônes extraites du Shell](icones.png)

De gauche à droite, le Shell fournit l’ICO de référence, l’application, le Setup, le retrait, le raccourci Démarrer et celui du Bureau. Les lignes montrent 16 puis 32 pixels sur blanc et bleu nuit. Les flèches des deux liens viennent de Windows.

![Menu natif du renard](menu.png)

Le menu Win32 du produit est ouvert à sa position de test sur le banc. La [sonde de notification](../../tests/notification.ps1) interroge séparément l’icône du produit installé, panneau visible puis masqué, et après sortie.

## Reproduire sur une VM de recette

- Suivre les [commandes de l’atelier](../../ATELIER.md) pour les témoins, la simulation avant et après, les comparaisons et les placements. Pour les captures, isoler les réglages et tenir le pointeur hors du panneau. Vérifier les PNG avant partage.
- Dans l’assistant interactif à 100 %, exécuter `python tests/assistant.py accueil`, puis les variantes `options`, `progression` et `fin` aux étapes correspondantes. Le contrôle porte sur l’assistant au premier plan. La progression ne dure que quelques secondes.
- Avec les deux raccourcis installés, lancer `./tests/renard.ps1 -Build <dossier-de-fabrication>`. La sonde recherche les dix images de l’ICO dans chaque PE, puis demande les icônes au Shell sans modifier le cache.
- Dans PowerShell, panneau visible, mémoriser localement `$h = (Get-Process TeleporteMoi).MainWindowHandle.ToInt64()`. Exécuter `./tests/notification.ps1 -Handle $h` aux trois étapes. Le second identifiant est un témoin négatif.
- Application fermée, lancer `dotnet run --project tests/Bureau.Tests -c Release --no-build -- --discret`. Rappeler par **Alt + ²**. **F9** ouvre le menu natif dans la fenêtre du banc. La commande `python tests/menu.py` enregistre uniquement ce menu à 100 %. Essayer Échap, P, A, I, O et Q en rouvrant le menu. Le test [Resident.cs](../../tests/Bureau.Tests/Resident.cs) reproduit en mémoire les événements du Shell et l’arrivée de frappes avant WebView2.
- Pour le conflit, exécuter `python tests/clavier.py libre --conflit` sur un poste de test libre. Pendant les 45 secondes de réservation, ouvrir la version installée, la relancer depuis Démarrer et vérifier l’avertissement. Quitter, attendre la libération du témoin et contrôler avec `python tests/clavier.py libre`. Le conflit utilise un processus différent du produit.
- Les mesures de premier plan de `python tests/mesure.py --focus` durent trois secondes et n’affichent que les catégories prédéfinies. Utiliser uniquement des témoins vides nommés TM007-Notes et TM007-Dossier.
