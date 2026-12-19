# TM-005 · Panneau flottant, apparence et aide

**GO pour recette sur VM** · 19 décembre 2026 · Atelier Windows `0.5.0-atelier`

[Essai d’une minute](../ATELIER.md#essai-dune-minute) · [40 prises comparées](TM-005/README.md) · [Mandat](../missions/TM-005_panneau_flottant_apparence_et_aide.md) · [Maquette V3](../maquettes/v3/Teleporte-moi-V3.html)

Le fond laisse réellement passer la couleur de la fenêtre derrière le panneau. Le réglage va de **0 à 34 %** par pas de 1. Au clavier, le premier D sur le curseur a changé le pourcentage sans déplacer le témoin. Après Échap, le deuxième D l’a placé à droite. Z a retrouvé son cadre au pixel près.

| TM-004a | TM-005 |
| --- | --- |
| ![Fenêtre Windows et cadre pointillé](TM-005/avant.png) | ![Palette flottante sur fond témoin](TM-005/apres.png) |

## 1 · De la maquette à la fenêtre

Le dépôt était propre sur `main` à [17f1332](https://github.com/ugadavid/teleporte-moi/commit/17f1332ff087078911d77d4f84bcf2cd86a91099). Avance rapide vers [14e638a](https://github.com/ugadavid/teleporte-moi/commit/14e638a53c79bf01b6f168acbab5a46159ca4975) pour le mandat et la V3. Les maquettes et les preuves antérieures sont intactes. Essai local de la V3 dans Edge avec F2, Sombre, clic au milieu du curseur, D à 21 % puis F1 et les quatre rubriques.

- [Fenêtre WPF](../src/TeleporteMoi/MainWindow.xaml) sans cadre, fond transparent, coins libres, ombre légère dans 8 unités de chaque côté. Le panneau reste dans la barre des tâches. Le glisser part de la partie libre du bandeau. Les boutons conservent le premier clic et leurs noms accessibles. Le badge court « Bureau réel » laisse la place aux commandes. Version précise le mode complet.
- [Géométrie](../src/TeleporteMoi/FloatingPanel.cs) calculée à partir de la zone utile du moniteur, du facteur DPI de la fenêtre et des dimensions CSS à zoom 1. La largeur naturelle est de 640 pixels CSS. Le haut reste fixe tant que la vue tient sur l’écran. Recalcul au changement de DPI ou d’affichage, après glisser et au retour de réduction. C dans Apparence recentre la palette.
- [WebView2](../src/TeleporteMoi/MainWindow.xaml.cs) utilise `WebView2CompositionControl` avec `DefaultBackgroundColor` transparent. Le projet cible `net10.0-windows10.0.19041.0` pour les références Windows nécessaires. Lors des premiers essais, des changements rapides de hauteur pouvaient laisser la partie basse vide au retour de F2. La surface de composition garde désormais la hauteur utile disponible. Le Canvas la découpe et seule la fenêtre adopte la hauteur du contenu. Trois séries natives successives ont retrouvé toute la surface. Le contrôle automatique vérifie aussi le bas de la palette.
- [Feuille de style](../src/TeleporteMoi/Palette.css) avec racine transparente et mélange de la seule couleur du fond avec du transparent. Les commandes gardent leurs propres surfaces. Aucune opacité globale, image de bureau ou scène de démonstration. La simulation garde ses paysages intérieurs. Le texte composé présente un lissage différent de celui du contrôle historique.
- Le bandeau, les réglages et l’aide viennent de la V3, adaptés aux actions Windows, au mode et aux données de l’atelier. L’aide et les réglages remplacent temporairement le corps du panneau. Sur petite hauteur, le contenu défile entre les commandes fixes. Les libellés de barre se replient sur les icônes selon la largeur.

Références de mise en œuvre Microsoft sur [la composition dans WPF](https://learn.microsoft.com/microsoft-edge/webview2/platforms/wpf) et [le fond du contrôle](https://learn.microsoft.com/en-us/dotnet/api/microsoft.web.webview2.wpf.webview2compositioncontrol.defaultbackgroundcolor).

## 2 · Mesures sur la fenêtre native

Écran unique de la VM à 100 %, zone utile de **1 920 × 1 032** pixels. Le [témoin Tk](../tests/fond.py) entoure la fenêtre entière d’un aplat. Chaque PNG inclut 16 pixels supplémentaires du témoin sur chaque côté. Le banc contrôle le processus au premier plan, le cadrage et les éventuelles superpositions avant et après la prise. La galerie contient uniquement des données fictives.

| Action | Observation |
| --- | --- |
| Ouverture de la simulation | Ancienne fenêtre de 704 × 686. Nouvelle fenêtre de 656 × 611, dont 640 × 595 pour le panneau. Coins dégagés sur le témoin bleu. |
| Agrandissement et réduction | Double-clic sans effet. Commande système d’agrandissement refusée. Réduction WPF confirmée puis restauration normale. Les fichiers [initial](TM-005/apres.png), [après tentative](TM-005/agrandissement.png) et [après restauration](TM-005/rappel.png) ont la même empreinte SHA-256. |
| Clics et glisser | Windows désigne le témoin aux deux coins opposés et juste à l’extérieur, le panneau dans le bandeau et sur Fermer. Glisser de (632, 186) à (708, 242). Premier clic sur Apparence reçu. C recentre à (632, 352) pour 656 × 328. |
| Commandes intégrées | Réduire range le panneau. Alt + Q depuis le témoin le rétablit sans agrandissement. Première frappe reçue. Croix et Alt + F4 ferment l’application. Alt + ² et Alt + Q libres après fermeture. |
| Mode réel | Hauteur de 701 pixels au repos, 709 pour la liste observée, 328 pour F2 et 604 pour la présentation F1. Haut à 186 pixels. Alt + ² pendant l’aide ou les réglages puis rappel depuis un autre témoin rend la main au panneau avec la nouvelle cible. |

### Transmission et lisibilité

Même position, même panneau sombre, témoin noir puis blanc. Le [calcul](../tests/contraste.py) lit le pixel (310, 160) de chaque PNG et compare le texte principal `#ebf4ff` au fond mesuré sur blanc. Le changement de chaque canal suit le pourcentage choisi.

| Curseur | Témoin noir · RVB | Témoin blanc · RVB | Écart par canal | Contraste sur blanc |
| --- | --- | --- | --- | --- |
| 0 % | [27, 36, 49](TM-005/fond-0-noir.png) | [27, 36, 49](TM-005/fond-0-blanc.png) | 0 | 14,08 pour 1 |
| 17 % | [22, 30, 41](TM-005/fond-17-noir.png) | [65, 73, 84](TM-005/fond-17-blanc.png) | 43 | 8,20 pour 1 |
| 34 % | [18, 24, 32](TM-005/fond-34-noir.png) | [105, 111, 119](TM-005/fond-34-blanc.png) | 87 | 4,57 pour 1 |

Aucun pixel modifié dans quatre zones contrôlées couvrant la carte de sélection, une tuile, un paysage et l’icône du bandeau. Sur les 620 × 575 pixels intérieurs, aucune différence supérieure à la transmission attendue majorée de deux niveaux par canal. Le réglage 0 % y donne zéro différence.

J’ai retenu un seuil de 4,5 pour 1 pour le texte courant. Le calcul en sombre sur blanc prédit 3,80 à 40 %, 4,44 à 35 % et 4,62 à 34 %. En clair sur noir, il prédit 5,81 à 34 %. Le résultat natif de 4,57 justifie le plafond de 34 %. Cette mesure porte sur le texte principal et les zones indiquées. Elle ne constitue pas un audit de chaque état ou de chaque glyphe.

## 3 · Apparence, aide et clavier

- **Préférences.** Système suit le changement clair/sombre émulé. Les deux choix forcés résistent à la préférence opposée. Le thème est injecté dans l’en-tête du document avant affichage. Tab, Q, D et flèche gauche pilotent le curseur. Redémarrage relu en sombre à 3 %, Réinitialiser revient à Système et 0 %. Une entrée à 101 % redémarre avec ces valeurs sûres. [Le fichier local](../src/TeleporteMoi/Appearance.cs) contient seulement le thème et le pourcentage. La VM est laissée sur Système et 0 %.
- **Aide locale.** Présentation, Raccourcis, Version et Outils parcourus avec F1 et les chiffres. Q et D changent de rubrique. W et S font défiler. Le mode réel explique les réductions, la pagination et F5. La simulation distingue ses commandes exclusives. Le libellé vient de l’inscription du raccourci. Contrôles avec Alt + ² et Alt + Q, puis diagnostic d’indisponibilité simulé sur le pont de test.
- **Isolation.** [Interception de la frappe](../src/TeleporteMoi/Palette.js) avant les commandes du panneau et barrière côté hôte. Ouvrir une vue vide les intentions en attente. Enchaînement F1, F2 et Échap avec chiffres, Q, D, Z, Espace, Entrée et F5 sans nouvelle opération sur le témoin. Retour au bouton Q de la famille W, écran 3 encore préparé. Retour à la page 2 de la liste avec le focus conservé. F5 fonctionne encore après la fermeture. Le banc de F5 suspendu vérifie aussi qu’une séquence D, 1, D, Z interrompue par F1 ne déclenche aucune demande.
- **Page locale.** [Document composé en mémoire](../src/TeleporteMoi/DesktopPage.cs) après vérification de l’empreinte de la V2 autonome. Navigation restreinte, autres requêtes refusées, page sans cache, objets hôtes interdits. Messages bornés et origine contrôlée. La simulation ne construit aucun fournisseur du bureau Windows. Les historiques restent en mémoire.

### Deux témoins Windows, mesures sans capture personnelle

| Séquence | Résultat observé |
| --- | --- |
| Lanceur Release, puis Alt + ² depuis Orion | Aucune cible au démarrage. Orion sélectionné au rappel, cadre visible (121, 131, 521, 383). |
| F2, Tab trois fois, D | 0 → 1 %. Orion garde exactement son cadre. Lyre reste réduite. |
| Échap, D, Z | Orion passe à (960, 0, 960, 1 032) puis retrouve (121, 131, 521, 383). |
| S, F2, retour à 0 %, F1, Z | Orion reste agrandi sur (0, 0, 1 920, 1 032). Le panneau garde sa largeur. Échap puis Z rend à Orion sa taille et sa position. |
| Lyre réduite avant le lancement, A puis numéro au pavé | La sélection seule la laisse réduite. Espace rétablit (1 167, 275, 521, 383). Z la réduit à nouveau. D puis Z rapprochés retrouvent aussi l’état réduit avec le rectangle de restauration (1 160, 275, 535, 390). |
| Rappel depuis Orion après réduction du panneau dans F1 | Orion redevient la cible. Aucun réveil de Lyre. Aucun déplacement involontaire observé. |

## 4 · Reproduction et limites

[Commandes de compilation et de recette](../ATELIER.md#compiler-et-contrôler). Release sans erreur ni avertissement. SDK .NET 10.0.404, runtime .NET 10.0.15, WPF 10.0.15-servicing.26529.108, SDK WebView2 1.0.4370.26, runtime 159.0.4402.55. L’édition d’atelier prend le numéro logiciel **0.5.0-atelier** dans le [projet](../src/TeleporteMoi/TeleporteMoi.csproj). Date UTC de construction et révision viennent de l’assembly. La prise Version montre la base `14e638a` avant commit des preuves. La révision change à la reconstruction. Lucide 1.8.0 conserve les notices ISC et MIT de la V2.

| Banc | Résultat |
| --- | --- |
| [Bureau.Tests](../tests/Bureau.Tests/Program.cs) | 14 placements, Espace, retours, réductions depuis normale ou agrandie et refus sur 1, 2 et 3 écrans synthétiques. Identités et projections jusqu’à 10 écrans. Document altéré rejeté. Bornage et recentrage avec changement de moniteur et DPI 125, 150 et 200 %. |
| [Bureau WebView2](../tests/bureau.mjs) | Carte et liste en clair/sombre à 640, 390 et 320 pixels CSS. Écart de projection maximal de 0,0292 pixel CSS. Premier clic, première frappe, aperçu, répétition, pagination pendant F5, inversion, ligne absente, fermeture et refus. |
| [Simulation actuelle](../tests/atelier.mjs) | 42 placements sur 42, six ordres et 18 choix après permutation. Favoris, saisie, échange, récupération, défilement, annulations et clic à travers une miniature. |
| [Référence V2](../tests/vues.mjs) | Comparaison indépendante entre Edge et l’ancienne simulation WebView2 conservée avant modification. 19 icônes, 43 paires et 0 pixel différent sur 15 819 484. La V3 est évaluée séparément dans la galerie. |
| [Palette](../tests/palette.mjs) | Rendus clair et sombre en 640 × 870 et 390 × 950 à 100 %, 390 × 430 à 150 % et 320 × 340 à 200 %. Vérification des largeurs, du défilement et de l’accès à Fermer. |

**Limites de la VM.** Un seul écran effectif. Les écrans supplémentaires, le retrait d’un moniteur, les hauts DPI et la bascule de préférence système sont couverts par calcul ou émulation. Aucun débranchement physique ni changement de configuration de Windows. Le contrôle des clics aux coins utilise la destination renvoyée par Windows avec `WindowFromPoint`. La commande système d’agrandissement a été envoyée directement au panneau du banc. Les variantes de menu du shell et les raccourcis système d’ancrage n’ont pas été parcourus séparément. Pas de conflit réel de raccourcis provoqué. Aucun contrôle image par image du démarrage sur d’autres GPU.

**Arrêt à TM-005.** Témoins fermés, raccourcis libérés, Release de recette sur la VM. Aucun installateur, transfert ou livraison finale.
