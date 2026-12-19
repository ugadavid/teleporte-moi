# TM-007 · Le renard, le démarrage automatique et la zone de notification

**GO-LIVRAISON pour transfert manuel · Téléporte-moi ! alpha-0.1.6.1 · Édition personnelle · Windows 11 x64 · 19 décembre 2026**

La mise à jour directe depuis alpha-0.1.6 a conservé le thème Sombre et les 17 % de transparence. Au premier rappel du démarrage discret reproduit, le Bloc-notes est resté la cible et le clavier est passé au panneau. L’installateur qualifié est dans la remise privée de CODEX_VM. Aucun transfert vers Zenith Ice, aucune publication de binaire ou de Release.

[Mission](../missions/TM-007_renard_demarrage_et_zone_de_notification.md) · [Galerie et protocole](TM-007/README.md) · [Atelier](../ATELIER.md) · [Notice de transfert](../installer/README_TRANSFERT.md)

## Révisions et fabrication

- Avance rapide de [dccf929](https://github.com/ugadavid/teleporte-moi/commit/dccf929eaf2e614f093af14f600f7f5153b7d12e) vers [9d334c7](https://github.com/ugadavid/teleporte-moi/commit/9d334c792bcd6de5b55ead5a95f73390c5d7ec8e). Dépôt, identité, accès GitHub et état de travail contrôlés avant modification.
- Ancien Setup conservé, issu de [816f58a](https://github.com/ugadavid/teleporte-moi/commit/816f58af61027f72f43ef4095147a96744a8f556). Les 413 fichiers de l’installation de départ correspondent à sa publication.
- **Fabrication qualifiée** [`9be17d56a2802a5353130087217edb1b73f3ca89`](https://github.com/ugadavid/teleporte-moi/commit/9be17d56a2802a5353130087217edb1b73f3ca89). Arbre propre contrôlé avant et après fabrication. [F1 → Version](TM-007/alpha-version.png) indique `9be17d5`, préfixe du SHA complet du manifeste et de la version informative. Les changements de clôture portent sur les preuves, la documentation et les tests. Le SHA de clôture se lit dans le [commit du rapport](https://github.com/ugadavid/teleporte-moi/commits/main/reports/TM-007_renard_demarrage_et_zone_de_notification.md).
- [Projet WPF](../src/TeleporteMoi/TeleporteMoi.csproj), [fabrication](../installer/Build.ps1), [assistant](../installer/TeleporteMoi.iss) et [remise](../installer/Remise.ps1) utilisent le même numéro. Les deux versions numériques des PE application et Setup, ainsi que l’identité du manifeste applicatif embarqué, valent **0.1.6.1**. Le produit, l’entrée Windows et le manifeste de remise portent **alpha-0.1.6.1**. Le compilateur laissait initialement la version numérique produit à zéro à cause du préfixe alpha. La génération aligne désormais les champs numériques en conservant le texte et le SHA.
- SDK .NET 10.0.404, publication autonome win-x64, .NET et WPF 10.0.15, WebView2 SDK 1.0.4370.26, Evergreen 159.0.4402.55, Inno Setup 7.1.1 en français. Détection du runtime, licences et identité `ugadavid.TeleporteMoi` conservées. Setup personnel **non signé**, 55 904 531 octets. Pas de modification des protections de Windows.

## Du premier lancement à la sortie

Le [démarrage WPF](../src/TeleporteMoi/App.xaml.cs) crée le destinataire des messages Windows et enregistre le renard et le rappel avant la première navigation. Une instance du bureau réel par utilisateur et session reçoit les relances manuelles. Une invocation de connexion tardive ne la révèle pas. La simulation et l’atelier ont des profils distincts et ne peuvent pas inscrire de démarrage.

Le [panneau](../src/TeleporteMoi/MainWindow.xaml.cs) capture l’identité de la fenêtre dans le traitement du raccourci avant de s’afficher. Les commandes précoces sont bornées et les commandes différées sont invalidées au masquage. Lors d’un premier essai, WPF se considérait actif alors que Windows gardait le clavier sur le témoin. Le candidat retenu vérifie le premier plan effectif. La réduction système rejoint le masquage de − et ×. L’historique de chaque cible reste en mémoire.

Le [renard](../src/TeleporteMoi/NotificationIcon.cs) propose le menu au clic droit et au clavier, le rappel au clic simple et la réinscription après recréation de la zone. Sans icône disponible, le panneau reste récupérable dans la barre des tâches. Une relance volontaire ou une ouverture depuis le menu demande une sélection par A. Alt + F4 et Quitter terminent le processus.

**F3 → Espace → Tab → Espace → Échap** active les deux choix au premier passage. Les [préférences](../src/TeleporteMoi/StartupSettings.cs) gèrent uniquement la valeur utilisateur TeleporteMoi dans Run. La commande vérifiée comporte le chemin absolu de l’exécutable installé entre guillemets, une espace puis `--connexion`. Le code signale une entrée différente, une désactivation Windows ou un raccourci manuel de démarrage sans modifier les décisions de Windows ni les liens personnels.

| Démarrer avec Windows | Arrière-plan | Vérification locale |
| --- | --- | --- |
| Non | Non | Aucune entrée à la mise à jour et après installation neuve. Ouverture manuelle visible, aucune cible. |
| Non | Oui | Entrée retirée par F3. Lancement manuel invisible et rappel indépendant Alt + Q. |
| Oui | Non | Entrée exacte. Lancement manuel et invocation de connexion visibles. Réinitialisation de F2 sans effet sur F3. |
| Oui | Oui | Lancements à froid discrets, sans panneau ni boîte de dialogue. Le Bloc-notes garde le premier plan jusqu’au rappel. Un second lancement manuel révèle le panneau. |

L’ouverture de session a été **reproduite par la commande enregistrée**. Aucune reconnexion réelle, aucun redémarrage de Windows ou de l’Explorateur. La présence d’un raccourci personnel dans Démarrage et une désactivation externe en situation réelle n’ont pas été provoquées. La lecture des états d’approbation a été testée sur des valeurs synthétiques.

## Qualification du fichier remis

| Parcours | Résultat observé |
| --- | --- |
| Assistant | Annulation avant remplacement sur la première itération. Correction du doublon de bienvenue et de la marge du portrait. Nouvelle installation de la 0.1.6 conservée puis mise à jour directe par le Setup définitif. Accueil, option Bureau décochée, progression et fin parcourus au clavier. |
| Installation par compte | Une entrée Windows, un raccourci Démarrer, 413 fichiers conformes. Exécutable et runtime privé chargés hors du clone depuis le lien installé. Premier clic sur Apparence reçu, 17 % conservés. |
| Instance masquée | Le Setup et le retrait silencieux refusent chacun avec le code 1. Résident et fichiers intacts. Les messages interactifs indiquent Quitter et Alt + F4. Après sortie, réinstallation à version égale avec le Bureau facultatif et les deux choix conservés. |
| Présence et sortie | Le Shell confirme l’icône ouverte puis masquée, et son absence après Alt + F4. Aucun panneau visible après les deux boutons et le rappel actif. Trois relances rapprochées retrouvent le même processus. Invocation tardive sans révélation. |
| Conflit | Témoin clavier distinct. Aucun dialogue au démarrage discret. Démarrer révèle l’instance, le panneau et F1 indiquent Alt + ² indisponible. Alt + Q testé séparément avec ² libre. |
| Notification | Suppression et recréation de l’icône dans le banc. Événements de clic et de sélection clavier reproduits sur le gestionnaire. Menu Win32 parcouru avec Préférences, Échap sans action, Apparence, Aide, Ouvrir et Quitter. |
| Retrait et retour | Désinstallation avec les deux cases actives, code 0. Programme, inscription gérée, options et raccourcis retirés. Apparence conservée. Installation neuve du même fichier sans réactivation, 413 fichiers revérifiés. |

## Témoins et non-régression

Un écran physique à 100 %, zone utile de 1 920 × 1 032. Les déplacements réels ont concerné uniquement les deux témoins. Les rectangles indiquent les cadres visibles mesurés en pixels.

| Témoin | Départ et dernier Z | D | Q | Premier Z |
| --- | --- | --- | --- | --- |
| Bloc-notes | 239, 234, 1430, 748 | 960, 0, 960, 1032 | 0, 0, 960, 1032 | 960, 0, 960, 1032 |
| Explorateur | 33, 329, 1251, 621 | 960, 0, 960, 1032 | 0, 0, 960, 1032 | 960, 0, 960, 1032 |

- Rappels Alt + ² et Alt + Q depuis les deux témoins. Première frappe D, focus conservé pendant les placements et retours. Pour le Bloc-notes, masquage puis rappel entre les deux Z. Aucun autre cadre déplacé.
- Bloc-notes réduit, F5, A puis numéro au pavé numérique, Espace et Z. Retour au même rectangle de restauration et à l’état réduit. Sélection rapide F5 puis numéro sur l’Explorateur. Aucune action de placement depuis F1, F2 ou F3 ni après masquage.
- [Banc de résidence](../tests/Bureau.Tests/Resident.cs) sur trois écrans fictifs. Frappes **3 → D → Z** avant initialisation de WebView2, deux écritures fictives et retour au cadre initial. Aucun déplacement après invalidation de la file. Le rappel sans origine ne choisit pas de cible.
- Bancs .NET et WebView2 sur 1, 2, 3 et 10 écrans synthétiques selon le scénario. Placements, fenêtres réduites, refus, retours, changements d’ordre pendant F5, fermeture, désactivation et aide. Projections et limites aux échelles mixtes. Simulation installée avec 42 placements, six permutations, 18 choix d’écran, favoris, échanges, aperçus et premiers clics. Empreintes et maquettes historiques préservées.

## Contrôle graphique

[Comparaisons et captures](TM-007/README.md) · [Référence](../installer/Renard/TeleporteMoi-Apercu.png)

Les dix images de l’ICO sont identiques dans chacun des trois exécutables contrôlés. Les icônes Shell des deux raccourcis et des exécutables présentent le renard en 16 et 32 pixels sur deux fonds, sans purge de cache. Le PNG transparent de 96 pixels est intégré localement au bandeau de 32 pixels. Aucun accès réseau supplémentaire.

Sur les deux thèmes du panneau installé en simulation, les différences se limitent à l’ancien pictogramme et son ombre. Les textes de l’aide et la commande F3 changent volontairement. Contrastes mesurés en sombre sur blanc pour 0, 17 et 34 % de transparence, respectivement 14,08, 8,20 et 4,57. Contrôles de disposition à 640, 390 et 320 pixels CSS, dont 390 × 430 à 150 % émulé. Les contrôles natifs de l’assistant suivent le thème Windows.

**Limites de la VM.** Le clic physique sur le renard dans le chevron, la présentation effective sur la barre des tâches et dans la grille Démarrer, le refus réel du Shell d’ajouter une icône et le rendu natif de l’assistant à 150 % restent à observer sur le poste cible. Les preuves distinguent les ressources du Shell, le menu natif, les événements reproduits, les variantes graphiques et la mise à l’échelle émulée. La VM n’a pas exercé un changement de moniteur physique.

## Remise et arrêt

Les quatre fichiers privés sont le Setup, le manifeste, les sommes SHA-256 et la notice. Les trois empreintes ont été recalculées dans la destination, le Setup est identique au fichier qualifié et les trois sommes de la livraison antérieure sont intactes. L’apparence initiale de CODEX_VM a été rétablie avec comparaison d’empreintes. Programme et témoins fermés, Alt + ² et Alt + Q libres, aucune inscription de recette active. La nouvelle version reste installée sur la VM.

David conserve le transfert manuel et la recette sur Zenith Ice. À la prochaine ouverture de session normale après activation des deux cases, vérifier le renard seul, puis **Alt + ² → 3 → D → Z** depuis un Bloc-notes d’un autre écran, le masquage, le rappel et Quitter.

**Arrêt à TM-007.**
