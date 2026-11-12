# ㊴ Acheter du renseignement — DESIGN v3 (lot client1)

Ferme **TD-988** (`Tools/juge-donnees/dettes-client1.md:53`) : cadre 136 de l'atelier (« Ce qui manque
encore » de ㊴), **L3 « Dire le prix »** et **L4 « Dire ce que le renseignement a donné »**. Suite de
TD-891 (prix servi, lu, non affiché).

> ## ⏳ PÉREMPTION — à re-mesurer au moment de poser, jamais à recopier d'ici
> **(1) Tout numéro de cadre et tout numéro de ligne de l'atelier.** L'atelier bouge toutes les nuits :
> ce design a été écrit contre **39818df**, relu contre **73806af8**, et re-mesuré pour cette v3 contre
> **454f4b6** (12/11, « ㉟ la vente »). **Le compte de cadres se re-mesure au moment de poser**, avec
> le **motif du dépôt** — `re.finditer(r'<div class="cadre">', s)`, celui de
> `poser-chaine-routes.py:63-69` — jamais `\bcadre\b`, qui ramasse en plus **5** `<div class="cadre-b">`
> (l. 4686-4694) et gonflait v2 de +5.
> **(2) Toutes les ancres de l'atelier sont TEXTUELLES** (un motif à retrouver), jamais un numéro de ligne.
> **(3) Les ancres `fichier:ligne` du client et du back** sont celles de CLIENT @436dd414 et BACK
> @44a645a2 : à revérifier au moment du code (V15), le design n'en est pas la source.

Arbres de mesure de cette v3 : CLIENT `mafia-unity-design-renseignement` @436dd414 ·
BACK `mafia-cumul-1114` @44a645a2 · ATELIER `atelier3d-mafia` **@454f4b6** (lecture seule).

**v3 — corrections de la revue ⊥ 2 (`REVUE-2.md` @a7e3d827 ; les 4 B et 7 M de la r1 y sont confirmés
FERMÉS).** Les 3 BLOCKING neufs étaient deux classes : *un patron recopié par ses lignes CITÉES au lieu
de son corps entier* (B1) et *un compte rendu par un instrument qui mesure autre chose* (B2, B3).
**Les deux classes sont fermées ci-dessous, chacune par sa ligne de corps.**

### Le patron du geste, recopié EN ENTIER (classe de B1)

Les **six** lignes qui rendent `fenPorte` pressable — v2 n'en citait que deux :

```
495:   fenetreFond[i] = AjouterFond(fen, FondFenetre);      ← le fond, et il naît NON raycastable
517:   fenPorte = porte.AddComponent<Button>();
518:   fenPorte.targetGraphic = fenetreFond[2];             ← v2 l'avait sautée
519:   fenPorte.transition = Selectable.Transition.None;    ← v2 l'avait sautée
520:   fenPorte.onClick.AddListener(Basculer);
211:   fenPorte.interactable = porte;                       ← au RENDU, pas à la construction
212:   fenetreFond[2].raycastTarget = porte;                ← v2 l'avait sautée : la ligne qui porte le doigt
```

et la fabrique qui explique pourquoi `:212` existe :

```
826-830 AjouterImage(go)      : pose CanvasRenderer + Image
832-838 AjouterFond(go, c)    : AjouterImage, puis  836: img.raycastTarget = false;
840-852 NouveauTexte(...)     :                     850: t.raycastTarget = false;
```

⇒ **Dans ce fichier, TOUTE `Graphic` naît non raycastable** : 4 affectations de `raycastTarget`
(`:212` conditionnelle, `:342`, `:836`, `:850`), 3 à `false` en dur. Le `.rg` est construit par
`AjouterFond` (`:372`) : écrit comme v2 le prescrivait, il portait un `Button` **qu'aucun doigt
n'atteint**. Le correctif porte sur la **fabrique**, pas sur la ligne (§2.1), et une garde neuve voit
la classe (**G8**).

### Les appelés, par leur ligne de CORPS (bornes corrigées, MINOR 2)

| appelé | corps | ce qu'il dit |
|---|---|---|
| `Repli.Etat` | `Repli.cs:21` (→ `EtatInconnu` `:15`) | « état inconnu », **jamais la valeur brute** |
| `Libelle.De` | `Libelle.cs:59-81` (`:62` `slug = Slug(litteral)`) | clé dérivée du **littéral** ; **aucun paramètre** ⇒ on écrit un **mot**, jamais une clé (M5) |
| `Libelle.ParValeur` | `:91-103` (⛔ `:85-90`) | clé dérivée de la **valeur servie** ; le FR n'est que le **repli** |
| `Libelle.Gabarit` | `:117-130` → `Remplir` `:152-158` | clé **explicite**, remplit le trou ; `repli` null ⇒ **rend null** (M4) |
| `Libelle.Slug` | `:165-176` | NFD, marques jetées, non-alphanumérique ⇒ `_` collapsé, `Trim('_')` |
| `RefusServi.Code` / `.Phrase` | `:43-76` / `:109-114` (contrat `:11-12`, familles `:25-28`) | le **code** discrimine ; `Phrase` rend **null** sur clé générique **ou bundle muet** |
| `Argent.DepuisCentimes` | `Argent.cs:23-30` → `Montant` `:33-43` | prend une **chaîne**, tronque, U+202F |
| `PiedDEcran.Couleurs` / `.StylerLeBouton` | `PiedDEcran.cs:30-43` / `:60-67` | une **couleur**, jamais un geste |
| `ProductionClickSupport.Click` | `ProductionClickSupport.cs:79` (doc `:75-78`) | passe par `Button.Press()` (`IsActive`/`IsInteractable`) ; **NE COUVRE PAS le hit-testing** |
| `ClientHttp.Idempotent` | `ClientHttp.cs:37-42` (garde `:9-15` : 0 littéral d'en-tête) | rend la clé émise |

---

## 1. Le problème, mesuré

| | mesuré | où |
|---|---|---|
| prix SERVI | `{ actors, intelCostCents }` | `internal-affairs.controller.ts:63,66` |
| prix LU | `intelCostCents` → `PrixServiCents` → `PrixDuRenseignementCents` | `ForensicDtos.cs:48-50` ; `ForensicScreenController.cs:45,112` |
| **non affiché**, geste **éteint** | aucun montant ; `.cta6.eteint` ; `.rg` non cliquable | `:258-271`, `:692`, `:370-382` |
| détecteur en place | « aucun montant affiché » | `ForensicScreenPlayModeTests.cs:1011-1012` |
| valeur du prix | `internal_affairs.intel_purchase_cost_cents` (env `IA_INTEL_PURCHASE_COST_CENTS`), **800000 ¢** | `ia.tunables.ts:155-161` |

### 1.1 Ce que rend l'achat (L4)

`POST /v1/me/internal-affairs/actors/:ref/intel`, corps `{ actor_type }` (`controller:76`).
Réponse, **trois clés** (`ia-intel-purchase.service.ts:121-134`, `return :326-330`) :
`{ purchaseId, band, costCents }`. **`band` est une BANDE** (`suspicionLevelToBand:100-110` consomme le
flottant et le jette) ; domaine **recopié de la migration** `0099_internal_affairs_targets.sql:40-45` :
`('silent','watching','investigating','revealing')`. `costCents` : seul scalaire (DD-P5, `:129-133`).

### 1.2 Les refus — **cinq** levées dans `:185-331`

| ligne | levée | code servi | famille | ce que l'écran en fait |
|---|---|---|---|---|
| `:198` | `ApiError('RESOURCE_NOT_FOUND')` | `RESOURCE_NOT_FOUND` 404 (`error-codes.ts:112-116`) | générique | mot 8 **+ extinction de la ligne** |
| `:217` | `HttpException(…, NOT_FOUND)` brut | idem (`codeForHttpStatus:731`) | générique | idem — même code, même traitement |
| `:302` | `HttpException(…, PAYMENT_REQUIRED)` | `PAYMENT_REQUIRED` 402 (`:98-102`) | **servie** | phrase servie **`??` mot 9** (M4), rien ne s'éteint |
| `:282` | `Error` TEST-ONLY | `INTERNAL_ERROR` 500 (`envelope.interceptor.ts:236-244`) | générique | phrase « pas de réponse », rien ne s'éteint |
| `:311` | `Error` défensive | idem | générique | idem |

⇒ **Ni « déjà acheté » ni cooldown** : `0101_ia_intel_purchases.sql:20-39` n'a que la PK, 2 FK et 2
index **non uniques**, aucune garde de temps dans `:185-331`. ⚠️ La colonne **`purchased_at`** existe
(`:26`) : cooldown **ou** relecture de la dernière bande sont possibles **sans migration**.

### 1.3 Le résultat est-il RELISIBLE ? **NON** — forme A

`revealed_band` : **0 SELECT de production** (`iaIntelPurchase` n'est relu qu'à
`ia-test.controller.ts:617`) ; `listActorStatuses` ne rend que `{actorRef, actorType, status}`
(`ia-projection.service.ts:118-122`). La maquette le disait (cadre 136, L4 : « *la route retourne un
résultat qu'aucune lecture ne conserve* »). ⇒ le lot n'ouvre pas cette lecture ; **le mot 7 le dit au
joueur** ; **TD-1180** la porte, **détecteur G7**.

### 1.4 Préconditions comptées PAR MAILLON (V18)

| # | précondition | écrivains de production | geste joueur |
|---|---|---|---|
| M1 | le joueur possède le référent | **1** `legal-case.repository.ts:89` · **1** `recruitment.repository.ts:158` (les 2 tables de `_hasReferentAccess`, `ia-target.service.ts:529-543`) | embauche d'avocat · tirage de candidats |
| M2 | ligne `internal_affairs_targets` | **1** écrivain `_getOrCreateTarget:519`, **1** appelant `recordCorruptUse:323` | **2** appelants de production : `handleTier3LawyerUsed:205` (← `Tier3LawyerUsedEvent`, `lawyer.service.ts:487-497`, tiré par `POST /v1/me/legal/cases/:id/payoff`) · `recruitment-quest.service.ts:358` |
| M3 | `cash_cents >= 800000` | ≥ 10 repositories | la boucle d'argent |
| M4 | la route | vivante, plancher `ia_player_intel_purchase.spec.ts` | — |

⇒ **Aucun maillon à zéro** ; l'atteignabilité n'est pas prouvée par routes joueur (`:115-156` sème en
SQL + `_test`) ⇒ **TD-1183**, dette (tranché revue 1 §D.2).

---

## 2. Le changement

### 2.1 Le GESTE — joignable au doigt (B1)

**Où il vit** : vue **ACTEURS**, sur le `.rg` de chaque ligne. Vue **PISTES** : le `.cta6` reste
**ÉTEINT, inchangé** (aucun `Button`, `:420` `RectTransform`, `:266`), seule sa **note** change (§4).

**Construction** (dans `ConstruireLigneActeur`, à la place de `:371-373`) — le patron `fenPorte`
**en entier**, ses six lignes :

| | ligne prescrite | d'où elle vient |
|---|---|---|
| 1 | `Image rgFond = AjouterFond(rg, DesignTokens.Current.hudGaugeFaceOuter);` **garder la référence** | `:495` `fenetreFond[i] = AjouterFond(...)` — v2 jetait le retour |
| 2 | `var btn = rg.AddComponent<Button>();` | `:517` |
| 3 | `btn.targetGraphic = rgFond;` | `:518` |
| 4 | `btn.transition = Selectable.Transition.None;` | `:519` |
| 5 | `btn.onClick.AddListener(() => StartCoroutine(Acheter(a.actorRef, a.actorType)));` | `:520` |
| 6 | **les deux ensemble, jamais l'une sans l'autre** : `btn.interactable = allume;` **et** `rgFond.raycastTarget = allume;` | `:211` **et** `:212` — `AjouterFond:836` les crée à `false` |

avec `allume = PrixDuRenseignementCents.HasValue && !parti && !achatEnVol && !BandesAchetees.ContainsKey(actorRef)`.
Les boutons sont retenus dans **`List<(Button btn, Image fond)> BoutonsDeLigne`**, vidée en tête de
`RendreActeurs` (qui détruit déjà ses enfants, `:312-318`) — sans cette liste, rien ne peut éteindre
les autres lignes (M6). `.rgr` (après achat) est un **texte**, donc jamais raycastable : il **remplace**
le `.rg`, bouton compris.

**Le POST** : `AcheterRenseignement`, patron **`ReputationClient.DeclareHouseRule:147-175`**
(`new UnityWebRequest(url, kHttpVerbPOST)`, `UploadHandlerRaw`, `ClientHttp.Json` / `.Idempotent` /
`.Authentifier` / `.Delai` ; **0 littéral d'en-tête**, garde `ClientHttp.cs:9-15`). `RequetesEmises++`
**avant** `SendWebRequest` (`ForensicClient.cs:35`). Sur échec :
`DernierCodeDeRefus = RefusServi.Code(corps)` **et** `DernierePhraseDeRefus = RefusServi.Phrase(corps)`.

| état | ce que l'écran fait |
|---|---|
| **pendant** | `achatEnVol = true` est posé **dans `Acheter`, AVANT le premier `yield`** (le corps d'une coroutine court synchroniquement jusque-là : c'est la seule chose qui ferme le double-clic, M6), puis **toute** `BoutonsDeLigne` passe `interactable = false` **et** `fond.raycastTarget = false` |
| **après (200)** | `BandesAchetees[actorRef] = band` ; la ligne porte `.rgr` (mot de la bande) **à la place** du `.rg` ; le pied ajoute le mot 7 ; **aucun rechargement** du GET (§1.3) |
| **402** | `.pann` = `RefusServi.Phrase(corps) ?? Lib(<mot 9>)` — `Phrase` rend **null** tant que le bundle ne sert pas `error.payment.required` (`:109-114`, `Gabarit(cle, null, …)`) ; la ligne **reste** cliquable |
| **404** (les deux levées) | `.pann` = mot 8 ; **cette ligne** repasse éteinte (`interactable` **et** `raycastTarget` à `false`), pour la session |
| **tout autre code / réseau** | `.pann` = le littéral **REUSE** de `:249` ; rien ne s'éteint |

### 2.2 Les cadres de l'atelier — motif du dépôt (B2), ancre textuelle (B3)

**Compté avec le motif strict, @454f4b6** (`python3 -I`, V2) : **172** cadres (indices 0..171).
⑯ = `[0,1,2,3]` (`ecrans-index.json`, la preuve de la convention 0-basée) tombe pile ; ㊴ :

```
136  l.6196  Ce qui manque encore                 ← le cadre L3/L4 (que v1/v2 appelaient 141)
150  l.6850  ㊴ · les pistes …                     ┐
151  l.6853  ㊴ · les acteurs …                    │ les quatre ㊴ (que v2 appelait 155-158)
152  l.6862  ㊴ · les pistes — Lt. Marrek …        │
153  l.6865  ㊴ · les pistes — nom PAS servi …     ┘
171  l.7080  La vente — l'écoulement et la clientèle   ← le DERNIER cadre
```

⇒ **`DecorsDeSceneFilets.cs:321` `Cadres = {131,…,136,150,151}` est JUSTE** sous ce motif. v2 ordonnait
de la réécrire : **retiré**. Le lot **ne touche ni `Cadres` ni `ecrans-index.json`** (TD-1182 refondée,
§8). ⇒ les 4 cadres neufs seront **172-175** — **à re-compter au moment de poser** (péremption).

**Ancre d'insertion, TEXTUELLE** : un bloc neuf
`<!-- ═══ ㊴ ACHETER DU RENSEIGNEMENT ═══ -->` + `<style>` + `<div class="rangee">` + `<aside>` +
`<!-- ═══ fin ㊴ ACHETER DU RENSEIGNEMENT ═══ -->`, inséré **après le DERNIER `<!-- ═══ fin … ═══ -->`
du fichier** (20 marqueurs ; le dernier à @454f4b6 est « fin ㉟ LA VENTE ») et **avant le DERNIER
`</div>`** — trouvés **par motif**, jamais par numéro de ligne. Ainsi les cadres neufs viennent
**après le dernier cadre** : **aucun écran existant n'est renuméroté** (v2 les plantait au milieu de la
rangée ㊳ et poussait ㊳ et ㉟). Produit par un poseur, comme `generateur-dossier-bascule.py`.

| idx (à re-compter) | étiquette | ce qu'il montre |
|---|---|---|
| +0 | `㊴ · le renseignement — le prix est servi, le geste s'ouvre` | pied en vue acteurs = **note du prix seule** ; chaque `.ac` non `parti` porte `.rg.vif` |
| +1 | `㊴ · le renseignement — après l'achat : ce qu'il a donné` | la ligne achetée porte `.rgr` **à la place** du `.rg` ; pied = mot 1 + mot 7 |
| +2 | `㊴ · le renseignement — refusé : pas assez d'argent` | `.pann` rouge + mot 9 ; toutes les lignes restent `.rg.vif` |
| +3 | `㊴ · le renseignement — refusé : rien à révéler sur cet acteur` | `.pann` orange + mot 8 ; **cette ligne** éteinte, les autres `.rg.vif` |

**CSS neuf, 2 règles**, dans le `<style>` du bloc neuf. Règle de base : motif `.dos6 .ac .rg{`
(0,3,0 ; l. 6844-6845 @454f4b6 — **ancre à retrouver par motif**), qui pose `border` **et** `color`.
- `.dos6 .ac .rg.vif{border-color:#b08d3e;color:#f2c96b}` — **4** classes (0,4,0) : gagne par
  **spécificité**, pas par l'ordre.
- `.dos6 .ac .rgr{flex:none;font:700 5.8px/1 'DejaVu Sans';letter-spacing:.11em;text-transform:uppercase;color:#f2c96b}`
  — **3** classes (0,3,0) ; **aucune règle concurrente sur `.rgr`** (MINOR 6 : la spécificité gagnante
  ne vaut que pour la première des deux, dit ici plutôt que sous-entendu).
Valeurs reprises de `.dos6 .ac .st` et `.dos6 .cta6` du même fichier — **aucune teinte neuve**.

### 2.3 Fichiers touchés — COMPTÉS

**ATELIER : 1** (`ecrans-brennar-6.html` : 4 cadres + 2 règles CSS, via un poseur).
**CLIENT : 4** (`DossierCalculs` l. **865** et `ForensicResolvers` l. **1085** vivent *dans*
`ForensicScreenController.cs` — MINOR 1) :

| fichier | changement |
|---|---|
| `…/Forensic/ForensicDtos.cs` | **+1 DTO** `AchatRenseignementDto { purchaseId, band, costCents }` + `…Payload/Envelope` : les 3 clés servies, **rien d'autre** (forme G) |
| `…/Forensic/ForensicClient.cs` | **+1 coroutine** `AcheterRenseignement(...)` (§2.1) |
| `…/Forensic/ForensicScreenController.cs` | `RendrePied` (§4) · `ConstruireLigneActeur` (§2.1) · `+BoutonsDeLigne`, `+BandesAchetees`, `+achatEnVol`, `+PhraseDeRefus`, `+DernierCodeDeRefus` · `ForensicResolvers` (l. 1085) **+`MotDeLaBande`** |
| `ShellContracts/DecorsDeSceneFilets.cs` | **+1 recette** `Forensic.RgVif`, recopiée du CSS du cadre neuf, à côté de `Forensic.Rg`. **`Forensic.Cadres` n'est PAS touchée** (B2) |

**BACK : 0 fichier**, 0 migration (plage 0215-0219 non entamée), 0 spec parcours, réserve de districts
non sollicitée. Preuve : le prix est servi, le résultat est servi ; seule manque la **relecture**
(§1.3) ⇒ TD-1180.

**Format monétaire** : `Argent.DepuisCentimes(PrixDuRenseignementCents.Value.ToString(CultureInfo.InvariantCulture), locale)`
(`Argent.cs:23-30`, seul formateur, gardé par `ArgentPlayModeTests.A3`). **Couleurs par jeton** :
`hudMoneyGold` (`DesignTokens.cs:253`), `hudHairlineGold` (`:252`) — jamais un littéral.

---

## 3. La falsifiable

Vue ACTEURS, roster de 4 (3 vivants + 1 `gone`), `intelCostCents = 800000` servi : le pied est dessiné,
sa note contient **exactement** le retour de `Argent.DepuisCentimes("800000","fr")` **appelé** ; **3**
`.rg` ont `interactable == true` **et** `targetGraphic.raycastTarget == true`, et un
`EventSystem.current.RaycastAll` au centre de chacun touche **ce `.rg` en premier**.
Un `ProductionClickSupport.Click` sur l'un d'eux porte `RequetesEmises` à **+1 exactement** ; sur le
corps `{"purchaseId":"…","band":"watching","costCents":800000}`, cette ligne porte `.rgr` avec le mot
de `watching`, et **2** `.rg` restent allumés.
**Contrôle positif** : `prixServiCents = null` ⇒ **0** allumé, aucun montant, et `RequetesEmises`
**inchangé** après un `ProductionClickSupport.Click` sur chacune des lignes.

---

## 4. Les MOTS joueur — à ratifier par f2

Le **corps décide de la mécanique** : littéral statique ⇒ `Libelle.De` (clé = `Slug(litteral)`,
`:59-81`) ; **bande servie** ⇒ `Libelle.ParValeur` (clé = `Slug(valeurServie)`, `:91-103`, ⛔ `:85-90`,
précédent `ChaineDApproScreenController.cs:1561-1564`) ; **trou** ⇒ `Libelle.Gabarit` (clé explicite,
`:117-130`, précédent `ForensicScreenController.cs:748-749`). Les clés sont **calculées par un oracle
Python de `Libelle.Slug:165-176`**. Typographie : apostrophe ’ · U+00A0 avant « : » · U+202F avant
« ? » et « ; ».

| # | mécanique | clé | FR (le **littéral** à écrire, à l'octet) | EN (généré) |
|---|---|---|---|---|
| 1 | `Gabarit`, trou `montant` | `forensic.bloc.le_renseignement_coute_montant_par_acteur` | le renseignement coûte {montant} par acteur | intel costs {montant} **per actor** |
| 2 | **REUSE servi** `De` | `forensic.bloc.acheter_du_renseignement` (`string_table.ts:1681`) | Acheter du renseignement *(littéral déjà écrit `:689`)* | `Buy intelligence` (servi) |
| 3 | `ParValeur(…,"silent",…)` | `forensic.renseignement.silent` | personne ne le regarde | nobody’s looking at him |
| 4 | `ParValeur(…,"watching",…)` | `forensic.renseignement.watching` | on le regarde | they’re watching him |
| 5 | `ParValeur(…,"investigating",…)` | `forensic.renseignement.investigating` | un dossier est ouvert sur lui | a file is open on him |
| 6 | `ParValeur(…,"revealing",…)` | `forensic.renseignement.revealing` | ils savent | they know |
| 7 | `De` | `forensic.bloc.ce_que_vous_venez_d_apprendre_ne_sera_pas_redit_notez_le` | ce que vous venez d’apprendre ne sera pas redit : notez-le *(U+00A0 avant « : », octet `0xa0` vérifié)* | what you just learned won’t be repeated: write it down |
| 8 | `De` | `forensic.bloc.personne_n_a_rien_a_dire_sur_lui` | personne n’a rien à dire sur lui | nobody has anything to say about him |
| **9** | `De` — **repli du 402** (M4) | `forensic.bloc.vous_n_avez_pas_de_quoi_le_payer` | vous n’avez pas de quoi le payer | you don’t have enough to pay for it |

**Les deux REUSE qui passent par `De` sont donnés par leur LITTÉRAL** (M5 : `De` dérive la clé du
**mot**, `:62` — on n'écrit jamais une clé) ; les deux slugs sont **vérifiés par l'oracle** :

| où | littéral à écrire | clé obtenue (= clé servie) |
|---|---|---|
| note du pied, vue **PISTES** | `sur un acteur, pas sur une piste — on n’achète pas un dossier` *(recopié de `string_table.ts:4713`, tiret **cadratin** U+2014, apostrophe U+2019)* | `forensic.bloc.sur_un_acteur_pas_sur_une_piste_on_n_achete_pas_un_dossier` (`:1682`) |
| `.pann`, **tout autre refus** | `on n'a pas eu de réponse. Ce n'est pas « tout va bien » : c'est « on ne sait pas ».` *(recopié **du site d'appel existant** `ForensicScreenController.cs:249`)* | `forensic.bloc.on_n_a_pas_eu_de_reponse_ce_n_est_pas_tout_va_bien_c_est_on_ne_sait_pas` (`:310`, FR `:3368`) |

La phrase du **402** reste un REUSE servi (`error.payment.required`, `string_table.ts:6445`) — mais
elle a désormais **son repli** (mot 9), parce que `Phrase` rend `null` tant que le bundle est muet.
⚠️ Le mot 5 voisine « Un dossier est ouvert » (`forensic.cran.un_dossier_est_ouvert`, appelé
`ForensicScreenController.cs:1208`) : rôles distincts, **aucune collision de clé** ; deux phrases
proches sur le même écran = **classe C consignée**, arbitrage de f2 avec les mots.

**Lignes à ajouter à `string_table.ts`** (fichier CHAUD — **listées ici, écrites nulle part ailleurs**) :
les clés **1, 3, 4, 5, 6, 7, 8, 9** (EN + FR, bloc ㊴). Le client les câble avec le FR **à l'octet**
comme repli, inscrit en `DetteDatee` tant que la pile ne les sert pas (patron ㉚/TD-1042).

---

## 5. Les gardes

Dans `ForensicScreenPlayModeTests.cs`, catégorie `ScreenB7`, par `MonterEcran()` + `RendrePourTest(...)`.
**Tout clic passe par `ProductionClickSupport.Click`** (`ProductionClickSupport.cs:79`), **jamais
`onClick.Invoke()`** — 15 sites du dépôt l'emploient, et `Invoke` court-circuite `IsActive()` /
`IsInteractable()` : écrite avec `Invoke`, la branche « éteint ⇒ aucune requête » serait **rouge par
construction** (M1). `Click` honore les deux gardes et **assert lui-même** qu'un handler existe ; sur un
bouton éteint il rend la main **sans effet**, et c'est l'**absence d'effet** (`RequetesEmises`
inchangé) qu'on observe, jamais un booléen de retour. Précondition posée par le helper :
`EventSystem.current` doit exister.

**G0 — le détecteur TD-891b est REMPLACÉ, pas supprimé** (§5 du socle) : `:1011-1012` ne peut être
satisfait qu'en cassant ce qu'il protège. Ce qu'il protégeait — *le pied ne ment pas* — devient **G1**,
et *le geste ne ment pas* devient **G8**. Sa branche « prix absent » (`:989-1002`) est **conservée**.

| garde | ce qu'elle asserte | contrôle positif |
|---|---|---|
| **G1** le prix | la note du pied **contient** le retour de `Argent.DepuisCentimes("800000","fr")` appelé ; plus aucune note « le prix n'est pas servi » | prix `null` ⇒ la note d'avant revient, aucun montant |
| **G2** l'**EFFET** du geste | `ProductionClickSupport.Click` sur un `.rg` allumé ⇒ `RequetesEmises` +1 et `BandesAchetees[ref]` posé | prix `null` ⇒ `interactable == false` **et** `RequetesEmises` **inchangé** après un `Click` sur chacune des 4 lignes |
| **G3** structurelle | chaque `.rg` allumé a son `Image` **et** son `CanvasRenderer` ; `.rgr` est un `MaskableGraphic` sous le `RectMask2D` (`:555`) | retirer le `CanvasRenderer` d'un `.rg` ⇒ rouge |
| **G8** **le hit-testing** (B1, M2) | pour chaque `.rg` allumé : `btn.targetGraphic != null` **et** `targetGraphic.raycastTarget == true` ; puis, au **centre** du rect (`RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center))`), `EventSystem.current.RaycastAll` rend `Count > 0` et `resultats[0].gameObject` **est ce `.rg`** — patron `CharpenteMontageLocatairesPlayModeTests.F0_2c_…:992` et son corps `:1041-1048`. Assertion **dédiée** en amont : `ProductionClickSupport.HasActiveInputModule(EventSystem.current, …)`, sans laquelle `RaycastAll` laisserait le test vert | **repasser `rgFond.raycastTarget = false`** sur une ligne allumée ⇒ `Count == 0` ⇒ **rouge**. (C'est exactement l'écran que v2 aurait livré.) |
| **G4** la bande | les **4** valeurs rendent **4 mots distincts**, aucun égal à la valeur servie | 5ᵉ valeur `"inconnue"` ⇒ **« état inconnu »** (`Repli.cs:21` → `:15`), ≠ les 4 mots **et** ≠ `"inconnue"` |
| **G5** le refus discriminé | 402 ⇒ `.pann` non vide (phrase servie **ou** mot 9) et les 3 `.rg` **restent** allumés · 404 ⇒ mot 8, **2** restent · 500 ⇒ littéral de `:249`, **3** restent | 402 **sans** `user_facing_i18n_key` ⇒ `.pann` porte le **mot 9** (jamais vide, jamais le `message` de dev) |
| **G6** clés du **POST** | `typeof(AchatRenseignementDto).GetFields()` = exactement `{purchaseId, band, costCents}` (patron `ChaineDApproScreenPlayModeTests.cs:693`) | **ajouter un champ au DTO** ⇒ rouge (ajouter une clé au **corps** ne rougit pas : `JsonUtility` la jette — c'est la forme G) |
| **G7** clés du **GET** — détecteur de TD-1180 | `typeof(GetActeursResponseDto).GetFields()` = exactement `{actors, intelCostCents}` (`ForensicDtos.cs:45-51` ; `PrixServiCents` est une **propriété**, invisible à `GetFields`) | ajouter `lastPurchasedBand` au DTO ⇒ rouge : **le jour où TD-1180 se ferme** |

**Les huit questions (§5 du socle), G1-G8** : **(1)** les événements qui doivent faire rougir sont
nommés un à un — prix servi (G1), clic (G2), **geste injoignable au doigt** (G8, l'événement que v2
n'avait dans la classe d'aucune garde), corps d'achat (G4, G6), corps de refus (G5), clé de plus (G6,
G7) · **(2)** le monde dégénéré « aucun acteur » est **exclu** par l'anti-vacuité (4 lignes dont 1
`gone`) · **(3)** G2 et G8 assertent l'**EFFET** (une requête part ; un raycast touche), jamais une
couleur · **(4)** chaque garde a son contrôle positif, et la cible `gone` est **inerte** · **(5)** on
asserte la **valeur d'une clé présente** (mot, montant, compte d'allumés, premier objet touché) ·
**(6)** dimensionné : « 3 et pas 4 », « 2 après un achat » discriminent · **(7)** uniquement les objets
**actifs** (`GetComponentsInChildren<T>(false)`, patron `:973-976`) · **(8)** comptes comparés sur la
**même clé** (`RequetesEmises` avant/après ; `.rg` par `actorRef`).

**Spec parcours back : AUCUNE** — le lot n'ajoute aucune clé servie.

---

## 6. Statiques à cocher (V14) — aucun E2E, aucun gate

- [ ] `typecheck-hors-porte.py --tout`, `--frais` par assembly, puis **`--controle`** (faute injectée qui DOIT rougir).
- [ ] Les **4** valeurs du `switch` de `MotDeLaBande` recopiées de `0099_internal_affairs_targets.sql:40-45`.
- [ ] Les **3** clés d'`AchatRenseignementDto` recopiées de `ia-intel-purchase.service.ts:121-134`.
- [ ] Les **2** codes de refus recopiés de `error-codes.ts:98-102` et `:112-116` (**game-back**, pas bo-back).
- [ ] Les **9** clés + les **2** littéraux REUSE re-calculés par l'oracle `Slug` contre le littéral réellement écrit (U+00A0 du mot 7, U+2014 du littéral des pistes).
- [ ] **Le compte de cadres re-mesuré** avec le motif `<div class="cadre">` au moment de poser, et les 4 indices écrits dans le commit.
- [ ] `grep` : 0 littéral `#f2c96b`/`#b08d3e` ajouté dans `Assets/Scripts` ; 0 littéral d'en-tête hors `ClientHttp.cs` ; **0 `onClick.Invoke`** dans les gardes neuves.
- [ ] G1-G8 vertes + chaque contrôle positif rouge **une fois**, sortie collée.

---

## 7. Deviations

1. **La bande achetée n'est pas persistée** : persister fabriquerait une vérité que le serveur ne
   confirme pas. Le mot 7 le dit au joueur. ⇒ TD-1180.
2. **Le GET n'est pas rejoué après l'achat** : rien de neuf à y lire (§1.3), et il effacerait la bande.
3. **Un achat à la fois** (`achatEnVol`, posé avant le premier `yield`) : conservateur, ferme le double-clic.
4. **4 cadres, pas 5** : l'état « après rechargement » est dit par le mot 7, pas dessiné. Classe C.
5. **Les cadres vont après le DERNIER cadre du fichier**, par ancre textuelle : préserver la
   numérotation positionnelle prime sur le regroupement visuel (c'est l'usage de ㉚ et de ㉟).
6. **Écran démonté pendant le vol de la coroutine** : le `using (var req = …)` d'une coroutine tuée par
   la destruction du MonoBehaviour ne voit pas son `finally`. **Pré-existant** (patron `ForensicClient`,
   `ReputationClient`), hors lot : **consigné**, pas traité (MINOR 9 de la revue 2).

---

## 8. Dettes neuves (plage TD-1180..1189, prise à partir de 1180)

| id | constat | ancre | fermeture |
|---|---|---|---|
| **TD-1180** | **Forme A** : `revealed_band` a **0 lecteur de production** ⇒ une bande achetée n'est relisible par aucune route joueur. ⚠️ `purchased_at` existe (`0101…sql:26`) : servir la dernière bande ne demande **aucune migration** | `ia-intel-purchase.service.ts:287-295` ; `ia-projection.service.ts:118-122` @44a645a2 | clé **additive** sur `GET …/actors` + `*.parcours.spec.ts`. **Détecteur : G7** |
| **TD-1181** | L'achat est **répétable et repaie** : ni unicité `(player_id, target_id)` ni cooldown (`0101…sql:20-39` ; aucune garde dans `:185-331`). `purchased_at` rendrait un cooldown possible sans migration | `ia-intel-purchase.service.ts:185-331` | arbitrage produit f2 ; si refus voulu : garde back + mot |
| **TD-1182** *(refondée — v2 était un artefact d'instrument)* | `Forensic.Cadres` (`DecorsDeSceneFilets.cs:321`) et `ecrans-index.json` listent ㊴ = `{131…136,150,151}` : **justes** sous le motif du dépôt, mais ils **ignorent les cadres ㊴ ajoutés depuis le 07/10** — 152, 153 (lot Q5) et les 4 neufs de ce lot. C'est un index de **provenance de mesure**, pas une numérotation fausse : **le lot n'y touche pas** (le réécrire casserait une constante correcte) | `DecorsDeSceneFilets.cs:318,321` ; `Tools/decor-de-scene-2026-10-07/ecrans-index.json` | au prochain re-mesurage de la série 6 (TD-1043 le déplace déjà) : y ajouter 152, 153 et les 4 neufs |
| **TD-1183** | La surface IA joueur n'a **aucune** `*.parcours.spec.ts` : le plancher sème en SQL et passe par `_test` ⇒ M1/M2 non prouvés par routes joueur | `ia_player_intel_purchase.spec.ts:115-156` | avec le premier lot back qui touche la surface (TD-1180) |

**Fichiers CHAUDS — lignes listées ici, écrites nulle part ailleurs** : `dettes-client1.md` (les 4
rangées + **TD-988 → FERMÉE**, citant ce design et le SHA du lot) · `docs_int/tech_debt_inventory.md`
(TD-1180, TD-1181, TD-1183) · `back.md` (une ligne pour TD-1180) · `error-codes.ts` et
`instruments_pins.spec.ts` : **rien** · `string_table.ts` : les 8 clés du §4, à la ratification de f2.

---

## 9. NON mesuré

- **Aucun corps réel d'achat capturé** : les 3 clés viennent du type et du `return`, pas d'une réponse
  vivante (G6 les tient par réflexion, pas par un corps).
- **Aucune bande autre que `silent`** observée sur un compte de démo.
- **Les 5 levées n'ont pas été provoquées** : leur chemin est **lu** (`envelope.interceptor.ts:224-244`
  → `codeForHttpStatus` → `renderError`), pas exécuté.
- **Aucun rendu Unity** : ni G8 ni aucune garde n'a tourné ; `RaycastAll` au centre est prescrit sur la
  foi du patron `F0_2c`, pas d'une exécution.
- **Les px du cadre neuf** ne sont pas mesurés (les 2 règles réemploient `.ac .st` et `.cta6`) ; aucun
  `mesurer-filets` lancé (TD-1043).
- **La locale EN** n'a pas été regardée sur ce pied (longueur de la note du prix dans `.note6`).
- **L'atelier bouge** : le compte de 172 et les 4 indices valent @454f4b6 et **doivent être
  re-mesurés** au moment de poser (péremption en tête).
- **Conflit avec le canon : aucun.** Rien n'est renommé, aucun tunable inliné, aucune migration
  ouverte, la réserve de districts n'est pas touchée.
