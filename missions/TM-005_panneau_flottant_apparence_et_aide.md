# TM-005 · Panneau flottant, apparence et aide

**19 décembre 2026 · CODEX_VM · [ugadavid/teleporte-moi](https://github.com/ugadavid/teleporte-moi) · branche `main`**

Coucou Codex ❤️

**TM-004a validée par David.** La sélection rapide et les fenêtres réduites fonctionnent à sa satisfaction. Avant la livraison, il veut garder à l’écran le seul panneau arrondi et pouvoir choisir son apparence sans toucher à Windows. Ajoutons une aide à la hauteur du reste de l’application.

**GO pour implémenter et tester sur CODEX_VM.** Aucune livraison finale dans cette mission. Pars de [TM-004a](https://github.com/ugadavid/teleporte-moi/commit/17f1332ff087078911d77d4f84bcf2cd86a91099). Vérifie les consignes, le dossier, l’identité Git, `origin` et la branche. Préserve les travaux locaux et synchronise `main` en avance rapide uniquement. Relis le présent mandat, le [rapport précédent](../reports/TM-004a_fenetres_reduites_et_selection_rapide.md) et la [notice](../ATELIER.md).

## 1. Référence et intention graphique

Ouvre la [maquette interactive V3](../maquettes/v3/Teleporte-moi-V3.html) localement. Essaie F2, Sombre, le curseur puis F1. Elle réutilise la [simulation V2](../maquettes/v2) pour illustrer le bandeau, les réglages et l’aide. Le paysage est un bureau fictif qui sert uniquement à visualiser la transparence. La réduction et la fermeture du navigateur y sont simulées. Les exemples de version et d’outils y décrivent la maquette. La V3 est une proposition à confronter à la vraie fenêtre. David validera le rendu de l’application sur la VM.

**Graphisme et ergonomie ont le même poids que le code. Aucune simplification graphique.** Préserve les fichiers V2 et V3, la fidélité des composants du panneau et les preuves antérieures. Reprends le bandeau et les nouvelles vues de la V3 dans le projet existant, avec les données et le fonctionnement réels de TM-004a. Conserve les écrans, leurs paysages intérieurs, les miniatures, pictogrammes, touches visibles, coins arrondis, cartes, familles, contours, états, messages et focus. La suppression demandée porte sur l’enveloppe extérieure.

## 2. Le panneau devient la fenêtre

Le cadre natif actuel vient de [MainWindow.xaml](../src/TeleporteMoi/MainWindow.xaml). L’espace pointillé et les marges viennent aussi du document HTML, dont la carte centrale est limitée à 640 px CSS. Traite les deux couches, y compris au chargement et au rappel.

- Seule la palette flotte sur le bureau. Retire barre de titre Windows, second titre, bordure de redimensionnement, fond pointillé et marges externes. Garde des coins réellement dégagés et une ombre légère. Aucun rectangle opaque résiduel, aucune grande zone invisible qui intercepte les clics. Ne livre pas de paysage de démonstration en arrière-plan.
- Interdis l’agrandissement et le plein écran du **panneau** par bouton, double-clic, menu système et commandes usuelles de la fenêtre. Empêche le retour à l’état maximisé après réduction. **Garde S · Agrandir pour la fenêtre cible**. Conserve la présence dans la barre des tâches, la réduction, Alt + F4 et la libération du raccourci à la fermeture.
- Intègre au bandeau, à côté de Favoris, **Apparence**, **Aide**, **Réduire**, **Fermer** avec icônes cohérentes, libellés accessibles, infobulles et navigation au clavier. Réduire range le panneau en gardant le raccourci. Fermer quitte réellement. Pas de nouvelle barre. Permets de glisser par la partie libre du bandeau sans voler le clic d’un bouton. Conserve un moyen de recentrer le panneau au clavier, par exemple depuis Apparence.
- Largeur naturelle proche des 640 px CSS actuels. Adapte largeur et hauteur au contenu et à la zone utile de l’écran courant. Garde le haut stable à l’ouverture de la liste, de l’aide et des réglages dans la mesure du possible. Si la place manque, fais défiler le contenu et garde le focus visible et la fermeture accessible. Aucune coupure sur écran court, DPI élevé ou écran débranché. Ne transforme pas les pixels CSS en pixels physiques sans conversion.

## 3. Apparence · F2

Actuellement la feuille V2 emploie `color-scheme: light dark` et `light-dark()`. Les tests de rendu émulent les deux préférences. David doit pouvoir faire son choix directement depuis l’application.

- Bouton identifiable dans le bandeau et **F2** local. Propose **Système**, **Clair**, **Sombre**, sélection visible. Système au premier lancement suit la préférence des applications Windows et ses changements. Clair et Sombre la remplacent uniquement dans Téléporte-moi !, y compris pour l’aide, les listes et les boutons de fenêtre. Ne touche à aucun paramètre Windows.
- **Transparence du fond** en pourcentage, avec aperçu immédiat. Proposition initiale de 0 % (opaque par défaut) à 40 % par pas de 1. Curseur accessible par Tab, flèches et Q/D quand il a le focus. Réinitialiser revient à Système et 0 %. Terminé ou Échap revient au panneau avec le réglage choisi. Les textes, pictogrammes, touches, contours et commandes doivent rester nets et contrastés sur fond sombre, clair ou chargé. Réduis le plafond si une mesure de contraste l’exige et documente le résultat.
- Le bureau et les fenêtres **réellement derrière** doivent transparaître. N’applique pas une opacité uniforme à toute la fenêtre. Distingue la composition WPF, le support WebView2 et la surface CSS du panneau. Teste le chemin de composition sur la VM avant de conclure. Préserve le focus et la qualité du texte si tu adaptes le contrôle WebView2. Aucun faux fond, capture du bureau, collage d’image ou passage des clics au travers des commandes. Si la transparence réelle reste impossible dans l’environnement, conserve le fond opaque lisible, explique la limite dans l’interface et rends un verdict PARTIEL.
- Mémorise localement le thème et le pourcentage entre les lancements de l’application. Valeurs bornées, repli sûr si le réglage est absent ou invalide, démarrage sans flash clair en mode sombre. N’ajoute aucun historique de fenêtres sur disque. Le stockage navigateur de la maquette ne sert qu’à sa démonstration.

## 4. Aide · F1

Le bouton **?** et **F1** ouvrent dans le panneau une aide locale, en français et utilisable hors connexion. Reprends les quatre rubriques suivantes dans cet ordre. Prévois une navigation directe par rubrique et des titres lisibles, un défilement au clavier et un retour visible.

| Rubrique | Contenu attendu |
| --- | --- |
| **Présentation** | À quoi sert Téléporte-moi !, démarrage en trois gestes, sélection automatique et manuelle, bleu et ambre, numérotation des écrans, fenêtres réduites, annulation et cas où une commande est refusée. Exemples applicables sur un seul écran et sur trois écrans. |
| **Raccourcis** | Classement par geste. Affiche le rappel réellement configuré et son indisponibilité éventuelle. Détaille A, chiffres AZERTY et pavé numérique, Q/D dans la liste, choix d’écran, les 14 placements B/W/T avec chaque touche, Espace, Z, F5, Échap, F1, F2, réduction et fermeture. Distingue les commandes du mode actif et celles de la simulation. |
| **Version** | Nom de l’application, version réellement construite, date de cette version, état atelier, mode réel ou simulation, identifiant de révision court si disponible. Distingue la version du logiciel du numéro de mission. Utilise une seule source de métadonnées et évite les valeurs inventées ou figées dans l’aide. |
| **Outils** | Présente les outils et composants réellement employés avec leur rôle et, quand disponible, leur version effective. Distingue .NET, WPF, WebView2 SDK et runtime, Win32/DWM, HTML/CSS/JavaScript, Lucide et les crédits/licences applicables. Aucune donnée personnelle ou chemin de profil. |

**Priorité à la main gauche.** Pendant l’aide ou les réglages, aucun chiffre, D, Q, Z, Espace, Entrée ou F5 ne doit agir sur une cible ou être rejoué ensuite. F1/F2 ouvrent directement la bonne vue. Échap ferme d’abord la vue active et redonne le focus à la commande précédente. Conserve la cible, la famille, l’historique, la page de liste et la destination si le contexte est toujours valide. Le rappel global continue à ranger ou rappeler le panneau selon TM-004a. Annule les intentions périmées, sans réactiver une commande après changement de cible.

## 5. Recette ciblée et preuves

1. **Fenêtre native entière.** Compare avant/après sur la VM, en état normal, après tentative d’agrandissement, réduction et rappel. Contrôle les coins, marges, ombre, clics hors panneau, déplacement par le bandeau, hauteur, focus et fermeture. Une capture du seul HTML ne prouve pas la disparition du cadre WPF.
2. **Transparence réelle.** Place derrière la fenêtre un témoin synthétique que tu crées, avec aplats clairs et sombres interchangeables. À position identique, varie le témoin à 0 %, à mi-course et au maximum. Montre qu’à 0 % le fond de la palette reste stable, puis réagit au témoin à mesure que le curseur augmente. Vérifie la lisibilité et l’opacité des commandes. Utilise uniquement des cadrages maîtrisés avec données fictives.
3. **Rendu et préférences.** Inspecte côte à côte les vues clair/sombre, largeur normale et étroite, écran court et DPI élevés. Prouve les trois choix, le changement système simulé si nécessaire, le réglage au clavier, le redémarrage, la remise à zéro et un réglage invalide. Indique les configurations réelles et simulées séparément.
4. **Aide et sécurité des touches.** Contrôle les quatre rubriques, la cohérence des raccourcis avec le mode actif et `--raccourci Alt+Q`, les vraies versions, l’absence d’écriture pendant les vues et la restitution du focus. Teste notamment F2 → curseur → D → Échap puis D → Z sur un témoin. Seul le second D doit déplacer la fenêtre.
5. **Non-régression.** Lanceur Release, Alt + ², premier clic, première frappe, enchaînement rapide, pagination pendant F5, ouverture depuis une fenêtre réduite, Espace, D et Z, placement S de la cible, libération des raccourcis et isolation de `--simulation`. Conserve une comparaison de référence V2 intacte. Rends compte séparément des écarts voulus de l’enveloppe et des nouvelles vues, sans remplacer les anciens témoins pour obtenir artificiellement zéro écart.

Travaille uniquement sur CODEX_VM dans ce projet et sur tes témoins de test. Respecte l’isolation de la page locale et du pont natif. Préserve les originaux, preuves antérieures et l’historique Git. Code et données de développement jetables, sans migration. Dépôt public. Aucune capture personnelle de David, titre de fenêtre réel, fond d’écran personnel, identifiant système, profil, secret ou binaire publié. Aucune modification de l’hôte, d’Hyper-V ni de la configuration Windows. Pas de nouvelle fonctionnalité de placement, d’installation, de transfert vers Zenith Ice ou de livraison finale.

## 6. Remise et arrêt

- Laisse la Release prête sur CODEX_VM. Ferme tes témoins, libère les raccourcis et donne en privé le lien cliquable du lanceur avec un essai d’une minute pour David.
- Mets à jour [ATELIER.md](../ATELIER.md). Livre sources, tests reproductibles, preuves synthétiques sous `reports/TM-005/` et rapport `reports/TM-005_panneau_flottant_apparence_et_aide.md`. Précise les observations, limites et tests non exécutés. Verdict **GO pour recette sur VM**, **PARTIEL** si une exigence reste à démontrer ou **NO-GO** en cas de déplacement involontaire ou régression bloquante.
- **Même en cas de résultat partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, et pousse sur `origin/main` sans forcer. Vérifie la présence du SHA sur la branche distante et l’accès aux livrables sur GitHub. Transmets le SHA vérifié et le lien direct du rapport. En cas d’échec du push, indique le SHA local et le blocage exact.
- **Arrêt à TM-005 pour la recette de David.** Bonne mission ! ❤️
