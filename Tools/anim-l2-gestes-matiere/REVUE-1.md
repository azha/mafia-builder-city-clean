# L2 — gestes de matière · REVUE ⊥ n°1

**Verdict : NOT_APPROVED — 2 BLOCKING, 3 MAJOR, 12 MINOR.**
Cible : `Tools/anim-l2-gestes-matiere/DESIGN.md` (245 lignes), worktree
`~/project/mafia-unity-design-anim-l2`, branche `design/anim-l2-gestes-matiere`, HEAD `250fbc82`,
base `0034237b`. Relecteur neuf, n'a pas écrit le design (V3).

**État de l'arbre, mesuré avant de lire** — le design n'a touché aucun `.cs`, donc tout corps lu
ci-dessous EST celui de `0034237b` :

```
$ git diff --stat 0034237b..HEAD
 Tools/anim-l2-gestes-matiere/DESIGN.md | 245 +++++++++++++++++++++++++++++++++
 1 file changed, 245 insertions(+)
$ git status --porcelain      # (vide)
```

Gel gate levé en cours de passe (message de l'orchestrateur) : mesures **statiques ciblées**
seulement — `grep`, `sed`, lecture de corps. Aucun Unity (V9), aucun docker, aucun E2E, aucun
typecheck. Ce qui l'exigerait est marqué « non mesuré ».

---

## BLOCKING

### B1 — Annexe A affirme « aucun CSF sur `Comptoir` » : MESURÉ FAUX. CAT avait raison, et TD-1219 prescrit de propager l'erreur dans la source de vérité.

`DESIGN.md:242` (Annexe A, rang `file.cachet`) :

> | `file.cachet` : `:477-495`, `:499-501`, CSF sur l'ancêtre `Comptoir` `:1132` | `:477-508`,
> `:499-501` tenue ; **aucun CSF sur `Comptoir`** — `BuildApres(comptoirGo.transform)` est `:1162`,
> et le seul `ContentSizeFitter` du fichier est `:499` |

Mesure :

```
$ grep -c "ContentSizeFitter" Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs
6
$ grep -n "ContentSizeFitter" Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs
499:            ContentSizeFitter fit = cachet.AddComponent<ContentSizeFitter>();
500:            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
501:            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
1132:            ContentSizeFitter ajuste = comptoirGo.AddComponent<ContentSizeFitter>();
1133:            ajuste.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
1134:            ajuste.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
$ grep -n "comptoirGo" Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs | head -3
1106:            GameObject comptoirGo = NewUI("Comptoir", racineGo.transform);
1107:            comptoir = (RectTransform)comptoirGo.transform;
1125:            VerticalLayoutGroup pile = comptoirGo.AddComponent<VerticalLayoutGroup>();
```

Il y a **deux** sites `AddComponent<ContentSizeFitter>()`, pas un : `:499` (le Cachet) **et `:1132`
sur `comptoirGo`**, dont `:1106` dit que le nom est littéralement `"Comptoir"`. `BuildApres(comptoirGo.transform)`
(`:1162`) parente `apresBloc` au Comptoir, et `cachet` à `apresBloc` (`:477` `NewUI("Cachet", apresBloc.transform)`)
⇒ `Comptoir` **est** un ancêtre du Cachet. Ce que CAT dit à `catalogue-mouvements.md:576` :

> **Pas d'`Echelle`** : un `ContentSizeFitter` est posé sur le `Cachet` (`:499-501`) et sur son
> ancêtre `Comptoir` (`:1132`), G11

— VRAI, les deux moitiés. Le design accuse CAT d'une dérive qui n'existe pas, et `DESIGN.md:217-220`
(TD-1219) ordonne d'**amender CAT** sur cette base, « par paraphrase, au même commit que le contrôle ».

**Portée et conséquence.** Aucune des 7 entrées retenues n'ouvre d'`Echelle` ni de translation sur
ces cibles : le lot livré ne change pas. Mais la prescription, exécutée, détruit un fait VRAI dans la
source de vérité, et ce fait décide d'un refus d'exécution :

```
$ sed -n '211,212p' Assets/Scripts/ShellContracts/Mouvements/Gardes.cs
            else if (c.P == Propriete.Echelle && cible.GetComponentInParent<ContentSizeFitter>(true) != null)
                return "G11 : une Echelle sur une cible dont la cible ou un ancêtre porte un ContentSizeFitter : " + cible.name;
```

et `dettes-design-mouvement.md:44` (dette 29) : « un canal `Echelle` fait refuser l'entrée **ENTIÈRE**
sous un `ContentSizeFitter` ancêtre (`Gardes.cs:211`) ». Un lot futur conçu sur « aucun CSF sur
Comptoir » écrirait une entrée refusée à l'attachement, en silence pour le compilateur.

**CLASSE et compte.** 1 rang faux sur les **8 rangs** d'Annexe A. J'ai rejoué les 7 autres contre le
corps ; tous tenus (détail au §« ce qui est vérifié vrai »). Le correctif doit porter la classe :
re-mesurer chaque rang, pas seulement celui-ci, et retirer la prescription TD-1219 qui en découle.

---

### B2 — D1 est asserté sans condition et faux pour 3 des 7 entrées : l'activité de l'hôte (ou de son parent) est écrite par le chemin de re-rendu, et GL2-3 ne voit pas l'événement.

`DESIGN.md:18-26` (D1, « la première des quatre décisions qui changeraient l'architecture ») :

> Conséquences, les deux dans le même sens : (i) **aucune piste de L2 ne tient un emplacement après
> son mouvement** — le quota non-`Ambiance` ne fuit pas ; (ii) `Detacher` ne défait rien […]

Le mécanisme réel, lu dans `Regie.cs` :

```
$ sed -n '271,286p' Assets/Scripts/ShellContracts/Mouvements/Regie.cs
            // (4) visibilité : une cible inactive n'est pas évaluée, son emplacement est gardé 30 s d'horloge de RÉGIE
            if (!p.cible.gameObject.activeInHierarchy)
            {
                if (float.IsNaN(p.horsChampDepuis)) p.horsChampDepuis = maintenant;
                else if (maintenant - p.horsChampDepuis > MouvementTunables.HorsChampLibereS)
                {
                    Journaliser("piste libérée, cible inactive plus de " + MouvementTunables.HorsChampLibereS + " s (horloge de la régie) : " + p.entree.Id);
                    LibererPiste(i, true);
                }
                return;
            }
            if (!float.IsNaN(p.horsChampDepuis))
            {
                p.horsChampDepuis = float.NaN;
                p.tRef = t;   // le temps n'a pas coulé pendant l'absence
            }
$ grep -n "HorsChampLibereS" Assets/Scripts/ShellContracts/Mouvements/MouvementTunables.cs
42:        public const float HorsChampLibereS = 30f;
```

Une cible désactivée **pendant la course** ⇒ `return` `:280` : la piste est **PARKÉE**, elle tient son
emplacement non-`Ambiance` (1 des 15 utilisables, `Regie.cs:544-547`), le mouvement est gelé, et elle
n'est libérée qu'au bout de **30 s** d'horloge de régie (`:275-278`), ou reprend là où elle en était
si l'hôte revient (`:282-286`). `EcrireTout` (`:389`) n'écrit rien entre-temps.

**Les trois écrivains d'activité, aucun nommé par le design :**

| entrée | écrivain | ce qu'il éteint |
|---|---|---|
| `decision.distribuee` | `DecisionDetailScreenController.cs:263` `carteRoot.gameObject.SetActive(carte != null);` | **l'hôte lui-même**, et il est DANS `Afficher` (`:253`), donc dans la plage `:253-258` que le §5 donne comme site d'attache |
| `revue.cachet` | `DailyReviewScreenController.cs:395` `tamponRoot.SetActive(tamponDisponible);` | le PARENT de `tamponCachet` (`:1287` `SetParent(tamponRoot.transform, false)`) |
| `file.cachet` | `ExceptionQueueController.cs:517` `apresBloc.SetActive(montre);` | le PARENT du Cachet (`:477` `NewUI("Cachet", apresBloc.transform)`) |

```
$ grep -n "SetActive" Assets/Scripts/Shell/DecisionDetailScreenController.cs | sed -n '1,2p'
263:            carteRoot.gameObject.SetActive(carte != null);
264:            grave.gameObject.SetActive(carte != null);
$ sed -n '390,395p' Assets/Scripts/Shell/DailyReviewScreenController.cs
        private void MajRegistre(int enAttente, bool tamponDisponible, int signalements)
        {
            if (registreCompte != null) registreCompte.text = enAttente.ToString();
            if (tamponRoot != null)
            {
                tamponRoot.SetActive(tamponDisponible);
$ grep -n "apresBloc.SetActive" Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs
508:            apresBloc.SetActive(false);
517:            apresBloc.SetActive(montre);
$ sed -n '514,519p' Assets/Scripts/Operational/Exceptions/ExceptionQueueController.cs
        private void RendreApres()
        {
            bool montre = ApresPresent;
            apresBloc.SetActive(montre);
            if (!montre) return;
            apresCachet.text = ExceptionBandes.Issue(trancheeIssue);
```

**Le design avait la mesure sous les yeux.** CAT `:548`, cité par le design comme source du rang
`revue.cachet`, porte l'avertissement en propre :

> ⚠️ `:395` `tamponRoot.SetActive(tamponDisponible)` peut éteindre tout le tampon au rendu suivant :
> la piste est alors libérée (cible inactive)

Le design ne le reprend pas ; son rang `revue.cachet` ne nomme comme site INTERDIT que
`PeindreLotSigne` `:726`. (CAT se trompe d'ailleurs sur l'effet : « libérée » est faux, c'est
**parkée 30 s** — le design était la bonne occasion de corriger CAT, pas de perdre l'avertissement.)

**La garde ne peut pas rougir sur cette classe.** GL2-3 (`DESIGN.md:113-119`) relève
`PistesVivantes` avant / après / après `DureeTotaleS + un Tick`, dans un scénario où aucun re-rendu
ne survient. Les 3 cas ci-dessus la laissent **VERTE** pendant que la production tient un
emplacement 30 s et montre un geste gelé. Huit questions (§5) : **q1** l'événement qui doit la faire
rougir (désactivation de l'hôte pendant la course) n'est pas dans la classe qu'elle voit ; **q6** le
scénario n'est pas dimensionné pour lui — le §3 dimensionne le roster, les 3 `Face`, les attendants,
mais jamais un re-rendu concurrent. Son contrôle positif (l'entrée jumelle qui finit à 0,72) est bon
et ne couvre pas ce cas.

**Ce qui est propre, par contraste, et qu'il faut écrire pour que la frontière se voie** : les 2
entrées dont l'hôte est **DÉTRUIT** (`file.part`, `ExceptionQueueController.cs:570-571` ;
`main.distribuee`, `ExceptionDetailController.cs:237` `ClearBody()`) sont sans défaut —
`Regie.LibererCiblesNulles` (`:252-259`) libère avec `restituer = false`, au début de chaque `Tick`
(`:234`), avant le court-circuit d'idempotence `:235`. Le design ne nomme pas ce mécanisme non plus.

**Compte de la classe : 3 entrées sur 7 (désactivation) + 2 sur 7 (destruction, bénigne).** Le
correctif doit nommer les 5, pas le seul `:395`.

---

## MAJOR

### M1 — D4 : la portée écrite de « `Echelle` retirée » est le SEUL retour d'appui ; l'étendre à tout L2 est un arbitrage produit, pas une règle reçue. Et l'ancre donnée est une ligne vide.

`DESIGN.md:37-39` : « La règle reçue est appliquée telle quelle. Son périmètre écrit est le retour
d'appui (`dettes-design-mouvement.md:29`, `design-retour-appui-v5.md:33`) ».

```
$ sed -n '29p' Tools/conformite-anim-2026-10-07/dettes-design-mouvement.md | cat -A
$
$ grep -n "Echelle\` du retour d'appui" Tools/conformite-anim-2026-10-07/dettes-design-mouvement.md | cut -c1-120
44:29. **`Echelle` du retour d'appui — DETTE, pas correctif** (arbitrage f2 du 08/10 ; revue ⊥ n°4 du §17, B2). L'
$ sed -n '32,33p' Tools/conformite-anim-2026-10-07/design-retour-appui-v5.md
**Décisions en vigueur, non rouvertes ici** (arbitrages f2) : `Echelle` **retirée** du retour d'appui
(08/10, dette 29) ⇒ **teinte + opacité seules** · **deux `Id`** `retour.appui` / `retour.appui-voile`,
```

`cat -A` ne rend que `$` : la **ligne 29 est VIDE**. Le **numéro d'item** (29) a été écrit à la place
du **numéro de ligne** (**44**). ⚠️ **Retiré après re-mesure** : la seconde ancre,
`design-retour-appui-v5.md:33`, est BONNE — `:33` porte « (08/10, dette 29) ⇒ teinte + opacité
seules », la seconde ligne de la phrase (`:34` est « pas de 3ᵉ · retour d'appui jamais refusé »).
Une seule ancre fausse, donc, pas deux.

**Et le fond.** Le titre de la dette 29 est « `Echelle` **du retour d'appui** », et ses trois raisons
d'inapplicabilité sont, mot pour mot, propres au retour d'appui :

> la condition est **par bouton**, les canaux sont une donnée **statique partagée** par les 67 boutons
> sous un même `Id` ; […] le seul levier qui aurait pu neutraliser un canal `Multiplicatif` (`KAmp`)
> n'est pas atteignable, `AttacherRetourAppui` imposant `Reglage.Defaut` (dette 23)

Aucune des trois ne touche une entrée L2 : elle a son propre `Id`, sa propre `Entree`, et passe par
`Regie.Attacher(e, cible, r)` (`Regie.cs:175`) où le `Reglage` est un argument libre — le design s'en
sert d'ailleurs lui-même pour `main.distribuee` (`Reglage.AvecPhase`, `Modele.cs:203`).

⇒ **Réponse au doute (a) : la portée écrite est le retour d'appui SEUL. Écarter
`semaine.jeton-depense` pour ce motif est FAUX comme argument de canon ; D4 est un arbitrage produit
ouvert, qui appartient à f2, et doit se présenter comme tel** (proposition numérotée + reco), pas
comme « la règle reçue appliquée telle quelle ». Ce n'est pas un BLOCKING parce que le second motif
de TD-1218 est indépendant et vrai (vérifié ci-dessous) : l'entrée reste écartée à bon droit.

À noter pour qui rouvrira : `Gardes.G11` ne nomme que `Propriete.Echelle` (`Gardes.cs:211`) —
`EchelleX`/`EchelleY` ne sont PAS couvertes (`implementation-notes.md:20-21`, déviation 3, « à
trancher avant E3 »). D4 ne dit rien de ces deux-là.

### M2 — GL2-1 (c) : la cible inerte de ⑤ n'est pas dans l'ensemble de confusion.

`DESIGN.md:99-100` : « (c) **cible inerte** : aucune piste de cet `Id` sur l'hôte voisin — ⑤
« Degrade » (`:711`) ». Mais `Degrade` est un enfant du **Tampon** (`:700` `tampon = Bloc("Tampon", pile, …)`,
`:711` `NouvelleImage("Degrade", tampon.transform)`, `ignoreLayout` `:713`), alors que l'hôte de
`decision.distribuee` est `carteRoot` (`:576`), sous « TableDeJeu » (`:567`). Les deux ne sont pas
voisins : ils sont dans deux sous-arbres de `pile`. Une mésattache plausible de `decision.distribuee`
irait sur `table`, sur `BordCarte`/`FiletCarte`/`Papier` (`:600-602`) ou sur `Coin` (`:613`) — aucune
ne fait rougir (c). ⑨ « Verre » (`:469`, frère du Cachet dans `apresBloc`) et ⑩ la `carte` parente
(`:524`) sont, eux, les bons voisins. **1 des 4 cibles inertes est hors sujet** ; (b)
(`ReferenceEquals` à l'hôte nommé) porte seule la garde sur ⑤.

### M3 — §2 nomme comme site d'attache une plage qui contient le site INTERDIT.

Rang `decision.distribuee` : site = « `Afficher(carte, budget)` `:253`, **première** pose d'une carte » ;
site INTERDIT = « **le reste de `Afficher` `:253`** ». Et §5 (`DESIGN.md:153`) donne la surface de
conflit `:253-258`. Les deux désignent la même méthode, et `:253-258` est le prologue
(`Init()` `:255`, `QuitterLApres()` `:256`, `CarteAffichee = carte` `:257`, `EtatSabot` `:258`) —
**avant** `:263` qui active l'hôte et avant toute pose de la carte. Un coder ne peut pas placer
l'attache sans trancher lui-même une question que le design a posée : il faut **une ligne**, située
après `:263`, pas une méthode et son complément.

---

## MINOR (12, comptés)

m1 `PeindreVerdict` est à `:651`, pas `:650` (`:650` est vide).
m2 ⚠️ **RETIRÉ.** J'avais écrit « `RendreApres` est à `:515`, pas `:514` » ; re-mesuré,
`grep -n "private void RendreApres"` rend `ExceptionQueueController.cs:514` — **l'ancre du design est
juste**, mon compte de lignes était décalé. Finding abandonné.
m3 `Commit()` attend le serveur en `:361-362` ; le design cite `:362` seul (la ligne de continuation).
m4 `Couple.Init` est en `:110-151` (capture Alpha `:119-121`, transforms via `LireBase` `:148`) ; le design cite `:110-125`.
m5 `FinRejointLaBase` est en `:417-442` ; `:405-438` mêle le commentaire `:405-411`, l'appel `:412` et une partie du corps.
m6 Le design cite `Gardes.cs:190-192` — le **DOCBLOCK** — pour le prédicat « parent direct seulement ». Le corps est `:203-208`. L'énoncé est vrai contre le corps, mais §5 dit qu'une correspondance portée par un commentaire ne s'asserte pas.
m7 §2 ne nomme pas `CatalogueHud.Progres(Aisance)` (`:248-251`), la forme obligée des clés d'une `Transitionner` (`Regie.cs:188-189` exige UN canal `Absolu`, clés 0 → 1).
m8 §5 : « `:48` : le compte 15 → 22, **une ligne** ». Le message d'assertion de cette même ligne décrit le contenu (« 10 du chrome et du ① + les deux retours d'appui + les trois passages de L1 ») et doit suivre, sinon il mentira sur 22.
m9 `main.distribuee` / `file.part` : ni `ClearBody()` (`ExceptionDetailController.cs:237`) ni `Regie.LibererCiblesNulles` (`:252-259`) ne sont nommés — c'est le mécanisme qui rend la destruction d'hôte propre, et il mérite une ligne à côté de D1.
m10 « `TranslationY` `Additif` **+48 u → 0** » est recopié de CAT `:604` (« = 40,5 px ») sans dire si l'unité du canal est bien l'`anchoredPosition` brute, alors que tous les repos de ⑩ sont `PxD(...)`-échelonnés (`:532`). C'est exactement la classe payée par la revue ⊥ B3 de L1 (`CatalogueHud.cs:185-187` : « les « 27,6 px » du catalogue ne sont pas l'unité du canal »).
m11 G8 : CAT `:604` signale que la dernière `Face` finit à 240 ms ; le design ne le reprend pas. Sans conséquence (`Bloquante = false`, `Gardes.cs:181`), mais la question posée par la source reste sans réponse écrite.
m12 `file.part` : « enfant direct de `fileRoot`, `HorizontalLayoutGroup` » — **non mesuré ici** (CAT `:577` donne `:1149`). Conservateur dans les deux sens (aucune translation n'est demandée).
m13 Taille : 245 lignes / 22 188 octets, au-delà d'« une page » (ruling « design proportionné », 11/11). Le lot touche 6 fichiers et 7 entrées, donc la densité se défend ; §0 et §2 pourraient fondre. MINOR, pas BLOCKING.

---

## Réponses aux deux doutes du mandat

**(a) « Echelle retirée » — où, par qui, pour quelle portée ?** `dettes-design-mouvement.md:44`
(dette **29**, pas la ligne 29), arbitrage **f2 du 08/10**, titre « **`Echelle` du retour d'appui** ».
Portée écrite : **le retour d'appui seul**, et ses trois raisons d'inapplicabilité sont toutes des
mécaniques du retour d'appui (condition par bouton · donnée statique partagée par 67 boutons sous un
`Id` · `AttacherRetourAppui` imposant `Reglage.Defaut`). Repris sans élargissement dans
`design-retour-appui-v5.md:32-33`. **Aucune des trois ne s'applique à une entrée L2.** ⇒ le motif (a)
de TD-1218 est faux ; D4 est **un arbitrage produit ouvert**, à remonter à f2 comme proposition, pas
à présenter comme reçu. L'écartement de `semaine.jeton-depense` **tient quand même**, par son motif
(b), que j'ai vérifié vrai (ci-dessous). Voir M1.

**(b) `revue.cachet` et `tamponRoot.SetActive(tamponDisponible)` — le risque est-il réel, et le lot
le ferme-t-il ?** **Réel, borné, et NON fermé.** Réel : `DailyReviewScreenController.cs:395`, dans
`MajRegistre` (`:390`), appelé par `Render` à `:370` et `:383` — donc à chaque (re)chargement, et
`tamponDisponible = LastLoadedReview.batch_confirm_available` (`:335`) tombe à faux dès que le lot
est signé. Borné : le parent éteint ne **libère pas** la piste — il la **parke** (`Regie.cs:272-281`),
30 s (`HorsChampLibereS`), puis la libère **avec restitution** (`LibererPiste(i, true)` `:278`), donc
le repos (+14°, α 1) est rendu : pas de corruption visuelle, pas de fuite permanente. Ce qui est
perdu : 1 des 15 emplacements non-`Ambiance` pendant jusqu'à 30 s, et le geste gelé à mi-course. Non
fermé : le design ne nomme jamais `:395` — alors que **CAT `:548`, sa propre source, le nomme et
l'avertit** — et GL2-3, la garde qui asserte D1, reste verte sur ce cas. Et ce n'est pas une
instance : la classe compte **3 entrées sur 7** (voir B2).

---

## Ce qui est vérifié VRAI, et qu'il faut garder

**Dépendances — L1 est bien livré dans cette base** (mandat 5). Trois entrées au catalogue
(`CatalogueHud.cs:183-237` : `ShellEntree` `:191`, `BandeauEntree` `:207`, `BasculeCourse` `:230`),
trois attaches de **production** relues :

```
$ sed -n '1551p' Assets/Scripts/Shell/AppShell.cs
            entreeOnglet = RegieMouvement.Attacher(CatalogueHud.ShellEntree, ContentSlot, Reglage.Defaut, FinDeLEntreeDeLOnglet);
$ sed -n '288p' Assets/Scripts/Shell/BandeauEphemere.cs
            entree = RegieMouvement.Attacher(CatalogueHud.BandeauEntree, rt, Reglage.Defaut);
$ sed -n '24p' Assets/Scripts/ShellContracts/Mouvements/CourseDeBascule.cs
            Handle h = RegieMouvement.Transitionner(CatalogueHud.BasculeCourse, curseur, xArr - sens * dx, xArr, _ =>
$ sed -n '48p' Assets/Tests/PlayMode/MouvementsGardesPlayModeTests.cs
            Assert.AreEqual(15, CatalogueHud.Entrees.Count, "10 du chrome et du ① + les deux retours d'appui (E-R2) + les trois passages de L1 (shell.entree, bandeau.entree, bascule.course)");
$ for c in 547d4d9f 99ed9a49 ae48c8dc; do git log -1 --format="%h %s" $c; done
547d4d9f L1 animations : shell.entree, bandeau.entree, bascule.course (design …, ratifié f2 11/11)
99ed9a49 TD-956 : ContentSlot est sourd aux appuis pendant shell.entree (sous Plein), rendu à la fin de la piste …
ae48c8dc TD-956 (revue ⊥ tour 1, B1 + N1/N2/N3/N4) : A4 attend la fin du fondu, quandFini sans Equals …
```

⇒ `DESIGN.md:48-54` CONFIRMÉ. Aucune entrée retenue n'est `SansHote` (`Entree.PrefixeSansHote`,
`Modele.cs:215` — ancre exacte).

**Les comptes de quota G4, re-dérivés ligne à ligne contre `CatalogueHud.cs` — TOUS EXACTS.**
Les 15 entrées de `Entrees` (`:240-245`) : `TousLesEcrans` (`:49`) pour Pouls(2), Tremble, Gyrophare,
FiletVirage, AnneauVirage, AiguilleBalayage, BandeauSortie, RetourAppui, RetourAppuiVoile,
ShellEntree, BandeauEntree = **11 entrées, 12 pistes** (2 + 10×1) ; `EcranDiorama = {"①"}` (`:50`)
pour Neon(2), Fumee, Scintillement ; `BasculeCourse` sur `{"⑲","㉕"}` (`:231`). Donc ① = 12+4 = **16**,
et `Gardes.G4` rougit sur `total > PistesParEcranMax` (`Gardes.cs:115`, `MouvementTunables.cs:28` = 16)
⇒ ① passe à 16 pile. Avec L2 : ⑤ 12+1 = **13** · ⑨ 12+2 = **14** · ⑯ 12+3 = **15** · ⑩ 12+3 = **15**.
`DESIGN.md:134-144` CONFIRMÉ, y compris l'avertissement « ① est déjà à 16 ». `PistesMelangeMax = 10`
(`:26`) et L2 = 0 `Melange` : exact.

**D1 pour les trois `Transitionner` — le raisonnement tient contre le corps, et contre un docblock
qui dit l'inverse en général.** `Regie.cs:183` promet « La piste TIENT `vers` à la fin […] jusqu'à
`Detacher` » ; `FinRejointLaBase` `:435-437` compare `v` à `couples[p.couple[ci]].baseF`, et la base
est capturée à l'attachement (`RegieInterne.cs:119-121` pour l'Alpha, `:148` pour les transforms) —
donc APRÈS la pose du propriétaire. Les trois valeurs d'arrivée sont la base : `:658`
`b.Bulle.alpha = 0.72f` ; `:667` `localRotation = Euler(0,0,12f)` ; `:610`
`a.AddComponent<CanvasGroup>().alpha = 0.28f`. ⇒ libérées. Et la restitution ne défait rien **parce
que le `CanvasGroup` PRÉEXISTE** : `RegieInterne.cs:348` `cg.alpha = cgPose ? 1f : baseF` — `cgPose`
n'est vrai que si la régie l'a posé (`:120`), ce qui n'est pas le cas pour la Bulle (`:443`) ni pour
le Parti (`:610`). C'est le point qui pouvait tuer le lot ; il est juste.

**Les deux corrections à CAT du §2 sont VRAIES.** (1) `b.Bulle.alpha = 0.72f` est à `:658`,
`if (verdict.token_returned)` à `:662` ⇒ la bulle s'atténue hors condition. (2) `:576`
`Attendant(trancheeCarte, "Parti", premier: false, parti: true, buste)` ⇒ `:610` (`if (parti)`)
court-circuite `:611` (`else if (!premier)`) : le cas 0,78 ne se produit pas, `de = 1,00` toujours.

**TD-1189 (`decision.cachet` écartée) — motifs (a) et (c) VRAIS.** (a) `:707`
`tf.sprite = RoundedRectMask`, `:709` `tf.color = Color.white`, `:710`
`tampon.AddComponent<Mask>().showMaskGraphic = false` ⇒ `Retour.MasqueInvisible` (`Retour.cs:155` :
`g.TryGetComponent(out Mask m) && m.enabled && !m.showMaskGraphic`) est VRAI, et `RendSurface`
(`:113`, filtre `:115`) l'écarte : un `Melange` y serait admis (`Couple.Realisable`,
`RegieInterne.cs:101-102`, ne demande qu'un `Graphic`) et jamais rendu. CAT `:500` décrit encore un
`RoundedRectOutline` rouge : prémisse morte, correction juste. (c) `Commit()` `:353` → `:361-362`
attend le serveur → `PoserLApres` `:382` → `AfficherApresGeste` `:395` → `Afficher(carte, null)`
`:400` → `tampon.SetActive(false)` `:402`. Toutes les ancres exactes.

**TD-1218 (`semaine.jeton-depense` écartée) — motif (b) VRAI et INDÉPENDANT de D4.**

```
$ sed -n '204,209p' Assets/Scripts/CoreLoops/Compression/CompressionScreenController.cs
        private void Rendre()
        {
            for (int i = lignes.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(lignes.GetChild(i).gameObject);
            for (int i = jetons.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(jetons.GetChild(i).gameObject);
$ sed -n '249,254p' Assets/Scripts/CoreLoops/Compression/CompressionScreenController.cs
        private void Jeton(bool libre)
        {
            GameObject j = new GameObject(libre ? "Libre" : "Depense", typeof(RectTransform));
            j.transform.SetParent(jetons, false);
            j.AddComponent<Image>().sprite = ProceduralUI.RadialDisc(
                (int)Px(13f), libre ? Or : Eteint, Hex("#7a5a14"));
```

`Decider` `:340-344`, câblé `:337` : exact. Il n'y a pas de jeton qui se retourne, il y a un jeton
remplacé, couleur cuite dans le sprite `:254`. **L'écartement tient sur ce seul motif**, D4 ou pas —
c'est ce qui empêche M1 d'être un BLOCKING. Le détecteur proposé (« le jeton dépensé est le MÊME
`RectTransform` qu'avant le geste ») est la bonne garde structurelle.

**Les 6 appelants de `Render()` de ⑩, comptés par le design, sont EXACTEMENT les 6 du dépôt.**

```
$ grep -n "Render()" Assets/Scripts/Operational/Exceptions/ExceptionDetailController.cs
125:            Render();
128:        private void Start() { EnsureInitialized(); Render(); }
162:            if (!Destroyed && initialized) Render();
198:                Render();
231:        private void Render()          ← la définition
400:            talonBouton.onClick.AddListener(() => { talonDeplie = !talonDeplie; Render(); });
482:            Render();
701:        // Render();`, aucun Token/IsAuthenticated dans ce fichier) — il reçoit ses données déjà   ← commentaire
```

`DESIGN.md:229-230` liste `:125, :128, :162, :198, :400, :482` — la mesure, pas l'argument.

**G11, les deux sens, confirmés contre le CORPS (`Gardes.cs:196-213`, et non son docblock).**
Translation **refusée** sur `carteRoot` : parent direct « TableDeJeu » (`:567-568`,
`HorizontalLayoutGroup`), `LayoutElement` `:607-611` **sans** `ignoreLayout` (`:610`
`flexibleWidth = 0f`) ⇒ `Gardes.cs:204-208`. Translation **admise** sur « Face » : parent direct
`carte` (`:524`) qui porte un `LayoutElement` (`:525`) et **aucun** `LayoutGroup` — le groupe est sur
`main` (`:367`), le grand-parent, que le prédicat `:203-204` ne regarde pas. Les deux lectures sont
justes, et c'est la différence qui autorise la translation de ⑩ et l'interdit à ⑤.

**Ancres de production re-mesurées, toutes exactes** (échantillon des plus porteuses) :
`DailyReviewScreenController.cs` — `tamponCachet` champ `:83`, `BilletVue.Bulle` `:94`,
`BilletVue.Jeton` `:95`, Bulle `:440` + `CanvasGroup` `:443`, Jeton `:568`, `AppliquerVerdict`
`:644-649` appelé `:236`/`:244`, `:658`, `:662`, `:667`, `AppliquerLotSigne` `:719-724` appelé `:256`,
`PeindreLotSigne` `:726`, `tamponCachet.SetActive(true)` `:735`, `BuildCachet` `:1284-1311`,
`ignoreLayout` `:1288`, `localRotation` +14° `:1293`, CSF `:1304-1306`, rejeux `:382` et `:404`.
`DecisionDetailScreenController.cs` — `carteRoot` `:141`, `InclinaisonCarteDeg = 2f` `:146`,
`Afficher` `:253`, `:257`, `:258`, table `:567-568`, carte `:575-576`, rotation `:584`,
`LayoutElement` `:607-611`, tampon `:706-710`, Degrade `:711-712`, `BoutonLire` `:725-726`.
`ExceptionQueueController.cs` — `:177-178`, `ApresPresent` `:425`, `garderTranchee = true` `:437-438`,
`PoserApresPourTest` `:447-452`, `BuildApres` `:462` appelé `:1162`, Verre `:469`, Cachet `:477`,
`ignoreLayout` `:478`, +8° `:482`, CSF `:499-501`, `RendreFile` `:568`, destruction `:570-571`,
« Parti » `:576`, `Attendant` `:596-598`, alpha 0,28 `:610-611`.
`ExceptionDetailController.cs` — `Render` `:231`, `RendreMain(c)` appelé `:288`, défini `:341`,
`main`+groupe `:366-367`, `rotationCss` `:382`/`:384`/`:386`, dépli `:400`, `carte` `:524`,
`LayoutElement` `:525`, « Face » `:528`, `anchoredPosition` `:532`, `Euler(0,0,-rotationCss)` `:533`,
`Mask` invisible `:539`. Noyau — `Regie.Attacher` `:175`, `Transitionner` `:184` + exigence
`:188-189`, `Inspecter` `:141-147`, `ValeurEcrite` `:152-165` (dont `occupant >= 0` `:158`),
`PistesVivantes` `:70`, `RefusMelange` `:73`, `Horloge` `:64`, réserve d'appui `:544-547`,
`Aisance.cs:16` + `:21-25`, `MouvementTunables` `:26`/`:28`/`:83-100`, `Modele.cs:154-155`/`:203`/`:215`/`:248-253`,
`Gardes.cs:39`/`:54-56`/`:98-119`, `Gardes.Toutes` `:294`, `ContexteRendu.Defaut` `:27`,
`CourseDeBascule.cs:8-10` + corps `:18-30`.

**Le compte des écrivains du mémo de ⑨ est juste et honnête** : 2 écrivains, dont la couture de test
`PoserApresPourTest` (`:447-452`) nommée comme telle. Une couture est ce qu'il faut pour que GL2-1
puisse exercer « après le geste » ; le design ne la fait pas passer pour une atteignabilité.

**Les trous documentés se gardent.** §8 « Non mesuré (gel gate) » est exactement la bonne forme :
il nomme ce qui manque (`tsc`/Roslyn et son contrôle positif, PlayMode, captures, GPU, `Refus` à
l'exécution, fréquence réelle de `Render()`) et dit « aucun chiffre de ce document ne vient d'une
exécution ». À garder tel quel, avec son commentaire de péremption.

---

## Les 7 entrées retenues : peuvent-elles se rendre ? (mandat 1 et 2)

| entrée | hôte existe | site du GESTE ≠ site du RE-RENDU | libérée sans fuite | contrôleur ne la détruit pas | verdict |
|---|---|---|---|---|---|
| `decision.distribuee` | oui `:575-576` | site = plage, pas ligne (M3) | oui (D1) | **non : `:263` l'éteint** (B2) | à corriger |
| `revue.jeton-rendu/jeton` | oui `:568` | oui, `:644-649` vs `:382` | oui, base = 12° (`:667`) | oui | **rendable** |
| `revue.jeton-rendu/bulle` | oui `:440`/`:443` | oui, `:644-649` vs `:382` | oui, base = 0,72 (`:658`), `cgPose` faux | oui | **rendable** |
| `revue.cachet` | oui `:1286-1311` | oui, `:719-724` vs `:726`/`:404` | oui | **non : `:395` éteint le parent** (B2) | à corriger |
| `file.cachet` | oui `:477`, persiste | oui, mémo 2 écrivains comptés | oui | **non : `:517` éteint le parent** (B2) | à corriger |
| `file.part` | né à chaque rendu `:576` | oui, mémo | oui, base = 0,28 (`:610`) | détruit, mais propre (`:252-259`) | **rendable** |
| `main.distribuee` | oui, 3 × `:528` | oui, mémo sur `card_id` vs 6 `Render()` | oui, 3 canaux à l'identité | détruit par `ClearBody()` `:237`, propre | **rendable** (unité de « +48 u » : m10) |

**Les 2 écartées** : `decision.cachet` écartée à BON DROIT (motifs (a) et (c) mesurés vrais, chacun
suffisant) ; `semaine.jeton-depense` écartée à BON DROIT, mais par son seul motif (b) — le motif (a)
est faux (M1). Aucune entrée écartée à tort. Aucune entrée retenue impossible à rendre.

---

## Auto-audit du verdict

J'ai lu le corps de chaque fichier que j'asserte : `Regie.cs`, `RegieInterne.cs`,
`MouvementTunables.cs`, `CatalogueHud.cs`, `Gardes.cs`, `Modele.cs`, `Aisance.cs`,
`CourseDeBascule.cs`, `Retour.cs`, les 5 contrôleurs d'écran, `MouvementsGardesPlayModeTests.cs`,
`AppShell.cs:1551`, `BandeauEphemere.cs:288`, et les rangs cités de `catalogue-mouvements.md`,
`dettes-design-mouvement.md`, `design-retour-appui-v5.md`, `implementation-notes.md`. Les comptes
que j'avance (6 CSF, 2 sites `AddComponent`, 11 entrées `Tous` = 12 pistes, 6 appelants de `Render`,
15 entrées au catalogue) viennent chacun d'un `grep`/`sed` collé ci-dessus, jamais d'une lecture au
fil du terminal. Je n'ai lancé ni Unity, ni docker, ni E2E, ni typecheck (V9, consigne du mandat) :
tout ce qui l'exigerait est au §« non mesuré » du design et le reste. Je n'ai pas modifié le design.

**Deux de mes propres énoncés ont été réfutés par re-mesure, et je les lâche** : m2 (`RendreApres`
est bien à `:514`, mon compte de lignes était décalé) et la moitié « v5 » de M1
(`design-retour-appui-v5.md:33` est une ancre juste). Corrigés avant commit ; `apresBloc.SetActive`
est à `:517` et non `:518`, mesuré par `grep`, pas compté à la main. Les deux BLOCKING, eux, reposent
sur des `grep` collés et non sur un comptage de lignes.

**NOT_APPROVED — 2 BLOCKING, 3 MAJOR, 12 MINOR.** Les deux BLOCKING sont bornés et se corrigent dans
le document : B1 = re-mesurer les 8 rangs d'Annexe A et retirer la prescription TD-1219 qui en
découle ; B2 = nommer les 5 écrivains d'activité/destruction des hôtes, qualifier D1 (i), et
dimensionner GL2-3 avec une désactivation d'hôte pendant la course. Le reste de la passe — D1 pour
les `Transitionner`, les comptes G4, les deux corrections à CAT, les deux écartements, G11 dans les
deux sens — tient contre le corps, et c'est l'essentiel du lot.
