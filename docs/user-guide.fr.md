# Guide d'utilisation de Prunel

*English version: [user-guide.md](user-guide.md).*

Prunel permet d'utiliser un ordinateur Windows uniquement avec les yeux : on déplace un cercle
au regard, on fixe un endroit, puis on choisit quoi y faire (clic, double clic, glisser-déposer,
défilement, écriture…). Ce guide explique comment s'en servir. Pour l'installer, voir le
[README](../README.fr.md).

## Avant de commencer

- Installer le pilote officiel de l'eyetracker (Tobii) depuis le site du fabricant, et faire
  sa calibration.
- **Mettre en pause** le logiciel de commande au regard fourni avec l'eyetracker (TD Control)
  pendant l'utilisation de Prunel, pour que les deux logiciels ne déplacent pas la souris en
  même temps.
- Prunel a besoin de trois fichiers de l'eyetracker (voir
  [Fichiers de l'eyetracker](#fichiers-de-leyetracker)). Sur la plupart des ordinateurs, il les
  trouve tout seul.

## Se déplacer et fixer

- **Mode mouvement** (au démarrage) : un cercle blanc suit le regard. Il se déplace en douceur,
  sans sauts.
- **Regard fixe** : quand le regard reste immobile un instant, le cercle se fige, le curseur de
  la souris va sur le point fixé, et une **icône d'options** apparaît à côté du cercle.
  - Regarder l'icône d'options : le **choix d'action** s'ouvre. Près des coins de l'écran,
    où le regard est moins précis, l'icône se déclenche même si le regard tombe un peu à côté.
  - Regarder ailleurs : le cercle suit de nouveau le regard.
  - Avec « Clic direct » activé (onglet « Fixation » des paramètres), garder le regard dans le
    cercle fait un clic gauche.
- **Suivi souris** (menu) : le curseur suit le cercle en permanence, et pas seulement quand le
  regard est fixé.

## Choix d'action

Un écran noir montre la zone fixée, agrandie deux fois, dans un rond, avec une croix sur le
point exact en son centre. Près d'un bord de l'écran, le rond est coupé droit par ce bord.
Il apparaît et disparaît en fondu (un cinquième de seconde), pour que l'écran ne flashe pas.
À l'ouverture, la photo grandit d'abord depuis sa vraie place à l'écran jusqu'au centre, puis
les icônes apparaissent (moins d'une demi-seconde) ; les icônes ne marchent qu'une fois
affichées. Le passage de la loupe au choix d'action (ou l'inverse) se fait en douceur de l'un
à l'autre, sans flash. Pour couper cette animation : Paramètres, onglet « Choix d'action », « Animation
d'ouverture ». Elle vaut aussi pour la loupe. « Durée de l'animation » (0,4 s par défaut, de
0,2 à 2 s) la rend plus lente ou plus rapide. Dans le même onglet, « Transparence du fond »
laisse voir le vrai écran autour de la photo (100 % par défaut = plus de fond noir du tout ;
0 % = entièrement noir).
Autour, des icônes : clic gauche, double clic, clic droit, loupe, glisser-déposer (bouton
gauche, bouton droit, android), défilement. On regarde une icône jusqu'à ce que son anneau soit
plein pour l'utiliser. Au bord gauche : **Ctrl**, **Maj**, **Alt** (un regard les active, le bord
devient vert ; ils sont appuyés pendant l'action suivante). En haut : **Copier**, **Couper**,
**Coller**. À droite : **Retour**. Après une action, on revient au mode mouvement.

Les boutons **Retour** à droite de l'écran (choix d'action, loupe, glisser-déposer,
défilement, paramètres, listes, et « Fermer » du clavier) sont faciles à viser : regarder le
bord de l'écran à leur hauteur, ou un peu au-delà, marche aussi.

Le double clic fait une courte pause entre ses deux clics (pour fermer deux onglets du
navigateur à la suite, par exemple). Pour la changer : Paramètres, onglet « Délais », « Pause du
double clic » (en millisecondes, 200 par défaut ; 0 = aucune pause).

Les icônes peuvent être déplacées ou retirées : Paramètres, onglet « Choix d'action », « Configurer les
icônes ».

## Loupe

Pour les petites cibles (une case à cocher, un petit lien). La zone est agrandie quatre fois,
dans un rond (coupé droit près d'un bord de l'écran) ;
on fixe le point exact sur l'image, et le choix d'action s'ouvre sur ce point. « Loupe avant
l'action » (onglet « Loupe, glisser ») ouvre la loupe à chaque fois, avant le choix d'action.
« Délai de la loupe » (même onglet) règle le temps de fixation sur l'image, séparément du délai
de fixation du mode mouvement.

## Glisser-déposer

On choisit un glisser-déposer dans le choix d'action, puis on regarde la destination : une ligne
pointillée suit le regard. On fixe la destination, on l'affine dans la loupe, et l'élément est
déplacé. Dans la loupe, une petite croix marque le point de départ quand il est dans la photo.
« Android » ajoute une pause avant le déplacement (pour les applications tactiles). Le
bouton retour au bord droit annule.

## Garder un bouton de la souris enfoncé

Pour les jeux qui déplacent le personnage tant qu'un bouton de la souris est enfoncé (par exemple
Back to Bed, bouton droit). On ajoute « Gauche maintenu » ou « Droit maintenu » sur la couronne
dans la configuration des icônes (ils n'y sont pas par défaut ; leur fond violet léger rappelle que ce sont des actions de jeu). On fixe le point de départ et on
le choisit : le bouton est enfoncé à cet endroit, puis le curseur suit le regard, bouton toujours
enfoncé (même lissage et même anti-tremblement qu'en mode jeu). Pour lâcher, on jette un coup d'œil au grand
bouton « Relâcher le bouton » (carré) au bord droit de l'écran : un regard bref suffit. Le bouton est aussi relâché avec Échap,
ou quand le regard est perdu plus d'une seconde.
On peut aussi simplement garder le regard fixe là où l'on veut s'arrêter : au bout de 1,5 s, le
bouton est relâché à cet endroit (pratique pour déposer quelque chose) ; un arc vert se remplit
autour de cet endroit pendant ce temps. Ce délai se règle dans
Paramètres, catégorie « Regard », onglet « Pause », « Relâcher le bouton maintenu » ; 0 le
désactive (pour les jeux où l'on regarde un endroit fixe, bouton enfoncé).

## Défilement

On choisit « Défilement » dans le choix d'action. Le cercle reste en place. On regarde au-dessus,
en dessous, à gauche ou à droite pour faire défiler dans ce sens : plus le regard est loin, plus
c'est rapide. Regarder dans le cercle arrête. Juste à côté du cercle, la page défile déjà
lentement (« Vitesse de départ » dans l'onglet « Défilement » des paramètres ; 0 rend le départ
très lent, loin du cercle). « Retour » (bord droit) termine le défilement ; regarder hors de l'écran à droite pendant une
seconde aussi.

## Menu

Regarder **sous l'écran** une demi-seconde : la barre de menu s'ouvre en bas : une rangée de
boutons bien espacés, sans fond derrière eux. Elle s'ouvre depuis le mode mouvement, la pause et
le mode jeu. Boutons :

- **Clavier** : le clavier du regard.
- **Pause** / **Reprendre** : voir plus bas.
- **Paramètres** : un bouton seul près du coin en bas à gauche, qui apparaît avec la barre (voir
  plus bas). Pour quitter Prunel : Paramètres, onglet « Général ».
- **Raccourcis** : un bouton seul près du coin en bas à droite, qui apparaît avec la barre. On
  le regarde : une colonne de raccourcis sort de sous lui et monte (bord vert) ; on le regarde
  de nouveau pour la replier. Ses quatre places se choisissent dans les paramètres (onglet
  « Raccourcis », voir plus bas). Au départ, de bas en haut :
  - **Applications** (Windows + Tab) : affiche toutes les fenêtres ouvertes (vue des tâches) : le menu se
    ferme, on regarde la fenêtre voulue et on clique dessus au regard comme d'habitude.
  - **Jeu** : mode jeu (voir plus bas). Depuis le mode jeu, il devient **Quitter le jeu**.
  - **Appeler** (sonnette) : sonne pour appeler quelqu'un. Avec la **sonnette de
    l'ordinateur** (activée au départ), un « ding-dong » fort sonne sur cet ordinateur pendant
    quelques secondes (par ses haut-parleurs, ou une enceinte Bluetooth si Windows y joue ses
    sons). Le menu reste ouvert et affiche « Appel envoyé ». Un deuxième appel dans les 5
    secondes est ignoré (« Appel déjà envoyé »). La sonnette n'est pas dans la barre de la
    pause : choisir d'abord « Reprendre », puis rouvrir le menu. Paramètres, catégorie
    « Actions », onglet « Sonnette ».
  - **Suivi souris** : activé / désactivé (bord vert quand il est activé).

  D'autres boutons peuvent prendre une place : **Quitter Prunel**, et **Maison** (voir plus bas).

Regarder hors de la barre et de la colonne pendant une seconde ferme le menu.

### Maison (prises, ampoules, imprimantes 3D)

Le bouton **Maison** (symbole de maison) de la colonne de raccourcis ouvre une page de grands
boutons pour les appareils de la maison. Il faut **Maison**, un petit programme à part qui
tourne sur cet ordinateur et parle aux appareils (prises et ampoules connectées Tuya,
imprimantes Creality). Prunel ne fait que lui demander, à l'adresse `http://127.0.0.1:8765` :
rien ne part sur internet. Mettre Maison à une place de la colonne : Paramètres, catégorie
« Actions », onglet « Raccourcis ».

- **Une prise** : symbole marche/arrêt, bord vert quand elle est allumée. On la regarde pour
  l'allumer ou l'éteindre. Sa puissance (watts) est écrite sous son nom quand la prise la
  mesure.
- **Une ampoule** : symbole d'ampoule, bord vert quand elle est allumée. On la regarde pour
  ouvrir sa page : Allumer / Éteindre, la luminosité (10, 25, 50, 75, 100 %) et douze couleurs
  (dont trois blancs). Une luminosité ou une couleur allume aussi l'ampoule ; une couleur garde
  la dernière luminosité.
- **Une imprimante 3D** : symbole d'imprimante, bord vert pendant une impression. On la
  regarde : son état s'écrit sous le titre (avancement, temps restant, ou « éteinte »).
- **Questions** : Maison demande avant certains ordres, par exemple avant d'éteindre une prise
  qui consomme encore, ou qui alimente une imprimante en train d'imprimer. La question occupe
  alors la page, avec **Oui** à gauche et **Non** à droite.
- **Historique de consommation** (symbole de graphique, en bas de la page) : ouvre dans le
  navigateur une page de Maison avec le graphique de chaque prise qui mesure sa puissance, sur
  la période choisie (heure, jour, semaine, mois, année, avant / après, ou deux dates), et
  l'énergie consommée. Prunel repasse en mode mouvement pour s'en servir.
- **En gris** : un appareil qui ne répond pas, et la prise qu'on ne doit jamais éteindre (celle
  de l'ordinateur) : ils ne réagissent jamais.
- Les réponses de Maison (« Lampe allumée. ») s'écrivent sous le titre.
- Les boutons qui agissent sur la maison (appareils, réglages de l'ampoule, Oui / Non)
  demandent un regard **deux fois plus long** que les autres boutons, pour qu'un coup d'œil
  n'allume ou n'éteigne jamais une prise. « Retour » et les flèches de page gardent le délai
  habituel.
- « Retour » (à droite de l'écran), ou la touche Échap, ramène aux appareils, puis à Prunel.

Si Maison n'est pas démarré, la page le dit et réessaie toute seule.

**Pause** / **Reprendre** : plus rien ne suit le regard, jusqu'à ce qu'on rouvre le menu et
qu'on choisisse « Reprendre ».

**Pause automatique** : quand l'eyetracker ne voit plus les yeux pendant 10 secondes (yeux
fermés, tête tournée, absence), Prunel se met en pause tout seul, pour que rien ne soit cliqué au
retour du regard. Un bouton rond « Reprendre » apparaît alors au centre de l'écran : le regarder
ramène au mode mouvement (le « Reprendre » du menu et Échap marchent aussi). Elle ne démarre que
depuis le mode mouvement et le regard fixe, jamais pendant le choix d'action, la loupe, le
défilement, le jeu ou les paramètres. Regarder sous l'écran ou à côté ne compte pas. Pour changer
le délai ou la désactiver : Paramètres, catégorie « Regard », onglet « Pause ».

## Clavier du regard

Menu, « Clavier ». Le clavier occupe la moitié basse de l'écran. On regarde une touche : elle
s'allume, clignote en vert et écrit. Au-dessus du clavier, le cercle fonctionne comme d'habitude
(on peut cliquer ailleurs). Cinq pages : lettres, accents, chiffres et ponctuation, symboles et
navigation, F1 à F12. Une touche de page regardée par erreur (« 123.! », « [(/ », « F1..F12 »…)
s'annule en gardant le regard au même endroit : après deux fois le délai des touches, le clavier
revient à la page d'avant. Après une lettre accentuée (é, à, ç…), le clavier revient tout seul à
la page des lettres.

On peut aussi placer « Clavier » sur la couronne du choix d'action (configuration des icônes).
On fixe le champ où l'on veut écrire, puis on choisit « Clavier » : Prunel clique d'abord à cet
endroit, le champ prend le focus et le curseur de texte se place là où l'on regardait. Si le
clavier est déjà ouvert, il reste ouvert : c'est ainsi que l'on passe à un autre champ.

- **Prédiction de mots** : les trois cases du haut proposent des mots. En regarder une l'écrit
  avec une espace. Un mot inconnu apparaît avec un « + » orangé : le regarder l'ajoute au
  dictionnaire personnel. Les nombres ne sont jamais ajoutés (un mot mêlant lettres et chiffres,
  comme « mp3 », peut l'être). Les mots courts passent devant, sauf si un mot plus long est beaucoup
  plus courant ou souvent utilisé (à quel point : réglage « Mots courts d'abord », voir plus bas). Prunel apprend aussi quel mot suit souvent un autre.
- **Barre du clavier** (regarder sous l'écran quand le clavier est ouvert) : monter ou descendre
  le clavier, changer sa taille (« Perso », « Petit », « Grand » ; la taille Perso se règle dans
  les Paramètres, onglet « Clavier », par pas de 5 %), rendre son fond transparent (« Transparence » : 0, 25, 50 ou
  75 %, les lettres restent nettes), le mettre en pause, afficher la « Zone de saisie » (un aperçu de
  ce qui est écrit), choisir la « Disposition du clavier » (AZERTY, QWERTY…), appeler (sonnette, comme dans la
  barre classique).
- **Mes mots** (Paramètres, onglet « Prédiction ») : les mots ajoutés ; en regarder un deux fois plus
  longtemps que d'habitude (deux fois le délai d'activation) le retire.
  « Ajouter un mot » ouvre une page avec le clavier du regard pour écrire un nouveau mot, puis
  « Enregistrer ». « Corriger des mots » met un crayon sur chaque mot : regarder un mot mal
  écrit, le corriger avec le clavier, puis « Enregistrer » ; ce que le clavier a appris sur lui
  est gardé. « Retirer des mots » revient à la suppression.
- **Exporter, Fusionner, Remplacer** (même onglet « Prédiction », sous « Mes mots ») : le clavier
  apprend au fil de l'écriture (mots ajoutés, mots les plus utilisés, mots suivants).
  « Exporter » écrit une copie datée, précédée du code de la langue (« FR Dictionnaire … »), dans `Documents\Prunel\Dictionaries` (pour la garder, ou
  l'emporter sur un autre ordinateur). « Fusionner » montre les copies de ce dossier ; en
  regarder une l'ajoute à ce qui est appris (rien n'est perdu). « Remplacer » montre la même
  liste ; après la question « Remplacer… ? Oui / Non », ce qui est appris devient exactement la
  copie choisie. Le dictionnaire actuel est d'abord gardé sous « Sauvegarde automatique » :
  remplacer par lui revient en arrière.
- On ferme le clavier par le bouton au-dessus de lui, par la barre du clavier, ou avec Échap.

## Mode jeu

Menu, « Raccourcis », « Jeu ». Rien n'est dessiné ; le curseur suit directement le regard (prévu pour des jeux
comme Mindball Play). Les clics se font avec un contacteur externe ou la reconnaissance vocale.
On ouvre le menu, « Raccourcis », et on choisit « Quitter le jeu » pour revenir. L'onglet « Jeu » des paramètres
contient les options du jeu, dont son propre « Lissage du jeu » et son propre « Anti-tremblement
du jeu » : ils ne changent que le mode jeu (et « Gauche / Droit maintenu »), pas le mode
mouvement. L'anti-tremblement du jeu avance par pas de 0,05 %, pour viser finement.

## Paramètres

Menu, « Paramètres ». Une page noire en plein écran, avec quatre catégories à gauche :
**Regard**, **Actions**, **Interface**, **Système**. Chaque réglage a un petit symbole devant son
nom, pour le repérer d'un coup d'œil, et « − » et « + » (garder le
regard dessus répète) ou un interrupteur oui / non. Les changements s'appliquent tout de suite et
sont enregistrés.

- **Défaut** (en haut à droite) : remet les valeurs d'origine de l'onglet affiché.
- **Retour** (bord droit) ou Échap : retour au mode mouvement.
- L'aidant peut aussi utiliser la souris et le clavier ici : cliquer sur une valeur pour la
  taper.
- **Langue** (onglet « Général ») : anglais ou français. Le dictionnaire de prédiction suit
  cette langue.
- **Profils** (onglet « Profils ») : enregistrer les réglages actuels sous un nom, et les
  recharger plus tard au regard (par exemple un profil « Matin » et un profil « Soir »).
- Onglet **Affichage** : **Rayon du cercle** règle la taille du cercle qui suit le regard en
  mode mouvement et en regard fixe. Un petit cercle (3 % par exemple) attire moins le regard et
  fatigue moins les yeux. **Rayon de la capture** règle, à part, la taille de la photo de la
  loupe et du choix d'action (4 % minimum, pour que les icônes du choix d'action ne se
  chevauchent pas).
- Onglet **Couleurs** (catégorie « Interface ») : l'aspect du cercle qui suit le regard.
  **Couleur du cercle** : gris (le cercle habituel), blanc, jaune, vert, bleu clair, bleu foncé,
  violet ou rose ;
  « − » et « + » passent d'une couleur à la suivante. **Épaisseur du cercle** : 100 % est le trait
  habituel, 200 % deux fois plus épais (de 50 à 400 %). **Contraste renforcé** : le cercle devient
  opaque et bordé de noir, et l'anneau de progression est plus épais ; utile sur un fond chargé ou
  quand les yeux sont fatigués. Sous les réglages, un **aperçu** montre le cercle tel qu'il sera,
  sur un fond sombre et sur un fond clair : le cercle du mouvement à gauche, le cercle du regard
  fixe avec son anneau de progression à droite. **Mode nuit** : des couleurs plus douces sur les
  écrans de Prunel (clavier, barre de menu, choix d'action, loupe, paramètres, icône d'options) :
  gris clair au lieu du blanc, verts et bleus plus sombres, pour moins éblouir le soir. La page
  des paramètres change tout de suite ; les autres écrans à leur prochaine ouverture. La couleur
  du cercle reste celle que vous avez choisie.
- Onglet **Prédiction** : **Mots courts d'abord** (1,3 au départ, de 1,0 à 2,0). Plus le nombre
  est grand, plus les mots courts passent devant les longs dans les trois cases du clavier du
  regard ; 1,0 = aucune préférence, seuls comptent la fréquence du mot et votre usage. Si des mots
  longs utiles arrivent trop tard, baissez-le ; si des mots longs rares gênent, montez-le.
- Onglet **Raccourcis** (catégorie « Actions ») : les quatre places de la colonne de raccourcis
  du menu, du bas (place 1) vers le haut (place 4). Pour chacune, « − » / « + » choisit parmi
  **Applications**, **Jeu**, **Appeler**, **Suivi souris**, **Quitter Prunel** (demande d'abord
  « Oui » / « Non ») ou **Aucun** (la colonne est alors plus courte). Au départ : Applications,
  Jeu, Appeler, Suivi souris.
- Onglet **Sonnette** (catégorie « Actions ») : **Sonnette de l'ordinateur** (oui au départ) :
  le bouton « Appeler » du menu sonne sur cet ordinateur. **Durée de la sonnerie** (6 s au
  départ, de 2 à 30 s) et **Volume de la sonnette** (80 % au départ, de 10 à 100 % ; le volume de
  Windows s'applique en plus). **Volume de Windows pendant la sonnerie** (80 % au départ) :
  pendant la sonnerie, le volume de Windows est monté à ce niveau s'il est plus bas (et le son
  est réactivé s'il était coupé), puis remis comme avant ; 0 = le volume de Windows n'est pas
  touché. Pendant que la sonnette sonne, les petits sons des touches et des
  boutons se taisent, pour ne pas la couper. Le bouton **Tester**, sous les réglages, fait sonner
  la sonnette de l'ordinateur une fois avec ces réglages, même si elle est désactivée, pour
  l'entendre sans quitter les paramètres.
- Onglet **Alexa** (catégorie « Actions ») : la **sonnette Alexa** (désactivée au départ).
  Activée, « Appeler » sonne aussi sur une enceinte Amazon Echo, par le service gratuit
  [Voice Monkey](https://voicemonkey.io) (une skill Alexa ; sa formule gratuite permet environ
  200 appels par mois). Installation à faire une seule fois, par exemple par un aidant :
  1. Dans l'application Alexa, activer la skill **Voice Monkey** et la relier à son compte Amazon.
  2. Sur [app.voicemonkey.io](https://app.voicemonkey.io), créer un **déclencheur de routine**
     (« routine trigger », par exemple « Sonnette Prunel »).
  3. Dans l'application Alexa, créer une **routine** : quand cet appareil Voice Monkey est
     activé, régler le volume, jouer un son de sonnette, dire une phrase, sur l'Echo choisi (on
     peut ajouter une notification sur un téléphone).
  4. Sur app.voicemonkey.io, créer un **jeton** (« token »). Le copier (Ctrl+C), puis dans
     Prunel regarder **Coller le jeton**. Copier l'identifiant du déclencheur, puis regarder
     **Coller l'appareil**.
  5. Regarder **Tester** : l'Echo doit sonner. Ensuite, activer la sonnette Alexa.
  Le jeton est enregistré chiffré pour votre compte Windows (jamais en clair, jamais dans le
  journal) et reste sur cet ordinateur : un profil ne l'emporte pas. Prunel n'envoie que
  « active cet appareil » : aucune donnée du regard, aucun texte tapé. Il faut Internet ; si la
  sonnette Alexa échoue et que la sonnette de l'ordinateur est désactivée, l'ordinateur sonne à
  la place. En attendant la réponse, le menu affiche « Appel en cours… ».
- Onglet **Sons** : deux options oui / non, toutes deux désactivées au départ. **Son des
  touches** : un petit « tic » à chaque touche du clavier du regard. **Son des boutons** : un petit
  son pour tous les autres boutons (menu, choix d'action, icône d'options, paramètres). Le son
  suit le volume de Windows.
- Onglet **Général**, en bas à droite : le bouton **Quitter Prunel**, puis la question « Quitter
  Prunel ? » (Oui / Non). C'est l'endroit pour quitter Prunel : le menu n'a plus de bouton
  « Quitter ».
- Onglet **Outils** : **Calibration** (lance la calibration de l'eyetracker) et **Diagnostic**
  (montre le regard et le curseur en direct, et la stabilité du regard en haut, au milieu et en
  bas de l'écran ; rien n'est enregistré). Calibration demande d'abord « Lancer la calibration
  de l'eyetracker ? » (Oui / Non) : quitter une calibration avant la fin peut bloquer le regard
  jusqu'au redémarrage de l'ordinateur (une limite de l'eyetracker, vue sur le PCEye 5), donc ne
  la lancer que pour la faire jusqu'au bout. Quand la calibration se ferme, Prunel se reconnecte
  à l'eyetracker et revient seul au mode mouvement.
- Onglet **À propos** : la version installée, et deux boutons qui ouvrent le **site web** de
  Prunel et ce **guide d'utilisation** dans le navigateur (Prunel revient alors au mode
  mouvement).

## Pour l'aidant

- **Échap** sur le clavier physique ramène Prunel au mode mouvement, d'où que l'on soit. Échap
  dit à un logiciel de reconnaissance vocale (comme Dragon) aussi. Pendant le défilement ou
  quand le clavier au regard est ouvert, Prunel garde Échap pour lui : les autres logiciels ne
  le reçoivent pas.
- Si le regard ne fait plus rien bouger (aucune mesure pendant 8 secondes, par exemple après
  une calibration), Prunel se reconnecte seul à l'eyetracker, puis réessaie, de moins en moins
  souvent, jusqu'au retour du regard.
- Lancer Prunel une deuxième fois (raccourci, commande vocale…) n'ouvre pas un deuxième
  Prunel : cela répare celui qui tourne. Il se reconnecte à l'eyetracker et revient au mode
  mouvement, comme avec Échap. Pratique quand le regard est bloqué.
- « Démarrer avec Windows » (onglet « Général ») lance Prunel automatiquement.

## Fichiers sur l'ordinateur

| Quoi | Où |
| --- | --- |
| Réglages | `%APPDATA%\Prunel\settings.json` (s'ouvre avec le Bloc-notes) |
| Dictionnaire personnel | `%APPDATA%\Prunel\personal-dictionary.json` |
| Profils | `Documents\Prunel\Profiles` |
| Dictionnaires exportés | `Documents\Prunel\Dictionaries` |
| Journal | `%LOCALAPPDATA%\Prunel\prunel.log` |

Si l'on vient de GazeBar (l'ancien nom de Prunel, jusqu'à la version 0.2.0) : au premier
lancement, Prunel renomme les dossiers `GazeBar` ci-dessus en `Prunel`, donc les réglages, le
dictionnaire personnel et les profils sont gardés (l'ancien journal y reste sous le nom
`gazebar.log`). L'installateur met Prunel dans `C:\Program Files\Prunel`, déplace un dossier
`Eyetracker` depuis `C:\Program Files\GazeBar` et supprime l'ancien programme et son raccourci
du menu Démarrer.

Prunel n'enregistre jamais l'endroit où l'on regarde (la licence de l'eyetracker l'interdit) et
n'écrit jamais dans le journal ce que l'on tape. Le journal est court par défaut ; « Journal
détaillé » (onglet « Général ») note davantage, pour chercher un problème.

## Fichiers de l'eyetracker

Le regard est lu par trois fichiers de Tobii (`Tobii.Interaction.Net.dll`,
`Tobii.Interaction.Model.dll`, `Tobii.EyeX.Client.dll`). Ils appartiennent à Tobii AB, donc
Prunel ne les contient pas. Prunel les cherche dans le dossier `Eyetracker` à côté de
`Prunel.exe`, puis dans les dossiers des logiciels Tobii, puis dans le cache NuGet de Visual
Studio.

Si la fenêtre Diagnostic indique qu'ils manquent, il faut les récupérer soi-même, en acceptant la
licence de Tobii :

1. Sur nuget.org, ouvrir le paquet `Tobii.Interaction`, version 0.7.3, et cliquer sur « Download
   package ».
2. Renommer le fichier `.nupkg` téléchargé en `.zip` et l'ouvrir.
3. Copier les deux DLL de `lib\net45` et celle de `build\x86` dans le dossier `Eyetracker` à côté
   de `Prunel.exe` (le créer si besoin).

## Installation complète (accès à l'interface)

Prunel s'installe avec son installateur (`Prunel-x.y.z-setup.exe`). Grâce à lui, le cercle du
regard reste au-dessus du menu Démarrer, de la recherche et des notifications, et les clics et
les touches atteignent les fenêtres lancées « en administrateur ». Windows ne donne cet « accès à
l'interface » qu'à un programme signé et installé dans `C:\Program Files` : l'installateur
s'occupe des deux. C'est pourquoi Prunel n'existe qu'avec un installateur : une commande au
regard qui n'atteint ni le menu Démarrer, ni les notifications, ni les pop-ups du système de
Windows aurait peu d'intérêt. (Jusqu'à la version 0.3.1, un zip simple sans ces deux possibilités était
aussi proposé.)

Pour installer ou mettre à jour :

1. Sur la page [Releases](https://github.com/Kopolitoo/Prunel/releases), télécharger
   `Prunel-x.y.z-setup.exe` (sous « Assets ») et double-cliquer dessus. Garder un autre moyen
   de cliquer (voix, souris, TD Control) pour cette étape : Prunel se ferme pendant
   l'installation.
2. L'installateur n'est pas signé par un éditeur connu : Windows peut afficher « Windows a
   protégé votre ordinateur » ; cliquer sur « Informations complémentaires », puis « Exécuter
   quand même ». Windows demande ensuite « Voulez-vous autoriser cette application à apporter des
   modifications à votre appareil ? » : répondre « Oui ».
3. L'installateur parle la langue de Windows. « Créer une icône sur le Bureau » est coché
   (décocher si vous n'en voulez pas). Cliquer sur « Installer », puis « Terminer » avec
   « Exécuter Prunel » coché : Prunel démarre depuis `C:\Program Files\Prunel`.

Pour épingler Prunel à la barre des tâches : Windows ne laisse pas un programme s'épingler
lui-même, mais quelques regards suffisent. Ouvrir le menu Démarrer, trouver Prunel (taper ou dire
« Prunel » dans la recherche), faire un clic droit dessus (choix d'action), puis « Épingler à la
barre des tâches ».

Ce que fait l'installateur : il copie Prunel dans `C:\Program Files\Prunel`, crée un
certificat sur cet ordinateur, le fait approuver par l'ordinateur, signe `Prunel.exe` avec, puis
supprime la clé privée du certificat (plus rien ne pourra jamais être signé avec). Un nouveau
certificat est créé à chaque mise à jour. Il ajoute aussi Prunel au menu Démarrer, au Bureau si la case est
cochée, et à « Paramètres > Applications » de Windows. Vos réglages sont gardés. Si « Démarrer avec Windows »
est activé, Prunel met lui-même à jour son lancement au démarrage. Il met aussi à jour une copie
installée par l'ancien script `Install.cmd`.

Pour vérifier : le journal (`%LOCALAPPDATA%\Prunel\prunel.log`) dit « UI access: yes » au
démarrage.

Pour la retirer : « Paramètres > Applications > Applications installées » de Windows, Prunel,
« Désinstaller ». Il supprime le dossier du programme, le raccourci et le certificat. Vos réglages
sont gardés.

Si les fichiers de l'eyetracker ont dû être copiés à la main (voir
[Fichiers de l'eyetracker](#fichiers-de-leyetracker)), mettre le dossier `Eyetracker` dans
`C:\Program Files\Prunel` (Windows demande les droits d'administrateur). Les mises à jour le
gardent.

## Limites connues

- Un seul écran.
- Lancé depuis Visual Studio (développeurs), Prunel n'a pas l'accès à l'interface : une
  fenêtre lancée « en tant qu'administrateur » ignore ses clics et ses touches, et le menu
  Démarrer de Windows peut cacher le cercle.
  L'[installateur](#installation-complète-accès-à-linterface) n'a aucune de ces deux limites.
- Testé uniquement avec le Tobii Dynavox PCEye 5.
- Le mode jeu avec déplacement relatif de la souris n'a pas encore été testé.
- Le dictionnaire personnel est commun à toutes les langues.
- Avec le PCEye 5, la reconnaissance du visage de Windows Hello utilise la caméra de
  l'eyetracker : pendant qu'elle reconnaît le visage, le cercle reste figé. Validez plutôt avec le
  code PIN (Paramètres Windows › Comptes › Options de connexion), ou utilisez une autre caméra
  compatible Windows Hello.
- Le cercle peut sautiller, surtout en bas de l'écran, quand les yeux sont plissés (fatigue) ou
  qu'une lumière forte éblouit la caméra de l'eyetracker (le soleil de côté, par exemple). C'est
  une limite de l'eyetracker : son propre logiciel (TD Control) fait pareil. Ce qui aide : fermer
  un rideau ou un store ; refaire la calibration dans ces conditions (Paramètres, onglet
  « Outils ») ; enregistrer un [profil de réglages](#paramètres) plus calme (par exemple
  « Fatigue »), à charger à ces moments-là : un **Lissage** plus petit (onglet « Regard », par
  exemple 0.05) et un **Rayon de fixation** plus grand (onglet « Fixation », par exemple 2.6). Le
  cercle est plus calme, mais suit le regard un peu plus tard. Pour comparer, la fenêtre
  **Diagnostic** (onglet « Outils ») montre la stabilité du regard en haut, au milieu et en bas de
  l'écran.
