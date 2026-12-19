# TM-004 · Première téléportation réelle et retour avec Z

**19 décembre 2026 · CODEX_VM · [ugadavid/teleporte-moi](https://github.com/ugadavid/teleporte-moi) · branche `main`**

Coucou Codex ❤️

**TM-003 validée par David.** Il a essayé le parcours sur son clavier et confirme que tout fonctionne de la main gauche. À nous de conserver ce confort quand les vraies fenêtres commencent à bouger !

Depuis une fenêtre de Bloc-notes en taille normale, David fait **Alt gauche + ²**, relâche, puis tape **D**. Il voit sa fenêtre occuper la moitié droite de la zone de travail. Le panneau garde le clavier. **Z** remet la fenêtre exactement où elle était. **Alt + ²** range le panneau. Sur un bureau à trois écrans, **3 → D → Z** fait le même aller-retour en passant par le troisième écran. Aucun clic, aucune confirmation, aucun délai imposé entre les touches.

## 1. Mandat et point de départ

Sur CODEX_VM, vérifie le dossier de travail, les consignes applicables, le dépôt, l’identité Git, la branche et `origin`. Préserve les travaux locaux. Synchronise `main` en avance rapide uniquement et relis ce mandat dans le clone. Pars de [TM-003 validée](https://github.com/ugadavid/teleporte-moi/commit/0d58fb5e88e28cb9d3f3ddc07e0dd2f45f7d95b6). Relis son [rapport](../reports/TM-003_bureau_reel_en_lecture_seule.md), la [notice](../ATELIER.md), les [sources](../src/TeleporteMoi) et le comportement de la [V2 autonome](../maquettes/v2/teleporte-moi-v2-autonome.html).

- **Le [lanceur habituel](../Lancer-Teleporte-moi.cmd) ouvre le bureau réel avec placements actifs.** Remplace la mention « Lecture seule » par un état immédiatement lisible, par exemple « Bureau réel · Déplacement ». Le lancement manuel reste sans cible. L’ouverture et le rappel seuls ne déplacent rien.
- **GO implémentation** pour placer, redimensionner, agrandir, rétablir et annuler sur la seule fenêtre applicative éligible désignée dans le panneau. Les commandes de placement et d’annulation restent locales au panneau au premier plan. Le seul raccourci global est celui du rappel. Conserve `Alt + ²`, l’alternative `--raccourci Alt+Q` et les lettres déjà admises.
- **Pour tes essais réels**, agis uniquement sur les fenêtres de test que tu crées sur la VM, sans données personnelles. Le produit doit fonctionner sur les applications usuelles de la session. N’introduis pas de dépendance aux noms des témoins.
- Conserve `--simulation` intégralement fictif, isolé de tout inventaire et de toute écriture sur le bureau. Les essais synthétiques n’ont jamais accès à un moteur d’écriture Windows.

## 2. Un geste délibéré, une seule fenêtre

Au rappel, garde la capture de l’origine **avant** activation du panneau. Préserve le choix manuel par `A`, les chiffres AZERTY sans Maj, le pavé numérique, le premier clic, la navigation au-delà de neuf fenêtres, le focus visible et `F5`. La liste et la carte doivent toujours désigner la même cible.

| Geste dans le panneau | Effet attendu en mode réel |
| --- | --- |
| `A`, puis chiffre d’une ligne | Choisir cette fenêtre. Dans la liste, `Q` et `D` paginent uniquement. |
| Chiffre d’écran ou clic sur sa carte | Préparer la destination. Sans choix explicite, utiliser l’écran de rattachement de la cible. Un numéro absent ne déclenche aucun repli sur un autre écran. |
| `B`, `W`, `T` | Choisir Essentiels, Quarts ou Tiers. Essentiels à chaque nouveau rappel ou changement de cible. |
| Survol ou focus d’une tuile de placement | Afficher uniquement l’aperçu ambré. Garder la position réelle en bleu. Le retrait du pointeur efface l’aperçu temporaire. |
| Touche du placement, clic unique ou Entrée sur sa tuile | Exécuter une fois. Le panneau conserve le focus pour la suite, y compris si la cible est agrandie. |
| `Espace` dans la vue des placements | Garder la disposition sur l’écran choisi. Sur le même écran, une disposition déjà satisfaite reste intacte. |
| `Échap` | Abandonner la liste ou effacer la préparation en cours. Aucun déplacement, aucune annulation implicite. |
| `Z` ou Annuler | Revenir d’un pas sur la cible courante. `F5` relit le bureau sans créer de pas. |
| `Alt + ²` | Ranger ou rappeler le panneau comme en TM-003. Ne jamais valider un aperçu au passage. |

Le changement de cible, le rangement et un nouveau rappel effacent la destination en attente. En cas d’écran demandé absent, signale-le et bloque le placement associé jusqu’à un choix valide ou abandon. Ainsi, sur la VM mono-écran, `3 → D` ne doit pas déplacer par surprise sur l’écran 1.

**Préserve la frappe rapide à une main.** Traite les commandes dans l’ordre, y compris pendant le premier relevé et la vérification d’un déplacement. `D → Z` rapide doit revenir au point de départ. Ignore l’auto-répétition et les doubles déclenchements clavier/clic. Ne rejoue jamais une commande différée sur une autre cible, une autre page ou après perte du contexte. Un échec de placement ne doit pas transformer le `Z` déjà en attente en annulation d’un mouvement antérieur.

## 3. Les 14 placements de la V2 et Espace

Applique les mêmes conventions aux touches et aux tuiles. Conserve les libellés, pictogrammes et l’ordre de la V2.

| Famille | Q | S | D | F | G | C |
| --- | --- | --- | --- | --- | --- | --- |
| B · Essentiels | Moitié gauche | Agrandir | Moitié droite | Normal | — | Centrer |
| W · Quarts | Haut gauche | Haut droit | Bas gauche | Bas droit | — | — |
| T · Tiers | Tiers gauche | Tiers central | Tiers droit | Deux tiers gauche | Deux tiers droit | — |

Les Essentiels sont déjà actifs à l’accueil. Les touches `C` et `D` y fonctionnent donc directement.

- **Agrandir** demande l’état agrandi Windows sur l’écran choisi, avec la barre des tâches disponible. N’envoie pas F11. **Normal** retrouve le rectangle normal de référence de cette fenêtre, transposé sur la destination. Mémorise cette référence avant le premier placement de la série, y compris la position de restauration d’une fenêtre agrandie. Un passage par une moitié ou un quart ne doit pas la remplacer. **Centrer** conserve les dimensions actuelles si elles tiennent, ou celles de restauration si la fenêtre est agrandie.
- **Garder la disposition** transpose la position et les dimensions relatives à la zone de travail source vers la zone de travail de destination. Conserve l’état agrandi le cas échéant et préserve une restauration utilisable. Ne confonds pas cette fonction avec Centrer.
- Utilise la **zone de travail** de destination et les limites visibles de la fenêtre. Déduis les bords communs des mêmes divisions, même si les dimensions sont impaires. Tiens compte des bordures invisibles, des origines négatives, des barres décalées, du portrait et des changements de DPI. Distingue coordonnées de restauration, pixels écran, unités WPF et unités CSS. Documente les conversions et la tolérance de mesure. Une fenêtre à cheval suit la règle de rattachement de TM-003.
- L’aperçu, le calcul natif et la carte après opération doivent être cohérents. Vérifie en particulier Normal, Centrer et Espace avec des fenêtres de tailles différentes. Les proportions décoratives des icônes ne fixent pas la taille réelle. Après action, relis la géométrie et l’état réellement obtenus, y compris après stabilisation du DPI. Signale les contraintes de taille ou le refus d’une application. Évite les boucles de correction et les blocages du panneau.

## 4. Une annulation sur laquelle David peut compter

**Z suit la fenêtre sélectionnée.** Conserve en mémoire une pile de session par identité vérifiée. Aucune persistance. Avant chaque opération, relève l’état effectif, le rectangle visible, le placement normal de restauration et l’écran. Après une modification effective, conserve aussi le résultat observé. Un placement identique, un aperçu, un abandon ou un refus sans effet n’ajoute rien.

- Depuis une fenêtre normale, `D → Q → Z → Z` revient d’abord à droite puis à la position et à la taille initiales. Depuis une fenêtre agrandie, `D → Z` retrouve l’état agrandi sur son écran d’origine **et** sa bonne position de restauration.
- Conserve l’historique valide au travers de `F5`, du rangement et du rappel. En changeant de cible, le bouton Annuler indique sa disponibilité pour cette cible. Aucune action sur une autre fenêtre, même si le titre est identique.
- Si l’utilisateur ou l’application a entre-temps déplacé la fenêtre, si l’identité a disparu ou si les écrans ont changé, écarte les états devenus incompatibles et explique brièvement pourquoi. Ne restaure jamais une géométrie périmée hors de l’espace accessible.
- En cas d’échec intermédiaire après une vraie modification, vérifie l’état, tente un retour contrôlé si l’identité et le contexte restent sûrs. Si un changement subsiste, rends-le visible et conserve une possibilité d’annulation quand elle est sûre. Ne dépile pas un retour avant vérification. La carte ne doit jamais annoncer un déplacement ou un retour que Windows n’a pas réalisé.

## 5. Limites du pilotage Windows

Réutilise les identités, révisions et exclusions de TM-003. Juste avant d’agir, contrôle dans l’hôte la cible choisie, sa présence, son identité, son bureau, son état et la destination actuelle. Ne te fie ni au titre ni au numéro d’une ligne. En cas de doute, n’agis pas et propose `F5` ou `A`. Pas de substitution automatique. Contrôle aussi les commandes en attente et les réponses tardives.

Garde le pont WebView2 limité au document local de confiance. Accepte uniquement des intentions connues pour la sélection et la révision courantes. L’hôte résout les identités et calcule les rectangles. Aucun handle natif, rectangle arbitraire ou pilotage Windows générique exposé à la page. Refuse les messages invalides, périmés ou issus du mauvais mode.

Prends en charge les fenêtres applicatives normales et agrandies, à commencer par Bloc-notes et l’Explorateur. Une fenêtre réduite ou entièrement hors écran reste identifiable dans la liste, avec une indisponibilité expliquée pour cette première version. Refuse proprement une cible exclue, non manipulable ou inaccessible. Ne force pas une fenêtre de taille fixe. Ne change aucun style de fenêtre, ne force pas l’ordre d’empilement et n’active pas volontairement d’application tierce. Aucune saisie simulée par l’application, fermeture de cible ou modification d’une fenêtre voisine.

Les favoris, la mémorisation, les échanges, la récupération et l’ordre personnalisé restent visibles et inactifs dans le mode réel, y compris au clavier. Aucun service, installation, démarrage automatique, élévation, modification des écrans, des bureaux virtuels ou d’Hyper-V. Aucun transfert vers Zenith Ice. Préserve les autres projets et les données de l’utilisateur.

**Dépôt public.** Conserve les protections de TM-003. Aucun contenu de document, titre réel, capture du bureau, identifiant natif, chemin personnel, journal de session, profil, secret ou binaire dans Git. Preuves graphiques exclusivement sur données synthétiques maîtrisées. Rapporte les mesures réelles anonymisées. Le code et les données de développement sont jetables, sans migration. Préserve les originaux, les preuves antérieures et l’historique Git.

## 6. Recette et verdict

**Le graphisme et l’ergonomie comptent autant que le code. Aucune simplification graphique.** Préserve les [deux originaux V2](../maquettes/v2), la carte, les miniatures, les illustrations, les couleurs, la typographie, les états, la navigation et les interactions validées. Utilise le bandeau et les retours existants pour distinguer aperçu, action vérifiée, refus et annulation. Aucun dialogue systématique ni nouveau raccourci à deux mains.

| Contrôle | Preuve attendue |
| --- | --- |
| Windows réel sur la VM | Build Release et lanceur. Depuis un Bloc-notes de test, `Alt + ² → D → Z`. Mesure indépendante avant, après et après retour, avec état, rectangle attendu, rectangle obtenu et écarts. Vérifie aussi une fenêtre d’Explorateur de test. |
| Géométrie et historique réels | Sur témoins redimensionnables créés pour le test, exercer les 14 placements, Espace sans effet sur écran identique, les retours successifs, le départ agrandi et la restauration après annulation. Contrôler le maintien du clavier dans le panneau. |
| Deux témoins homonymes | Appeler depuis le premier, sélectionner le second via `A`, déplacer puis annuler. Mesurer que le premier est resté intact. Tester la fermeture de la cible entre relevé et commande et un changement manuel avant `Z`. |
| Commandes sans effet de bord | Lancement, rappel, survol, Tab, sélection, pagination, écran seul, famille seule, Échap, F5, destination absente, maintien prolongé, commandes périmées, mauvais mode. Vérifier l’absence d’écriture. Tester aussi le premier clic et `D → Z` rapide. |
| Plusieurs écrans synthétiques | Même calculateur et chemin de commandes avec exécuteur factice. Exercices aller-retour sur 1, 2 et 3 écrans, dont `3 → D → Z` et `3 → Espace → Z`, tailles impaires, portrait, coordonnées négatives, DPI mixtes, barre décalée, fenêtre à cheval et écran retiré. Attendus indépendants. Simuler aussi un déplacement partiel ou refusé. |
| Rendu et régressions | Comparer les rendus côte à côte en clair et sombre, 390 et 688 px, données et états comparables. Vérifier le contour, l’aperçu, le résultat, Annuler actif/inactif, les messages et le focus. Rejouer les tests voisins TM-003 et la simulation V2, dont 42 placements, six ordres et 43 paires de référence. Contrôler les deux variantes du raccourci et leur libération. |

Distingue dans le rapport les observations Windows, les scénarios synthétiques et ce qui reste à confirmer sur matériel. **Un seul écran réel sur CODEX_VM suffit pour un GO pour recette sur VM** si les déplacements et annulations ont été mesurés dans l’exécutable et si le chemin multi-écrans est éprouvé en synthétique. Aucun GO matériel multi-écrans sur cette base. Une mauvaise cible, une écriture sans commande ou une annulation qui déplace la mauvaise fenêtre impose un NO-GO. Signale tout contrôle non exécuté ou résultat incomplet.

## 7. Remise à David et arrêt

1. Laisse la build Release prête sur CODEX_VM. Ferme uniquement tes instances et témoins de test, libère les raccourcis. Actualise [ATELIER.md](../ATELIER.md), les tests reproductibles et le lanceur si nécessaire. Donne en privé le lien cliquable du lanceur et un essai d’une minute sur l’unique écran de la VM.
2. Publie les sources, tests, notice, rapport `reports/TM-004_premiere_teleportation_reelle.md` et les preuves synthétiques utiles sous `reports/TM-004/`. Explique les choix de placement, les protections, les mesures et limites, les comparaisons graphiques et le verdict **GO pour recette sur VM**, **PARTIEL** ou **NO-GO**.
3. **Même en cas de résultat partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, et pousse sur `origin/main` sans forcer. Vérifie la présence du commit sur la branche distante et l’accès aux livrables sur GitHub. Transmets le SHA vérifié et le lien direct du rapport. Si le push échoue, indique le SHA local et le blocage exact.
4. **Arrêt à TM-004 pour la recette de David.** Ne lance pas TM-005.

Bonne première téléportation ! ❤️
