# TM-004a · Fenêtres réduites et sélection rapide

**19 décembre 2026 · CODEX_VM · [ugadavid/teleporte-moi](https://github.com/ugadavid/teleporte-moi) · branche `main`**

Coucou Codex ❤️

David a choisi une fenêtre réduite avec **A**. L’atelier lui a demandé de la rétablir lui-même. Désormais, il doit pouvoir rester dans Téléporte-moi !, taper **D** et voir cette fenêtre apparaître à droite. **Z** la remet dans la barre des tâches. Avec **Espace**, il la retrouve telle qu’elle était avant réduction. Tout se fait de la main gauche, sans souris, sans Alt + Tab et sans confirmation supplémentaire.

**GO implémentation sur CODEX_VM pour ces deux corrections.** La validation définitive de TM-004 reste ouverte. Corrige d’abord la sélection rapide, puis branche la restauration sur ce parcours. Les deux doivent fonctionner ensemble.

## Point de départ

Vérifie le dossier, les consignes, le dépôt, l’identité Git, `origin` et la branche. Préserve les travaux locaux, synchronise `main` en avance rapide uniquement, puis relis cette mission. Référence avant correction [045e99d](https://github.com/ugadavid/teleporte-moi/commit/045e99d63c0c6a8fccdb1f12ac4de0bc3463fb62). Consulte le [mandat TM-004](TM-004_premiere_teleportation_reelle.md), son [rapport](../reports/TM-004_premiere_teleportation_reelle.md) et [ATELIER.md](../ATELIER.md).

Ce mandat lève la restriction de TM-004 sur les **fenêtres réduites éligibles**. Il autorise leur rétablissement à la demande et leur remise à l’état réduit par annulation ou retour contrôlé après échec. La récupération des fenêtres réellement hors écran reste hors périmètre.

## 1. Corriger la cible pendant F5

**Reproduction sur une liste stable de douze fenêtres**, neuf par page, cible initiale en première page. Les numéros ci-dessous désignent les identités du jeu de test.

| Étape | Résultat attendu |
| --- | --- |
| `A → F5` | La liste est ouverte, le relevé est en cours. |
| `D → 1` avant la fin du relevé | D demande la page 2. Sa première ligne désigne la fenêtre n° 10. |
| `D` immédiatement à la suite | Après confirmation de la sélection, seule la n° 10 reçoit le placement à droite. |
| `Z` | Seule la n° 10 retrouve son état initial. |

Dans la logique JavaScript isolée de TM-004, la même suite envoie une demande de déplacement pour la n° 1 si les touches arrivent pendant F5, contre la n° 10 après F5. Ce constat porte sur les messages émis par l’interface. Reproduis-le dans le banc WebView2 et ajoute un test de régression déterministe **avant** correction.

Dans [Bureau.js](https://github.com/ugadavid/teleporte-moi/blob/045e99d63c0c6a8fccdb1f12ac4de0bc3463fb62/src/TeleporteMoi/Bureau.js#L178-L215), le chiffre reçoit un identifiant à partir de la page encore affichée alors que la pagination précédente attend dans la file. Vérifie aussi le rejeu de la file après réception du relevé.

- Interprète les gestes dans l’ordre et dans leur contexte. D peut signifier « page suivante » puis « droite » dans la même séquence. Tiens compte de la page demandée avant de résoudre le chiffre. Une touche de ligne et un numéro de session ont des rôles distincts.
- Préserve la protection existante de `A → F5 → 1` si la liste change d’ordre. Quand la ligne visée est identifiable dans la liste de départ, suis cette identité à travers le relevé. Ne reporte jamais le chiffre sur le nouvel occupant. Une simple suppression de la mémorisation de l’identité casserait cet acquis.
- Si la ligne est vide, la cible a disparu, la sélection est refusée ou le contexte devient ambigu, abandonne aussi les actions dépendantes déjà en attente. Aucun mouvement de la cible précédente, aucune restauration par défaut. Un retour tardif après rangement, perte du focus ou nouveau rappel ne doit rien déclencher.
- Garde la première frappe, les chiffres AZERTY sans Maj, le pavé numérique, le premier clic et le filtrage de la répétition. Aucun délai imposé entre les touches. Ne résous pas le problème en désactivant la saisie pendant F5.

## 2. Rétablir au moment du placement

**Choisir une fenêtre ne la réveille jamais.** Le bandeau conserve « Réduite » et son écran de restauration quand il est connu. Pour une cible éligible, rends les placements disponibles. Remplace l’injonction actuelle par une aide courte, par exemple « Fenêtre réduite · Espace pour rétablir ou choisis un placement ». Actualise aussi la notice.

| Geste après sélection | Comportement |
| --- | --- |
| Chiffre d’écran, changement de famille, focus, survol | Préparation et aperçu ambré uniquement. Aucune fausse miniature bleue sur le bureau tant que la fenêtre reste réduite. |
| `Espace` sans changement d’écran | Rétablir sur l’écran d’origine, avec la taille et la position normales antérieures ou l’état agrandi si la fenêtre était agrandie avant réduction. |
| `3 → Espace` | Rétablir sur l’écran 3 en conservant la disposition relative et l’état normal ou agrandi selon les règles de TM-004. |
| `D` ou `3 → D` | Rétablir directement dans la moitié droite de l’écran d’origine ou de l’écran 3. Un seul geste de placement, une seule étape d’historique. |
| Autres placements | Les 14 placements restent accessibles au clavier, au clic et par Entrée sur la tuile. Normal et Centrer utilisent les dimensions de restauration utiles. Agrandir conserve une restauration normale exploitable. |
| `Z` après restauration seule ou avec placement | Réduire à nouveau la même fenêtre. Rétablir aussi ses paramètres de restauration antérieurs, y compris l’écran d’origine. |
| `D → Q → Z → Z` | Droite, gauche, droite, puis état réduit initial. |

La commande de placement garde le focus dans le panneau. Le bandeau, la carte et Annuler suivent l’état observé. Après **Z**, la cible réduite reste sélectionnée et peut être rétablie à nouveau avec **Espace**. Aucun réveil au lancement, au rappel, à la sélection, à l’actualisation, à l’abandon ou au rangement. Sur la VM mono-écran, **3 → D** signale l’écran absent et laisse la cible réduite. Une fenêtre visible conserve les comportements de TM-004, dont Espace sans effet sur place.

### État et annulation

- Dans [WindowsDesktop.cs](../src/TeleporteMoi/WindowsDesktop.cs), une fenêtre réduite sort actuellement avant la mesure. [Desktop.cs](../src/TeleporteMoi/Desktop.cs) déduit sa position du cadre visible et [Placement.cs](../src/TeleporteMoi/Placement.cs) refuse la réduction. Traite ensemble la lecture de l’état, l’éligibilité, les aperçus, l’exécution et l’historique. Ne te limite pas à réactiver les touches.
- Conserve l’état réduit séparément du rectangle de restauration et de l’état à retrouver au rétablissement. N’utilise jamais les coordonnées de minimisation comme géométrie normale. Couvre le cas d’une fenêtre déjà réduite au premier inventaire, sans historique de l’atelier. Documente les limites réellement observées. En cas d’incertitude empêchant un retour sûr, explique le refus avant toute écriture.
- Avant chaque étape native, vérifie l’identité, la session, la sélection, le premier plan du panneau et les écrans. Préserve les exclusions de TM-004. Aucun recours au seul titre, aucune activation volontaire d’un tiers. Si l’utilisateur a rétabli lui-même la cible entre-temps, ne la réduis pas sur la foi d’un ancien relevé.
- Vérifie l’état final et les dimensions après stabilisation. En cas d’échec après rétablissement, tente un seul retour contrôlé si le contexte reste sûr. Signale tout résidu et rends-le annulable si possible. Un refus ne consomme aucune étape précédente, même avec un Z déjà en attente. Conserve les piles indépendantes par fenêtre et les contrôles d’identité à l’annulation.

## 3. Preuves attendues

| Contrôle | Critère de réussite |
| --- | --- |
| Sélection rapide dans [bureau.mjs](../tests/bureau.mjs) | Forcer le relevé en attente, injecter les touches puis libérer la réponse. Comparer avant et après correction, avec et sans attente. Tracer les identités choisies et les écritures effectives du banc. Tester aussi le retour de page avec Q, un réordonnancement, une disparition et une ligne vide. |
| Les deux corrections ensemble | Le [jeu de test](../tests/Bureau.Tests/Program.cs) contient déjà une n° 10 réduite. Donne-lui un état de restauration vérifiable. À ordre stable, `A → F5 → D → 1 → D → Z` doit rétablir puis réduire uniquement la n° 10. La n° 1 reste intacte à chaque étape. Avec une cible en page 1, `A → F5 → D → 4 → D` vise une ligne absente en page 2. Aucune sélection de la n° 4 ni écriture de repli. |
| Windows réel sur CODEX_VM | Avec tes propres témoins et une fenêtre de Bloc-notes de test, mesurer le cycle réduction, sélection, Espace ou D, Z, puis rétablissement indépendant de l’atelier. Comparer écran, état, rectangle normal et focus. Inclure un départ normal et un départ agrandi sur témoin. Une simple vérification de l’icône réduite après Z ne suffit pas. |
| Robustesse | Deux homonymes, cible fermée, perte du focus, refus après restauration, touche maintenue, Z rapide, F5 et rappel. Vérifier l’absence de mouvement ou de réveil parasite et le maintien de l’historique des autres fenêtres. |
| Géométrie et régressions | Rejouer les tests voisins de TM-004 sur fenêtres visibles. Vérifier les 14 placements depuis l’état réduit dans le banc, les allers-retours sur 1, 2 et 3 écrans, dont `3 → D → Z` et `3 → Espace → Z`, le portrait, les DPI mixtes et une destination absente. Distinguer preuves synthétiques et mesures Windows. |
| Graphisme et clavier | Comparer côte à côte les rendus à contenu et dimensions comparables, clair et sombre, 390 et 688 px. Vérifier liste, aide, aperçu, placement, retour réduit, focus, premier clic, `Alt + ²` et `Alt + Q`. Confirmer que `--simulation` reste isolé. |

**La fidélité à la [V2](../maquettes/v2) et l’ergonomie comptent autant que le code. Aucune simplification graphique.** Conserve les composants, icônes, styles, proportions et raccourcis. Aucun nouveau dialogue ni touche obligatoire. Préserve les maquettes et les preuves antérieures.

## 4. Périmètre, livraison et arrêt

Interviens uniquement dans ce projet sur CODEX_VM. Pour les essais réels, manipule exclusivement les témoins que tu crées. Aucun transfert vers Zenith Ice, changement d’Hyper-V, service, installation ou élévation. Les autres fonctions conservent le comportement de TM-004. Développement jetable, sans migration. Préserve les originaux et l’historique Git.

**Dépôt public.** Aucune capture du bureau réel, aucun titre personnel, identifiant natif, chemin privé, profil, secret ou binaire dans Git. Utilise des captures synthétiques et des mesures anonymisées. Garde le pont WebView2 restreint aux intentions autorisées et l’historique en mémoire.

1. Laisse la build Release prête sur la VM, ferme tes témoins et instances de test, vérifie la libération des raccourcis. Actualise [ATELIER.md](../ATELIER.md) et les tests reproductibles. Remets en privé le lien du lanceur et un essai d’une minute au clavier, avec une fenêtre réduite sur l’unique écran.
2. Rédige `reports/TM-004a_fenetres_reduites_et_selection_rapide.md`. Joins les preuves utiles sous `reports/TM-004a/`. Donne le résultat avant/après du défaut de cible, les mesures de restauration et d’annulation, les comparaisons graphiques, les limites et les contrôles non réalisés. Une mauvaise cible ou un réveil sans commande impose un **NO-GO**. Si les deux corrections sont démontrées, **GO pour recette sur VM**. Sinon, **PARTIEL** ou **NO-GO** selon le risque. Le multi-écran physique reste à confirmer.
3. **Même si le résultat est partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, puis pousse sur `origin/main` sans forcer. Vérifie le SHA distant et l’accès aux livrables sur GitHub. Donne le lien direct du rapport et le SHA vérifié. Si le push échoue, indique le SHA local et le blocage exact.
4. **Arrêt à TM-004a pour la recette de David.** Ne lance pas TM-005.

Bonne mission, et que seule la bonne fenêtre décolle ! ❤️
