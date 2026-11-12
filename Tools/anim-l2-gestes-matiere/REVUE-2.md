# L2 — gestes de matière · REVUE ⊥ n°2 (v2)

**Cible** worktree `~/project/mafia-unity-design-anim-l2`, branche `design/anim-l2-gestes-matiere`,
HEAD `c14f1735`, base `0034237b`. Delta relu : `git diff 3080b755..c14f1735` = **1 fichier**,
`Tools/anim-l2-gestes-matiere/DESIGN.md`, +221 / −176. Aucun `.cs` touché (vérifié : le diff ne porte
que ce chemin).

```
$ cd /home/erutheone/project/mafia-unity-design-anim-l2 && git rev-parse HEAD && git diff --stat 3080b755..HEAD
c14f173599e5e323396846a8219418fba429518d
 Tools/anim-l2-gestes-matiere/DESIGN.md | 397 ++++++++++++++++++---------------
 1 file changed, 221 insertions(+), 176 deletions(-)
```

## VERDICT : **NOT_APPROVED** — 2 BLOCKING, 2 MAJOR, 8 MINOR

Les **2 BLOCKING de la r1 sont FERMÉS** (B1 et B2, preuves ci-dessous), les 3 MAJOR aussi, et 13 des
13 ancres m1-m13 se rejouent juste. Les deux BLOCKING de ce tour sont **neufs** : deux nombres
présentés comme mesurés que le corps contredit. Chacun est une ligne de design.

---

## 1. La prémisse contestée par l'auteur — TRANCHÉE EN SA FAVEUR

L'auteur conteste le compte « 3 parkées + 2 détruites » de ma r1 (B2) en mesurant que les billets de
⑯ sont **détruits** à `:314-315`. **Il a raison, et mon compte de la r1 était faux.**

```
$ grep -n 'billets.Clear()\|rowsRoot.GetChild\|SetParent(rowsRoot\|GameObject("Bulle"\|jeton.transform.SetParent\|col.transform.SetParent' Assets/Scripts/Shell/DailyReviewScreenController.cs
314:            for (int i = rowsRoot.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(rowsRoot.GetChild(i).gameObject);
315:            billets.Clear();
413:            billet.transform.SetParent(rowsRoot, false);
440:            GameObject bulle = new GameObject("Bulle", typeof(RectTransform));
441:            bulle.transform.SetParent(billet.transform, false);
551:            col.transform.SetParent(billet.transform, false);
569:            jeton.transform.SetParent(col.transform, false);
```

`Bulle` (441 → billet) et `Jeton` (569 → col → 551 → billet) sont **descendants d'un `billet`**, et
chaque `billet` est enfant de `rowsRoot` (`:413`), que `Render` détruit en entier à `:314`. Les deux
hôtes de `revue.jeton-rendu` sont donc **détruits**, pas désactivés. Répartition exacte de la classe,
sur les **7** entrées retenues :

| hôte au re-rendu | entrées | mécanisme |
|---|--:|---|
| **désactivé** (parkable) | **3** | `decision.distribuee` `:263` · `revue.cachet` `:395` · `file.cachet` `:517` |
| **détruit** (bénin) | **4** | `revue.jeton-rendu/jeton` + `/bulle` `:314-315` · `file.part` `:570-571` · `main.distribuee` `:237` `ClearBody()` |

3 + 4 = 7 ✓. La table D1 du design (`DESIGN.md:38-47`) est **juste**, et son intitulé « 3 parkées + 4
détruites » est le bon compte. **Je lâche le finding.** (La forme de mon erreur : j'avais classé la
ligne `revue.jeton-rendu` par son *écrivain d'activité* — il n'y en a pas — sans ouvrir le corps de
`Render` pour voir qui détruit `rowsRoot`. Hit vu ≠ hit classé, §4.5.)

---

## 2. Les deux BLOCKING de la r1 — fermés contre le CODE

### B1 (« aucun CSF sur Comptoir ») — **FERMÉ**, et la prescription est retirée

```
$ grep -n "ContentSizeFitter\|NewUI(\"Comptoir\"\|BuildApres(comptoirGo" Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs
499:            ContentSizeFitter fit = cachet.AddComponent<ContentSizeFitter>();
500:            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
501:            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
1106:            GameObject comptoirGo = NewUI("Comptoir", racineGo.transform);
1132:            ContentSizeFitter ajuste = comptoirGo.AddComponent<ContentSizeFitter>();
1162:            BuildApres(comptoirGo.transform);
$ sed -n '576p' Tools/conformite-anim-2026-10-07/catalogue-mouvements.md   # CAT, extrait
… **Pas d'`Echelle`** : un `ContentSizeFitter` est posé sur le `Cachet` (`:499-501`) et sur son ancêtre `Comptoir` (`:1132`), G11 …
```

Le design v2 dit maintenant les deux moitiés vraies en **trois** endroits — `:13` (table B1), `:129-131`
(§2bis ⇒), `:287` (Annexe A) — et **retire** la prescription d'amender CAT : `:264-265` « ⚠️ **Rien à
amender sur le CSF du « Comptoir »** : CAT `:576` est vrai (B1) ». Le fait vrai de la source de vérité
est sauvé. Le contrôle positif de GL2-4 (`:162-164`) mord désormais par **les deux** chemins, cible
`:499` **et** ancêtre `:1132`, contre `Gardes.cs:211` recopié :

```
$ sed -n '211,212p' Assets/Scripts/ShellContracts/Mouvements/Gardes.cs
            else if (c.P == Propriete.Echelle && cible.GetComponentInParent<ContentSizeFitter>(true) != null)
                return "G11 : une Echelle sur une cible dont la cible ou un ancêtre porte un ContentSizeFitter : " + cible.name;
```

### B2 (D1 asserté sans condition, parking invisible à la garde) — **FERMÉ**

Les trois écrivains d'activité sont nommés (`:42-44`), le parking est décrit avec son mécanisme exact,
et **GL2-5 est neuve, écrivable, et son contrôle positif rougit**. Vérifications :

**(a) `DetacherSous` existe, signature recopiée du corps.**

```
$ sed -n '210,218p' Assets/Scripts/ShellContracts/Mouvements/Regie.cs
        public void DetacherSous(Transform racine)
        {
            if (racine == null) return;
            for (int i = 0; i < pistes.Length; i++)
            {
                Piste p = pistes[i];
                if (p.vivante && p.cible != null && p.cible.IsChildOf(racine)) LibererPiste(i, true);
            }
        }
$ sed -n '117,120p' Assets/Scripts/ShellContracts/Mouvements/RegieMouvement.cs
        public static void DetacherSous(Transform racine)
        {
            if (Courante != null) Courante.DetacherSous(racine);
        }
```

`void DetacherSous(Transform)`, `LibererPiste(i, true)` = restitue puis libère ✓, `IsChildOf` couvre
la racine elle-même ✓ (Unity : vrai si `this == parent`). Les trois correctifs du design **compilent
tels quels** — et l'auteur a distingué les types : `carteRoot` est un `RectTransform`
(`DecisionDetailScreenController.cs:141`, donc un `Transform`), `tamponRoot` et `apresBloc` sont des
`GameObject` (`DailyReviewScreenController.cs:78`), d'où le `.transform` écrit sur ces deux-là
seulement. Précédent de production relu : `DistrictInteriorScreenController.cs:1849`.

**(b) Détacher au re-rendu ne peut PAS tuer la piste que le geste vient d'attacher.** Mesuré site par
site — c'est la question centrale du mandat :

| entrée | détache si | attache | les deux peuvent-ils courir dans le même appel ? |
|---|---|---|---|
| `decision.distribuee` | `carte == null`, avant `:263` | dernière ligne d'`Afficher`, après `:286` | **NON** — `:268` `if (carte == null) return;` : la branche d'attache est **inatteignable** quand la branche de détachement s'active |
| `file.cachet` | `!montre`, avant `:517` | dans `RendreApres`, sous le mémo | **NON** — `:518` `if (!montre) return;`, même exclusion |
| `revue.cachet` | `!tamponDisponible`, avant `:395` (dans `MajRegistre`) | `AppliquerLotSigne` `:724`, **autre méthode** | OUI en théorie, mais seulement quand `tamponRoot` s'éteint : rien ne peut alors être montré, et libérer vaut mieux que parker 30 s |

```
$ sed -n '263,268p' Assets/Scripts/Shell/DecisionDetailScreenController.cs
            carteRoot.gameObject.SetActive(carte != null);
            grave.gameObject.SetActive(carte != null);
            if (carte == null) sabotTexte.text = PhraseDuSabot();   # la phase servie peut avoir changé depuis le montage
            sabotTexte.gameObject.SetActive(carte == null);
            tampon.SetActive(carte != null);
            if (carte == null) return;
$ sed -n '514,519p' Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs
        private void RendreApres()
        {
            bool montre = ApresPresent;
            apresBloc.SetActive(montre);
            if (!montre) return;
            apresCachet.text = ExceptionBandes.Issue(trancheeIssue);
```

Le cas ⑯ : `RequestBatchConfirm` (`:251-257`) ne recharge pas la revue — aucun `Render` n'est déclenché
par la réponse qui porte le geste. ⇒ **aucun BLOCKING de détachement.**

**(c) Le mécanisme de parking est écrivable tel quel.** `Regie.cs:272-281` : `return` `:280` sans
évaluer, `horsChampDepuis` posé `:274`, libération avec restitution `:278` après
`MouvementTunables.HorsChampLibereS` (mesuré `:42` = `30f`), reprise `:282-286`. `LibererCiblesNulles`
`:252-259` appelé en `Tick` `:234`, **avant** le court-circuit `:235` ✓ (le témoin négatif des 4 hôtes
détruits tient).

**(d) GL2-5 est pilotable par des coutures PUBLIQUES, les trois.**

```
$ grep -n "public void Afficher\|public void AppliquerRevue\|public IEnumerator LoadQueue\|public ExceptionsClient ClientPourTest\|public IHorloge Horloge\|public void Tick\|public int PistesVivantes" <4 fichiers>
DecisionDetailScreenController.cs:253:        public void Afficher(HlCardDto carte, StructuralBudgetDto budget)
DailyReviewScreenController.cs:214:        public void AppliquerRevue(FlagReviewResponseDto revue)
ExceptionQueueController.cs:166:        public IEnumerator LoadQueue()
ExceptionQueueController.cs:919:        public ExceptionsClient ClientPourTest { get { … } }
Regie.cs:64:        public IHorloge Horloge { get; set; } = HorlogeReelle.Instance;
Regie.cs:70:        public int PistesVivantes => nAmbiance + nAutres;
Regie.cs:232:        public void Tick(float t)
```

⑤ : `Afficher(null, null)` ⇒ `:263`. ⑯ : `AppliquerRevue(revue{batch_confirm_available:false})` ⇒
`:335` ⇒ `:395` (la suite le fait déjà : `RetourGpLotBPlayModeTests.cs:284`). ⑨ : `LoadQueue()` avec
`ClientPourTest.SubstitutFilePourTest` (motif déjà employé,
`ExceptionsNonRecouvrementPlayModeTests.cs:78`) ⇒ `:177-178` efface `trancheeCarte` ⇒ `ApresPresent`
faux ⇒ `:517`. **Écrivable.**

**(e) Le contrôle positif de GL2-5 DOIT rougir — oui.** Sans `DetacherSous` : la cible devient
inactive, `EvaluerPiste` prend la branche `:272`, pose `horsChampDepuis` et `return` `:280` ⇒ la piste
reste `vivante` ⇒ `PistesVivantes` **ne revient pas** ⇒ l'assertion « revient aussitôt » **échoue**.
Et le **second temps** (horloge +30 s ⇒ elle revient) est exactement ce qui distingue « parkée » de
« non libérée » : l'auteur l'écrit (`:171-174`), et c'est la réponse à §5 q1/q4. **Bonne garde.**

---

## 3. BLOCKING du tour

### ⊥B1 — GL2-2 épingle `PxD(48f)` là où la régie écrit **base + PxD(48)** : la garde est ROUGE sur du code juste, et ne se satisfait qu'en cassant la géométrie du lot

`DESIGN.md:113` (m10) : « **Épinglé par GL2-2** : la valeur écrite doit valoir `PxD(48f)`, pas 48 »,
repris `:150` (« porte aussi l'unité de ⑩ (m10 : `PxD(48f)`, pas 48) »).

Or `ValeurEcrite` rend `q.ecrit`, et `ecrit` est la valeur **composée**, base comprise :

```
$ sed -n '238,241p;258,263p' Assets/Scripts/ShellContracts/Mouvements/RegieInterne.cs
        public bool Appliquer()
        {
            float b = hasAbs ? absVal : baseF;
            float v = (b + add) * mul;
                case Propriete.TranslationY:
                {
                    if (ecritValide && Mathf.Abs(v - ecrit) <= MouvementTunables.EpsTranslationPx) return false;
                    Vector2 ap = rt.anchoredPosition; ap.y = v; rt.anchoredPosition = ap;
                    ecrit = v; ecritValide = true;
                    return true;
                }
$ sed -n '160p' Assets/Scripts/ShellContracts/Mouvements/Regie.cs
                    valeur = q.ecrit;
```

Le canal de ⑩ est `TranslationY` **`Additif`** ⇒ `hasAbs` faux ⇒ `v = baseF + add`. Et la base des
**3** `Face` n'est **pas** 0 :

```
$ grep -n "translateYCss: \|CssCarteLeve   =\|anchoredPosition = new Vector2(0f, -PxD(translateYCss))" Assets/Scripts/Operational/Exceptions/ExceptionDetailController.cs
316:        private const float CssCarteLeve   = 8f;     // .carte:nth-child(2){translateY(-8px)}
382:                                         glyphe: "♠", rotationCss: -5f, translateYCss: 6f);
384:                                         glyphe: "♦", rotationCss: 0f, translateYCss: -CssCarteLeve);
386:                                         glyphe: "♣", rotationCss: 5f, translateYCss: 6f);
532:            frt.anchoredPosition = new Vector2(0f, -PxD(translateYCss));
```

⇒ bases ♠ `−PxD(6)`, ♦ `+PxD(8)`, ♣ `−PxD(6)`. La valeur **écrite** à l'image 0 vaut donc `PxD(42)`,
`PxD(56)`, `PxD(42)` — **jamais `PxD(48)`**, sur **3 instances / 3**. Une garde qui exige `PxD(48f)`
n'est satisfaisable qu'en portant l'amplitude du canal à 54 / 40 unités de maquette, c'est-à-dire en
cassant l'éventail que l'entrée dessine (§5 ⇒ « une garde qu'on ne peut satisfaire qu'en cassant ce
qu'elle protège se REMPLACE »). C'est aussi §5 **q8** : deux comptes comparés qui ne sont pas sur la
même clé (un **delta** contre une **absolue**).

**CLASSE et compte sur toute la population** : les canaux `Additif` dont la base du propriétaire est
non nulle, donc dont `ValeurEcrite` ≠ l'amplitude du canal — **5 canaux sur 4 entrées** :
`decision.distribuee` `Rotation` (base **+2°**, `DecisionDetailScreenController.cs:146`/`:584`) ·
`revue.cachet` `Rotation` (base **+14°**, `:1293` `rt.localRotation = Quaternion.Euler(0f, 0f, 14f);`) ·
`file.cachet` `Rotation` (base **+8°**, `ExceptionQueueController.cs:482`) · `main.distribuee`
`TranslationY` (bases ci-dessus) **et** `Rotation` (bases **+5 / 0 / −5**, `:533`). Le design n'écrit le
nombre faux que pour ⑩, mais le correctif doit porter la **forme** pour les cinq : l'épingle se prend
sur `base + amplitude × courbe(t)`, la base étant celle que `LireBase`
(`RegieInterne.cs:154-164`) capture à l'attachement. *(Le mécanisme, lui, est JUSTE : `KDepl` n'est
appliqué qu'aux translations — `Regie.cs:345-346`, `Canal.EstTranslation` `Modele.cs:84` — et
`EchelleMaquette.Px` est strictement linéaire (`:112 return valeurCss * (LargeurCanvas(racine) /
largeurMaquetteCss);`), donc `48 × PxD(1f) == PxD(48f)` exactement. Seule l'omission de la base est
fausse.)*

### ⊥B2 — §2bis.2 « `de = 1,00` **toujours** » : la prémisse « la carte tranchée tenait la première place » est MESURÉE FAUSSE ; CAT `:577` avait raison

`DESIGN.md:123-125` (§2bis, titré « Deux corrections à CAT, **mesurées** ») : « `de = 1,00` **toujours**
[…] et la carte tranchée tenait la **première** place (`:574-576`) — un `premier` non parti ne reçoit
aucun `CanvasGroup` », d'où le canal de `:104` : « `Transitionner` `Alpha` `Absolu`, **de 1,00 → vers
0,28** ».

Les deux premiers tiers sont vrais (`:576` passe `parti: true` ⇒ `:610` court-circuite `:611` ✓ ; un
`premier` non parti ne reçoit aucun `CanvasGroup` ✓). **Le troisième est faux** : `:574-575` est un
commentaire sur la place où le `Parti` est **redessiné après**, pas sur le rang qu'occupait la carte
**avant** le geste. Le rang d'avant vient de la boucle `:578-579`, et **deux** écrivains de l'après
existent, dont un qui n'est pas borné au premier :

```
$ grep -n "premier: i == 0\|alpha = 0.78f\|alpha = 0.28f\|ApresPuisRecharger\|MontrerApres\|ExceptionCardDto c = Cards\[0\]\|OpenDetail(carteDeCetAttendant)" Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs
249:                MontrerApres(carte, issue);
435:        private IEnumerator ApresPuisRecharger(ExceptionCardDto c, string issue)
442:        private void MontrerApres(ExceptionCardDto c, string issue) =>
443:            StartCoroutine(ApresPuisRecharger(c, issue));
579:                Attendant(Cards[i], $"Attendant{i}", premier: i == 0, parti: false, buste);
608:                ba.onClick.AddListener(() => OpenDetail(carteDeCetAttendant));
610:            if (parti) a.AddComponent<CanvasGroup>().alpha = 0.28f;         // `.attendant.parti{opacity:.28}`
611:            else if (!premier) a.AddComponent<CanvasGroup>().alpha = 0.78f;   // `.attendant{opacity:.78}`
895:            ExceptionCardDto c = Cards[0];
910:                yield return ApresPuisRecharger(c, DerniereIssue);
```

**2 écrivains de `trancheeCarte`, comptés** : `:910` (`ResoudreLaSuggestion`, qui résout `Cards[0]` ⇒
le premier ⇒ alpha **1,00** ✓) et `:249` (`detail.SurResolution`, posé pour **la carte de n'importe
quel attendant** : `:608` `OpenDetail(carteDeCetAttendant)` pour i ∈ {0,1,2}). Le docblock de
`ApresPuisRecharger` le dit en propre : « L'après d'une résolution, **d'où qu'elle vienne (le tampon
de ⑨, la main de ⑩)** » (`:433`). Pour i ∈ {1,2}, `premier: false` ⇒ `:611` pose **0,78**.

⇒ `de = 1,00` est faux dans **2 des 3** rangs d'attendant : la piste ferait **monter** le parti de 0,78
à 1,00 avant de le fondre à 0,28 — un sursaut de matière, classe A/B. CAT `:577` (« 1,00 s'il était le
`premier`, **0,78** sinon (`:611`) […] Le contrôleur connaît l'attendant tranché, donc son rang
d'avant ») est **juste**, et le design l'écarte au nom d'un commentaire. C'est la forme même du B1 de
la r1 (§5 ⇒ « une correspondance portée par un commentaire ne s'asserte pas ») et de
`reference_commentaire_declenche_la_garde`. **Compte de la classe** : 1 entrée, 1 valeur, 2 des 3
chemins joueur ; **et** la seconde « correction à CAT » du §2bis (`:120-122`, la bulle hors du `if`)
est, elle, **vérifiée vraie** — `:658` est bien avant `:662` :

```
$ grep -n "b.Bulle.alpha = 0.72f\|if (verdict.token_returned)\|Euler(0f, 0f, 12f)" Assets/Scripts/Shell/DailyReviewScreenController.cs
658:            b.Bulle.alpha = 0.72f;
662:            if (verdict.token_returned)
667:                b.Jeton.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 12f);
```

---

## 4. MAJOR (2)

**M1 — §2 prescrit `Reglage.AvecPhase` que m10 interdit, trois lignes plus bas.** `:105` : « **3**
attachements à `Reglage.AvecPhase` (0 / 0,045 / 0,090 s, `Modele.cs:203`) » ; `:112` : « Le site passe
donc `new Reglage(phaseS, 1f, 1f, PxD(1f), 0f, 0f)` — **jamais** `Reglage.AvecPhase`, qui force
`KDepl = 1` ». La cellule du tableau est ce qu'un coder recopie. Les deux formes sont recopiées juste
du corps (`$ sed -n '196,203p' Modele.cs` ⇒ `public Reglage(float phaseS, float kAmp, float kDuree,
float kDepl, float dx, float chute)` `:196` ; `AvecPhase` `:203` = `new Reglage(phaseS,1f,1f,1f,0f,0f)`),
mais le design dit deux choses opposées de la même ligne de code. Trancher **dans la cellule**.

**M2 — les 3 « Face » sont des locales de `Carte` ; le §5 ne liste pas le changement qui les expose.**
`$ sed -n '528p' ExceptionDetailController.cs` ⇒ `GameObject face = NewUI("Face", carte.transform);` —
`face` ne sort pas de `Carte(...)` (`:521-533`, `void`), et rien ne le mémorise. L'attache « après
`:386` », avec un `Reglage` **par instance**, exige soit que `Carte` rende son `Face`, soit une
collecte ordonnée. Le §5 (`:208`) ne nomme que « `:341`, `:382-386` » : la surface de conflit annoncée
au fusionneur est incomplète, et l'ordre des trois phases (0 / 0,045 / 0,090) n'a pas de porteur écrit.

## 5. MINOR (8)

m1 `:42` — l'attache de ⑤ n'est sûre que par `:268` `if (carte == null) return;`, que le design ne cite
jamais (il cite `:263`). L'énoncé « l'hôte y est actif (`:263`) » est vrai **par** `:268`.
m2 `:162` — « `RefusMelange` (`:73`) » : relatif à `Gardes.cs` par le contexte, où `:73` est l'accolade
de `G3` ; le membre est `Regie.cs:73`. Et c'est un compteur d'**exécution** dans une garde dite « statiques
du catalogue », que le §8 (`:272`) déclare non mesuré. La propriété statique assertable est « aucune
entrée L2 ne déclare un canal `Melange` ».
m3 `:102` — `revue.cachet` « construit `:1284-1311` » : le `GameObject` naît à `:1286` (CAT dit
`:1286-1311`) ; `:1284-1285` sont docblock/blanc.
m4 `:175` — témoin négatif de GL2-5 : `Object.Destroy` est **différé en fin d'image**, donc
`LibererCiblesNulles` ne voit `cible == null` qu'au `Tick` d'une image suivante. Le scénario doit porter
son `yield return null`.
m5 `:100` — l'attache de `revue.jeton-rendu/jeton` est dans `AppliquerVerdict` (`:644-649`) mais l'hôte
est `b.Jeton` : il faut le `billets.TryGetValue(flagId, out BilletVue b)` (idiome `:742`), et savoir que
`PeindreVerdict` a pu sortir à `:653` sans billet. Non dit.
m6 `:18` — « G11 **corps** `:201-212` » : le corps est `:197-214` (prédicats `:198-213`). Le §2 (`:99`)
cite `:203-208`, juste.
m7 `:228` — `MouvementDefini.PoseALaFin` cité `:154-155` : la `const` est `:155`, `:154` est le docblock
(la classe de m6 de la r1).
m8 taille — **290 lignes / 28 022 octets** (`$ wc -l -c DESIGN.md` ⇒ `290 28022`), contre 245 / 22 188
au v1 : la surcharge signalée par m13 de la r1 a **augmenté** de 5 834 octets. MINOR par mandat.

## 6. Ce qui est vérifié VRAI et qu'il faut garder (rejoué contre le corps)

- **Les 7 entrées passent G11.** Mesuré pour chacune. ⑤ : aucune translation, et c'est obligé —
  `carteRoot` est enfant direct de « TableDeJeu » (`:567` `Bloc("TableDeJeu", pile, horizontal: true…)`,
  `:568` `HorizontalLayoutGroup th`), `LayoutElement` `:607-611` **sans** `ignoreLayout` ⇒ `Gardes.cs:203-208`
  refuserait. `file.part` : idem sous `fileRoot` (`:1148`) + `HorizontalLayoutGroup` (`:1149`) — **m12 de la
  r1 est maintenant mesuré**. ⑩ : la `TranslationY` passe parce que le parent du `Face` est `carte`, qui
  porte un `LayoutElement` (`:525`) et **aucun** `LayoutGroup`, et parce qu'aucun `ContentSizeFitter`
  n'existe dans tout `ExceptionDetailController.cs` (`grep -c` ⇒ 0). C'est la bonne cible.
- **§4, quota G4 : les comptes sont EXACTS.** Mesuré sur le catalogue :
  `Entrees` = **15** membres (`python3` sur `:240-245`), 11 d'entre eux `TousLesEcrans` pesant **12**
  pistes (Pouls 2 + 10 × 1 : `Pouls:52 p2`, `Tremble:69`, `Gyrophare:86`, `FiletVirage:104`,
  `AnneauVirage:108`, `AiguilleBalayage:112`, `BandeauSortie:121`, `RetourAppui:157`,
  `RetourAppuiVoile:167`, `ShellEntree:191`, `BandeauEntree:207`), les 3 `Boucle` sur
  `EcranDiorama = { "①" }` (`:50`) pesant 2+1+1. ⇒ ① = **16**, et ⑤ 13 · ⑨ 14 · ⑯ 15 · ⑩ 15 avec L2 ✓,
  plafond `PistesParEcranMax = 16` (`MouvementTunables.cs:28`) recopié ✓. `G4` corps **exactement**
  `Gardes.cs:98-119` ✓. 15 + 7 = **22** ✓ et `MouvementsGardesPlayModeTests.cs:48` porte bien
  `Assert.AreEqual(15, …)` **avec** le message qui énumère le contenu ⇒ m8 de la r1 correctement spécifié ✓.
- **Sémantique `Transitionner` / `Absolu` : juste.** `Regie.cs:188-189` exige UN canal `Absolu` ✓ ;
  `ValeurCanal` `:341` `if (p.transitionner) return p.de + (p.vers - p.de) * v;` ⇒ sort **avant** `KAmp`/`KDepl`,
  et `Composer` `:376` pose `absVal` ⇒ la valeur `Absolu` est écrite **telle quelle** (base ignorée).
  Les trois `Transitionner` (jeton 0→12, bulle 1→0,72, part 1→0,28) sont donc des valeurs d'arrivée
  pures — et `FinRejointLaBase` `:417-442` (`:435-437` pour un `Absolu`) les libère toutes, D1 (i) tient.
- **D1 (ii) tient** : `RegieInterne.cs:348` `cg.alpha = cgPose ? 1f : baseF;` ✓ (bulle `:443` et parti
  `:610` ont un `CanvasGroup` **préexistant** ⇒ `baseF`, pas 1).
- **m11 / G8 : juste.** `Regie.cs:536-537` ne teste que `e.Bloquante` ✓. Places réservées : `:539-547` ✓.
- **D4 : dit sans contradiction, et sa portée est recopiée de la source.** `dettes-design-mouvement.md:44`
  = dette **29**, titre « **`Echelle` du retour d'appui** — DETTE, pas correctif », et ses trois raisons
  sont littéralement celles que le design cite (condition **par bouton** · canaux statiques partagés par
  **67** boutons sous un même `Id` · `AttacherRetourAppui` imposant `Reglage.Defaut`) ;
  `design-retour-appui-v5.md:32-33` reprend « `Echelle` **retirée** du retour d'appui (08/10, dette 29) ⇒
  teinte + opacité seules » **sans élargissement** ; `implementation-notes.md:20-21` dit bien
  qu'`EchelleX`/`EchelleY` ne sont pas nommées par le prédicat, « à trancher avant E3 ». Le design ne
  rouvre rien : il constate que la règle ne porte pas sur L2, que l'étendre serait un arbitrage f2, et que
  **c'est sans objet** (aucune des 7 n'a besoin d'`Echelle`). M1 de la r1 **FERMÉ**, et TD-1218 perd son
  motif (a) en le disant (`:256`).
- **TD-1189 et TD-1218 : leurs motifs sont mesurés.** ⑤ : `:707` `RoundedRectMask`, `:709`
  `color = Color.white`, `:710` `Mask.showMaskGraphic = false`, « Degrade » `:711` ✓ ; `Couple.Realisable`
  (`RegieInterne.cs:97-102`) n'exige qu'un `Graphic` ⇒ un `Melange` serait **admis et jamais rendu** ✓.
  ⑭ : `:208-209` détruisent les enfants de `jetons`, `Jeton(bool libre)` `:249-254` crée un
  `GameObject` neuf « Libre »/« Depense » couleur **cuite dans le sprite** `:254`, `Decider` `:340-344`
  câblé `:337` ✓. Les deux écartements tiennent, chacun avec son détecteur.
- **Fichiers chauds : la propriété est vraie.** Rien de ce que le design demande n'exige d'écrire dans
  `Regie.cs`, `Retour.cs` ou `AppShell.cs` : `DetacherSous`, `Attacher` `:175`, `Transitionner` `:184`,
  `Admettre` `:131`, `Horloge` `:64`, `Tick` `:232`, `Inspecter` `:141-147`, `ValeurEcrite` `:152-165`,
  `PistesVivantes` `:70` et `Gardes.G11` sont **tous publics** ; `Progres` est privé mais les 7 entrées
  naissent dans `CatalogueHud` ; `Reglage(…)` `:196` est public. `:237` est bien la dernière ligne de
  `BasculeCourse` et `:240-245` bien la liste ⇒ le §5 dit vrai au fusionneur (sauf M2).
- **Ancres de ⑯ et de ⑨ : toutes tenues**, rejouées une à une — `:78`, `:83`, `:94`, `:95`, `:236`, `:244`,
  `:256`, `:314-315`, `:335`, `:370`, `:382`, `:383`, `:390`, `:395`, `:404`, `:440`, `:443`, `:644-649`,
  `:651`, `:658`, `:662`, `:667`, `:719-724`, `:726`, `:735`, `:1286-1288`, `:1293`, `:1304-1306` ·
  `:177-178`, `:425`, `:435-438`, `:447-452`, `:462`, `:469`, `:477-478`, `:482`, `:499-501`, `:508`,
  `:514-519`, `:568`, `:570-571`, `:576-579`, `:596-598`, `:610-611`, `:1106`, `:1132`, `:1148-1149`,
  `:1162`. Ancres de ⑩ : `:231`, `:237`, `:288`, `:330`, `:341`, `:382-386`, `:521-533`, `:539`, `:785`, et
  les **6** appelants de `Render()` comptés juste (`:125`, `:128`, `:162`, `:198`, `:400`, `:482` — `:701`
  est un commentaire, correctement exclu). `Aisance.cs:16` + membres `:21-25` ✓, `Progres` `:248-251` ✓,
  `Epsilon` `:83-100` ✓, `Concerne` `:248-253` ✓, `PrefixeSansHote` `:215` ✓, `CauseMinCar` `:39` + test
  `:54-56` ✓. **Aucune autre dérive d'ancre trouvée.**

## 7. Auto-audit du verdict

Ce que j'ai **réellement** ouvert, ligne à ligne : `Regie.cs` (`:55-294`, `:320-454`, `:530-550`),
`RegieInterne.cs` (`:95-120`, `:150-182`, `:232-274`, `:341-366`), `RegieMouvement.cs:105-122`,
`Modele.cs` (`:13-50`, `:84`, `:145-256`), `Gardes.cs` (`:27`, `:35-58`, `:70-76`, `:96-121`,
`:186-214`, `:288-300`), `CatalogueHud.cs` (`:47-52`, `:104-147`, `:180-300`), `MouvementTunables.cs`
(`:24-44`, `:80-101`), `Aisance.cs:14-26`, `EchelleMaquette.cs:101-121`,
`DecisionDetailScreenController.cs` (`:130-150`, `:245-294`, `:395-405`, `:560-615`, `:705-712`),
`DailyReviewScreenController.cs` (`:92-96`, `:228-262`, `:305-345`, `:360-410`, `:440-444`,
`:644-680`, `:715-740`, `:1286-1311`), `ExceptionQueueController.cs` (`:166-182`, `:236-275`,
`:362-370`, `:430-458`, `:466-510`, `:566-615`, `:888-920`, `:1146-1150`),
`ExceptionDetailController.cs` (`:316-345`, `:366-404`, `:515-545`), `catalogue-mouvements.md`
(`:547-548`, `:576-577`, `:604`), `dettes-design-mouvement.md:44`, `design-retour-appui-v5.md:32-33`,
`implementation-notes.md:20-21`, et la suite PlayMode pour les coutures.
Les comptes qui DÉCIDENT (15 entrées, 12 pistes, ① = 16, 6 appelants de `Render`, 2 écrivains de
`trancheeCarte`, 3 bases de `Face`, 290/28 022) sont sortis de `grep -n`, `python3` ou `wc`, jamais
d'une lecture de terminal. **Non mesuré** (et hors gel) : `tsc`/Roslyn, toute suite PlayMode, Unity,
docker, E2E — donc rien de ce rapport n'affirme qu'un test passe, seulement ce que le corps dit.
Je confirme avoir **lâché** mon finding de r1 sur le compte 3+2, contre la mesure de l'auteur, et
n'avoir gardé aucun finding que le corps n'ait confirmé.

**NOT_APPROVED** — 2 BLOCKING (⊥B1 valeur épinglée de GL2-2, ⊥B2 `de = 1,00` de `file.part`), 2 MAJOR,
8 MINOR. Les deux BLOCKING sont chacun **une ligne** à corriger, mesure fournie ; aucun ne touche
l'architecture du lot, qui tient.
