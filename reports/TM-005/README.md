# TM-005 · Comparaisons visuelles

[Rapport et mesures](../TM-005_panneau_flottant_apparence_et_aide.md) · [Notice](../../ATELIER.md) · [Maquette V3](../../maquettes/v3/Teleporte-moi-V3.html)

## Toute la fenêtre Windows

Même simulation, même écran de la VM à 100 %. Le bleu uni appartient au témoin placé derrière. Chaque prise native comprend le rectangle Windows entier et 16 pixels de témoin sur chaque côté. Le cadre et les pointillés disparaissent. Les paysages et les miniatures restent dans les cartes.

| TM-004a · 704 × 686 | TM-005 · 656 × 611 |
| --- | --- |
| ![Avant](avant.png) | ![Après](apres.png) |

| Après la commande Agrandir | Après réduction puis restauration |
| --- | --- |
| ![Agrandissement refusé](agrandissement.png) | ![Panneau restauré](rappel.png) |

## Transmission du fond

Les deux colonnes montrent le même panneau sombre devant deux couleurs successives de la fenêtre témoin. Comparez surtout les espaces entre les cartes et le haut du bandeau. De haut en bas, le curseur passe de 0 à 17 puis à 34 %. Les touches, les paysages et les boutons restent lisibles.

| Témoin noir | Témoin blanc |
| --- | --- |
| ![0 % sur noir](fond-0-noir.png) | ![0 % sur blanc](fond-0-blanc.png) |
| ![17 % sur noir](fond-17-noir.png) | ![17 % sur blanc](fond-17-blanc.png) |
| ![34 % sur noir](fond-34-noir.png) | ![34 % sur blanc](fond-34-blanc.png) |

## Apparence et aide en simulation

![Apparence sombre à 34 %](apparence.png)

Le rappel du banc est Alt + Q. La révision visible dans la rubrique Version correspond à la base de travail au moment des prises, avant le commit des preuves.

| F1 · Présentation et Version | F1 · Raccourcis et Outils |
| --- | --- |
| ![Présentation](aide-1.png) | ![Raccourcis](aide-2.png) |
| ![Version](aide-3.png) | ![Outils](aide-4.png) |

## Bureau réel alimenté par le banc synthétique

Les vues suivantes sont des rendus de la seule page WebView2. Les données proviennent de douze fenêtres fictives. À 640 puis 390 pixels CSS, la carte montre une cible à cheval sur deux écrans. La troisième rangée montre Apparence et la quatrième, les raccourcis du mode réel.

| Clair | Sombre |
| --- | --- |
| ![panneau-640-870 clair](panneau-clair-640-870.png) | ![panneau-640-870 sombre](panneau-sombre-640-870.png) |
| ![panneau-390-950 clair](panneau-clair-390-950.png) | ![panneau-390-950 sombre](panneau-sombre-390-950.png) |
| ![reglage-640-870 clair](reglage-clair-640-870.png) | ![reglage-640-870 sombre](reglage-sombre-640-870.png) |
| ![guide-640-870 clair](guide-clair-640-870.png) | ![guide-640-870 sombre](guide-sombre-640-870.png) |

### Écrans courts et DPI émulés

Les deux premières rangées sont prises à 390 × 430 pixels CSS et 150 %. Les deux suivantes sont prises à 320 × 340 et 200 %. Le texte de l’aide défile dans son cadre. La dernière rangée montre le haut du panneau au repos, entre le bandeau et les commandes fixes du bas.

| Clair | Sombre |
| --- | --- |
| ![reglage-390-430 clair](reglage-clair-390-430.png) | ![reglage-390-430 sombre](reglage-sombre-390-430.png) |
| ![guide-390-430 clair](guide-clair-390-430.png) | ![guide-390-430 sombre](guide-sombre-390-430.png) |
| ![reglage-320-340 clair](reglage-clair-320-340.png) | ![reglage-320-340 sombre](reglage-sombre-320-340.png) |
| ![guide-320-340 clair](guide-clair-320-340.png) | ![guide-320-340 sombre](guide-sombre-320-340.png) |
| ![panneau-320-340 clair](panneau-clair-320-340.png) | ![panneau-320-340 sombre](panneau-sombre-320-340.png) |

### De la sélection au retour

[Exemple à un seul écran](ecran-seul.png). Sur trois écrans, la première ligne de la deuxième page est réduite. L’aperçu ambré indique la moitié droite du troisième écran. Après D, le cadre bleu y apparaît. Z ramène la cible dans la barre des tâches.

| Sélection puis placement | Aperçu puis annulation |
| --- | --- |
| ![Liste page 2](liste-2-clair-640.png) | ![Aperçu](apercu-3-clair-640.png) |
| ![Moitié droite](droite-clair-640.png) | ![Retour à la réduction](retour-reduit-clair-640.png) |

## Témoin historique V2

Extrait des 43 paires avec le rendu antérieur de la simulation. Les changements de la V3 sont examinés séparément ci-dessus.

| V2 dans Edge | V2 dans la WebView2 de TM-004a |
| --- | --- |
| ![V2 Edge](688-clair-accueil-edge.png) | ![V2 WPF](688-clair-accueil-wpf.png) |
