# TM-006 · Finitions de l’aide et première livraison personnelle pour Zenith Ice

**GO-LIVRAISON pour transfert manuel** · **alpha-0.1.6** · Windows 11 x64 · 19 décembre 2026

[Galerie comparative](TM-006/README.md) · [Notice](../ATELIER.md) · [Recette sur trois écrans](../installer/README_TRANSFERT.md) · [Mandat initial](../missions/TM-006_aide_et_livraison_Zenith_Ice.md)

L’installateur personnel a passé trois installations sur la VM, dont une réinstallation et une installation après retrait. Le même fichier a servi à chaque essai. Les 413 fichiers de la publication ont été comparés par SHA-256 à chaque installation. Les deux rendus du panneau principal, clair et sombre, sont identiques au pixel près à TM-005 dans les conditions du banc.

**Révision de fabrication** — [`816f58af61027f72f43ef4095147a96744a8f556`](https://github.com/ugadavid/teleporte-moi/commit/816f58af61027f72f43ef4095147a96744a8f556). L’exécutable affiche `816f58a` dans F1. La [révision de clôture](https://github.com/ugadavid/teleporte-moi/commits/main/reports/TM-006_aide_et_livraison_Zenith_Ice.md) ajoute les tests, les preuves et la documentation. Son SHA complet est communiqué séparément après vérification de la branche distante.

## Version et périmètre

Le dépôt était propre sur la [révision validée b16e2d6](https://github.com/ugadavid/teleporte-moi/commit/b16e2d6318209e125106cf838ef6d5c690df852b). Vérification de l’identité Git et du compte GitHub, du dépôt et de la branche, puis avance rapide de `main` vers `db54304`. Le nom **alpha-0.1.6** suit la correction de David en cours de mission. TM-006 désigne la mission. Les champs Windows exclusivement numériques utilisent **0.1.6.0**. Le SDK .NET emploie la forme SemVer `0.1.6-alpha` en interne. Le libellé produit de l’exécutable est `alpha-0.1.6` suivi de la révision Git.

- [Présentation et Raccourcis](../src/TeleporteMoi/Palette.js) affichent les deux textes demandés. Le premier paragraphe est « Pilotez vos fenêtres d’une seule main, sans quitter le clavier. » Le texte « Le bouton − du bandeau réduit le panneau dans la barre des tâches. » précède l’explication du rappel réel. Le signe − ne figure plus dans une touche simulée.
- [Version](../src/TeleporteMoi/Appearance.cs) lit le produit, l’édition personnelle, la version, la date UTC et la révision de l’assemblage. Le mode, les outils et les crédits restent disponibles. La [galerie](TM-006/README.md) montre la version issue de l’installation.
- Les maquettes, les preuves antérieures, les styles, les placements, le routage des touches, les thèmes et le plafond de transparence à 34 % sont inchangés. Aucun service, mise à jour ou démarrage automatique ajouté.

## Construction du paquet

Le [script de fabrication](../installer/Build.ps1) exige une révision propre et publie le [projet WPF](../src/TeleporteMoi/TeleporteMoi.csproj) en Release autonome `win-x64`, sans élagage. SDK .NET 10.0.404, .NET et WPF 10.0.15, SDK WebView2 1.0.4370.26, Inno Setup 7.1.1. Le premier contrôle a repéré les espaces de remplissage des chaînes de version Inno. Après correction du contrôle et nouveau commit, le Setup a été reconstruit avant toute installation. Seule cette dernière fabrication a été qualifiée.

| Contrôle | Constat |
| --- | --- |
| Exécutable et Setup | Format PE x64. Métadonnées vérifiées et [manifeste](../src/TeleporteMoi/app.manifest) harmonisé. Setup de 51 331 553 octets, **non signé**. |
| Publication | 413 fichiers, 173 394 583 octets avant installation. Moteur .NET, WPF, chargeurs WebView2 x64, assemblages associés et cinq ressources incorporées contrôlés. Le processus installé a chargé son propre `coreclr.dll`. |
| Document local | `teleporte-moi-v2-autonome.html` à côté de l’exécutable. SHA-256 `5434A00D846AC82A71193B4DCB7942C91EF67AAFD952779EE0833347AEFEE9DA`. |
| Notices | Mentions Lucide et Feather conservées dans le document autonome. Licences et notices .NET, Windows Desktop, WebView2 et Inno dans le dossier Licences. Aucun banc, profil, réglage, journal, source de développement ni symbole de débogage dans la publication. |
| [Installation française](../installer/TeleporteMoi.iss) | Compte courant, identité stable `ugadavid.TeleporteMoi`, icône de l’[avion](../installer/Avion.ps1) en dix tailles, menu Démarrer sans argument et Bureau facultatif décoché. Entrée Windows « Téléporte-moi ! » en alpha-0.1.6. |

Le Setup vérifie la version du runtime Evergreen inscrite pour la machine ou l’utilisateur suivant les [indications Microsoft](https://learn.microsoft.com/microsoft-edge/webview2/concepts/distribution). Le Setup et l’application expliquent en français comment obtenir le [runtime officiel](https://developer.microsoft.com/microsoft-edge/webview2/#download) en cas d’absence. Aucun téléchargement silencieux. Le runtime partagé 159.0.4402.55 et .NET 10 étaient déjà présents sur la VM. La voie nominale est vérifiée. Aucune désinstallation du runtime partagé, aucun essai sur une machine vierge de .NET ou dépourvue d’Evergreen.

## Qualification de l’installation

Les essais se sont limités à CODEX_VM avec des fenêtres témoins dédiées. Les réglages initiaux ont été isolés avant les essais et restaurés à la fin avec la même empreinte. Les profils de recette sont distincts. Aucune capture du bureau réel n’est publiée.

| Étape | Observation |
| --- | --- |
| Première installation | Code 0, journal en mode non administratif. Un raccourci Démarrer, aucune icône Bureau et une seule entrée de désinstallation. Le raccourci cible le bon exécutable. |
| Lancement | Ouverture par le fichier de raccourci du menu Démarrer, contrôle du chemin du processus et de F1 → Version. Bureau réel, Alt + ², aucune cible imposée. Lancement direct également depuis un répertoire temporaire extérieur au clone. |
| Préférences | F2, Sombre, Tab, D et touches de page jusqu’à 17 %, Échap. Aucun déplacement dans les vues. Réglage enregistré puis relu après fermeture, relance et nouvelle installation. |
| Rappel | Alt + ² et Alt + Q vérifiés séparément. F1 reflète la combinaison active. Deux simulations concurrentes ont provoqué le conflit réel Alt + Q. Diagnostic Windows puis mention « Alt + Q · indisponible » et renvoi à la barre des tâches dans l’aide de l’installation. |
| Boutons | Réduire conserve son nom accessible. Depuis F1, Maj + Tab deux fois puis Entrée réduit le panneau. Le rappel retrouve la nouvelle cible. Les touches moins testées ne réduisent pas le panneau. Alt + F4 et la croix quittent et libèrent les raccourcis. Le lanceur du clone fonctionne également. |
| Réinstallation | Après fermeture, même Setup, code 0. Une seule entrée et un seul raccourci Démarrer. Préférences de test identiques par empreinte. |
| Retrait Windows | Programme de désinstallation issu de l’entrée Windows du compte courant, code 0. Dossier programme, raccourcis et entrée retirés. Préférences, profil préexistant et runtimes partagés conservés. |
| Dernière installation | Même Setup, code 0. Raccourci Démarrer relancé, mode réel sans cible, F2 à 17 %, F1 en alpha-0.1.6 personnelle, révision 816f58a. Application laissée installée et fermée. Témoins fermés, Alt + ² et Alt + Q libres. |

La [sonde de vérification](../tests/installation.ps1) confirme les 413 empreintes installées et l’absence de fichier supplémentaire hors désinstalleur. Les installations et le retrait ont utilisé le mode silencieux. La navigation manuelle dans les assistants et la création optionnelle du raccourci Bureau n’ont pas été exercées.

## Fenêtres Windows et clavier

Écran unique à 100 %, zone utile de 1 920 × 1 032 pixels. La [sonde](../tests/mesure.py) lit le cadre DWM visible sous la forme (gauche, haut, largeur, hauteur). Le panneau garde le premier plan pendant les placements et les retours.

| Témoin | Cadre initial | D puis Q | Z puis Z | S puis Z |
| --- | --- | --- | --- | --- |
| Bloc-notes vide | (31, 26, 1430, 748) | Premier clic Droite vers (960, 0, 960, 1032), puis (0, 0, 960, 1032) | Droite puis cadre initial exact | Agrandi (0, 0, 1920, 1034), puis cadre initial exact |
| Explorateur vide | (7, 303, 1251, 621) | Première frappe D vers (960, 0, 960, 1032), puis (0, 0, 960, 1032) | Droite puis cadre initial exact | Agrandi (0, 0, 1920, 1032), puis cadre initial exact |

Alt + ² a retenu la bonne fenêtre avant chaque prise de focus. En état agrandi, le cadre DWM de Bloc-notes dépasse la hauteur utile de deux pixels. Le retour est exact. Après réduction du Bloc-notes, A puis le numéro de ligne le laissent réduit. Espace restitue le cadre de départ et Z rétablit la réduction avec le rectangle de restauration Win32 (26, 26, 1440, 753). Aucun mouvement involontaire observé.

## Rendu, isolation et non-régression

| Banc | Résultat |
| --- | --- |
| [Comparaison native](../tests/livraison.mjs) | Même position, même simulation, même témoin et même préférence émulée. Panneau de 656 × 611 pixels. [Mesure](../tests/comparaison.py) de 0 pixel différent sur 442 384 en clair et autant en sombre. Le fichier clair est identique à la preuve originale de TM-005. |
| [Aide](../tests/palette.mjs) | Textes contrôlés dans les deux modes. Les écarts des vues F1 sont limités au contenu, avec retour à la ligne et défilement adaptés. Quatre rubriques, raccourci réel, lisibilité à 390 pixels et vues à 320 pixels. F1 et F2 isolent les frappes. |
| [Simulation installée](../tests/atelier.mjs) | `--installe` lance l’exécutable installé avec `--simulation`. Trois écrans et quatre fenêtres fictives. 42 placements, six ordres, 18 choix après permutation, premier clic, favoris et annulations réussis. Aucun fournisseur du bureau Windows en simulation. |
| [Banc .NET](../tests/Bureau.Tests/Program.cs) | 14 placements, Espace, réductions, refus et retours sur un, deux et trois écrans synthétiques. Identités et projections jusqu’à dix écrans. Bornage et recentrage à 125, 150 et 200 %. |
| [Bureau synthétique](../tests/bureau.mjs) | D, 1, D, Z pendant F5 conserve l’identité même après inversion. Aucune écriture sur ligne absente, fermeture, refus, suspension ou interruption par F1. Écart de projection maximal de 0,0292 pixel CSS sur trois écrans. |

**Limites de la saisie et de l’affichage.** Les séquences F1 puis 1 à 4 passent dans la simulation installée avec les codes physiques AZERTY fournis au banc WebView2. L’outil d’entrée Windows n’a pas basculé de rubrique avec les chiffres synthétiques lors de l’essai sur le bureau réel. Les quatre rubriques ont été parcourues avec D. La touche physique reste à essayer par David. Aucun remappage ajouté. Les configurations multi-écrans et DPI mixtes sont synthétiques. La recette matérielle sur Zenith Ice reste entière.

## Remise et arrêt

Le [script de remise](../installer/Remise.ps1) a créé un dossier privé neuf avec exactement quatre fichiers. L’installateur testé, le manifeste, la [notice de transfert](../installer/README_TRANSFERT.md) et les sommes SHA-256 sont présents. Le manifeste a été relu dans la destination. Les trois empreintes ont été recalculées sur place et l’installateur a été rapproché de celui utilisé pendant toute la qualification. Le chemin privé et le SHA-256 du Setup sont transmis directement à David.

Aucune publication d’exécutable, de Release ou de paquet public. Aucun transfert vers Zenith Ice. **Arrêt à TM-006 pour la copie manuelle et la recette de David.**
