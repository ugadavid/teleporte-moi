# TM-002 · Téléporte-moi ! — Premier clic et raccourci global

**19 décembre 2026 · CODEX_VM · [ugadavid/teleporte-moi](https://github.com/ugadavid/teleporte-moi) · `main`**  
**Mandat** — Corriger le clic perdu et permettre de rappeler ou réduire l’atelier au clavier depuis une autre application. Les déplacements restent simulés.

Coucou Codex ❤️

Bonne nouvelle ! David a essayé la **touche physique 3 de la rangée haute AZERTY sans Maj** dans TM-001. Elle fonctionne parfaitement. Cette réserve est levée sur sa configuration. Conserve ce comportement sans remappage. Merci aussi d’avoir isolé le problème du premier clic dans les deux rendus et préservé notre référence.

Pour cette deuxième étape, voici le geste qu’on veut réussir. L’atelier tourne déjà. Depuis un Bloc-notes de test, David appuie sur **Alt + ²**, relâche les touches, puis tape **3**, **D**, **Z** de la main gauche, à son rythme. Le panneau reçoit la toute première frappe. Le même raccourci permet de le ranger. S’il passe du clavier à la souris en cours de route, un seul clic doit suffire.

## 1. Repartir de TM-001

- Sur CODEX_VM, vérifie le dépôt, `origin`, la branche, l’identité Git et les consignes applicables. Préserve les modifications locales. Synchronise `main` par avance rapide uniquement, puis relis cette mission. Le [commit TM-001](https://github.com/ugadavid/teleporte-moi/commit/e601a6b7e926187c29cce6738f6285406e202744) est le point de comparaison, pas une cible de réinitialisation.
- Relis le [rapport TM-001](../reports/TM-001_atelier_windows_v2.md), la [notice](../ATELIER.md), le [projet WPF](../src/TeleporteMoi), les [tests](../tests) et les [références V2](../maquettes/v2). Conserve les deux HTML de référence, leurs empreintes et les preuves TM-001 intacts.
- **Le graphisme et l’ergonomie ont exactement le même poids que le code. Aucune simplification graphique.** Préserve la V2 intégrale, ses commandes, aperçus, miniatures, raccourcis locaux, favoris, historique, adaptation en largeur, thèmes, icônes et licences. La seule différence voulue dans les interactions existantes est la correction du clic. Garde la mention de simulation.
- Développement jetable, aucune migration. Respecte les originaux, les autres projets et l’historique Git. Le dépôt est public. Utilise des données fictives et des profils isolés. Aucune capture du bureau, contenu d’application tierce, donnée personnelle, chemin de profil privé, secret ou binaire dans Git.

## 2. Un clic doit suffire

### Reproduire et corriger

Depuis un accueil neuf, amène le focus sur **Normal** avec Tab (15 frappes dans la V2, vérifie la cible). L’aperçu apparaît. Clique **sur la miniature Chrome de l’écran 3**, bien à l’intérieur du dessin de la fenêtre, en plus de rejouer exactement le point testé par TM-001. Dans TM-001, la destination reste sur le 2 au premier clic et passe au 3 au deuxième.

Le `focusout` de la zone de placement appelle `drawDefault()` et le contenu des miniatures est remplacé entre l’appui et le relâchement. Vérifie ce diagnostic et applique le plus petit correctif robuste côté application. Une piste consiste à laisser le bouton stable de l’écran recevoir le pointage sur toute sa surface, dessins décoratifs compris. Garde le clic normal au relâchement, les annulations de geste et l’activation clavier. Aucun double déclenchement, clic synthétique, délai arbitraire ou validation au simple appui.

Le document autonome de TM-001 est copié tel quel par le projet. Garde cette source unique et isole le correctif dans le code ou les ressources de l’atelier. Évite une deuxième V2 copiée et maintenue à la main. Le correctif doit être actif dans la vraie build Release, y compris sans outil de test. Documente la différence et garde les contrôles d’intégrité du témoin.

### Ce que le test doit prouver

- Dans [vues.mjs](../tests/vues.mjs), la sonde actuelle compare seulement les deux résultats. Fais constater séparément le comportement du témoin et impose **3 dès le premier clic** dans WebView2. Sur la configuration TM-001, la trace attendue est `[2, 3]` côté témoin et `[3, 3]` côté application. Ne rends pas la réussite de l’application dépendante de la persistance du défaut dans une future version d’Edge.
- Utilise de vrais événements de pointeur avec appui et relâchement au même endroit. Vérifie que le point atteint bien le dessin apparent de Chrome. Après un seul clic, destination 3, aperçu clavier terminé, contour de destination correct, aucune fenêtre encore déplacée et historique inchangé. Puis `D` applique une fois et `Z` revient à l’état initial en une fois.
- Vérifie aussi une zone libre de la miniature, un autre écran, un clic direct sans aperçu, Tab et Entrée, le survol seul et un appui relâché hors du bouton. Ne déplace rien sur aperçu ou geste abandonné. Montre que le contrôle du premier clic différencie TM-001 du correctif.

## 3. Rappeler l’atelier depuis Windows

### Contrat d’usage pour cette recette

| Situation | Résultat attendu avec le raccourci |
| --- | --- |
| Atelier réduit ou derrière une autre application | Restaurer si nécessaire, afficher au premier plan et donner le focus à WebView2 sans clic. |
| Atelier déjà au premier plan | Réduire dans la barre des tâches. L’application continue de tourner et reste rappelable. |
| Raccourci maintenu | Une seule bascule jusqu’au relâchement. |
| Atelier quitté par la croix ou Alt+F4 | Processus terminé, raccourci libéré. Un nouveau lancement doit pouvoir le reprendre. |

Le lancement manuel existant ouvre toujours la fenêtre. Conserve la même session en réduisant et rappelant le panneau, sans recharger le document. Préserve le contexte, la sélection, les favoris et l’historique. Si un nom de favori était en cours de saisie, conserve le texte et rends le focus au champ. Hors saisie, la première commande après rappel doit parvenir au panneau. Ne laisse ni Alt bloqué ni caractère parasite. Échap garde sa sémantique V2. Une action simulée laisse le panneau ouvert.

**Choix de départ pour la recette** — `Alt + ²` sur AZERTY français, avec l’Alt gauche et la touche ² à gauche du 1. Distingue cette touche du chiffre 2 de la rangée haute et du 2 du pavé numérique. Vérifie le code virtuel sur la disposition réellement utilisée. Indique dans la notice comment sélectionner une autre combinaison à gauche du clavier sans recompiler. Une option de lancement documentée suffit. Aucun écran de réglages supplémentaire.

- Utilise le mécanisme Windows [RegisterHotKey](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-registerhotkey), `WM_HOTKEY`, `MOD_NOREPEAT` et [UnregisterHotKey](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-unregisterhotkey), liés au cycle de vie de l’hôte WPF. Ne réserve qu’une combinaison. Pas de crochet clavier global, de sondage continu ni de capture des frappes des autres applications.
- Si la combinaison est indisponible, invalide ou déjà occupée, donne un message clair indiquant le raccourci concerné et la solution. Conserve l’accès manuel à l’atelier. Ne détourne pas le raccourci d’un autre processus, ne choisis pas de remplacement silencieux. Un second lancement ne doit pas perturber le premier.
- Évite les inscriptions multiples, libère les ressources en sortie normale et en cas d’échec d’initialisation. Seul un rappel volontaire peut amener l’atelier au premier plan. Si Windows refuse l’activation, constate et signale la limite sans forcer le focus en boucle.

**Frontière de TM-002** — Seule la propre fenêtre de Téléporte-moi ! change réellement d’état. Les fenêtres et les trois écrans du panneau restent fictifs. Aucune identification ou mémorisation de fenêtre tierce, énumération, lecture de titre ou manipulation d’une autre fenêtre. Aucun service Windows, démarrage automatique, installation, privilège administrateur, icône de notification, persistance des bureaux ou livraison sur Zenith Ice. Ne démarre pas TM-003.

## 4. Recette sur CODEX_VM

1. **Compilation et fidélité.** Compile en Release. Rejoue la suite existante adaptée à la divergence intentionnelle du clic. Vérifie les 42 placements, les six ordres, les 19 icônes et les 41 comparaisons à états identiques. Préserve les assertions utiles de [atelier.mjs](../tests/atelier.mjs). Si la méthode d’intégration change, contrôle le témoin et le correctif de manière distincte. Rapporte les écarts. Compare visuellement le rendu réel de l’accueil et de la destination après le premier clic, clair et sombre, à conditions équivalentes. Ne modifie pas les images de référence pour masquer une différence.
2. **Raccourci réellement global.** Avec la build normale et un Bloc-notes de test au premier plan, essaie le rappel depuis l’arrière-plan puis depuis l’état réduit. Relâche la combinaison et enchaîne `3 → D → Z` avec et sans pause. Vérifie le premier caractère sans clic et l’absence de frappe parasite dans le Bloc-notes. Hors panneau, les touches ordinaires restent disponibles, y compris `3`, `D`, `Z` et `²` seule. Contrôle le maintien et plusieurs cycles de bascule, dont un entre un déplacement et son annulation, puis un pendant une saisie de favori.
3. **Conflit et sortie.** Teste une combinaison occupée dans un contexte isolé, l’alternative configurée, la fermeture puis la réattribution du raccourci. Vérifie que l’atelier reste accessible par la barre des tâches en cas de problème. Ne laisse pas de processus de test détenant la combinaison.
4. **Niveau de preuve.** Distingue les événements DOM ou DevTools, l’entrée Windows et le clavier physique. Une commande injectée dans WebView2 ne valide pas un raccourci global. Si l’outil VM ne transmet pas correctement ², vérifie autant que possible le chemin Windows, teste l’alternative et précise ce qui reste à confirmer par David. Ne transforme pas la validation humaine du 3 dans TM-001 en preuve du rappel global de TM-002.

## 5. Remise

- Mets à jour les sources, les tests et [ATELIER.md](../ATELIER.md). Conserve le [lanceur habituel](../Lancer-Teleporte-moi.cmd). Laisse l’atelier Release prêt sur CODEX_VM et indique à David, en privé, le lien du lanceur, la combinaison effective, la façon de quitter et deux essais très courts pour le raccourci et le clic.
- Publie `reports/TM-002_premier_clic_et_raccourci_global.md` avec le diagnostic, le correctif, les observations avant/après, les commandes, les résultats distincts du clic, du raccourci et de la fidélité graphique, les limites et un verdict motivé **GO pour recette sur VM**, **PARTIEL** ou **NO-GO**. Distingue une validation technique d’une validation d’usage. Aucune opération sur les fenêtres tierces ne fait partie du verdict.
- **Dans tous les cas, même partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, et pousse sur `origin/main` sans forcer. Vérifie le SHA sur la branche distante et l’accessibilité des livrables. Transmets le SHA vérifié et le lien direct du rapport. Si le push échoue, indique le SHA local et le blocage exact.
- Arrête-toi à TM-002 pour la recette de David. Merci mon Codex ❤️
