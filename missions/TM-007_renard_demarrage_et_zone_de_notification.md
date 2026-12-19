# TM-007 · Le renard, le démarrage automatique et la zone de notification

**Téléporte-moi ! · alpha-0.1.6.1 · Édition personnelle · Windows 11 x64 · 19 décembre 2026**

Coucou Codex ❤️ David a validé [TM-006](../reports/TM-006_aide_et_livraison_Zenith_Ice.md) sur ses trois écrans. Notre renard polaire prend la relève de l’avion ! Après réglage, David doit pouvoir ouvrir sa session, travailler sans voir le panneau, puis taper **Alt gauche + ² → 3 → D → Z** d’une main. Le premier rappel doit déjà viser la bonne fenêtre. Un nouvel Alt + ² range le panneau et le renard veille près de l’horloge.

**GO pour implémenter, qualifier et préparer la remise sur CODEX_VM.** David assure le transfert manuel et l’installation sur Zenith Ice. Aucun accès à l’hôte, à ses partages ni à Hyper-V. La livraison reste privée.

## 1. Partir de la bonne version

- Vérifie machine, projet, consignes applicables, identité Git et GitHub, `origin` et état local. Préserve tout travail en cours. Synchronise `main` en avance rapide uniquement, puis relis ce mandat et la [notice](../ATELIER.md). Base validée [dccf929](https://github.com/ugadavid/teleporte-moi/commit/dccf929eaf2e614f093af14f600f7f5153b7d12e), ancienne fabrication [816f58a](https://github.com/ugadavid/teleporte-moi/commit/816f58af61027f72f43ef4095147a96744a8f556).
- Version demandée **alpha-0.1.6.1**. Le quatrième nombre vaut **1**. Affiche le libellé complet dans l’aide, le produit, le Setup, l’entrée Windows, la notice, le manifeste de remise et le rapport. Utilise **0.1.6.1** dans les champs numériques Windows, y compris les ressources de version et le manifeste applicatif. Adapte les champs internes .NET selon leurs contraintes. Garde le SHA source identifiable séparément.
- Vérifie [le projet](../src/TeleporteMoi/TeleporteMoi.csproj), [Build.ps1](../installer/Build.ps1), [TeleporteMoi.iss](../installer/TeleporteMoi.iss), [Remise.ps1](../installer/Remise.ps1) et les tests. Supprime les suffixes numériques « .0 » ajoutés systématiquement et le contrôle de remise figé sur l’ancienne version. Fais dériver les formats d’une même valeur et contrôle les fichiers produits. Ne renumérote aucune ancienne preuve.

## 2. Le renard partout où l’application se présente

![Maquette approuvée avec le renard, le portail et les tailles d’icônes](../installer/Renard/TeleporteMoi-Apercu.png)

**Le graphisme et l’ergonomie ont le même poids que le fonctionnement. Aucune simplification graphique.** Les [ressources validées](../installer/Renard/) sont dans ce commit. Utilise-les directement. Pas de redessin, substitution, recadrage du museau ou ajout d’une tuile derrière le renard. Conserve les maquettes V2/V3, leurs empreintes et les preuves historiques intactes.

| Emplacement | Rendu attendu |
| --- | --- |
| Exécutable, fenêtre, barre des tâches, menu Démarrer, raccourci Bureau facultatif, zone de notification, Setup et désinstallation | [ICO à dix tailles](../installer/Renard/Windows/TeleporteMoi.ico). Remplace le recours à Avion.ps1 pour la fabrication. Contrôle les icônes réellement affichées après mise à jour sans purger les caches système. |
| Bandeau du panneau dans les deux modes, aide et réglages | [Renard transparent](../installer/Renard/Windows/Renard-96.png) à la place du pictogramme « send ». Conserve l’encombrement et l’alignement du bandeau, les thèmes, les focus, la transparence et les zones de glisser. Ressource locale, sans réseau ni ouverture du pont WebView2. |
| Bienvenue et fin de l’installation | Grande illustration verticale du portail et des trois fenêtres. Active explicitement la bienvenue et garde la page finale. Reprends le texte d’accueil et la composition de la maquette. |
| Pages intermédiaires, dont progression | Portrait dans le bandeau en haut à droite. Conserve l’assistant français moderne, lisible et utilisable au clavier. Vérifie les deux types de pages en mode interactif. |

Suis les [indications Inno Setup](../installer/Renard/Lisez-moi.md) et utilise les [variantes par échelle](../installer/Renard/Assistant/) déjà livrées. La planche juxtapose deux pages et des tests de taille. Chaque page reste un véritable assistant Windows. Compare visuellement les écrans aux références, notamment à 100 % et 150 %. N’embarque ni la planche ni les sources haute définition inutiles dans le produit.

## 3. Vivre dans la zone de notification

Une seule instance du **bureau réel** par utilisateur et session, avec une seule icône et un seul enregistrement du raccourci. L’icône reste disponible tant que l’application tourne, y compris quand le panneau est ouvert. Infobulle « Téléporte-moi ! » avec l’état du rappel. Windows peut ranger le renard dans les icônes masquées. Ne force pas son épinglage.

| Geste | Comportement |
| --- | --- |
| Alt + ² depuis une autre fenêtre, panneau masqué ou en arrière-plan | Capture la fenêtre d’origine **avant** activation, attente ou création visible du panneau. Affiche le panneau, cible la bonne fenêtre et rends immédiatement la main au clavier. Garde l’alternative `--raccourci Alt+Q`. |
| Raccourci global pendant que le panneau est actif | Masque le panneau, même depuis l’aide ou les réglages. Plus de bouton dans la barre des tâches ni d’entrée Alt + Tab pour le panneau masqué. |
| Boutons − et × du bandeau | Masquent tous les deux. Info-bulles et noms accessibles explicites. Le processus et le rappel restent actifs. |
| Clic simple sur le renard ou deuxième lancement volontaire par le raccourci Démarrer | Affiche et active le panneau existant. Aucun doublon, aucun basculement involontaire vers l’état masqué. Si la cible est incertaine, proposer la sélection A. Ne jamais cibler le menu Démarrer, le bureau, la barre des tâches, le renard ou le panneau lui-même. |
| Clic droit ou menu au clavier | **Ouvrir Téléporte-moi !**, **Apparence**, **Préférences**, **Aide**, séparateur, **Quitter**. Ouvre directement la vue demandée. Échap ferme le menu sans action. |
| Alt + F4 sur le panneau, ou Quitter | Quitte réellement, depuis toute vue. Libère icône, raccourci et ressources d’instance. Respecte la fin de session Windows. Quitter ne change pas la préférence du prochain démarrage. |

- Préserve l’historique en mémoire entre deux rappels, l’annulation par cible et les préférences. À la dissimulation, invalide les commandes différées et les aperçus périmés. Aucune frappe en attente ne doit agir après le rappel. Aucun mouvement de fenêtre au lancement ou au simple affichage.
- Le code actuel enregistre le raccourci après la navigation WebView2 et traite le masquage comme une réduction. Vérifie soigneusement le premier démarrage invisible, l’arrivée d’un rappel pendant l’initialisation, le premier clic et la première frappe. Aucune fenêtre fantôme, prise de focus au démarrage discret ou boucle de surveillance du bureau.
- Rétablis l’icône si l’Explorateur recrée la zone de notification. En cas de conflit clavier, le renard et le raccourci Démarrer restent utilisables. Signale le problème sans boîte bloquante à la connexion. Si l’icône échoue, conserve un chemin visible de récupération et de sortie. Aucun processus inaccessible.
- Isole la simulation, les bancs et la version de développement des réglages de démarrage et de la session installée. Une simulation ne doit jamais provoquer une action sur le bureau réel. Garde un test de conflit explicite avec un témoin distinct, sans contourner l’instance unique du produit.

## 4. Préférences et ouverture de session

Ajoute **Préférences · F3**, accessible depuis le menu du renard et au clavier depuis le panneau. Intègre cette vue au panneau dans le style de F2, avec un accès visible depuis Apparence sans surcharger le bandeau. Conserve **F1** pour l’aide et **F2** pour l’apparence. Sur F3, place le focus sur la première case. Espace bascule la case, Tab avance, Échap revient au panneau. Enregistre immédiatement chaque choix et donne un retour lisible en cas d’échec. Isole les frappes de la même façon que F1 et F2.

Deux cases indépendantes, décochées lors d’une première installation ou du passage depuis TM-006 en l’absence de choix antérieur. Explique sous chaque case son effet. La première commande l’ouverture à la connexion du compte courant. La seconde commande la visibilité lors d’un lancement à froid. Un second lancement **manuel** révèle toujours l’instance active, même si le démarrage discret est coché.

| Démarrer avec Windows | Démarrer en arrière-plan | À l’ouverture de session | Lancement manuel à froid |
| --- | --- | --- | --- |
| Non | Non | Rien | Panneau visible |
| Non | Oui | Rien | Renard seul |
| Oui | Non | Panneau visible | Panneau visible |
| Oui | Oui | Renard seul | Renard seul |

**Pour David**, depuis le panneau après une première mise à jour, la séquence **F3 → Espace → Tab → Espace → Échap** active les deux cases sans souris. La prochaine ouverture de session doit être silencieuse, sans flash, son, notification de bienvenue ni prise de focus.

- Enregistre une seule entrée de démarrage pour le compte courant, pointant vers l’exécutable installé avec chemin correctement cité. Distingue la demande de connexion d’une relance manuelle. Une entrée de démarrage tardive laisse une instance existante tranquille. Désactiver retire seulement l’entrée gérée par Téléporte-moi ! Reste cohérent avec une désactivation externe par Windows et signale tout écart. Ne réactive rien dans le dos de l’utilisateur.
- Si un raccourci manuel existe déjà dans le dossier Démarrage, évite le double lancement et indique comment résoudre le doublon. Ne supprime ni n’écrase de fichier personnel. Aucun service Windows, tâche planifiée, privilège administrateur, modification globale ou enregistrement visant le dossier de compilation.
- Conserve le thème et le pourcentage de TM-006. Réinitialiser l’apparence ne modifie pas le démarrage. Aucun titre ou historique de fenêtre enregistré sur disque.
- Mets à jour F1, les messages d’erreur et les notices. Élimine les anciennes indications selon lesquelles la croix quitte ou la barre des tâches suffit à récupérer un panneau caché. Explique le chevron des icônes masquées, le rappel réellement actif, le second lancement et la sortie complète.

## 5. Installation et recette sur CODEX_VM

**Préserve le dossier privé alpha-0.1.6 et les préférences d’origine.** Travaille avec des réglages isolés et des fenêtres témoins fictives. Conserve l’identité Inno `ugadavid.TeleporteMoi`, le chemin installé, l’installation française par utilisateur sans élévation, le raccourci Démarrer et l’option Bureau. Conserve .NET 10/WPF autonome x64, la vérification WebView2 Evergreen et les licences. Ne modifie pas la sécurité Windows.

1. **Mise à jour réelle.** Pars de l’installation alpha-0.1.6 qualifiée ou réinstalle son Setup conservé. Règle Sombre et 17 %. Lance le nouvel installateur sur place, sans désinstaller l’ancienne version. Vérifie la conservation des valeurs, la version, les icônes et l’unicité des entrées Windows. Contrôle le processus exécuté depuis le menu Démarrer, hors du clone.
2. **Programme résident.** Essaie une réinstallation et un retrait pendant que le panneau est masqué. Demande une fermeture propre ou guide clairement vers « Quitter » avant tout remplacement. Ne tue aucun processus tiers. Vérifie aussi l’annulation de l’assistant. Une réinstallation de la même version conserve les options sans créer de doublon. Le retrait enlève l’entrée de démarrage gérée, le programme, l’icône et ses raccourcis. Documente les préférences conservées. Une nouvelle installation ne réactive pas automatiquement une ancienne inscription retirée.
3. **Démarrage.** Exerce les quatre combinaisons sur l’exécutable installé. Vérifie l’entrée Windows et son invocation exacte, l’absence de focus volé sur un témoin, l’activation et la désactivation, les relances rapprochées, le rappel après masquage et le conflit de raccourci. Contrôle la recréation de l’icône par un test isolé. Ne ferme pas la session de travail de David, ne redémarre ni Windows ni son Explorateur. Distingue explicitement une invocation reproduite d’une vraie reconnexion. Si la reconnexion réelle n’est pas disponible dans une session de test indépendante, réserve-la à David comme contrôle matériel.
4. **Rendu réel.** Parcours l’assistant interactif, dont accueil, étape intermédiaire, progression et fin. Compare le renard en petit format sur fonds clair et sombre, le panneau avant/après, F3 et le menu. Contrôle un écran étroit et les échelles 100 % et 150 %. Sépare rendu natif, simulation et vérifications à faire sur ZI. Utilise uniquement des preuves sans données personnelles. Ne revendique pas zéro écart sur les zones qui changent.
5. **Non-régression.** Depuis Bloc-notes puis Explorateur témoins, teste Alt + ², Alt + Q séparément, premier clic, première frappe, maintien du focus, D → Q → Z → Z, fenêtre réduite puis A → numéro → Espace → Z, F5 pendant la sélection rapide. Vérifie l’absence d’action en F1/F2/F3 et après masquage. Rejoue les bancs pertinents de simulation, de placement et de DPI mixtes. Trace les limites et les essais non exécutés.

## 6. Remise, preuves et arrêt

Construis le paquet définitif depuis une révision source propre, identifiée et versionnée. Requalifie le fichier exact après toute correction. Vérifie que le SHA de fabrication indiqué par F1 correspond au manifeste. Une fois les tests finis, restaure les réglages et l’état initial du démarrage sur la VM, ferme les témoins et l’application, libère les raccourcis. Ne laisse aucune inscription de test active.

**GO-LIVRAISON pour transfert manuel** si le Setup est qualifié, la mise à jour directe démontrée et les comportements critiques vérifiés. **PARTIEL** si une preuve essentielle manque. **NO-GO** si fenêtre déplacée par erreur, processus impossible à rappeler ou à quitter, démarrage incontrôlé, installation défectueuse ou régression graphique bloquante.

- Pour un GO, prépare le dossier privé `C:\Users\codex\Documents\Livraisons\TeleporteMoi-alpha-0.1.6.1-ZI\` avec exactement **TeleporteMoi Setup.exe**, **manifest.json**, **SHA256SUMS.txt** et **README_TRANSFERT.md**. Recalcule les empreintes dans la destination et vérifie l’identité du Setup testé. Aucune livraison précédente écrasée.
- Dans la notice privée, donne à David la procédure de mise à jour directe depuis alpha-0.1.6, les contrôles d’intégrité, le statut de signature, le parcours F3 à une main, la désactivation et la désinstallation. Pour la prochaine ouverture de session normale, propose de vérifier le renard seul, puis Alt + ² → 3 → D → Z sur un Bloc-notes depuis un autre écran, le masquage, le rappel et Quitter.
- Actualise [ATELIER.md](../ATELIER.md) et la [notice de transfert](../installer/README_TRANSFERT.md). Publie code, scripts, tests reproductibles, preuves contrôlées dans `reports/TM-007/` et rapport `reports/TM-007_renard_demarrage_et_zone_de_notification.md`. Distingue la fabrication de la clôture. Ce dépôt est public. Aucune capture personnelle, information de session, titre réel, secret, journal brut, exécutable de livraison ou Release publique.
- **Même en cas de résultat partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, puis pousse sur `origin/main` sans forcer. Vérifie sur GitHub les SHA, le rapport et les livrables. Transmets le lien direct du rapport, le SHA de fabrication et le SHA distant de clôture vérifié. En cas de GO, donne en privé le lien cliquable du dossier et le SHA-256 du Setup. Si le push échoue, indique le SHA local et le blocage exact.
- **Arrêt à TM-007.** David garde le transfert et la recette sur Zenith Ice. Bonne mission, et prends soin du renard ! 🦊
