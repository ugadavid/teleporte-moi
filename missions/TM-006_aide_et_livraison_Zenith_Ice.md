# TM-006 · Finitions de l’aide et première livraison personnelle pour Zenith Ice

**19 décembre 2026 · GO sur CODEX_VM · Téléporte-moi ! 0.6.0 · Windows 11 x64**

Coucou Codex ❤️ David a validé TM-005 sur la VM. Tout fonctionne à sa satisfaction. On garde le panneau tel qu’il l’a adopté et on prépare enfin le voyage vers ses trois écrans ! Son premier essai devra pouvoir se faire d’une seule main, depuis le raccourci de l’application installée.

**Ta mission va jusqu’au dossier de remise vérifié sur CODEX_VM.** David assure le transfert manuel, l’installation et la recette physique sur Zenith Ice. Aucun accès à l’hôte, à ses partages ou à Hyper-V. Usage personnel uniquement. Aucune publication de binaires, de Release GitHub ou de paquet public.

## 1. Point de départ

- Vérifie la machine, le dossier du projet, les consignes applicables, l’identité Git et GitHub, `origin` et la branche `main` de `ugadavid/teleporte-moi`. Préserve les travaux locaux. Synchronise en avance rapide uniquement et relis ce mandat depuis la branche synchronisée.
- Retrouve [la version validée b16e2d6](https://github.com/ugadavid/teleporte-moi/commit/b16e2d6318209e125106cf838ef6d5c690df852b), le [rapport TM-005](../reports/TM-005_panneau_flottant_apparence_et_aide.md), sa [galerie](../reports/TM-005/README.md) et la [notice](../ATELIER.md). Préserve les maquettes, les témoins et l’historique Git.
- Le graphisme et l’ergonomie comptent autant que le code. **Aucune simplification graphique.** La fenêtre réellement validée en TM-005 fait référence. Garde son bandeau, ses icônes, ses proportions, les thèmes, la transparence de 0 à 34 %, les focus et les interactions. Les seules différences attendues dans le panneau sont les textes ci-dessous et les informations de version.
- Limite les modifications à l’aide, aux métadonnées, à la fabrication, à l’installation et à leurs contrôles. Conserve les placements, le clavier AZERTY, les fonctions réservées à la simulation et les choix de démarrage. Aucun nouveau raccourci, service, lancement automatique avec Windows ou dispositif de mise à jour. Aucun changement de configuration globale. Développement jetable, aucune migration. Préserve les fichiers personnels et les autres projets.

## 2. Deux retouches dans F1

Dans [Palette.js](../src/TeleporteMoi/Palette.js), contrôle le résultat dans les deux modes.

1. **Présentation.** Remplace le premier paragraphe, y compris la phrase qui assigne un rôle à chaque main, par cette phrase exacte.

   > Pilotez vos fenêtres d’une seule main, sans quitter le clavier.

2. **Raccourcis → Panneau.** Le signe « − » seul ressemble à une touche à presser. Retire cette fausse touche de la liste des raccourcis. Écris en texte ordinaire, près des commandes du panneau, « Le bouton − du bandeau réduit le panneau dans la barre des tâches. » Pour l’usage au clavier, renvoie à la combinaison de rappel effectivement enregistrée, en précisant qu’elle réduit le panneau actif. Si le rappel est indisponible, indique la barre des tâches. Conserve le nom accessible « Réduire », la navigation par Tab et l’activation du bouton au clavier. Vérifie que le signe moins ne déclenche aucune nouvelle action. La croix et Alt + F4 quittent l’application.

Vérifie la lisibilité et le défilement en largeur réduite. Conserve les quatre rubriques et les variantes de rappel, dont `--raccourci Alt+Q`. Harmonise la notice.

## 3. Construire la version à remettre

- Version **0.6.0**, édition personnelle. Harmonise projet, exécutable, installateur, entrée des applications installées, manifeste et **F1 → Version**. Remplace le libellé figé « Atelier · TM-005 ». Utilise les métadonnées réelles pour la version, la date de construction et la révision. Conserve la distinction entre Bureau réel et Simulation, les versions des outils et les notices des composants.
- Versionne les sources et scripts de fabrication avant la fabrication définitive. Construis depuis une révision propre et identifiée. Après toute correction du produit, reconstruis et requalifie l’installateur concerné. Le SHA source de la build et celui du rapport de clôture peuvent différer. Indique les deux sans ambiguïté.
- Produis une publication Release `win-x64` autonome pour .NET 10/WPF, sans élagage risqué. Contrôle le contenu de sortie, notamment le chargeur natif WebView2 x64, les ressources et **`teleporte-moi-v2-autonome.html`** attendu à côté de l’exécutable avec son empreinte intacte. Aucune dépendance au clone, à son lanceur, au SDK, à Node ou à un serveur.
- Contrôle séparément **WebView2 Evergreen**. Détecte son absence et explique en français comment obtenir le runtime officiel si nécessaire, sans téléchargement silencieux. Ne désinstalle aucun composant partagé pour faire ce test. Documente la limite si seule la voie nominale est vérifiée.
- Prépare avec Inno Setup un installateur français par utilisateur, sans élévation, avec identité d’application stable, icône fidèle à l’avion du panneau, raccourci du menu Démarrer et désinstallation Windows. Raccourci Bureau facultatif, décoché par défaut. Lancement standard en **Bureau réel**, Alt + ², aucune cible imposée. L’exécutable installé doit accepter les options existantes. Le panneau réduit reste rappelable tant que l’application tourne et que le raccourci est enregistré.
- Écarte du paquet les sources inutiles, bancs, profils, préférences de la VM, journaux et données personnelles. Conserve les mentions de licence requises. Indique le statut réel de la signature. Aucun contournement des protections Windows.

## 4. Qualifier l’installateur final sur CODEX_VM

Utilise des fenêtres témoins fictives et des réglages de test isolés. Préserve les préférences existantes. Ferme les instances de test avant chaque installation et libère les raccourcis à la fin.

| Essai | Preuve attendue |
| --- | --- |
| Installation puis lancement depuis le menu Démarrer | Vérifie la cible du raccourci, le chemin du processus installé et F1 → Version. Démarre aussi depuis un répertoire courant extérieur au clone. Aucun besoin du lanceur de développement. |
| Aide et rendu | Compare côte à côte le panneau installé et TM-005 dans des conditions identiques, en clair et sombre, dont les deux textes corrigés. Vérifie F1 → 1 à 4, le bouton −, le rappel configuré et son indisponibilité. Contrôle une petite largeur. Documente les différences volontaires. |
| Clavier sur le bureau réel | Depuis Bloc-notes puis l’Explorateur témoins, Alt + ² capture la bonne cible. Premier clic, première frappe, D → Q → Z → Z, S → Z, fenêtre réduite puis A → numéro → Espace → Z. Vérifie cadres, état et focus. Contrôle la sélection rapide durant F5 avec le banc existant. |
| Réglages et rappel | F2, Sombre, curseur à 17 %, Échap. F1 et F2 isolent les frappes. Réduis et rappelle le panneau. Quitte, vérifie la libération du raccourci, relance et retrouve les réglages. Vérifie aussi Alt + Q sur un lancement séparé. |
| Simulation et écrans | Vérifie l’isolation de la simulation installée. Rejoue les contrôles existants pertinents de placement, d’annulation, de projection sur trois écrans et de DPI mixtes. Sépare les résultats synthétiques des mesures Windows. |
| Réinstallation et retrait | Réinstalle le même paquet après fermeture. Vérifie l’absence de doublon et la conservation des préférences. Désinstalle via Windows, contrôle raccourcis, fichiers et résidus, sans supprimer les préférences personnelles ni les composants partagés. Vérifie une nouvelle installation et un dernier lancement du même paquet. |

Garde le lanceur de développement fonctionnel. Note précisément les tests exécutés et les limites, notamment les runtimes déjà présents sur la VM. Confronte les preuves visuelles au rendu installé. Les comparaisons historiques V2 ne couvrent pas à elles seules la V3. Ne déclare jamais les trois écrans physiques validés sur la base de la simulation.

## 5. Dossier de remise privé

Sur CODEX_VM, réserve **`C:\Users\codex\Documents\Livraisons\TeleporteMoi-0.6.0-ZI\`** au paquet qualifié. N’écrase aucune livraison existante. Garde la fabrication et les essais hors de ce dossier. Dépose exactement les quatre fichiers suivants pour un GO.

| Fichier | Contenu |
| --- | --- |
| `TeleporteMoi Setup.exe` | L’installateur exact testé sur la VM. |
| `manifest.json` | Produit, version, architecture, révision source complète, date de construction, prérequis, statut de signature, taille et SHA-256 du Setup. |
| `README_TRANSFERT.md` | Copie manuelle du dossier, vérification PowerShell avec Get-FileHash, installation, lancement, recette ci-dessous, aide en cas de conflit, fermeture et désinstallation. Indique où restent les préférences. |
| `SHA256SUMS.txt` | SHA-256 des trois fichiers précédents, noms relatifs exacts. |

Relis le manifeste, recalcule les empreintes **dans le dossier final** et rapproche le Setup du fichier effectivement testé. Communique en privé le lien cliquable du dossier et l’empreinte du Setup pour le contrôle après copie. En cas de blocage, isole les essais et indique ce qui manque. Ne présente aucun paquet incomplet comme prêt à transférer.

### Recette réservée à David sur Zenith Ice

1. Lance depuis le menu Démarrer. Sur l’écran de départ, ouvre un Bloc-notes vide en taille normale. Appelle le panneau par **Alt gauche + ²**. Identifie les trois écrans sur la carte. Leur numérotation peut différer de celle de Windows.
2. Choisis un autre écran, par exemple **3** sans Maj, puis **D**. Seul le Bloc-notes doit rejoindre sa moitié droite. **Z** doit le ramener à sa position et à sa taille initiales sur l’écran de départ.
3. Essaie l’autre écran avec **2 → Q → Z** en adaptant les numéros. Vérifie la barre des tâches, les différences d’échelle éventuelles et le retour. Essaie ensuite une fenêtre réduite avec **A → numéro → écran → Espace → Z**.
4. Vérifie **F2 → C**, l’apparence sur tes fonds habituels et **F1 → 2**. Réduis avec le rappel puis rappelle depuis une autre fenêtre. Si un écran manque ou si le retour est incohérent, arrête les essais sur les fenêtres de travail et note la séquence avec le témoin.

## 6. Rapport, publication et arrêt

- Actualise [ATELIER.md](../ATELIER.md). Publie les sources, scripts de fabrication reproductibles, tests, preuves graphiques exclusivement fictives sous `reports/TM-006/` et le rapport `reports/TM-006_aide_et_livraison_Zenith_Ice.md`. Donne les résultats mesurés, les écarts, les limites et la révision de fabrication. Le dépôt est public. Garde hors Git les exécutables de livraison, le dossier de remise, les profils, secrets, captures personnelles, titres réels et informations privées de la machine.
- **GO-LIVRAISON pour transfert manuel** si le paquet exact est qualifié. **PARTIEL** si une preuve essentielle manque. **NO-GO** si installation défaillante, cible erronée, mouvement involontaire ou régression bloquante. La validation matérielle et l’acceptation sur Zenith Ice restent à David.
- **Même en cas de résultat partiel, négatif ou bloqué**, fais un commit des livrables disponibles, au minimum du rapport, et pousse les commits sur `origin/main` sans forcer. Vérifie le SHA distant, la présence de la révision de fabrication et l’accès aux livrables sur GitHub. Donne le lien du rapport, le SHA de clôture vérifié et, en cas de GO, les informations privées de remise. Si le push échoue, précise le SHA local et le blocage exact.
- **Arrêt à TM-006.** Aucun transfert, installation sur Zenith Ice ou lancement de la mission suivante. Bonne mission ! ❤️
