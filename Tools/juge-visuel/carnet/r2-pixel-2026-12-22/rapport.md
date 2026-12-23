# Juge visuel ⊥ — ㉞ Les ordres du soir — r2-pixel — 2026-12-22

## Verdict : NON APPROUVÉ
Le carnet papier est fidèle (géométrie, palette, rythme) ; restent des écarts perçus sur le texte, le pli à 1920, le bloc verrou et le bandeau haut.

Références : `../reference-1080x2102.png` (cadre 85, fait autorité d'après le mandat) ; `ref/cadre-88.png` (verrou) ; `ref/planche.png` (cadres 85 à 91).
Jeu (commit bdcc67ad) : `mafia-unity-F/.../passe-totale-v3-p1-2026-12-22/19-*` et `20-*`, 1080×2400 et 1920. Même largeur que la référence : échelle 1.

**Choix de référence, à confirmer.** `../maquette-composeur-2026-09-26/` dessine cet état vide tout autrement : panneau de verre sombre centré sur la ville, titre or centré, quatre types d'ordre avec boutons, pas de papier ni de bande de pied.
L'atelier la qualifie de PROPOSÉE (25921f4 / 2f1237e, a2c0b2e4) et je n'ai pas trouvé de ratification (recherche non exhaustive). Je juge donc contre le cadre 85. Si le composeur est ratifié, tout l'état vide est un écart A.

## Contrôle positif (mesures/mesurer.sortie.txt)
- Instrument : le cadre 85 re-rendu diffère de la référence de 1,1/255 en moyenne.
- Papier (239,231,214) : delta 0. Pastille vide : delta 0.
- Fond du bandeau de titre : delta 3. Fond du pied : delta 2.
- Hauteur du « L » du titre : 32 → 34 px. Sous-titre : h 25 → 26.
- « Carnet » : h 26 → 27. « — rien — » : 143×23 → 141×23.
- « LANCER » : 396×33 → 394×32.
- Pas des rangées : environ 94 px des deux côtés.
- Largeur du carnet : 980 → 988.

## 0. L'écran selon la maquette
On compose les ordres du soir puis on lance la soirée. Lecture : titre, carnet crème (héros) à huit rangs, puis voix et bouton en pied.
Identité : papier crème sur nuit, pastilles numérotées, bande de titre, bande de geste.

## 4. Lecture globale
Même but et même héros : l'écran se reconnaît. Trois écarts de tête :
1. À 1920, l'explication « Il faut au moins quatre ordres… » est sous le pli.
2. Le bloc « Rejouer » ne ressemble pas au cadre 88.
3. Le bandeau haut est nettement plus petit et porte un gribouillis sur « ARGENT ».

## 3. Écarts A/B
| # | partie | réf | jeu |
|---|---|---|---|
| B1 | bloc sous les huit rangs, 1920 à l'ouverture | contenu du carnet visible | « Il faut au moins… » et « Vous pouvez déjà poser » sous le pied, seul le sommet des lettres perce sous un fondu (`mesures/crop-1920-pli.png`) ; accessible en défilant |
| B2 | sous-titre | « Entre … partiront. » | « entre … partiront » : minuscule initiale, point final absent |
| B3 | HUD, argent | rien sur le montant | arabesque grise par-dessus « ARGENT / 10 000 € » (`mesures/crop-hud-argent.png`) |
| B4 | HUD, tailles | montant h 41, « Plein jour » large de 262 | montant h 34, moment nettement plus petit (les mots diffèrent : hauteur d'encre 53 → 30 non comparable telle quelle) |
| B5 | HUD, ornements | aucun | filet or horizontal et losange sous le cadran, en trop |
| B6 | ascenseur | aucun trait | ligne verticale claire à x≈1026, sur le bord droit du papier et dépassant au-dessus |
| B7 | verrou « Rejouer » (cadre 88) | phrase « ⛔ Vous ne pouvez pas encore mettre une soirée de côté. » en gras, citation à barre gauche, soirées grisées, titre « Rejouer une soirée » | carte « CE QUI S'OUVRIRA PLUS TARD / Rejouer une soirée — verrouillé », sans la phrase, sans ⛔ ni barre. Les soirées grisées relèvent peut-être des données (compte neuf) |

B3 à B5 portent sur le bandeau commun : à dédoublonner avec les autres écrans.

## C (consignés, sans correctif)
- « — rien — » nettement plus foncé : (103,93,77) contre (168,158,136).
- Bande de titre : hauteur 170 → 155.
- Titre et carnet décalés d'environ 4 px ; carnet plus large de 8 px.
- Compteur « 0 ORDRES SUR 8 » : interlettrage plus large (239 → 260).
- Fond du bouton éteint : (36,28,17) → (28,22,22). La référence est ici le bouton ACTIF ; le jeu suit le style éteint du cadre 88.
- Cadran : « Froid / CHALEUR » plus petit et autrement placé (estimé à l'œil).
- À 2400, la carte « Rejouer » est coupée par le pied à l'ouverture (défilement).

## Arbitrages (états non dessinés par le cadre 85)
- Choix de maquette pour l'état vide (voir en tête).
- Bouton « POSER UN ORDRE » dans le rang 1, qui décentre son « — rien — » (x≈410 au lieu de 580).
- Texte d'aide et « Faire l'entretien — 5 cibles » en texte nu dans le papier, sans aspect de geste.
- Dock à quatre onglets : absent du cadre 85, présent sur la maquette composeur.

## 5. Résolutions
- 2400 : rien hors cadre. Tout est accessible en défilant.
- 1920 : mêmes proportions, B1 en propre.

## 6. Non jugé
- Voix « Lt. … » en pied : absente à 0 ordre. État rempli non capturé.
- Carnet avec 1 à 8 ordres, cadre 86 (blocage), cadre 87 (site en cours), cadre 89 (rejouer ouvert).
- « Ce qui s'est passé en ville » (90) et « Ce qui arrive » (91) : absents en bas de défilement. Je ne sais pas si c'est faute de données (à voir par le juge données).
- Composeur « Sur quoi ? » et carnet à quatre (composeur, cadres 1 et 2).
- Gestes, animations, police (DejaVu des deux côtés à l'œil).
- Titre « Les ordres à lancer » : valeur servie, arbitrage acquis.

## Annexes
`mesures/rendre-cadres.py`, `mesures/mesurer.py` et sa sortie, deux recadrages. Inventaires réduits aux tables ci-dessus.
