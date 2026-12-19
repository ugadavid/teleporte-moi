# Téléporte-moi ! · Le renard polaire

Proposition graphique à intégrer après validation. La planche PNG illustre les emplacements et les proportions. Le rendu final dépend du thème, de la police et de l’échelle de Windows. Pour juger la taille réelle, afficher la planche à 100 %.

## Éléments fournis

- Sources contient les deux illustrations originales. Le logo a un fond transparent.
- Windows contient TeleporteMoi.ico, une icône à dix résolutions, et les PNG correspondants. Utiliser le même fichier ICO pour l’application, le Setup et la zone de notification. Pour le bandeau WebView2, prendre le PNG 96 ou 128 px et conserver la taille actuelle du pictogramme.
- Assistant contient les images du volet et de l’en-tête. Les suffixes numériques correspondent aux échelles Windows usuelles, avec la police par défaut. Les variantes HD offrent une marge pour les autres configurations.

## Exemple pour Inno Setup

Si le dossier est placé sous installer/Renard à côté de TeleporteMoi.iss, remplacer la ligne SetupIconFile et ajouter les autres directives dans la section [Setup] existante.

```ini
SetupIconFile=Renard\Windows\TeleporteMoi.ico
DisableWelcomePage=no
WizardImageFile=Renard\Assistant\Portail-*.png
WizardSmallImageFile=Renard\Assistant\Renard-*.png
```

La grande illustration accompagne l’accueil et la fin. Le petit portrait se place dans le bandeau des pages intermédiaires. Conserver le style moderne. Adapter aussi la référence à l’ancienne icône dans le script de fabrication. Vérifier visuellement en mode interactif à 100 % et à 150 %, puis vérifier le raccourci et l’exécutable installé. Aucun installateur compilé dans cette archive.

[Volet](https://jrsoftware.org/inno-setup/documentation/topic_setup_wizardimagefile.htm) · [En-tête](https://jrsoftware.org/inno-setup/documentation/topic_setup_wizardsmallimagefile.htm) · [Accueil](https://jrsoftware.org/inno-setup/documentation/topic_setup_disablewelcomepage.htm)
