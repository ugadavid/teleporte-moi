# TM-006 · La version installée face à TM-005

[Rapport de qualification](../TM-006_aide_et_livraison_Zenith_Ice.md) · [Notice](../../ATELIER.md) · [Banc de prise de vue](../../tests/livraison.mjs) · [Mesure des écarts](../../tests/comparaison.py)

Les deux colonnes utilisent **la simulation** avec Alt + Q et un fond opaque. Les sept premières paires incluent la fenêtre Windows entière, son ombre et 16 pixels d’aplat synthétique tout autour. Les deux couleurs sont imposées par émulation de la préférence système. Les images sont publiées telles que mesurées.

## Panneau principal

Aucun pixel différent sur les 442 384 pixels de chaque paire. Le fichier clair est également identique à la [prise originale de TM-005](../TM-005/apres.png).

| TM-005 · b16e2d6 | alpha-0.1.6 installée · 816f58a |
| --- | --- |
| ![Panneau clair de référence](tm005-panneau-clair.png) | ![Panneau clair après installation](alpha-panneau-clair.png) |
| ![Panneau sombre de référence](tm005-panneau-sombre.png) | ![Panneau sombre après installation](alpha-panneau-sombre.png) |

## F1 · Présentation

La nouvelle phrase d’ouverture tient sur une ligne à cette largeur. La suite du texte remonte, le bandeau et les onglets restent en place.

| TM-005 · b16e2d6 | alpha-0.1.6 installée · 816f58a |
| --- | --- |
| ![Présentation en clair de référence](tm005-presentation-clair.png) | ![Présentation en clair après installation](alpha-presentation-clair.png) |
| ![Présentation en sombre de référence](tm005-presentation-sombre.png) | ![Présentation en sombre après installation](alpha-presentation-sombre.png) |

## F1 · Raccourcis

Après défilement jusqu’en bas, le texte explique le rôle du bouton − et indique la combinaison enregistrée pour cette session. La touche fictive a disparu. Le défilement change la première ligne visible.

| TM-005 · b16e2d6 | alpha-0.1.6 installée · 816f58a |
| --- | --- |
| ![Raccourcis en clair de référence](tm005-raccourcis-clair.png) | ![Raccourcis en clair après installation](alpha-raccourcis-clair.png) |
| ![Raccourcis en sombre de référence](tm005-raccourcis-sombre.png) | ![Raccourcis en sombre après installation](alpha-raccourcis-sombre.png) |

## F1 · Version et lecture sur petit écran

La première rangée donne les métadonnées des deux exécutables. La seconde compare le contenu WebView2 seul, à 390 × 540 pixels CSS. Le texte peut défiler et le retour reste accessible.

| TM-005 · b16e2d6 | alpha-0.1.6 installée · 816f58a |
| --- | --- |
| ![Version personnelle de référence](tm005-version.png) | ![Version personnelle après installation](alpha-version.png) |
| ![Raccourcis à 390 pixels CSS de référence](tm005-etroit.png) | ![Raccourcis à 390 pixels CSS après installation](alpha-etroit.png) |
