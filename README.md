COTTIER ALEXANDRE
num etu: P2018147

Vidéo de la démo disponible sur ce lien : https://drive.google.com/drive/u/0/folders/1cVRgldJz7exwME5FBPBB2q-q8ZztaGb4

Pour le projet, j'ai fait toute la partie MecAnim :
    - Personnage avec une state machine (avancé, reculer, droite, gauce, les diagonales aussi, et le saut) avec les animations correspondantes.
    - Collision avec des objets.
    - BlendTree.

J'ai fait l'implémentation de l'IK de Unity sur la tête pour viser une cible

J'ai fait l'IK Fabric manuel pour une chaine, puis pour plusieurs.

J'ai fait l'implémentation de l'IK Fabric a la main pour les pieds d'un biped et les mains d'un biped mais le resultats étais décevant (pieds et bras en spaguetti au début puis apres les contraintes faite j'avais quand même de gros soucis d'angles...)

J'ai fini par faire l'IK Fabric a la main (pas de unity) d'un "animal"/spider avec 4 pattes, le tout sur un terrain générer procéduralement (avec perlin noise) dans la démo.

Le corps s'oriente et se leve ou descend selon la hauteur de l'animal, tout est procédurale, les ciples des pieds sont parametrables pour avoir des nextstep plus ou moins loin, avec une vitesse controlable aussi (voir dans les scripts et dans la démo).

Pour le rendu dans le fichier il y a le code dans le fichier code dont 2 n'étais pas présent dans la scene que j'ai mise dans l'archive, pour certains scripts j'utilisais d'autres scene d'ou le fait qu'elles ne sont pas la dans la scene mais bien présente dans le fichier "code", la scene présente c'est surtout pour l'IK fabric, dans "TP_FINAL" a décompresser.

