# TM-001 · Téléporte-moi ! — La V2 dans sa première fenêtre Windows

**19 décembre 2026 · CODEX_VM · [ugadavid/teleporte-moi](https://github.com/ugadavid/teleporte-moi) · branche `main`**  
**Autorisation** — Réaliser et tester l’atelier Windows en simulation, puis le remettre à David pour recette sur la VM.

Coucou Codex ❤️

On aimerait pouvoir envoyer une fenêtre à l’autre bout d’un bureau de trois écrans avec la seule main gauche. Voici la première expérience à réussir. David lance Téléporte-moi !, relâche la souris et tape successivement **3**, **D**, puis **Z**. L’Explorateur passe de la moitié gauche de l’écran central à la moitié droite du troisième écran, puis retrouve sa place. Aucun accord de touches, aucune course contre la montre, aucune fenêtre réelle déplacée.

La V2 est la référence choisie par David. Ton travail consiste à faire vivre **toute cette V2** dans l’application Windows et à nous montrer que le résultat est fidèle et agréable à utiliser.

## 1. Point de départ

- Vérifie la machine, le dossier et le dépôt. Sur CODEX_VM, utilise le clone de `ugadavid/teleporte-moi` ou clone-le dans un dossier dédié si nécessaire. Respecte les consignes applicables, contrôle `origin`, l’identité Git et les modifications locales. Synchronise `main` par avance rapide uniquement avant d’intervenir. Protège tout travail préexistant.
- Relis cette mission et les deux fichiers de référence sur la branche synchronisée. Les sources et données de développement sont jetables. Aucune migration à prévoir. Préserve l’historique, les originaux, les autres projets et les données personnelles.
- Le dépôt est **public**. La maquette et ses exemples fictifs sont autorisés. Travaille avec un profil de test isolé. Ne publie aucune capture du bureau, donnée personnelle, information d’accès, trace brute de la machine ou chemin de profil privé.

### Les deux fichiers de référence

| Fichier | Usage |
| --- | --- |
| [teleporte-moi-v2.html](../maquettes/v2/teleporte-moi-v2.html) | Fragment original exact de la conversation, avec HTML, CSS et JavaScript. Référence immuable. |
| [teleporte-moi-v2-autonome.html](../maquettes/v2/teleporte-moi-v2-autonome.html) | Document ouvrable directement dans Edge. Il contient le fragment intact entre deux commentaires, le cadre de présentation, le choix du thème et les 19 icônes Lucide locales avec leur licence. Base d’intégration et témoin de comparaison. |

Empreintes SHA-256 des fichiers UTF-8 avec fins de ligne LF, dans le même ordre.

```text
1fbce37bec0c5b4b340ca4ae034f76132b503a5d84114f372021e30bd8b25b48
5434a00d846ac82a71193b4dcb7942c91ef67aafd952779ee0833347aefee9da
```

Compare le fragment embarqué à l’original. Si les références divergent, identifie la cause avant de poursuivre. Ne modifie jamais le témoin pour faire passer une comparaison. Les tests de logique réalisés en amont ne prouvent ni le rendu dans WebView2 ni la prise en charge du clavier dans la VM.

## 2. Ce que tu construis

Crée un petit exécutable d’atelier en **C# / .NET 10, WPF et WebView2**. WPF accueille la fenêtre. WebView2 affiche la vraie V2. Réutilise directement le document autonome comme ressource locale de l’application, par exemple en le liant au projet et en le copiant à la compilation. Garde une seule source effective de l’interface, sans réécriture en XAML, sans dépendance au répertoire courant. Conserve les notices Lucide. Documente les prérequis, y compris le runtime WebView2, et la version des dépendances employées.

- Un lancement direct ouvre le panneau, prêt à recevoir la première frappe. Le clavier fonctionne sans clic préalable, y compris après un retour dans l’application. La fermeture standard de la fenêtre termine proprement l’atelier. Vérifie la relance.
- La fenêtre doit présenter le panneau entier au format de départ, avec un cadre discret et sans chrome de navigateur. Préserve la taille de lecture, laisse les vues plus longues accessibles, respecte la zone de travail et les adaptations de largeur de la V2. Garde le zoom à 100 % pour la comparaison.
- Fonctionnement local et hors ligne une fois les prérequis en place. Aucun serveur de développement, appel distant ou CDN à l’exécution. Le profil WebView2 et les sorties de compilation restent hors Git.
- Conserve le mode **Simulation · V2**, les trois écrans fictifs même si la VM n’en expose qu’un, les quatre fenêtres, les deux favoris initiaux et la durée de vie limitée à la session. Les touches n’agissent que dans l’atelier au premier plan.

**Graphisme et ergonomie ont le même poids que le code. Aucune simplification graphique.** Respecte le bandeau, les icônes, les paysages et miniatures, la fenêtre active, les contours d’aperçu, les pastilles de touches, les couleurs, la typographie, les proportions, les espacements, les états, l’ordre de navigation et chaque interaction. Pas de menu réduit, de nouveaux onglets ni de commandes provisoires. Si un défaut existe déjà dans la V2, reproduis-le sur le témoin, distingue-le d’un défaut d’intégration et documente-le pour arbitrage. Corrige les défauts de l’hôte dans cette mission.

**Limites de TM-001.** Aucun branchement sur les fenêtres ou moniteurs réels, aucune détection de fenêtre active du système, aucun raccourci global, interception système, processus résident, démarrage automatique ou service. Aucun stockage permanent des favoris. Aucun installateur, transfert vers une autre machine, publication de binaire ou distribution. La simulation reste ouverte après une action, comme dans la V2. Échap revient en arrière ou abandonne la sélection en cours.

## 3. Recette ciblée

Les trois écrans sont numérotés de gauche à droite au départ. L’Explorateur « Captures d’écran » est actif à gauche sur le 2, TRAME est sur le 1, Chrome à droite sur le 3 et le Bloc-notes est hors écran. Repars de cet état pour les scénarios indépendants. Les touches s’utilisent **successivement**, dans le contexte affiché.

| Parcours | Résultat observable |
| --- | --- |
| Première frappe `3` puis `D`, puis `Z` | Aperçu de destination, moitié droite du 3, retour exact à gauche du 2. Tester la rangée haute AZERTY sans Maj, avec une pause entre les touches. |
| `B` essentiels, `W` quarts, `T` tiers | Contrôler les **42 combinaisons** de destinations et de placements. Pour chaque écran, cinq essentiels `Q S D F C`, quatre quarts `Q S D F`, cinq tiers et deux tiers `Q S D F G`. Vérifier les coordonnées et dimensions attendues, pas seulement le libellé. Centrer conserve la taille. |
| `3` puis Espace, puis `1` et Échap | Même disposition sur le 3. La destination en attente est ensuite abandonnée sans déplacement. |
| `A` puis `2`, puis `X` puis `1` | TRAME devient la cible et échange sa place avec l’Explorateur. `Z` restaure ensemble les deux positions, dimensions et la cible précédente. |
| `1` puis `R`, puis `Z` | Bloc-notes récupéré et centré sur le 1. Compteur à zéro, récupération indisponible. Annuler le remet hors écran et rétablit le compteur. |
| `E` puis `5` | Ordre visuel 3–1–2. Les fenêtres restent attachées aux mêmes numéros. Contrôler les six ordres et le choix d’écran après permutation. |
| `V` puis `2`, puis `Z` | « Rédaction en duo » place TRAME sur les deux tiers gauches du 2, l’Explorateur sur le tiers droit et Chrome agrandi sur le 3. Une annulation restaure le bureau entier. |
| `Y`, nommer, enregistrer, rappeler via `V`, supprimer | Essayer un placement puis tout le bureau. Réutiliser un placement sur une autre cible. Le champ accepte lettres, accents, espaces et chiffres sans déclencher de commandes. La relance retrouve seulement les favoris initiaux. |
| Survol, navigation au clavier, clics et annulations successives | Un aperçu seul ne modifie ni disposition ni historique. Les contrôles visibles restent accessibles. Hors de l’atelier, aucune touche n’agit sur la simulation. |

Automatise les répétitions à faible coût et garde quelques parcours réels dans l’exécutable, dont le premier entièrement au clavier. Vérifie les changements de focus et la saisie AZERTY sur la VM. Si une configuration manque, décris ce qui a été réellement testé et ce qui reste à confirmer.

### Preuve visuelle

Ouvre le document autonome dans Edge et l’application compilée côte à côte. Compare les surfaces utiles à largeur CSS, état, thème, taille du texte, zoom et échelle Windows équivalents. Note les conditions et les versions utilisées. Compare au minimum l’accueil, une destination en attente, les quarts, les tiers, les fenêtres, l’échange, l’ordre et les favoris avec saisie. Vérifie aussi une largeur étroite et les deux thèmes. Contrôle les icônes après changement de vue, les débordements, le focus et la lisibilité.

Conserve quelques paires de captures recadrées **au seul contenu fictif** et indique les écarts constatés et corrigés. Laisse les preuves sur la VM si elles ne sont pas publiables. L’identité des sources et une compilation réussie ne suffisent pas à établir la fidélité visuelle. Si une comparaison est impossible, indique **non vérifié**. Toute divergence visible persistante doit être signalée. La validation d’usage revient à David.

## 4. Remise et arrêt

1. Laisse sur CODEX_VM l’atelier compilé et un lanceur Windows simple, utilisable hors de l’IDE par double-clic. Donne à David le chemin cliquable du lanceur dans ta réponse privée et un essai de 30 secondes. Aucun déploiement sur Zenith Ice.
2. Versionne les sources, le projet, les exclusions Git utiles, le lanceur, les contrôles reproductibles et une courte notice de compilation et de lancement. Préserve les références et le contenu initial du dépôt.
3. Rédige `reports/TM-001_atelier_windows_v2.md`. Indique les commandes, les essais exécutés ou omis, les résultats chiffrés, la comparaison graphique, les preuves, les réserves et un verdict motivé **GO pour recette sur VM**, **PARTIEL** ou **NO-GO**. Distingue clairement la simulation de toute opération Windows réelle.
4. **Même si le résultat est partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, puis pousse sur `origin/main` sans forcer. Vérifie que le SHA est présent sur la branche distante et que le rapport et les livrables sont consultables sur GitHub. Transmets le SHA vérifié et le lien direct du rapport. En cas d’échec du push, donne le SHA local et le blocage exact.
5. Arrête-toi là, sans démarrer TM-002. David doit pouvoir prendre le clavier et faire sa recette. ❤️
