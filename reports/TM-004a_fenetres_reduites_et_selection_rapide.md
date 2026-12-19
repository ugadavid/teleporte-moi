# TM-004a · Fenêtres réduites et sélection rapide

**19 décembre 2026 · CODEX_VM · GO pour recette sur VM**

La première ligne de la page 2 désigne bien la n° 10 pendant F5. Elle reste réduite jusqu’au placement. D la place à droite, Z la remet dans la barre des tâches et Espace retrouve la disposition de départ. Le contrôle physique sur plusieurs écrans reste à faire. La validation définitive appartient à David.

[Essai d’une minute](../ATELIER.md) · [Comparaisons côte à côte](TM-004a/README.md) · [Mandat](../missions/TM-004a_fenetres_reduites_et_selection_rapide.md)

## Le défaut de cible, avant et après

Départ sur `main` propre, avance rapide de [045e99d](https://github.com/ugadavid/teleporte-moi/commit/045e99d63c0c6a8fccdb1f12ac4de0bc3463fb62) à `89d927a`. Première étape avant de modifier le produit, ajout d’une barrière au deuxième relevé de [Bureau.Tests](../tests/Bureau.Tests/Program.cs). Le [pilote WebView2](../tests/bureau.mjs) ouvre la liste depuis la n° 2, déclenche F5 et attend le signal de blocage. Il envoie les gestes puis libère la lecture, ou libère d’abord pour le cas témoin. Les messages de la page et les écritures effectives du fournisseur sont comptés séparément. Tous les numéros de cette section appartiennent au jeu fictif de douze fenêtres.

| Version et moment des frappes | Suite après A et F5 | Sélection demandée | Mouvements demandés | Écritures | Cibles observées à chaque réponse |
| --- | --- | --- | --- | --- | --- |
| TM-004, après | D 1 D | 10 | — | — | 2, 10 |
| TM-004, pendant | D 1 D | **1** | **1** | **1** | 2, 1, 1 |
| Sélection corrigée seule, pendant et après | D 1 D | 10 | — | — | 2, 10 |
| TM-004a, après | D 1 D Z | 10 | 10, 10 | 10, 10 | 2, 10, 10, 10 |
| TM-004a, pendant | D 1 D Z | 10 | 10, 10 | 10, 10 | 2, 10, 10, 10 |
| Ordre inversé pendant F5 | D 1 D Z | 10 | 10, 10 | 10, 10 | 2, 10, 10, 10 |
| Retour page 1 | D Q 1 D | 1 | 1 | 1 | 2, 1, 1 |
| Ordre inversé pendant F5 | 1 D | 1 | 1 | 1 | 2, 1, 1 |
| Page 2, ligne vide | D 4 D | — | — | — | 2 |
| N° 10 disparue | D 1 D | — | — | — | 2 |
| Sélection refusée | D 1 D | 10 | — | — | 2, 2 |
| Suspension injectée avant réponse | D 1 D Z | — | — | — | 2 |

Sur TM-004, la n° 10 était réduite et bloquée. L’assertion de sélection a échoué pendant F5 avant la correction. La seule erreur de cible observée appartient à cette reproduction sur données fictives. Après correction, le banc exige la trace `select 10, move 10, write 10, move 10, write 10`, la n° 1 identique aux quatre étapes et Annuler actif uniquement après le placement. Pour la n° 10, aucun fragment au départ, puis (960, 0, 960, 1040) sur l’écran 2, puis restitution de la ligne réduite complète.

Dans [Bureau.js](../src/TeleporteMoi/Bureau.js), le chiffre était associé à la page affichée alors que D attendait encore. Les touches déjà en attente sont maintenant interprétées sur la liste de départ, avec les changements de page et d’ouverture. La ligne désigne une identité ou marque une absence. Une seule file s’arrête à chaque demande, attend la confirmation et abandonne la suite en cas de refus. Le second D devient un placement après confirmation. Le rangement et la perte du premier plan suspendent les intentions. Un nouveau rappel change la révision.

## Mesures Windows

Mesures indépendantes par [la sonde en lecture seule](../tests/mesure.py), sur le seul écran principal. Zone de travail **1 920 × 1 032**. Rectangles en pixels physiques dans l’ordre x, y, largeur, hauteur. Le cadre DWM visible exclut la bordure invisible. Le rectangle normal Win32 est celui qui servira à la restauration. Les deux témoins WPF étaient déjà réduits au premier inventaire.

| Départ réduit | Cadre normal avant réduction | Rectangle Win32 initial et après Z | Placement et contrôle indépendant |
| --- | --- | --- | --- |
| WPF, taille normale | (121, 131, 521, 383) | (114, 131, 535, 390) | D à droite, Q à gauche, Z à droite, Z réduit. Espace et le rétablissement par Windows après Z rendent exactement le cadre initial. |
| WPF, agrandi | (1167, 275, 521, 383) | (1160, 275, 535, 390) | Espace donne (0, 0, 1920, 1032). Z réduit. D puis Z rend aussi le retour agrandi. Windows rétablit en grand, F8 retrouve le cadre initial. |
| Bloc-notes, agrandi | (187, 182, 1430, 748) | (182, 182, 1440, 753) | D puis Z, Espace puis Z. Rétablissement Windows agrandi (0, 0, 1920, 1034), puis taille normale initiale. |
| Bloc-notes, taille normale, dernier passage | (−2, 0, 964, 1034) | (−7, 0, 974, 1039) | S, Z, D, Z, Espace, Z. Le rétablissement indépendant et Espace donnent le même cadre. |

La moitié droite mesurée vaut **(960, 0, 960, 1032)** et la gauche **(0, 0, 960, 1032)**. Les deux pixels en bas du Bloc-notes agrandi correspondent au cadre retourné par DWM. Le rectangle normal externe et l’état de retour sont vérifiés séparément. Panneau au premier plan après les gestes validés, écran principal conservé. La restauration indépendante se fait en activant directement le témoin après Z, hors de l’atelier.

### Incidents et contrôles de sécurité

- Bloc-notes pouvait reprendre le clavier au réveil, notamment après S puis Z. Une réactivation immédiate rendait le premier plan au panneau sans lui rendre les touches. Dans la version livrée, le rétablissement demande d’abord le cadre normal sans activation avant un éventuel agrandissement. Si la cible exacte s’active spontanément, le panneau attend la fin de la désactivation WPF (20 ms) et tente une seule reprise dans les 300 ms du début de la commande, sous contrôle d’identité, de révision et sans nouvelle entrée. Seul l’horodatage [GetLastInputInfo](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getlastinputinfo) est comparé en mémoire. Aucun délai de saisie imposé. Le dernier cycle Bloc-notes du tableau a validé le clavier jusqu’au Z final. Les essais Bloc-notes depuis l’état agrandi ont eu lieu au cours de cette mise au point. Les deux départs WPF ont été rejoués sur la build finale.
- **Refus réel** avec un minimum de largeur de 1 100 imposé au témoin WPF. Après réduction et F5, D suivi de Z à environ 43 ms a signalé le refus et remis la cible à l’état réduit, rectangle normal (114, 131, 1100, 390). Windows a retrouvé (121, 131, 1086, 383). Même refus depuis une position agrandie par S, qui a été conservée malgré le Z en attente. Un Z volontaire a ensuite annulé S. Sur un témoin sans contrainte, D puis Z à environ 44 ms ont abouti au retour réduit vérifié.
- **Cibles et contexte**. Deux témoins homonymes dans le même processus ont gardé leurs piles distinctes. Après fermeture du second, aucun mouvement de repli sur le premier. Un rappel du premier puis Z a restitué son cadre initial. Un rétablissement manuel a invalidé la commande périmée. Même refus après une nouvelle réduction dont seul le retour agrandi avait changé. F5, sélection au pavé numérique, Échap, rangement et rappel ne réveillent aucun témoin. Sur la VM, 3 puis D signale l’écran absent.
- Rappel réel par **Alt + ²** depuis WPF et **Alt + Q** depuis Bloc-notes. Le banc couvre aussi les touches physiques AZERTY sans Maj, la répétition, le clic unique, le focus et Entrée. La suspension au milieu du relevé bloqué est injectée dans WebView2. La perte de premier plan avant et après le rétablissement est aussi simulée dans le moteur. Aucun essai de changement de session Windows.

## État natif et limites

[WindowsDesktop](../src/TeleporteMoi/WindowsDesktop.cs) conserve les exclusions existantes. [WindowsPlacement](../src/TeleporteMoi/WindowsPlacement.cs) lit le rectangle de restauration en coordonnées de travail et le rattache à l’écran de restauration. Aucune géométrie tirée de l’icône réduite. [Layout](../src/TeleporteMoi/Layout.cs) calcule la vue attendue séparément du cadre observé. Le contrôle avant chaque écriture vérifie la commande active, le premier plan, les écrans, l’identité et l’état de départ. Le [moteur](../src/TeleporteMoi/Placement.cs) relit après stabilisation, tente au plus un retour contrôlé si le contexte le permet et conserve un résidu identifiable dans la pile de la cible. Une commande réussie compte pour une étape, même si plusieurs appels natifs ont été nécessaires.

Sur cette VM, le bit de retour agrandi de [WINDOWPLACEMENT](https://learn.microsoft.com/windows/win32/api/winuser/ns-winuser-windowplacement) a distingué les deux types de réduction dès le premier inventaire, y compris sans historique. Il est lu uniquement à l’état réduit. La documentation de [GetWindowPlacement](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getwindowplacement) indique pourtant des indicateurs à zéro en lecture. Une autre implémentation qui masquerait ce bit pourrait rendre indétectable un départ agrandi. Ce point reste à revalider sur d’autres versions de Windows. Un état incohérent, une fenêtre fixe ou désactivée, une restauration illisible ou hors écran bloquent le placement. Les marges normales d’une fenêtre invisible sont estimées pour l’aperçu. Le cadre externe original est conservé pour le retour. Les cadres atypiques et les applications qui imposent le premier plan ou une taille peuvent refuser l’opération.

## Banc, graphisme et livraison

- Release .NET 10 compilée sans erreur ni avertissement. [Tests de géométrie](../tests/Bureau.Tests/PlacementTests.cs) réussis sur un, deux et trois écrans fictifs, avec les fenêtres visibles, les deux départs réduits, les 14 placements, Espace et Z. Origine négative, barres latérales, dimensions impaires, 100 / 125 / 150 %, écran 3 portrait. Sur le portrait, D donne (2462, −458, 540, 1860). Espace transpose le cadre normal en (2124, −136, 540, 929) et conserve l’agrandissement le cas échéant. Les deux Z retrouvent l’écran et les paramètres initiaux. Disparition d’écran, identité périmée, refus, retour unique et résidu annulable couverts. **Mono-écran physique uniquement.** Aucun changement Hyper-V et aucun transfert vers Zenith Ice.
- [20 captures synthétiques](TM-004a/README.md) en clair et sombre, 390 et 688 px. Page 2 avec focus, aide, aperçu sans contour bleu, placement et retour réduit. L’aide occupe deux lignes à 390 px, sans chevauchement. Carte et liste également contrôlées à 320 px. Écart maximal de projection 0,0279 px CSS. Les 22 PNG communs du banc bureau sont identiques par empreinte à TM-004. Accès au dixième écran simulé vérifié.
- [Simulation](../tests/atelier.mjs) isolée du fournisseur Windows. Comparaison Edge et WebView2 **43 paires, 0 pixel différent sur 15 819 484**, 86 PNG identiques par empreinte à TM-004. Les 42 placements, permutations, favoris, annulations, le premier clic et les 19 icônes passent. Maquettes, styles et preuves antérieures intacts.
- [Reproduction dans la notice](../ATELIER.md#compiler-et-contrôler). Les sorties de test restent locales. Seuls des rendus synthétiques et des mesures anonymisées sont publiés. Aucun titre personnel, identifiant Windows, profil, exécutable ou capture du bureau. Les témoins et les instances d’essai sont fermés, les deux raccourcis libérés. Arrêt à TM-004a pour la recette.
