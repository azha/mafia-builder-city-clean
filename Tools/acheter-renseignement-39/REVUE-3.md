# ㊴ Acheter du renseignement — REVUE ⊥ 3 · **NOT_APPROVED**

Cible : `Tools/acheter-renseignement-39/DESIGN.md` @ **46bb29d8** (branche `design/acheter-renseignement-39`,
worktree `~/project/mafia-unity-design-renseignement`, base `a28cf6c1`).
Relecteur ⊥ n°3 : contexte neuf, ni auteur du design, ni relecteur 1 (`49302706`), ni relecteur 2 (`a7e3d827`).
Arbres de mesure : CLIENT = ce worktree (`git diff --name-only a28cf6c1..46bb29d8` ⇒ **3 fichiers, tous sous
`Tools/acheter-renseignement-39/`** : aucun fichier de code n'a bougé, les ancres client valent donc aussi
pour @436dd414) · BACK `~/project/mafia-cumul-1114` @**44a645a2** · ATELIER `~/project/atelier3d-mafia`
@**454f4b6** (HEAD re-mesuré ce jour : **identique** à celui du design, aucune dérive depuis la v3).
Aucun test lancé (statiques seulement). Aucune écriture hors ce fichier.

**Verdict : NOT_APPROVED — 2 BLOCKING, 5 MAJOR, 4 MINOR.**
Les **3 BLOCKING et les 6 MAJOR de la revue 2 sont FERMÉS**, vérifiés dans le corps (§D). Les deux BLOCKING
neufs sont **tous les deux dans le §5 (les gardes)** et sont la **même classe** : *une garde prescrite contre
un harnais qui n'est pas le sien*. Le reste du design (back, mots, cadres, DTO, refus, V18) tient à la lettre :
**41 ancres `fichier:ligne` ouvertes une à une, 41 justes** (§E).

---

## A. BLOCKING

### B1 — G8 porte une précondition que son harnais ne peut pas satisfaire : la garde qui FERME B1 de la revue 2 est rouge (ou floue) par construction

Le design (l. 304) :

> Assertion **dédiée** en amont : `ProductionClickSupport.HasActiveInputModule(EventSystem.current, …)`,
> sans laquelle `RaycastAll` laisserait le test vert — patron `CharpenteMontageLocatairesPlayModeTests.F0_2c_…:992`

**Le patron cité tire son EventSystem de la PRODUCTION ; le harnais de G8 n'en a aucun.**

```
CharpenteMontageLocatairesPlayModeTests.cs:994   yield return ChargerLaSceneDeDemarrageDuBuild();
                                        :995   AppShell shell = SondeShellDansLaScene(sceneDeDemarrage);
                                        :1007  Assert.IsNotNull(EventSystem.current,
                                        :1008      "aucun EventSystem.current — AppShell.EnsureEventSystem() doit avoir tourné.");
```
contre le harnais que le design prescrit (§5 l. 286, « par `MonterEcran()` + `RendrePourTest(...)` ») :
```
ForensicScreenPlayModeTests.cs:55-60
    private ForensicScreenController MonterEcran()
    {
        hostGo = new GameObject("ForensicScreen", typeof(RectTransform));
        var ecran = hostGo.AddComponent<ForensicScreenController>();
        return ecran;
    }
```
Mesures qui ferment la question, sans rien lancer :

1. **Le contrôleur ㊴ ne crée aucun EventSystem.**
   `grep -n "GraphicRaycaster\|EventSystem" Assets/Scripts/Operational/Forensic/ForensicScreenController.cs`
   ⇒ **0 hit** sur `EventSystem` (seuls `:555 RectMask2D` et `:818 new GameObject` sortent). Les 12 écrans qui,
   eux, en posent un passent par un `EnsureEventSystem()` privé (`ChaineDApproScreenController.cs:184-189`,
   `AppShell.cs:2796`, …) — **㊴ n'en a pas**.
2. **Le seul fil d'EventSystem du fichier de tests ㊴ pose le module LEGACY** :
   `ForensicScreenPlayModeTests.cs:465`
   `GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(StandaloneInputModule)) : null;`
   alors que `ProjectSettings/ProjectSettings.asset:957` ⇒ **`activeInputHandler: 1`** (Input System package
   **seul**), que `grep -rn "UnityEngine.Input\b\|Input\.mousePosition\|Input\.GetKey\|Input\.touch" Assets/Scripts`
   rend **0 hit**, et que **les 13 sites qui posent un module dans ce dépôt posent `InputSystemUIInputModule`**
   (`grep -rn "InputSystemUIInputModule\|StandaloneInputModule" Assets/Scripts Assets/Tests` : 12 en production,
   2 dans les contrôles négatifs de `HasActiveInputModule`, **1 seul `StandaloneInputModule`, celui-ci**).
   ⇒ `HasActiveInputModule` exige `es.currentInputModule != null && module.isActiveAndEnabled`
   (`ProductionClickSupport.cs:132-141`) : un module legacy sous `activeInputHandler: 1` ne peut pas être élu.
3. **Le dépôt a DÉJÀ mesuré que l'élection d'un EventSystem synthétique est flaky** —
   `CharpenteMontageLocatairesPlayModeTests.cs:1171-1180` :
   « `m_CurrentInputModule` n'est écrit que par `TickModules()`, dans `Update()`, qui commence par
   `if (current != this) return;` — dans un domaine PlayMode qui peut déjà porter un EventSystem résiduel d'un
   test voisin, RIEN ne garantit que CE synthétique devienne "current", donc un `[UnityTest]` qui yield une
   frame serait FLAKY, dépendant de l'ordre d'exécution. »

**Conséquence** : écrite telle que prescrite, G8 est **rouge** (aucun `EventSystem.current` sous `MonterEcran`),
ou **verte par accident** (EventSystem résiduel d'un test voisin, donc dépendante de l'ordre) — jamais la garde
que le design annonce. C'est **la** garde qui ferme B1 de la revue 2 : sans elle, la v3 ne ferme rien.

**CLASSE et COMPTE** — toute garde neuve du §5 qui a besoin d'un `EventSystem.current` :
`ProductionClickSupport.Click` l'exige par `Assert.IsNotNull` (`ProductionClickSupport.cs:83-86`).
⇒ **4 sites prescrits** : **G2** (l. 302), **G5** (l. 306), **G8** (l. 304) et la **falsifiable §3** (l. 233-239).
**0 des 4 ne nomme qui crée l'EventSystem.** Le design ne cite jamais le fil déjà écrit dans son propre fichier
cible (`:465`), ni `Toucher` (`:504-511`), ni `AUnGestionnaireDeClic` (`:513-518`) — le harnais de raycast
**existe déjà à 3 lignes de là**.

**Ce que le design doit écrire** (une ligne, pas un tour) : le fil de G2/G5/G8 est
`new GameObject("fil_es", typeof(EventSystem), typeof(InputSystemUIInputModule))` (**jamais** `StandaloneInputModule`,
`activeInputHandler: 1`), détruit en `finally` comme `:465/:501` ; et si l'élection par frame n'est pas tenable,
poser `m_CurrentInputModule` par réflexion comme le contrôle négatif 4/4 (`CharpenteMontage…:1186-1192`).

### B2 — Le §5 G0 inventorie UNE assertion à retirer ; il y en a DEUX, dans le même test — la seconde contredit frontalement la falsifiable §3

Le design (l. 295-297) : « **G0 — le détecteur TD-891b est REMPLACÉ, pas supprimé** : `:1011-1012` ne peut être
satisfait qu'en cassant ce qu'il protège. […] Sa branche « prix absent » (`:989-1002`) est **conservée**. »

Le corps du test dit autre chose :
```
ForensicScreenPlayModeTests.cs:1013   ecran.Basculer();                       // → vue ACTEURS, prix servi
                              :1015   Assert.IsEmpty(NotesDuPiedVisibles(), …);                 ← reste VRAIE
                              :1016   Assert.AreEqual(0, PiedsVisibles(), "prix servi : le pied des ACTEURS
                                        n'est pas dessiné (il ne portait que la note : une bande vide serait un écart B)");
```
et la falsifiable du design (l. 231-232) : « Vue ACTEURS, roster de 4 […] : **le pied est dessiné**, sa note
contient **exactement** le retour de `Argent.DepuisCentimes("800000","fr")` **appelé** » — plus le cadre `+0`
(l. 192) : « pied en vue acteurs = **note du prix seule** ».
`PiedsVisibles()` compte les `Transform` **actifs** nommés `Pied` (`:973`). Le lot rend ce pied actif ⇒ **`:1016`
devient ROUGE**. Le design ne le nomme nulle part : `grep -n "1016\|PiedsVisibles" DESIGN.md` ⇒ **0 hit**.

**CLASSE et COMPTE** — assertions de `ScreenB7TD891b_…` (`:983-1018`) que le nouveau comportement falsifie,
vérifiées **une à une** :

| ligne | assertion | sous le lot |
|---|---|---|
| `:993,:994,:998,:999` | branche « prix absent » | **VRAIES** (conservées, le design le dit) |
| `:1008` | `IsEmpty(NotesDuPiedVisibles())` vue pistes | **VRAIE** (le mot 1 ne contient pas « le prix n'est pas servi ») |
| `:1009` | `1 == PiedsVisibles()` vue **pistes** | **VRAIE** (le pied des pistes reste, §2.1) |
| `:1010` | `BoutonAcheter` montré en pistes | **VRAIE** (`.cta6` inchangé, §2.1) |
| **`:1011-1012`** | aucun montant affiché | **FAUSSE** — nommée par le design |
| `:1015` | `IsEmpty(NotesDuPiedVisibles())` vue acteurs | **VRAIE** |
| **`:1016`** | `0 == PiedsVisibles()` vue **acteurs** | **FAUSSE** — **jamais nommée** |
| `:1017` | `RequetesEmises` inchangé après rendu+bascule | **VRAIE** (aucune requête au rendu) |

⇒ **2 assertions à traiter, 1 inventoriée.** La prémisse « le détecteur se résume à `:1011-1012` » **porte** le §5
G0 du lot, et elle est fausse. Écrit tel quel, le lot livre une suite **rouge** sans instruction — ou pousse à
supprimer `:1016` en silence, exactement ce que le socle §5 interdit (une garde qu'on ne peut satisfaire qu'en
cassant ce qu'elle protège **se REMPLACE par la propriété du nouveau dispositif**, avec son commentaire de
péremption, V17). La propriété de remplacement existe et se dit en une ligne : *en vue acteurs, le pied est
dessiné **si et seulement si** un prix est servi, et sa note porte alors le montant* — c'est G1.

---

## B. MAJOR

### M1 — Le design nomme les ÉTATS du geste, jamais le geste de RENDU qui les installe : écrit à la lettre, le premier 402 tue les trois lignes pour la session

§2.1 (l. 158) : « **pendant** : `achatEnVol = true` […] puis **toute** `BoutonsDeLigne` passe
`interactable = false` **et** `fond.raycastTarget = false` ». Puis (l. 160) « **402** : […] la ligne **reste**
cliquable » et (l. 159) « **après (200)** : la ligne porte `.rgr` **à la place** du `.rg` ».
**Aucune ligne du design ne dit qui RE-allume** les boutons éteints pendant le vol, ni qui reconstruit la ligne
pour y mettre le `.rgr` : `allume` n'est calculé qu'**à la construction** (l. 144), et `RendreActeurs` ne
reconstruit que sur un rendu complet (`ForensicScreenController.cs:310-319`). Écrit littéralement, après le
premier refus **402** (le plus fréquent — la boucle d'argent, M3 de §1.4) **les 3 `.rg` restent morts pour la
session** : régression de parcours joueur.
**Détecté** par G5 (« les 3 `.rg` **restent** allumés ») ⇒ MAJOR, pas BLOCKING. Le design doit nommer **la**
méthode (`MajBoutonsDeLigne()` / un re-rendu) et **les 4 branches terminales** qui l'appellent (200, 402, 404,
autre) — 4 sites, pas le seul 402.

### M2 — `RendrePied` : la ligne même que le lot doit inverser n'est pas récrite

§2.3 ne dit que « `RendrePied` (§4) » ; §4 ne parle que des mots. Or la condition en place est
`ForensicScreenController.cs:265` :
`pied.gameObject.SetActive(Vue != VueDossier.Vide && !(Vue == VueDossier.Acteurs && !noteVraie));` avec
`:262 bool noteVraie = !PrixDuRenseignementCents.HasValue;` ⇒ **aujourd'hui le pied des acteurs est éteint
EXACTEMENT quand le prix est servi**, le cas que le lot veut montrer. S'y ajoutent `:267 note6.SetActive(noteVraie)`
et `:268` (texte vide si `!noteVraie`) : **3 lignes** à inverser, 0 nommée. (C'est la cause mécanique de B2.)

### M3 — `{montant}` : sur `note6`, l'accolade veut déjà dire « emphase », et le design ne nomme pas la composition

Mot 1 est un `Gabarit` à trou `{montant}` (l. 254). Mais les **deux seuls** écrivains existants de `note6`
(`:269`, `:270`) passent par `Riche`, et `Riche` est `ForensicScreenController.cs:714-716` :
```
private static string Riche(string litteral) =>
    ReposerLesEmphases(Lib(litteral), litteral)
        .Replace("{", $"<b><color=#{ColorUtility.ToHtmlStringRGB(DesignTokens.Current.hudMoneyGold)}>").Replace("}", "</color></b>");
```
Deux compositions plausibles, toutes deux fausses, aucune écartée par le design :
`Riche("le renseignement coûte {montant} par acteur")` ⇒ le **mot « montant »** en or, jamais le montant
(G1 l'attrape) ; `Riche(Gabarit(cle, repli, {montant}))` ⇒ la note est juste **mais** `Riche` rappelle
`Lib(litteral)` sur la chaîne **déjà remplie** et dérive une **clé parasite**
`forensic.bloc.le_renseignement_coute_8_000_par_acteur` jamais servie, avec son repli compté — **invisible à G1**.
Le design cite pourtant le bon précédent ailleurs (`:748-749`, `Gabarit` **nu**, sans `Riche`) : il suffit de dire
que la note du prix s'écrit comme `:748-749` et que l'emphase or est **perdue** (classe C) ou reposée après coup.

### M4 — `HasActiveInputModule` transplantée hors de son harnais ne mesure plus qu'elle-même

Dans F0_2c, l'EventSystem vient de la **production** (`AppShell.EnsureEventSystem`, `:1019-1021`) : l'assertion
mesure une propriété du jeu. Sous `MonterEcran`, il viendra du **test** : l'assertion mesure alors la fixture que
le test vient d'écrire — vraie par construction. À trancher avec B1 : soit on la garde en disant **ce qu'elle
vaut ici** (une précondition d'instrument, pas une propriété de production), soit on la remplace par
l'anti-vacuité déjà écrite dans le fichier (`:481`, « le raycast du centre de la porte touche un gestionnaire :
la garde (c) serait vraie à vide »).

### M5 — Le filet du `.rg` : « à la place de `:371-373` » jette la ligne qui pose le filet, et la recette neuve n'a pas de site

§2.1 l. 132 : « **Construction** (dans `ConstruireLigneActeur`, **à la place de `:371-373`**) ». Or `:373` est
`Filets.Poser((RectTransform)rg.transform, DecorsDeScene.Filets.Forensic.Rg);` — le bord 1 px du `.rg`. Et §2.3
ajoute « **+1 recette** `Forensic.RgVif` […] à côté de `Forensic.Rg` » **sans dire où elle est choisie**. Le
design doit écrire le site : `Filets.Poser(rect, allume ? …Forensic.RgVif : …Forensic.Rg)` — sinon le lot perd le
bord, ou pose la recette vive sur une ligne éteinte.

---

## C. MINOR (consignés, aucun tour de revue)

- **m1 — « 15 sites du dépôt l'emploient »** (§5, l. 288) : unité fausse.
  `grep -rn "ProductionClickSupport.Click(" Assets/Tests | wc -l` ⇒ **43** ; `… -l | wc -l` ⇒ **15**.
  Ce sont **43 sites dans 15 fichiers**. (§5(8) du socle : deux comptes se comparent sur la **même clé**.)
- **m2 — le détecteur crédité en §1 (l. 78) est aveugle au montant qu'il surveille** :
  `ForensicScreenPlayModeTests.cs:1011` compare `t.text.Contains("8 000")` avec une **espace ordinaire**
  (octets mesurés : `0x38 0x20 0x30 0x30 0x30`), alors qu'`Argent.Montant` sépare par **U+202F**
  (`Argent.cs:18 EspaceFine`, `:39-40`) et rend `« 8 000 € »`. Le lot le remplace : sans effet, mais §1 lui prête
  une portée qu'il n'a pas.
- **m3 — mot 1 EN** : `intel costs {montant} per actor` garde le nom de trou **français**. C'est **juste** (le trou
  est une clé de paramètre, pas un mot) — à dire explicitement, sinon il sera « traduit » à la ratification f2.
- **m4 — REUSE 2, octets** : le littéral du design (apostrophes **droites**) est conforme à l'octet au site
  d'appel `ForensicScreenController.cs:249` (vérifié), mais le FR **servi** (`string_table.ts:3368`) porte des
  apostrophes **U+2019**. Même clé (oracle vérifié) ⇒ aucun effet ; à consigner, le client et le bundle ne
  diffèrent qu'au repli.

---

## D. Les 3 BLOCKING et 6 MAJOR de la revue 2 — FERMÉS, vérifiés dans le CORPS

| | ce que la v3 affirme | ce que j'ai ouvert | verdict |
|---|---|---|---|
| **B1** patron `fenPorte` entier | `:495`, `:517-520`, `:211-212` ; toute `Graphic` naît non raycastable | `:495 fenetreFond[i] = AjouterFond(fen, FondFenetre);` · `:517 fenPorte = porte.AddComponent<Button>();` · `:518 .targetGraphic = fenetreFond[2];` · `:519 .transition = Selectable.Transition.None;` · `:520 .onClick.AddListener(Basculer);` · `:211 fenPorte.interactable = porte;` · `:212 fenetreFond[2].raycastTarget = porte;` · `AjouterFond :832-838` dont `:836 img.raycastTarget = false;` · `NouveauTexte :840-852` dont `:850 t.raycastTarget = false;` · `grep -c raycastTarget` ⇒ **4** (`:212` conditionnelle, `:342`, `:836`, `:850` — **3 à `false` en dur**) · le `.rg` est bien construit par `AjouterFond` (`:372`, retour jeté) | **FERMÉ** — les 6 lignes sont exactes, la fabrique explique `:212`, le texte enfant du `.rg` (`:379`) est non raycastable par `:850` ⇒ « premier objet touché » reste le fond du `.rg` ; le fond de la ligne (`:326`) et celui de la fenêtre passent aussi par `AjouterFond` ⇒ le contrôle positif « `Count == 0` » est **exact**, rien de raycastable derrière |
| **B2** 172 cadres, motif du dépôt | `re.finditer(r'<div class="cadre">')`, `poser-chaine-routes.py:63-69` | motif recopié (`:63-72`, `cadres(s)`) ; `python3 -I` sur `ecrans-brennar-6.html` @454f4b6 ⇒ **172** cadres stricts, **5** `cadre-b` ; `136 l.6196 "Ce qui manque encore"` · `150 l.6850 "㊴ · les pistes…"` · `151 l.6853 "㊴ · les acteurs…"` · `152 l.6862` · `153 l.6865` · `171 l.7080 "La vente…"` ; `DecorsDeSceneFilets.cs:321 Cadres = {131,…,136,150,151}` et `:318` (131-135 = « Le dossier », « Ils sont venus », « Qui parle », « Il ne reviendra pas », « Rien à votre nom ») | **FERMÉ** — le compte, les indices, le dernier cadre et le retrait de la réécriture de `:321` sont **justes au HEAD actuel** (re-mesuré : master = **454f4b6**, inchangé) |
| **B3** ancre textuelle | insérer après le **dernier** `<!-- ═══ fin … ═══ -->` et avant le **dernier** `</div>` | **20** marqueurs `fin` ; le dernier = `l.7108 <!-- ═══ fin ㉟ LA VENTE … ═══ -->` ; dernier cadre `l.7080` ; dernier `</div>` `l.7110` ⇒ **`fin` (7108) > dernier cadre (7080)` et `</div>` (7110) > `fin`** | **FERMÉ** — le bloc neuf tombe **après** le cadre 171 : indices neufs 172-175, aucun écran renuméroté |
| **M1** `ProductionClickSupport.Click` | `:79`, jamais `onClick.Invoke` | `:79-113` (`ExecuteEvents.Execute` → `pointerClickHandler`, `Assert` sur le booléen), doc `:75-78` « **NE COUVRE PAS le hit-testing** » | **FERMÉ** (l'unité du compte : m1) |
| **M2** question (1) pour le geste | G8 | la garde existe et nomme son événement | **FERMÉ sur le fond**, ouvert sur le harnais (B1) |
| **M3** EN « per actor » | l. 254 | `intel costs {montant} per actor` | **FERMÉ** |
| **M4** repli du 402 | mot 9, `Phrase` rend null sur bundle muet | `RefusServi.cs:109-113` → `Libelle.Gabarit(cle, null, …)` → `Libelle.cs:126-129 return Remplir(repli, …)` → `:152-154 if (gabarit == null …) return gabarit;` ⇒ **null** ; `PAYMENT_REQUIRED` porte `error.payment.required` (`error-codes.ts:98-102`), **hors** `FamillesGeneriques` (`RefusServi.cs:25-28`) ⇒ `Phrase` ne rend null **que** sur bundle muet | **FERMÉ** |
| **M5** REUSE par LITTÉRAL | 2 littéraux + oracle | oracle Python de `Libelle.Slug:165-176` (NFD, `Mn` jetées, non-alphanumérique ⇒ `_` collapsé, `Trim('_')`) rejoué sur les **11** chaînes du §4 ⇒ **11/11 identiques** aux clés écrites, dont `sur_un_acteur_pas_sur_une_piste_on_n_achete_pas_un_dossier` (= `string_table.ts:1682/4713`) et `on_n_a_pas_eu_de_reponse_…_on_ne_sait_pas` (= `:310/:3368`) | **FERMÉ** |
| **M6** `BoutonsDeLigne` + `achatEnVol` avant le premier `yield` | l. 144-146, 158 | le mécanisme est juste (le corps d'une coroutine court jusqu'au premier `yield` ; `interactable = false` ferme le second clic par `Button.Press`) | **FERMÉ pour le double-clic**, incomplet pour la sortie de vol (**M1** ci-dessus) |

---

## E. Ce que j'ai ouvert et qui tient (41 ancres, 41 justes)

**BACK @44a645a2** — `internal-affairs.controller.ts:63,66` (`{ actors, intelCostCents }`), `:76-80` (POST,
`@Param('ref', UuidParam)`) · `ia-intel-purchase.service.ts:100-110` (`suspicionLevelToBand`, 4 bandes),
`:121-134` (les **3** clés), `:287-295` (insert), `:326-330` (`return`), **les 5 levées** `:198` `ApiError('RESOURCE_NOT_FOUND')`,
`:217` `HttpException(…NOT_FOUND)`, `:282` `Error` TEST-ONLY, `:302-305` `HttpException(…PAYMENT_REQUIRED)`,
`:311` `Error` défensive · `0099…sql:40-45` `ENUM ('silent','watching','investigating','revealing')` **recopié**
· `0101…sql:20-29` (PK, 2 FK, `purchased_at` **`:26`**, `revealed_band`, `cost_cents`), `:33-39` **2 index non
uniques**, aucune unicité ⇒ TD-1181 juste · `error-codes.ts:98-102` (402, `error.payment.required`) et `:112-116`
(404, `error.resource.not_found` — **famille générique** ⇒ `Phrase` null ⇒ mot 8 : le §2.1 est juste) ·
`ia.tunables.ts:155-161` ⇒ **800000** · `ia-projection.service.ts:118-122` (`ActorSummary` = 3 clés) ·
`ia-target.service.ts:518-526` (1 écrivain), `:529-543` (les 2 tables de `_hasReferentAccess`) ·
**forme A confirmée** : `grep -rn iaIntelPurchase services/game-back/src` ⇒ hors service, **aucun SELECT** sauf
`ia-test.controller.ts:617-618` (route `_test`) · `ia_player_intel_purchase.spec.ts:115-130` (`runsql` INSERT),
`:148` (`/v1/_test/distribution/read-shift`) ⇒ TD-1183 juste ·
`string_table.ts` **:310**, **:1681**, **:1682**, **:3368**, **:4713**, **:6445** — **6/6 exactes**, et les **8**
clés neuves du §4 sont bien **absentes** (`forensic.bloc.le_renseignement_coute…`, `forensic.renseignement.*`,
`…ce_que_vous_venez…`, `…personne_n_a_rien…`, `…vous_n_avez_pas_de_quoi…` ⇒ **0 hit** chacune), `forensic.cran.un_dossier_est_ouvert`
existe (`:286/:3344`) ⇒ aucune collision (l. 274-276 juste).

**CLIENT @46bb29d8** — `ForensicDtos.cs:45-51` (`actors`, `intelCostCents`, `PrixServiCents` **propriété** ⇒
invisible à `GetFields` : G7 juste) · `ForensicScreenController.cs:45`, `:112`, `:249` (littéral REUSE **conforme
à l'octet**), `:258-271`, `:266`, `:312-318`, `:322-336`, `:370-382`, `:420`, `:555`, `:692`, `:714-716`,
`:736-737` (`Lib` = `Libelle.De("forensic","bloc", …)` ⇒ **toutes** les clés `forensic.bloc.*` du §4 sont
atteignables), `:748-749`, `:865` + `:1085` (les deux classes vivent bien dans ce fichier : MINOR 1 juste),
`:1208` · `ForensicClient.cs:35` (`RequetesEmises++` **avant** `SendWebRequest`) · `ClientHttp.cs:9-15`
(garde 0 littéral d'en-tête), `:37-42` (`Idempotent` rend la clé) · `ReputationClient.cs:147-175` (patron POST
exact : `new UnityWebRequest(..., kHttpVerbPOST)`, `UploadHandlerRaw`, `Json`/`Idempotent`/`Authentifier`/`Delai`) ·
`Argent.cs:23-30` (prend une **chaîne**) → `:33-43` (U+202F) · `Repli.cs:15,21` · `Libelle.cs:59-81`, `:85-90`,
`:91-103`, `:117-130`, `:152-158`, `:165-176` · `RefusServi.cs:11-12`, `:25-28`, `:43-76`, `:109-114` ·
`ProductionClickSupport.cs:79`, `:132-141` · `ChaineDApproScreenPlayModeTests.cs:693` (patron `GetFields`) ·
`CanvasRacine.cs:41-50` (le Canvas du test isolé porte bien un **`GraphicRaycaster`** ⇒ `RaycastAll` **peut**
toucher : G8 n'est pas vide pour cette raison-là) · `DecorsDeSceneFilets.cs:318,321`.

**Réponses aux trois questions posées**
1. **G8 exécutable ou vert-vacueux ?** Le `RaycastAll` lui-même **fonctionne** dans ce harnais (`CanvasRacine.cs:43`
   pose le `GraphicRaycaster` ; `ForensicScreenPlayModeTests.cs:481` prouve déjà, par anti-vacuité, qu'un centre
   de rect touche un gestionnaire). Ce qui ne passe pas, c'est la **précondition de module** (B1).
2. **Le contrôle positif rougit-il vraiment ?** **Oui** : le fond de la ligne (`:326`), celui du `.rg` (`:372`),
   le texte (`:379`) et la fenêtre passent tous par `AjouterFond`/`NouveauTexte` ⇒ `raycastTarget = false` ;
   remettre `rgFond.raycastTarget = false` laisse **0** cible raycastable sous le point ⇒ `Count == 0`.
3. **Un objet par-dessus ?** Le seul enfant du `.rg` est un `TextMeshProUGUI` posé par `NouveauTexte` (`:850`
   `raycastTarget = false`) ; le `.rgr` est **aussi** un texte. Le `RectMask2D` (`:555`) est un **filtre** de
   raycast : il ne pose pas de cible, mais il **cullerait** un `.rg` hors de la fenêtre ⇒ G8 doit dimensionner
   son roster pour que les 3 lignes soient **dans** le masque (la falsifiable, 4 lignes, le fait).
4. **Parcours du geste** : prix servi → clic → vol (double-clic **fermé** par `interactable = false` avant le
   premier `yield`) → 200 / 402 / 404 / autre : **la sortie de vol n'est pas écrite** (M1). **Quitter l'écran
   pendant le vol** (Deviation 6) : le `finally` du `using` est sauté ⇒ `UnityWebRequest` non libérée ; **pas de
   régression de parcours** (aucun état joueur n'est écrit côté client, rien n'est persisté, §1.3/TD-1180), et
   le patron est pré-existant (`ForensicClient.cs:31`, `ReputationClient.cs:151`) ⇒ **Deviation acceptée**.

## F. Auto-audit du verdict

J'ai ouvert **le corps** de chaque appelé cité (AjouterFond, NouveauTexte, fenPorte, `ProductionClickSupport.Click`
et `HasActiveInputModule`, `RefusServi.Code`/`.Phrase`, `Libelle.De`/`ParValeur`/`Gabarit`/`Slug`/`Remplir`,
`Repli.Etat`, `Argent.DepuisCentimes`/`Montant`, `CanvasRacine.Resoudre`, `Riche`/`Lib`), **re-mesuré** l'atelier
au HEAD du jour (**454f4b6**, identique à celui du design) avec le motif du dépôt sous `python3 -I`, **rejoué
l'oracle `Slug`** sur les 11 chaînes du §4, et **ouvert les 6 ancres `string_table.ts`** une à une. Les deux
BLOCKING portent leur **CLASSE** et le **compte de la classe** (4 gardes sans fixture d'EventSystem ; 2
assertions à traiter sur 8 dans `ScreenB7TD891b`, inventoriées une à une). Je n'ai **rien exécuté** : aucun test,
aucun rendu Unity, aucun gate — le §9 du design dit déjà « aucun rendu Unity », et ce trou-là est **honnêtement
documenté, il se garde**. Ce que je n'ai **pas** mesuré : les comptes d'écrivains par maillon de §1.4 (M1/M2/M3),
tranchés par la revue 1 §D.2 et non rouverts ici ; les px des 2 règles CSS neuves ; `ecrans-index.json`.

**Tour suivant : delta + les 2 BLOCKING seulement.**
