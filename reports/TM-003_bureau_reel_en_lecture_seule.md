# TM-003 · Téléporte-moi ! découvre le bureau réel

**19 décembre 2026 · CODEX_VM · GO pour recette sur VM**

Le [lanceur habituel](../Lancer-Teleporte-moi.cmd) ouvre désormais **Bureau réel · Lecture seule**. La build Release est prête sur la VM. L’[essai d’une minute](../ATELIER.md#essai-dune-minute) permet de vérifier le passage d’une fenêtre de Bloc-notes à une autre. Le lancement avec `--simulation` conserve la V2 de TM-002.

Le rappel réel a distingué deux fenêtres d’un même processus, y compris sous un titre commun, puis une autre application. La VM présente **un écran**. Les configurations à plusieurs écrans ont été éprouvées avec des données synthétiques. La validation matérielle reste ouverte.

Point de départ vérifié sur `main` · [TM-002 validée](https://github.com/ugadavid/teleporte-moi/commit/854b492e43ffaa1ddbfee229d8dbe0128298c49a), puis avance rapide jusqu’au [mandat TM-003](https://github.com/ugadavid/teleporte-moi/commit/dccfbe6ed25638ececd0d8b86b8756fcc996f7d7). Les deux [originaux V2](../maquettes/v2) et les preuves antérieures sont intacts.

## Recette dans l’exécutable sur CODEX_VM

Contrôles par le lanceur depuis un autre répertoire, raccourcis Windows et lecture des états d’accessibilité du panneau. Seuls les résultats des vérifications et les libellés de test sont rapportés ici. Aucune capture du bureau réel.

| Essai | Observation |
| --- | --- |
| Release .NET 10, WPF et WebView2 | Compilation réussie, zéro erreur et zéro avertissement. Lancement manuel sans cible. Un seul écran principal, 1 920 × 1 080 à 100 %. |
| Alt + ², panneau à l’arrière-plan puis réduit | Le bandeau suit successivement les deux témoins WPF Orion et Lyre. La réduction rend la main à l’application précédente. Le rappel fonctionne également depuis la Calculatrice. |
| Deux fenêtres avec le même titre | Après renommage par F6 dans chaque témoin, les deux rappels donnent des numéros de session distincts, conservés depuis les titres initiaux. |
| Première commande, choix et abandon | A ouvre la liste. La sélection de l’autre témoin par chiffre laisse le panneau au premier plan. F5 conserve ce choix. A puis Échap conserve la cible. L’atelier et son moteur WebView2 sont absents de la liste. |
| Ouverture et fermeture entre deux relevés | Les deux témoins ouverts après le lancement apparaissent au rappel. Fermer la cible homonyme puis faire F5 donne « Choisis une fenêtre avec A ». L’autre homonyme reste disponible. |
| Rappels successifs | Le dernier témoin appelé est celui affiché à la fin du relevé. L’inversion forcée de deux réponses est testée séparément dans le banc .NET. |
| Alt + Q | Réduction et rappel depuis la Calculatrice réussis en lecture seule et avec `--simulation --raccourci Alt+Q`. La simulation reste sur sa scène fictive. |
| Fin de session | Fermeture par Alt + F4. Les deux combinaisons sont libres après les essais. Aucun témoin à laisser ouvert. |

Le test natif des chiffres a utilisé le pavé numérique. Les tests WebView2 injectent les codes physiques `Digit1` à `Digit9` avec les caractères de la rangée AZERTY sans Maj. La validation humaine antérieure de la touche 3 reste celle de David. Un contrôle sur son clavier dans la nouvelle liste sera utile.

## De la fenêtre d’origine à la cible

Dans [TogglePanel](../src/TeleporteMoi/MainWindow.xaml.cs), le geste de rangement réduit uniquement le panneau et sort immédiatement. Pour le rappel, [CaptureForeground](../src/TeleporteMoi/WindowsDesktop.cs) appelle [GetForegroundWindow](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getforegroundwindow) avant la restauration, l’activation, le focus WebView2 et toute attente. L’identité associe handle de fenêtre, processus, thread, date de création du processus et classe. Aucun titre n’est requis à ce stade.

L’inventaire démarre sur un thread de travail. L’atelier reprend le focus sans attendre la liste. Pendant le relevé, la page indique « Lecture du bureau… » et conserve les premières commandes. Un nouveau rappel annule la demande précédente. La [session](../src/TeleporteMoi/Desktop.cs) vérifie la révision à la livraison et au choix. Elle distingue l’origine et la cible, conserve les numéros des fenêtres encore présentes et écarte les identités ambiguës. A modifie la cible interne. F5 relit le bureau sans recapturer le premier plan. Quand une ligne visible est choisie pendant F5, son identifiant interne suit la fenêtre même si le classement change.

Une identité disparue, inaccessible, exclue ou incohérente ne donne aucune sélection automatique. Le handle est recontrôlé à la lecture et au choix. Un recyclage absolument identique du handle, du thread et de la classe dans le même processus, sans disparition observée entre deux instantanés, ne peut pas être distingué avec certitude. Il n’y a pas de surveillance permanente.

## Ce qui entre dans l’inventaire

- [EnumDisplayMonitors](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-enumdisplaymonitors) et les périphériques attachés au bureau donnent les écrans visibles. Les pilotes miroirs et les rectangles vides sont écartés. Le relevé conserve le rectangle complet, la zone de travail, le principal, l’orientation et le [DPI effectif](https://learn.microsoft.com/windows/win32/api/shellscalingapi/nf-shellscalingapi-getdpiformonitor) quand il est disponible. La numérotation propre à l’atelier suit X puis Y croissants, avec priorité au principal en cas d’égalité.
- [EnumWindows](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-enumwindows) fournit l’ordre des fenêtres de premier niveau. Les miniatures sont dessinées du fond vers l’avant. Les doublons sont réunis. Les fenêtres invisibles, enfants, outils, sans activation, masquées par DWM ou étrangères au [bureau virtuel courant](https://learn.microsoft.com/windows/win32/api/shobjidl_core/nf-shobjidl_core-ivirtualdesktopmanager-iswindowoncurrentvirtualdesktop) sont exclues, ainsi que l’atelier, WebView2, le fond, les barres et divers auxiliaires du shell.
- Les fenêtres appartenant à une autre fenêtre sont ignorées sauf fenêtre applicative explicite ou dialogue standard. Un dialogue personnalisé peut donc manquer. Les fenêtres sans titre avec barre de titre reçoivent « Sans titre ». Celles qui n’ont ni titre ni cadre sont exclues. Une application protégée ou dont le bureau virtuel ne peut être vérifié peut manquer. Une application hébergée peut porter le libellé générique « Application Windows ».
- Le nom de l’exécutable sert au libellé de l’application. Le chemin n’est pas transmis. [GetWindowTextW](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getwindowtextw) lit la légende de la fenêtre étrangère, limitée à 511 unités UTF-16. Aucun contrôle de document n’est interrogé. Une disparition en cours de lecture est tolérée. Si le gestionnaire de bureaux est indisponible, la liste est vide. En cas d’échec global ou de délai supérieur à cinq secondes, le panneau propose un nouvel essai avec F5.

## Géométrie vérifiée

Le [manifeste](../src/TeleporteMoi/app.manifest) déclare PerMonitorV2. Les données Windows restent en pixels physiques, y compris les origines négatives. Les limites étendues DWM excluent la bordure invisible de redimensionnement. Le repli sur [GetWindowRect](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getwindowrect) peut la réintroduire. WPF dimensionne son propre panneau en unités indépendantes du périphérique. La page conserve les proportions de l’enveloppe des écrans et convertit chaque rectangle en pourcentages locaux, sans réappliquer le facteur DPI.

Une fenêtre produit une ligne et autant de fragments que d’intersections de surface positive. La plus grande détermine le rattachement, puis le plus petit numéro à égalité. Zéro intersection donne « Hors écran ». Pour une fenêtre réduite, [MonitorFromWindow](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-monitorfromwindow) indique l’écran de restauration. Ses coordonnées de minimisation ne produisent aucun dessin. La zone de travail sert à tracer la réserve de la barre des tâches et à limiter l’aperçu.

Le [banc .NET](../tests/Bureau.Tests/Program.cs) remplace uniquement le fournisseur derrière `IDesktop`. Le reste du chemin, de la projection C# aux éléments WebView2, est commun. Le [contrôle de rendu](../tests/bureau.mjs) compare les rectangles DOM à des valeurs attendues écrites indépendamment du calcul de l’application. Mesures aux largeurs 688, 390 et 320 pixels CSS dans les deux thèmes, avec une tolérance de 0,1 pixel CSS.

| Données synthétiques | Cas mesurés | Écart maximal en pixels CSS |
| --- | --- | ---: |
| 1 écran à 125 % | Principal, barre basse, fenêtre partiellement hors champ | 0,0221 |
| 2 écrans à 100 et 125 % | Second écran en X négatif, abaissé de 180 px, barre à gauche | 0,0252 |
| 3 écrans à 100, 125 et 150 % | Portrait à droite en Y négatif, barre haute, agrandie, vides | 0,0279 |

Exemple contrôlé sur les deux premiers écrans, la fenêtre commence en (−350, 280) et mesure 1 000 × 600. Son fragment de gauche mesure 350 × 600 en (1 250, 100) dans la miniature locale. Celui du principal mesure 650 × 600 en (0, 280). Le principal l’emporte. Le contour suit les deux fragments même sous une autre fenêtre. Le banc couvre aussi l’égalité des surfaces, la réduction, le hors-écran, les identités indisponibles, les doublons, le réemploi avec nouvelle date de création, les réponses périmées et le rejet d’un document altéré. Une configuration supplémentaire de dix écrans vérifie l’accès à la dernière légende.

## Recette graphique et clavier

Le [document local](../src/TeleporteMoi/DesktopPage.cs) réutilise la structure, les styles, les pictogrammes, les familles et les composants de la V2 validée. Les [compléments CSS](../src/TeleporteMoi/Bureau.css) et la [logique de la vue](../src/TeleporteMoi/Bureau.js) distinguent la cible bleue, le focus pointillé de la liste et la destination ambrée. Les légendes donnent la correspondance avec les touches. Les commandes d’écriture restent grisées et leurs raccourcis annoncent l’indisponibilité. B, W, T et les touches de placement donnent un aperçu local effaçable par Échap. Les rectangles relevés restent identiques.

**Toutes les images ci-dessous sont synthétiques**, y compris celles qui portent le bandeau du mode réel. Les titres, les programmes, les coordonnées et les numéros y proviennent du jeu d’essai.

| Vue | Clair 688 | Sombre 688 | Clair 390 | Sombre 390 |
| --- | --- | --- | --- | --- |
| Carte | [Voir](TM-003/carte-clair-688.png) | [Voir](TM-003/carte-sombre-688.png) | [Voir](TM-003/carte-clair-390.png) | [Voir](TM-003/carte-sombre-390.png) |
| Liste | [Voir](TM-003/liste-clair-688.png) | [Voir](TM-003/liste-sombre-688.png) | [Voir](TM-003/liste-clair-390.png) | [Voir](TM-003/liste-sombre-390.png) |

[Vue à un écran](TM-003/ecran-seul.png) · [Aperçu d’un quart sur le portrait](TM-003/apercu.png)

L’inspection visuelle et les mesures n’ont révélé aucun chevauchement de boutons ou défilement horizontal aux trois largeurs testées. La liste passe sur une colonne en largeur étroite. Un défilement vertical est possible. Les titres longs sont ellipsés, leur texte reste accessible au survol. Le test vérifie les accents, guillemets, esperluettes, une balise HTML affichée littéralement, les homonymes, un titre vide et un titre de 411 caractères.

Le sélecteur propose neuf lignes par page. A, clic unique, chiffres directs, Q et D, Tab, Entrée et Échap sont éprouvés avec douze fenêtres. Le passage à la dixième entrée et le retour sont contrôlés, ainsi que la première commande pendant un relevé retardé et la sélection pendant l’inversion de la liste. Pour les écrans au-delà du neuvième, les légendes sont accessibles par Tab et Entrée ou au clic.

**Simulation de référence** · [atelier.mjs](../tests/atelier.mjs) passe explicitement `--simulation`. Premier clic sur miniature après aperçu, 42 placements, six ordres et 18 choix après permutation, favoris, annulations, échange et récupération réussis. Les 19 icônes sont présentes. Les 43 paires Edge / WebView2 donnent **0 pixel différent sur 15 819 484**. Les 86 PNG ont aussi la même empreinte SHA-256 que les fichiers locaux de TM-002.

## Lecture seule et confidentialité

Revue des [imports natifs](../src/TeleporteMoi/Native.cs), du [raccourci](../src/TeleporteMoi/GlobalHotKey.cs), de l’hôte et des messages de la page. Les processus sont ouverts avec le seul droit de consultation limitée. Les appels d’activation, de réduction, de restauration et de focus concernent la fenêtre WPF et son propre contrôle. Aucun appel de déplacement, de changement d’ordre, d’état ou de bureau tiers, d’injection de frappes ou de capture d’image dans l’application. L’unique inscription globale est celle du raccourci demandé.

Le mode réel vérifie l’empreinte SHA-256 du document de référence avant de composer la page en mémoire. L’adresse locale réservée est servie par interception WebView2 avec `no-store`, navigation limitée, autres requêtes refusées, politique de contenu restrictive et aucun objet hôte exposé. Les deux sens du pont vérifient l’origine. Les seules demandes acceptées sont l’actualisation et le choix d’un numéro interne pour la révision courante. Aucun identifiant natif ne figure dans les objets sérialisés. Les titres sont affectés comme texte.

Le relevé courant vit en mémoire, sans sauvegarde, journal de titres, favoris réels ou envoi réseau par l’atelier. WebView2 fonctionne en navigation privée. La simulation ne construit aucun fournisseur Windows. Les ports de diagnostic et les captures des scripts de recette sont réservés au témoin, à la simulation et au banc synthétique. Aucun profil, binaire, chemin personnel, titre réel ou identifiant système n’est livré.

## Limites et arrêt

Les essais sur matériel restent à faire pour plusieurs écrans physiques, les DPI mixtes, le changement de bureau virtuel et les cas particuliers de fenêtres protégées ou de compositeur. Les filtres appliquent une politique prudente et ne garantissent pas la parité avec tous les sélecteurs Windows. Le panneau représente un instantané. Une fenêtre peut changer après sa lecture, jusqu’au prochain rappel ou F5.

[Rejouer les tests](../ATELIER.md#compiler-et-contrôler) · [Mission](../missions/TM-003_bureau_reel_en_lecture_seule.md)

**Arrêt à TM-003 pour la recette de David.**
