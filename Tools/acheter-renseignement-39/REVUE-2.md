# ㊴ Acheter du renseignement — REVUE ⊥ 2 · **NOT_APPROVED**

Cible : `Tools/acheter-renseignement-39/DESIGN.md` @436dd414 (306 l., 26 849 o), lu par
`git show 436dd414:<chemin>`. Relecteur ≠ auteur (V3), contexte neuf, **je ne suis pas le relecteur
n°1**. Aucun test lancé (ni Unity, ni E2E, ni docker, ni `tsc`) : lecture + commandes statiques.

Arbres de mesure :

```
$ git -C ~/project/mafia-unity-design-renseignement rev-parse HEAD
436dd414fb0ac263450ebcc4400272ca29a53a18   (design/acheter-renseignement-39, arbre propre)
$ git -C ~/project/mafia-cumul-1114 rev-parse HEAD
44a645a286cbd3c982d500fe0a590230dd6d8c80
$ git -C ~/project/atelier3d-mafia rev-parse HEAD
73806af8ceb63acdf1d43abfa9d8726c5638edbf   ← PAS 39818df : master a avancé (12/11 01:54)
```

**Verdict : NOT_APPROVED — 3 BLOCKING, 6 MAJOR, 9 MINOR.**

Les **4 BLOCKING de la revue 1 sont tous FERMÉS, vérifiés dans le corps** (§D). Le §4 (les mots) et
le §1 (le back) sont maintenant exacts : l'oracle `Slug` rejoué rend les 8 clés déclarées, les 3
REUSE existent avec le bon sens, les 5 levées sont au compte, le 402 est bien `PAYMENT_REQUIRED`.

Les 3 BLOCKING neufs sont ailleurs, et **deux d'entre eux sont la MÊME CLASSE que les quatre de la
revue 1** : *une prescription tirée des lignes CITÉES d'un patron au lieu de son corps entier*
(B1), et *un compte rendu par un instrument qui mesure autre chose* (B2, B3 — socle §4.2 :
« résultat UNIFORME ⇒ l'instrument mesure autre chose »).

---

## A. BLOCKING

### B1 — Le `.rg` devenu `Button` est INJOIGNABLE AU DOIGT : le geste du lot est mort, et aucune des 7 gardes ne le voit

Le design donne le geste « en entier » (`DESIGN.md:104-106`) :

> **Le geste, en entier** (patron `fenPorte`, même fichier `:517,:520`) :
> `rg.AddComponent<Button>()` ; `onClick.AddListener(() => StartCoroutine(Acheter(a.actorRef, a.actorType)))`.
> `interactable` = `PrixDuRenseignementCents.HasValue && !parti && !achatEnVol && !BandesAchetees.ContainsKey(actorRef)`.

et le tableau de tête (`DESIGN.md:24`) ancre le patron sur exactement deux lignes :
« `ForensicScreenController.cs:517` `fenPorte = porte.AddComponent<Button>();` `:520`
`fenPorte.onClick.AddListener(Basculer);` ».

**Le fond du `.rg` n'est pas raycastable.** Le `.rg` est construit à `:371-373` :

```
$ sed -n '370,374p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
370:            if (parti) return;   // `.rg` : DERNIER enfant de chaque ligne sauf `gone`
371:            GameObject rg = NouveauUI("Renseignement", ligne.transform);
372:            AjouterFond(rg, DesignTokens.Current.hudGaugeFaceOuter);
373:            Filets.Poser((RectTransform)rg.transform, DecorsDeScene.Filets.Forensic.Rg);
```

et le corps d'`AjouterFond`, lu :

```
$ sed -n '832,838p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
832:        private static Image AjouterFond(GameObject go, Color couleur)
833:        {
834:            Image img = AjouterImage(go);
835:            img.color = couleur;
836:            img.raycastTarget = false;
837:            return img;
838:        }
```

```
$ grep -n "raycastTarget" Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
212:            fenetreFond[2].raycastTarget = porte;
342:            silImg.raycastTarget = false;
836:            img.raycastTarget = false;
850:            t.raycastTarget = false;
```

**Les DEUX lignes qui rendent `fenPorte` pressable sont précisément celles que le design n'a pas
lues** — l'une entre les deux qu'il cite, l'autre 300 lignes plus haut :

```
$ sed -n '517,520p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
517:            fenPorte = porte.AddComponent<Button>();
518:            fenPorte.targetGraphic = fenetreFond[2];      ← NON CITÉE
519:            fenPorte.transition = Selectable.Transition.None;
520:            fenPorte.onClick.AddListener(Basculer);

$ sed -n '210,213p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
210:            bool porte = Vue != VueDossier.Vide;
211:            fenPorte.interactable = porte;
212:            fenetreFond[2].raycastTarget = porte;         ← NON CITÉE
213:            fenetreFond[2].color = porte ? DesignTokens.Current.surfaceCard : FondFenetre;
```

Le design reprend `:211` (`interactable`) et **jette `:212`**. Écrit tel qu'il est spécifié, le
`.rg` porte un `Button` sans aucune `Graphic` raycastable : le `GraphicRaycaster` ne le trouve
jamais, **le doigt d'un joueur ne l'atteint pas**. L'écran montrerait un geste or, allumé, qui
n'arme rien — exactement l'écran qui ment que le détecteur TD-891b protégeait, et que G0 prétend
remplacer.

**Et aucune des 7 gardes ne rougit** : le seul helper de clic de production du dépôt dit lui-même
qu'il ne couvre pas cette moitié —

```
$ sed -n '55,59p;75,78p' Assets/Tests/PlayMode/ProductionClickSupport.cs
55:    // Bypass volontaire du RAYCAST (pas de coordonnées d'écran, pas de `GraphicRaycaster`) —
...
75:        /// pas), jamais supposer que l'appel a réussi. NE COUVRE PAS le hit-testing (raycastTarget /
76:        /// CanvasGroup.blocksRaycasts — § MAJEUR 1 ci-dessus) : cette moitié se prouve par
77:        /// `F0_2c_...` (`EventSystem.current.RaycastAll` réel, round 6 — jamais un appel direct
78:        /// sur le `GraphicRaycaster`), jamais par ce helper.
```

G3 (`DESIGN.md:231`) asserte `Image` + `CanvasRenderer` + `MaskableGraphic` — jamais
`raycastTarget`. G2 asserte `RequetesEmises` par un clic simulé, qui ne passe pas par le raycast.
Les sept gardes resteraient **VERTES sur un bouton mort**.

**CLASSE et compte sur toute la population** : le lot crée **1** site interactif neuf
(`ConstruireLigneActeur`, `:371-383`) ; **4** affectations de `raycastTarget` existent dans ce
fichier (`:212` conditionnelle, `:342`, `:836`, `:850`), dont **0** n'est ouverte par le design ;
**2** fabriques posent un fond (`AjouterFond:832-838`, `NouveauTexte:850`) et **les deux** coupent
le raycast. Le correctif porte donc sur la fabrique, pas sur la ligne : le design doit prescrire
`targetGraphic` **et** la remise à `true` du `raycastTarget` du fond du `.rg`, et **une garde qui
voit cette classe** (un `RaycastAll` réel, ou au minimum `Assert.IsTrue(img.raycastTarget)` sur
chaque `.rg` allumé — la forme `F0_2c` nommée ci-dessus).

⇒ **Régression joueur** au sens du §1 du socle : le lot existe pour « allumer le geste d'achat », et
le geste ne part pas.

---

### B2 — Les 4 numéros de cadres, le total, et la ligne de `DecorsDeSceneFilets` sont FAUX de +5 : le motif du design compte 5 `<div class="cadre-b">`

`DESIGN.md:120-123` :

> Numérotation = **index POSITIONNEL 0-BASÉ** des `class="cadre"` (convention prouvée par
> `ecrans-index.json`, ⑯ = `[0,1,2,3]`), vérifiée **identique** à @8f59cf9 et @39818df : cadre
> **141** = « Ce qui manque encore » de ㊴ (l. 6196), **155-158** = les quatre ㊴ (l.
> 6850/6853/6862/6865), total **175** (indices 0..174).

Le motif du DÉPÔT est strict — c'est celui du poseur de l'atelier :

```
$ sed -n '63,69p' ~/project/atelier3d-mafia/poser-chaine-routes.py
63: def cadres(s):
64:     out = []
65:     for m in re.finditer(r'<div class="cadre">', s):
66:         d, i = 0, m.start()
67:         for t in re.finditer(r'<(/?)div\b[^>]*>', s[i:]):
68:             d += -1 if t.group(1) else 1
69:             if d == 0:
```

Les deux motifs, rejoués (`python3`, V2 — jamais une sortie lue au terminal) :

```
$ python3 -I scratchpad/cadres.py          # re.finditer sur le fichier de chaque révision
8f59cf9 | STRICT (poser-chaine-routes.py:63-69): 154 | LACHE: 159
39818df | STRICT (poser-chaine-routes.py:63-69): 170 | LACHE: 175
HEAD    | STRICT (poser-chaine-routes.py:63-69): 172 | LACHE: 177
  positions LACHE non-STRICT: 5
    l. 4686 '<div class="cadre-b"></div><svg class="fil" ...'
    l. 4688 '<div class="cadre-b"></div><svg class="fil" ...'
    l. 4690 '<div class="cadre-b"></div><svg class="fil" ...'
    l. 4692 '<div class="cadre-b"></div><svg class="fil" ...'
    l. 4694 '<div class="cadre-b"></div><svg class="fil" ...'
```

Le « 175 » du design est le compte **LÂCHE** à @39818df. Les 5 unités d'écart ne sont pas des
cadres : ce sont **cinq `<div class="cadre-b">`**, un autre élément, que `\bcadre\b` attrape parce
que le `-` est un non-mot. **Le +5 que le design diagnostique comme une dérive est fabriqué par son
propre instrument.**

Le motif STRICT, lui, reproduit **exactement** la convention que le design invoque comme preuve :

```
$ python3 -I scratchpad/cadres3.py
HEAD strict 172 lache 177
=== indices 0..3 strict (⑯ ?) ===
  strict[0] l.697 :: Revue du jour — le registre : trois jetons
  strict[1] l.709 :: Revue du jour — le registre : rien à signaler
  strict[2] l.715 :: Revue du jour — le registre : après vos verdicts
  strict[3] l.727 :: Revue du jour — le registre : avec les lots back
=== cadres ㊴ sous STRICT ===
  strict[136] l.6196 :: Ce qui manque encore …
  strict[150] l.6850 :: ㊴ · les pistes — la fenêtre des acteurs mène à eux …
  strict[151] l.6853 :: ㊴ · les acteurs — le renseignement par ligne, éteint …
  strict[152] l.6862 :: ㊴ · les pistes — « le train de vie de Lt. Marrek » …
  strict[153] l.6865 :: ㊴ · les pistes — le nom n’est PAS servi …
```

⇒ ⑯ = `[0,1,2,3]` **sous le motif strict** (`ecrans-index.json`, la preuve même du design).
⇒ Le « Ce qui manque encore » de ㊴ est l'indice **136**, pas 141. Les quatre ㊴ sont **150-153**,
pas 155-158. Le total est **172**, pas 175. Les cadres neufs seront **172-175**, pas 175-178.

**Conséquence la plus grave** : `ecrans-index.json` dit ㊴ = `[131,132,133,134,135,136,150,151]` —

```
$ python3 -I … Tools/decor-de-scene-2026-10-07/ecrans-index.json
'["㊴", "Le dossier ``", "ForensicScreenController", {"cadres": [131, 132, 133, 134, 135, 136, 150, 151]'
$ sed -n '318,321p' Assets/Scripts/ShellContracts/DecorsDeSceneFilets.cs
318:            /// <summary>㊴ — cadres 131, 132, 133, 134, 135, 136, 150, 151 : 16 recette(s).</summary>
321:                public static readonly int[] Cadres = { 131, 132, 133, 134, 135, 136, 150, 151 };
```

— et sous le motif du dépôt **cette ligne est JUSTE** : 136 et 150, 151 tombent pile. Elle n'est pas
« périmée de 5 » : elle ignore seulement les **2** cadres ajoutés depuis (152, 153, le lot Q5).
Or `DESIGN.md:284` (TD-1182) ordonne au lot de la réécrire :

> le lot **remet à jour les 2 fichiers qu'il touche de toute façon** (`DecorsDeSceneFilets.cs:318,321`
> → `{136…141,155,156,157,158}` + les 4 neufs ; `ForensicScreenPlayModeTests.cs`)

⇒ **Le lot CASSERAIT une constante de production correcte**, dans deux fichiers, en croyant corriger
une dette. TD-1182 (« la numérotation dérive à chaque insertion… 11 fichiers / 28 occurrences ») est
un **fantôme de l'instrument** : il doit être retiré, ou re-mesuré sous le motif strict.

**CLASSE et compte** : tous les numéros de cadre du design sont tirés du même motif — **13
occurrences** (§2.2 l.118-123 : 141, 155, 156, 157, 158, 175 ; l.128-129 : 175-178 ; l.133-136 : 175,
176, 177, 178 ; l.143 et §6/§8 : « cadre 175 ») plus **2 fichiers de production** que TD-1182
prescrit de réécrire. Aucun n'est juste.

---

### B3 — L'ancre d'insertion pointe dans la rangée ㊳ : les 4 cadres neufs RENUMÉROTENT deux écrans existants

`DESIGN.md:125-129` (le correctif du MINOR 7 de la revue 1) :

> **Ancre d'insertion, écrite** (MINOR 7) : un bloc neuf … inséré **après la l. 7049**
> (`<!-- ═══ fin ㉚ … ═══ -->`) et **avant la l. 7051** (le `</div>` final) … ⇒ indices **175-178**,
> **rien n'est renuméroté**.

L'atelier a avancé (`73806af8`, « ㉟ la vente », 12/11 01:54). Ces trois lignes ne sont plus celles-là :

```
$ sed -n '7045,7051p' ~/project/atelier3d-mafia/ecrans-brennar-6.html | cut -c1-90
7045 <style>
7046 /* ═══ ㊳ la brève VISÉE par « Y PRÊTER ATTENTION » (classe NEUVE seule, f2 12/11) …
7047 .jrn6 .brv.visee{border-color:#b08d3e;box-shadow:inset 2px 0 0 #f2c96b}
7048 </style>
7049 <div class="rangee">                                   ← PAS « fin ㉚ »
7050   <!-- ㊳ LE JOURNAL — les trois fraîcheurs · posé par poser-journal-ecarts-38.py -->
7051 <div class="cadre"><div class="etiquette">Le journal — les trois fraîcheurs</div>…
                                                            ← PAS le `</div>` final : c'est strict[170]
$ sed -n '7106,7110p' ~/project/atelier3d-mafia/ecrans-brennar-6.html
7106 </aside>
7107 </div>
7108 <!-- ═══ fin ㉟ LA VENTE — L’ÉCOULEMENT ET LA CLIENTÈLE (2026-11-12) ═══ -->
7109
7110 </div>                                                  ← LE `</div>` final
$ python3 -I … print("total lignes fichier:", s.count('\n')+1)
total lignes fichier: 7111                                  ← le design en annonce 7052
```

Un poseur qui applique l'ancre écrite insère les 4 cadres **entre `<div class="rangee">` et le
premier cadre de ㊳** : ils prennent les indices **170-173**, et poussent ㊳ (170 → 174) et ㉟
(171 → 175). Le design promet l'inverse à la ligne suivante (« rien n'est renuméroté »), et la
Deviation 5 (`:273-274`) fonde justement le choix de l'ancre sur « préserver la numérotation
positionnelle prime sur le regroupement visuel ».

⇒ Un énoncé daté sans mode d'emploi de péremption (socle §4.9) : le design épingle l'atelier
@39818df (`DESIGN.md:7`) mais prescrit des numéros de LIGNE absolus dans un fichier qui bouge toutes
les nuits. L'ancre doit être **textuelle** (le commentaire de fin de la dernière rangée, retrouvé par
motif), jamais un numéro de ligne.

---

## B. MAJOR

### M1 — G2 ne dit pas COMMENT on clique : l'idiome majoritaire du dépôt court-circuite `interactable`

G2 (`DESIGN.md:230`) et la falsifiable §3 (`:176-177`) reposent tous deux sur la branche
« prix `null` ⇒ `.rg` non `interactable` **et** `RequetesEmises` **inchangé** après un clic sur
chacune des 4 lignes ». Le design ne nomme aucun helper.

```
$ grep -rn "onClick.Invoke\|ProductionClickSupport" Assets/Tests/PlayMode | wc -l   → 15 sites onClick.Invoke
$ sed -n '143,146p' Assets/Tests/PlayMode/NavigationPlayModeTests.cs
143:            // round 4 (revue ⊥, BLOQUANT) — `onClick.Invoke()` court-circuite Button.Press()'s
144:            // IsActive()/IsInteractable() gates; ProductionClickSupport.Click goes through the
145:            // EventSystem instead, so it honors both like a real tap does.
146:            ProductionClickSupport.Click(enterBtn); // the REAL click path, not a shortcut
$ sed -n '22,24p' Assets/Tests/PlayMode/MenuPlusParcoursJoueurPlayModeTests.cs
22:    // comme un doigt le ferait — via `ProductionClickSupport`, jamais `onClick.Invoke()`, qui
23:    // court-circuite les deux gardes de `Button.Press()` (`IsActive()`, `IsInteractable()`). Ce
24:    // dépôt a déjà mesuré une garde restée VERTE sur un dock rendu non-interactif exprès.
```

Écrit avec l'idiome majoritaire (`onClick.Invoke()`, 15 sites), G2 est **ROUGE par construction** :
l'écouteur part malgré `interactable = false`. Le coder a alors deux issues, toutes deux fausses —
retirer l'assertion `RequetesEmises` (le défaut que ce dépôt a déjà payé deux fois), ou retirer
`interactable`. Le design doit nommer `ProductionClickSupport.Click` (`Assets/Tests/PlayMode/ProductionClickSupport.cs:79`).

### M2 — Les huit questions : la question (1) n'est pas traitée pour le geste

`DESIGN.md:237-238` : « **(1)** l'événement est « prix servi », « clic », « corps d'achat », « corps
de refus », et chaque garde voit sa classe ». L'événement qui DOIT faire rougir le lot — *le geste
est injoignable* (B1) — n'est dans la classe d'aucune des 7 gardes : ni G2 (compte de requêtes, par
un clic qui bypasse le raycast), ni G3 (`Image`, `CanvasRenderer`, `MaskableGraphic` — pas
`raycastTarget`). Socle §4.14 : « une garde neuve est le texte le moins relu : où mord-elle le
plus ? ». Ici, elle ne mord pas là où le lot peut échouer.

### M3 — Mot 1 : l'EN dit « per player » là où le FR dit « par acteur »

`DESIGN.md:193` : FR « le renseignement coûte {montant} par acteur » · EN « intel costs {montant}
per player ». Le prix est par **acteur** (`internal-affairs.controller.ts:63` sert
`intelCostCents` pour la liste d'acteurs ; `ia.tunables.ts:155-161`
`internal_affairs.intel_purchase_cost_cents`). « per player » dit au joueur anglophone une règle de
prix qui n'existe pas. Le §4 est la liste que f2 ratifie : le mot faux partirait tel quel.
Correctif : `per actor`.

### M4 — Le 402 n'a AUCUN repli : `.pann` peut rester VIDE sur le refus le plus fréquent

`DESIGN.md:112` : « **refus `PAYMENT_REQUIRED`** | `.pann` porte `RefusServi.Phrase(corps)` ».
Le corps de `Phrase` rend `null` dans trois cas, et son contrat le dit :

```
$ sed -n '11,12p;109,114p' Assets/Scripts/I18n/RefusServi.cs
11:    /// ⚠️ `Phrase` rend NULL quand l'enveloppe ne porte pas de clé, ou que le bundle ne la sert pas …
12:    ///   l'appelant garde alors SA phrase d'avant. Jamais le `message` de développeur à la place d'une clé manquante.
109:        public static string Phrase(string corps)
110:        {
111:            string cle = Cle(corps);
112:            if (cle == null || EstGenerique(cle)) return null;
113:            return Libelle.Gabarit(cle, null, VariablesDeRefus.Resoudre(VariablesDeRefus.Lire(corps)));
114:        }
```

`Libelle.Gabarit(cle, **null**, …)` rend `Remplir(null, …)` = **null** tant que le bundle ne sert pas
`error.payment.required`. Le design ne nomme AUCUNE phrase d'écran à garder : `.pann` afficherait
une chaîne vide quand le joueur n'a pas les 800 000 ¢ — le refus le plus courant du lot. Le contrôle
positif de G5 (`:233`, « corps 402 sans `user_facing_i18n_key` ⇒ l'écran garde sa phrase ») nomme une
phrase que le design n'a jamais écrite. ⇒ il faut un `??` et son mot (un 9ᵉ mot, ou un REUSE).

### M5 — Les deux REUSE qui passent par `De` sont donnés par leur CLÉ, jamais par leur LITTÉRAL

`DESIGN.md:101` et `:114` prescrivent deux notes par leur clé servie
(`forensic.bloc.sur_un_acteur_pas_sur_une_piste_on_n_achete_pas_un_dossier` ·
`forensic.bloc.on_n_a_pas_eu_de_reponse_…`). Or `Lib()` = `Libelle.De`, et `De` **dérive la clé du
littéral** (`Libelle.cs:62` `string slug = Slug(litteral);`) : on n'écrit pas une clé, on écrit un
mot. Le design impose par ailleurs « le FR du tableau **à l'octet** » (`:212-214`) pour les 7 mots
neufs — et laisse ces deux-là sans littéral. Un caractère d'écart (tiret cadratin, apostrophe) et la
clé est manquée en silence, comptée dans `NbReplis`, jamais rouge. Les deux littéraux existent et se
recopient :

```
$ grep -n "forensic.bloc.sur_un_acteur…\|forensic.bloc.on_n_a_pas_eu_de_reponse…" \
    ~/project/mafia-cumul-1114/services/game-back/src/i18n/string_table.ts
4713:  'forensic.bloc.sur_un_acteur_pas_sur_une_piste_on_n_achete_pas_un_dossier':
         'sur un acteur, pas sur une piste — on n’achète pas un dossier',
3368:  'forensic.bloc.on_n_a_pas_eu_de_reponse_ce_n_est_pas_tout_va_bien_c_est_on_ne_sait_pas':
         'on n’a pas eu de réponse. Ce n’est pas « tout va bien » : c’est « on ne sait pas ».',
$ sed -n '249p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
249:   Lib("on n'a pas eu de réponse. Ce n'est pas « tout va bien » : c'est « on ne sait pas »."),
```

### M6 — `achatEnVol` doit éteindre TOUS les `.rg`, et rien ne les tient

`DESIGN.md:110` : « `achatEnVol = true` ⇒ **tous** les `.rg` passent `interactable = false` ». Les
`Button` sont créés dans `ConstruireLigneActeur` et §2.2 (`:152`) n'ajoute que trois membres
(`+BandesAchetees`, `+achatEnVol`, `+PhraseDeRefus`) : **aucune collection ne retient les boutons**,
et le design ne prescrit pas de re-rendu. Le design ne dit pas non plus que `achatEnVol` est posé
**avant le premier `yield`** de `Acheter` — la seule chose qui ferme le double-clic (le corps d'une
coroutine court synchroniquement jusqu'au premier `yield`). Deux phrases à écrire.

---

## C. MINOR (9 — consignés, aucun tour de revue)

1. **`ForensicResolvers` est déclaré l.1085, pas 1086.** Le design l'écrit **1086** deux fois
   (`:145`, `:152`), sur la foi du MINOR 5 de la revue 1, lui-même faux :
   `$ grep -n "public static class ForensicResolvers" …  → 1085:    public static class ForensicResolvers`
   (`DossierCalculs` l.865 est juste.)
2. **Cinq bornes de corps dépassent la fin réelle** (le tableau de tête promet « sa ligne de
   corps ») : `Libelle.ParValeur` finit **:103** (design `:91-105`) · `Libelle.Gabarit` finit
   **:130** (design `:117-135`, qui mord dans le docblock de `GabaritExigeant`) · `RefusServi.Code`
   finit **:76** (design `:43-70`) · `PiedDEcran.StylerLeBouton` est **:60-67** (design `:59-66`) ·
   le patron `Libelle.Gabarit` est **:748-749** (design `:747-749` ; `:747` est `return Lib(piste.Titre);`).
   Mesure : `$ awk 'NR>=59 && NR<=180 && /^        \}$/ {print NR}' Assets/Scripts/I18n/Libelle.cs → 81 103 130 147 158 176`.
3. **`purchased_at` est à `0101_ia_intel_purchases.sql:26`, pas `:28`** (design `:63-65` et TD-1180) :
   `$ grep -n purchased_at …/0101_ia_intel_purchases.sql → 26:  "purchased_at"  timestamptz NOT NULL DEFAULT now(),`
   (un seul candidat : `git ls-files | grep 0101_ia_intel_purchases` ne rend qu'un fichier).
4. **`0101…sql:20-37` tronque le 2ᵉ index** : `CREATE INDEX "ia_intel_purchases_target_idx"` est à
   `:38-39`. La borne doit être `:20-39` pour que « 2 index non uniques » soit lisible dans la plage citée.
5. **`forensic.cran.un_dossier_est_ouvert` est appelé à `:1208`, pas `:1205`** (design `:207-208`) ;
   `:1205` est une ligne de **COMMENTAIRE**, et elle nomme une AUTRE clé
   (`forensic.evenement.convocation_recue`). Dernière survivance de la classe « valeur tirée d'un
   commentaire » dans le design — ici sans conséquence de code (c'est une consignation classe C).
6. **« les neuves portent 4 classes (0,4,0) » ne tient que pour une des deux** (`DESIGN.md:140-142`) :
   `.dos6 .ac .rg.vif` = 4 classes ✓ (elle gagne bien sur `.dos6 .ac .rg`, 0,3,0, l.6844-6845 —
   vérifié présent à HEAD) ; `.dos6 .ac .rgr` = **3** classes (0,3,0). Sans conséquence (aucune règle
   concurrente sur `.rgr`), mais « somme = total » ne tient pas.
7. **« vérifiée identique à @8f59cf9 et @39818df »** (`:122`) : sous le motif du dépôt les totaux sont
   154 / 170 / 172 — jamais identiques. Le résultat uniforme venait de l'instrument (socle §4.2).
8. **`DESIGN.md:7` épingle l'atelier @39818df** ; master est à `73806af8` (12/11 01:54, ㉟ la vente,
   +2 cadres) **avant même que le lot commence**. Un design qui prescrit des lignes d'un dépôt tiers
   doit porter sa péremption.
9. **Écran démonté pendant le vol de la coroutine : non traité** — ni §2.1, ni Deviations, ni §9. Le
   `using (var req = …)` d'une coroutine arrêtée par la destruction du MonoBehaviour ne voit pas son
   `finally`. Pré-existant au lot (patron `ForensicClient`), à consigner plutôt qu'à traiter.

---

## D. Les 4 BLOCKING et 7 MAJOR de la revue 1 — FERMÉS, vérifiés dans le CORPS

| finding r1 | ce que j'ai rouvert | verdict |
|---|---|---|
| **B1** `Repli.Etat` | `Repli.cs` entier (26 l.) : `:21 Etat(v) => IsNullOrWhiteSpace(v) ? "—" : EtatInconnu;` · `:15 EtatInconnu => Libelle.De("commun","repli","état inconnu")` | **FERMÉ** — G4 et son contrôle (`:232`) disent « état inconnu », ≠ les 4 mots **et** ≠ `"inconnue"` |
| **B2** bandes par `ParValeur` | `Libelle.cs:91-103` (`slug = Slug(valeurServie)`, `return repli`) · ⛔ `:85-90` · précédent `ChaineDApproScreenController.cs:1561-1564` (4 `case` `ParValeur`) | **FERMÉ** — les 4 clés sont `forensic.renseignement.silent\|watching\|investigating\|revealing` |
| **B3** `.cta6` allumé | `:266` `SetActive(Vue == Pistes)` · `:420` `RectTransform` · `:689-692` (aucun `Button`) | **FERMÉ** — issue (a), le `.cta6` est retiré de la vue acteurs ; G2 asserte `RequetesEmises`, plus une couleur |
| **B4** `{montant}` | `Libelle.De:59-81` (aucun `parametres`) · `Gabarit:117-130` → `Remplir:152-158` → `IcuFormat.Formater` | **FERMÉ** — mot 1 passe par `Gabarit` avec le trou `montant` |
| **M1** slugs | oracle Python de `Libelle.Slug:165-176` rejoué sur les 8 littéraux ET les 3 REUSE : **11/11 OK**, mot 7 compris (`…_redit_notez_le`). U+00A0 présent l.199 ; le seul `0x27` de la ligne est dans la prose (« l'espace »), pas dans le littéral ; U+202F absent — aucun `?` ni `;` dans les 8 mots | **FERMÉ** |
| **M2** détecteur TD-1180 | G7 épingle `GetActeursResponseDto` (`ForensicDtos.cs:45-51`). `GetFields()` ne rend que `actors` + `intelCostCents` : `PrixServiCents` (`:50`) est une **propriété** | **FERMÉ**, et satisfaisable |
| **M3** contrôle de G6 | patron `ChaineDApproScreenPlayModeTests.cs:693` `typeof(SupplyChainRouteDto).GetFields()` + `:694 Assert.IsEmpty(Ecarts(...))` ⇒ un champ de plus rougit | **FERMÉ** |
| **M4** classe TD-1182 | re-mesurée | **FERMÉ comme finding, ROUVERT comme B2** : la dette elle-même est un artefact de motif |
| **M5** refus discriminés | `RefusServi.Code:43-76` (code de 1ᵉʳ niveau, indépendant de l'ordre) · `FamillesGeneriques:25-28` | **FERMÉ** (reste M4 ci-dessus : le repli du 402) |
| **M6** 5 levées | `$ awk 'NR>=185 && NR<=335 && /throw /' ia-intel-purchase.service.ts → 198, 217, 282, 302, 311` | **FERMÉ — EXACT** |
| **M7** spécificité CSS | `.dos6 .ac .rg` l.6844-6845 (0,3,0) vérifié à HEAD ; `.rg.vif` à 4 classes gagne | **FERMÉ** (cf. MINOR 6) |

**Re-mesuré et EXACT (à ne pas re-litiger)** :
`0099_internal_affairs_targets.sql:40-45` = `('silent','watching','investigating','revealing')` ·
`suspicionLevelToBand:100-110` (4 retours) · `IAIntelPurchaseResult:121-134` et `return :326-330` =
`{purchaseId, band, costCents}` · `HttpStatus.PAYMENT_REQUIRED` à `:302-305` ·
`internal-affairs.controller.ts:63,66` (`{actors, intelCostCents}`) et `:76` (le POST) ·
`ia.tunables.ts:155-161` = **800000** · `Argent.cs:23-30` (prend une **chaîne**) et `Montant:33-43`
(U+202F) · `ClientHttp.cs:9-15` (garde 0 littéral d'en-tête) et `Idempotent:37-42` (rend la clé) ·
`ReputationClient.DeclareHouseRule:147-175` (le vrai patron POST : `UnityWebRequest(url,
kHttpVerbPOST)`, `UploadHandlerRaw`, `Json`/`Idempotent`/`Authentifier`/`Delai`) ·
`ForensicClient.cs:23` `RequetesEmises` et `:35` incrémenté **avant** `SendWebRequest` ·
`DesignTokens.cs:253` `hudMoneyGold // #f2c96b` et `:252` `hudHairlineGold // #b08d3e` ·
`PiedDEcran.Couleurs:30-43` · `RectMask2D` à `:555` · détecteur TD-891b `:1011-1012` et sa branche
« prix absent » `:989-1002` · les 3 REUSE EN `string_table.ts:310, 1681, 1682` et FR `:3368, 4712,
4713, 6445`.

⚠️ **Deux candidats pour `error-codes.ts`** (`services/bo-back/` et `services/game-back/`) : j'ai
d'abord mesuré le mauvais et failli écrire un finding faux. Dans le BON
(`services/game-back/src/protocol/error-codes.ts`) les deux ancres du design sont **EXACTES** —
`PAYMENT_REQUIRED` `:98-102` (402, `error.payment.required`) et `RESOURCE_NOT_FOUND` `:112-116`
(404, `error.resource.not_found`), `codeForHttpStatus` `:719-720` et `:731`. Socle §4.4 : identifier
la CIBLE avant de mesurer.

**L4 / TD-1180** : non re-litigé (mandat). **IDOR / authz** : rien à signaler — le lot n'ouvre
aucune route back, et la revue 1 a lu `resolveOwnedTarget` avant le débit.

---

## E. Auto-audit du verdict

J'atteste avoir **ouvert et lu le corps** de chaque chose que j'asserte, jamais un commentaire ni le
texte du design : `Repli.cs` (entier) · `Libelle.cs:50-180` · `RefusServi.cs` (entier, 116 l.) ·
`Argent.cs:20-45` · `ClientHttp.cs:1-45` · `PiedDEcran.cs:28-70` · `DesignTokens.cs:250-256` ·
`DecorsDeSceneFilets.cs:315-332` · `ForensicDtos.cs:40-57` · `ForensicClient.cs:20-45` ·
`ForensicScreenController.cs` (extraits bornés : 40-50, 105-120, 205-215, 250-294, 360-400, 415-425,
505-525, 550-560, 680-700, 705-732, 730-760, 832-845, 860-870, 1080-1095, 1190-1227) ·
`ForensicScreenPlayModeTests.cs:965-1035` · `ProductionClickSupport.cs:55-110` ·
`NavigationPlayModeTests.cs:138-155` · `MenuPlusParcoursJoueurPlayModeTests.cs:15-40` ·
`ChaineDApproScreenPlayModeTests.cs:688-700` · `ChaineDApproScreenController.cs:1560-1567` ·
`ia-intel-purchase.service.ts:100-134, 185-335` · `internal-affairs.controller.ts:60-80` ·
`ia.tunables.ts:153-163` · les deux migrations · `error-codes.ts` (game-back) `:91-118, :715-735` ·
`string_table.ts` (4 blocs) · `poser-chaine-routes.py:55-75` · `ecrans-brennar-6.html` et
`ecrans-index.json` **par `python3`**, jamais par lecture de terminal.

**Les comptes qui DÉCIDENT sont passés par `python3 -I`** (V2), scripts conservés dans
`/tmp/claude-1000/-home-erutheone-project-mafia-clean-city/c3121be3-a80d-4391-8250-09881be1b5f8/scratchpad/`
(`slug.py`, `cadres.py`, `cadres2.py`, `cadres3.py`) : les 11 slugs contre les 11 clés déclarées · le
compte de cadres sous les **deux** motifs à **trois** révisions (154/159, 170/175, 172/177) · la
position des indices 0-3, 136, 150-153 · les 5 positions `cadre-b` · le nombre de lignes du fichier
(7111). Les octets du mot 7 sont lus par `ord()`, pas à l'œil.

**Attestations R4.1 portées par le chunk** : la case statique §6 est une liste **à cocher au moment
du code**, pas une mesure faite — je ne la compte pas comme evidence, sauf les 5 ancres que j'ai
vérifiées moi-même (0099:40-45 ✓, service:121-134 ✓, error-codes:98-102 et :112-116 ✓, Slug ✓).
Je **ne couvre pas** : le rendu réel (aucun Unity lancé), le comportement du bundle i18n chargé, les
px du cadre neuf.

**Aucun test lancé** ; **aucune écriture** hors de ce fichier ; aucun `git switch`.

**Reste à faire pour APPROVED** : B1 (prescrire `targetGraphic` + `raycastTarget` sur le `.rg`, et
une garde qui voit cette classe) · B2 (re-numéroter tout le §2.2 sous le motif strict, et **retirer
la réécriture de `DecorsDeSceneFilets.cs:321`** + re-fonder ou supprimer TD-1182) · B3 (ancre
d'insertion textuelle, pas un numéro de ligne). M1-M6 traités ou reclassés en dette par l'auteur.
Tour suivant : **delta + BLOCKING ouverts seulement**.
