# TM-002 · Premier clic et raccourci global

**GO pour recette sur VM** · 19 décembre 2026 · CODEX_VM · `main`

L’atelier sélectionne l’écran 3 au premier clic après l’aperçu **Normal**. Depuis Bloc-notes, **Alt gauche + ²** rappelle la build Release, puis la réduit si elle est au premier plan. La session survit à la bascule. Les **43 comparaisons graphiques** ne montrent aucune différence. La validation d’usage sur le clavier physique revient à David.

[Notice et deux essais rapides](../ATELIER.md) · [Lanceur](../Lancer-Teleporte-moi.cmd) · [Mission](../missions/TM-002_premier_clic_et_raccourci_global.md) · [Comparaison TM-001](TM-001_atelier_windows_v2.md)

## 1. Clic après un aperçu clavier

### Diagnostic et correction

Les 15 frappes de Tab depuis l’accueil amènent bien le focus sur **Normal**. La V2 montre alors l’Explorateur en taille normale. À l’appui sur Chrome, la zone des placements perd le focus. Son gestionnaire `focusout` appelle `drawDefault()` et remplace les dessins. Dans TM-001, l’élément `.win.web` qui a reçu l’appui est déjà détaché au relâchement. Le premier geste produit zéro clic sur le bouton d’écran.

L’[hôte WPF](../src/TeleporteMoi/MainWindow.xaml.cs) ajoute la seule règle `#tm-deux button.monitor * { pointer-events: none; }` à la création du document dans WebView2. Les dessins restent visibles. Le bouton reçoit l’appui et le relâchement malgré leur remplacement. Le navigateur conserve la décision de déclencher ou d’abandonner le clic. Aucun clic synthétique, délai, traitement à l’appui ou changement des touches locales.

### Mesures avant et après

Chaque paire indique la destination **après le premier puis après le deuxième clic**. La [sonde](../tests/premier-clic.mjs) mesure les rectangles affichés, vérifie le point visé et envoie des événements de pointeur avec appui et relâchement aux mêmes coordonnées.

| Point testé après 15 Tab | Edge, témoin intact | WebView2 TM-001 | WebView2 TM-002 |
| --- | --- | --- | --- |
| Centre du bouton 3, point exact de TM-001 | [2, 3] | [2, 3] | **[3, 3]** |
| Centre du dessin de Chrome, à plus de 5 px de chaque bord | [2, 3] | [2, 3] | **[3, 3]** |

Le nouveau test a d’abord échoué sur l’exécutable TM-001, puis réussi sur TM-002. L’assertion exige **3 dès le premier clic dans l’atelier**. La trace d’Edge est informative, même si le moteur évolue.

- Sur les deux points, le dessin est remplacé et la cible du pointeur reste attachée dans TM-002. La destination est encore 2 à l’appui. Au relâchement, un seul clic sélectionne le 3, efface l’aperçu clavier et dessine le contour en moitié gauche du 3. Les trois fenêtres visibles conservent leurs positions et Annuler reste désactivé.
- `D` déplace l’Explorateur à droite du 3. Une seule frappe de `Z` restaure la scène initiale et épuise l’historique.
- Le clic sur le fond libre du 3, le clic sur TRAME du 1, le clic direct sans aperçu et Tab puis Entrée sur le 3 réussissent. Le survol seul et le relâchement hors du bouton ne créent aucun déplacement ni historique.
- En complément des essais DevTools, l’entrée Windows a reproduit les 15 Tab puis le clic unique dans Chrome sur la build normale, sans débogueur. L’écran 3 a été sélectionné immédiatement.

## 2. Raccourci Windows

Le [gestionnaire de raccourci](../src/TeleporteMoi/GlobalHotKey.cs) vérifie la touche sur la disposition du thread WPF au lancement avec [VkKeyScanExW](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-vkkeyscanexw) et [MapVirtualKeyExW](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-mapvirtualkeyexw). Sur la VM française `040C:0000040C`, la touche ² donne **VK 0xDE, scan 0x29**, sans modificateur. Le 2 de la rangée haute et celui du pavé numérique ont les codes distincts `0x32` et `0x62`.

Après chargement réussi du document, l’atelier réserve une seule combinaison avec [RegisterHotKey](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-registerhotkey), `MOD_ALT | MOD_NOREPEAT`. Lors d’une relance, la sonde a trouvé le raccourci libre avant l’ouverture de la fenêtre, puis occupé une fois le panneau prêt. Le geste testé utilise Alt gauche. Le drapeau Windows représente Alt sans imposer le côté. Le gestionnaire de `WM_HOTKEY` est attaché uniquement à la fenêtre WPF. À la fermeture, [UnregisterHotKey](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-unregisterhotkey) libère l’inscription avant la destruction de la fenêtre.

### Recette de la build Release avec entrée Windows

Les essais ci-dessous utilisent le lanceur, un profil WebView2 isolé et un onglet vierge de Bloc-notes. Le raccourci est envoyé à Windows depuis l’application au premier plan. Le retour de l’atelier et le focus du panneau ont été observés avant de lui adresser les commandes. Aucune commande DevTools n’intervient dans ces essais.

| Essai | Observation |
| --- | --- |
| Atelier derrière Bloc-notes puis réduit | Retour au premier plan dans les deux cas. Un nouvel accord au premier plan réduit l’atelier. Plusieurs cycles réussis sans clic dans le panneau. |
| Première commande et rythme | Après rappel, `3` du pavé numérique, `D`, `Z` passent sans pause ajoutée. Avec pauses, le chiffre obtenu par Maj + 3 sur la rangée haute fonctionne aussi. Aperçu, moitié droite du 3, retour exact à gauche du 2. |
| Frappes ordinaires | Aucun caractère parasite dans l’onglet vierge. `²` seule puis `3`, `D`, `Z` y produisent le texte attendu sans agir sur l’atelier. Aucun Alt bloqué constaté. Alt avec chacun des deux `2` laisse le panneau au premier plan. |
| Répétition | Deux puis quatre appuis simulés sur la touche ² dans un même accord avant relâchement donnent une seule bascule par accord. Sans Alt, le double appui écrit deux caractères. Le maintien prolongé d’une touche physique reste à confirmer. |
| Sélection et annulation | La destination 3 en attente survit à une réduction. Après déplacement, réduction puis rappel, une seule frappe de `Z` suffit. |
| Nom et favoris | `Y`, saisie de « é », réduction puis rappel. Le curseur reste dans le champ et `D` donne « éd » sans placement. Entrée crée le favori. Il est toujours présent après un autre cycle. Échap revient à l’accueil. |
| Deux instances | La seconde signale que Alt+² est occupé et explique la solution. Elle accepte les commandes en mode manuel et peut être réduite puis restaurée. L’accord continue de rappeler la première avec sa sélection intacte. Aucune reprise automatique après fermeture de la première. |
| Option et erreur | `--raccourci Alt+Q` réserve Q seul avec Alt et laisse Alt+² libre. Réduction et rappel depuis Bloc-notes réussis. `--raccourci Alt+2` affiche un avertissement, laisse le raccourci par défaut libre et la commande locale A fonctionne. |
| Sorties et relance | Fermeture par la croix puis contrôle de disponibilité. Même contrôle après Alt+F4. Un nouveau lancement reprend Alt+². Une copie de test sans HTML affiche l’erreur, ne réserve rien et se ferme. Aucun processus d’essai ne garde la combinaison. |

**Limites de la preuve.** David a confirmé le 3 physique sans Maj dans TM-001. Dans la VM, l’outil d’entrée envoie le guillemet sans le code physique attendu et cette frappe ne sélectionne pas le 3. Le cas `Digit3` sans Maj passe dans les tests DevTools. Aucun remappage ajouté. L’enchaînement physique complet après rappel reste à essayer par David. Le retour manuel depuis l’état réduit a été vérifié par activation Windows, sans clic direct sur l’icône de la barre des tâches. Le cas d’un refus de mise au premier plan par Windows n’a pas été provoqué. Le code le signale dans le titre sans réessayer en boucle.

## 3. Fidélité graphique et données

**0 pixel RVB différent sur 15 819 484** entre Edge et WebView2. Les 41 paires de TM-001 sont rejouées à l’identique. Les 82 PNG correspondants ont aussi les mêmes empreintes que les fichiers de TM-001 conservés sur la VM. Deux paires supplémentaires comparent le résultat du premier clic en clair et sombre. Pour atteindre le même état, le témoin reçoit un clic direct sur Chrome et l’atelier le reçoit après l’aperçu Normal.

Les fenêtres de comparaison utilisent des profils distincts. L’accueil natif mesure 688 × 647 px utiles, avec 645 px de contenu. Les autres vues sont alignées sur des surfaces CSS de 688 × 850 et 390 × 1 050 px, thèmes émulés, zoom et échelle Windows à 100 %, corps de texte de 14 px. Les images sont limitées au document fictif. La revue visuelle confirme les paysages, les miniatures, les touches, le contraste et le contour de destination. Aucun écart persistant relevé.

| État | Témoin Edge | Atelier WebView2 |
| --- | --- | --- |
| Accueil clair | [Témoin](TM-002/688-clair-accueil-edge.png) | [Atelier](TM-002/688-clair-accueil-wpf.png) |
| Premier clic clair | [Témoin](TM-002/688-clair-premier-clic-edge.png) | [Atelier](TM-002/688-clair-premier-clic-wpf.png) |
| Accueil sombre | [Témoin](TM-002/688-sombre-accueil-edge.png) | [Atelier](TM-002/688-sombre-accueil-wpf.png) |
| Premier clic sombre | [Témoin](TM-002/688-sombre-premier-clic-edge.png) | [Atelier](TM-002/688-sombre-premier-clic-wpf.png) |

Les [scénarios](../tests/scenarios.mjs) valident **42/42 placements** par mesure des rectangles, **6/6 ordres**, **18/18 choix après permutation** et **19/19 icônes** dans la suite graphique. Échange, récupération, centrer sans redimensionner, maintien de la disposition, abandons, favoris, saisie, défilement et annulations passent également.

## 4. Reproduction et périmètre

Clone propre, identité et origine vérifiées. Avance rapide de `e601a6b` à `f0eb349`. Les deux SHA-256, le fragment embarqué et la copie HTML de sortie sont vérifiés par [atelier.mjs](../tests/atelier.mjs). Les deux références, leurs licences et les preuves TM-001 sont inchangées.

```powershell
git pull --ff-only origin main
dotnet build src\TeleporteMoi -c Release
dotnet build src\TeleporteMoi -c Release --no-restore
python tests/clavier.py libre
node tests/atelier.mjs
.\Lancer-Teleporte-moi.cmd
# Attendre l’accueil, puis contrôler la réservation.
python tests/clavier.py occupe
# Fermer par Alt+F4 avant de vérifier la libération.
python tests/clavier.py libre
.\Lancer-Teleporte-moi.cmd --raccourci Alt+Q
python tests/clavier.py occupe --touche Q
# Fermer l’atelier puis vérifier la libération de l’alternative.
python tests/clavier.py libre --touche Q
```

Compilation Release avec **0 erreur, 0 avertissement**. Suite finale terminée avec le code 0. SDK .NET 10.0.404, runtime Desktop 10.0.15, paquet WebView2 1.0.4370.26, Edge et runtime WebView2 159.0.4402.55, Node.js 24.22.2, Python 3.13.17 et Pillow 13.0.0. Les 43 paires restent sur la VM dans `artifacts/TM-002/vues/`.

Le raccourci agit uniquement sur la fenêtre de Téléporte-moi ! L’application n’identifie et ne pilote aucune fenêtre tierce. Aucun crochet clavier global, sondage continu, service ou stockage du bureau. Les trois écrans et quatre fenêtres restent fictifs. Arrêt à TM-002.
