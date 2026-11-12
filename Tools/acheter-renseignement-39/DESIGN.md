# ㊴ Acheter du renseignement — DESIGN v2 (lot client1)

Ferme **TD-988** (`Tools/juge-donnees/dettes-client1.md:53`) : cadre 141 de l'atelier, **L3 « Dire le
prix »** et **L4 « Dire ce que le renseignement a donné »**. Suite de TD-891 (prix servi, lu, non affiché).

Arbres : CLIENT `mafia-unity-design-renseignement` @a28cf6c1 · BACK `mafia-cumul-1114` @44a645a2
(lecture seule) · ATELIER `atelier3d-mafia` @39818df (lecture seule).

**v2 — corrections de la revue ⊥ 1 (`REVUE-1.md` @49302706).** Les 4 BLOCKING étaient une même classe :
*une valeur déduite d'un commentaire au lieu du CORPS de l'appelé*. J'ai **ré-ouvert le corps de chaque
fonction que ce design prescrit d'appeler** ; chaque prescription ci-dessous cite **sa ligne de corps**.

| appelé | ligne de **corps** relue | ce que le corps dit, et qui corrige v1 |
|---|---|---|
| `Repli.Etat` | `Repli.cs:21` `=> string.IsNullOrWhiteSpace(v) ? "—" : EtatInconnu;` + `:15` `EtatInconnu => Libelle.De("commun","repli","état inconnu")` | **jamais la valeur brute** ⇒ **B1** |
| `Libelle.De` | `Libelle.cs:59-81` : `string slug = Slug(litteral); cle = domaine+"."+role+"."+slug;` — **aucun paramètre** | clé dérivée du **mot**, pas de trou ⇒ **B2**, **B4** |
| `Libelle.ParValeur` | `Libelle.cs:91-105` : `string slug = Slug(valeurServie);` puis `return repli;` | clé dérivée de la **valeur servie**, le FR n'est que le **repli** ⇒ **B2** |
| `Libelle.Gabarit` | `Libelle.cs:117-135` : clé **explicite**, `I18nCatalog.Traduire(cle, parametres)`, repli `Remplir(repli, parametres)` | le seul qui remplit un trou ⇒ **B4** |
| `Libelle.Slug` | `Libelle.cs:165-176` : NFD, marques non espaçantes jetées, non-alphanumérique ⇒ `_` collapsé, `Trim('_')` | oracle Python rejoué sur **tous** les littéraux ⇒ **M1** |
| `RefusServi.Phrase` / `.Code` | `RefusServi.cs:109-114` (null si clé générique) · `:43-70` (lit `payload.error.code` au **1ᵉʳ niveau**) | le **code** discrimine, pas le statut ⇒ **M5** |
| `Argent.DepuisCentimes` | `Argent.cs:23-30` : `decimal.TryParse` d'une **chaîne**, `Truncate(c/100)`, puis `Montant` `:33-43` (U+202F milliers **et** avant « € ») | inchangé (revue : EXACT) |
| `PiedDEcran.Couleurs` / `.StylerLeBouton` | `PiedDEcran.cs:30-43` (tuple fond/cerne/libellé) · `:59-66` (pose les 3, **ne change ni taille ni mise en page**) | une **couleur**, jamais un geste ⇒ **B3** |
| `boutonAcheter` | `ForensicScreenController.cs:420` (`RectTransform`), `:689`, `:266` (`SetActive(Vue == Pistes)`) | **aucun `Button`, aucun `onClick`** ⇒ **B3** |
| le seul `Button` de ㊴ | `ForensicScreenController.cs:517` `fenPorte = porte.AddComponent<Button>();` `:520` `fenPorte.onClick.AddListener(Basculer);` | le patron du geste, **dans le fichier même** |
| `ClientHttp.Idempotent` | `ClientHttp.cs:37` (rend la clé émise ; garde de classe : **0 littéral d'en-tête** hors de ce fichier) | ⇒ MINOR 3 |

---

## 1. Le problème, mesuré

| | mesuré | où |
|---|---|---|
| prix SERVI | `{ actors, intelCostCents }` | `internal-affairs.controller.ts:63,66` @44a645a2 |
| prix LU | `intelCostCents` → `PrixServiCents` → `PrixDuRenseignementCents` | `ForensicDtos.cs:48-50` ; `ForensicScreenController.cs:45,112` |
| **non affiché**, geste **éteint** | `RendrePied` n'écrit aucun montant ; `.cta6.eteint` ; `.rg` non cliquable | `ForensicScreenController.cs:258-271`, `:692`, `:370-382` |
| détecteur en place | « aucun montant affiché » | `ForensicScreenPlayModeTests.cs:1011-1012` |
| valeur du prix | `internal_affairs.intel_purchase_cost_cents`, env `IA_INTEL_PURCHASE_COST_CENTS`, **800000 ¢** | `ia.tunables.ts:155-161` |

### 1.1 Ce que rend l'achat (L4) — corps RÉEL

`POST /v1/me/internal-affairs/actors/:ref/intel`, corps `{ actor_type }`
(`internal-affairs.controller.ts:76`). Réponse, **trois clés** (`ia-intel-purchase.service.ts:121-134`
et le `return` `:326-330`) : `{ purchaseId, band, costCents }`.

- **`band` est une BANDE** (R2.2 tenu par le serveur : `suspicionLevelToBand` `:100-110` consomme le
  flottant et le jette). Domaine **RECOPIÉ de la migration**
  `0099_internal_affairs_targets.sql:40-45` : `('silent','watching','investigating','revealing')`.
- **`costCents`** : seul scalaire, valeur de transaction (DD-P5, `:129-133`).

### 1.2 Les refus — **cinq** levées dans le corps `:185-331` (M6 : v1 en comptait deux)

| ligne | levée | code servi | famille | ce que l'écran en fait |
|---|---|---|---|---|
| `:198` | `ApiError('RESOURCE_NOT_FOUND')` (acteur non possédé **ou** aucune ligne de soupçon) | `RESOURCE_NOT_FOUND` 404 (`error-codes.ts:112-116`) | **générique** | mot 8 **+ extinction de la ligne** |
| `:217` | `HttpException(…, NOT_FOUND)` **brut** (ligne disparue entre deux lectures) | idem, via `codeForHttpStatus(404)` | **générique** | idem — même code, donc même traitement, **compté** |
| `:302` | `HttpException(…, PAYMENT_REQUIRED)` | `PAYMENT_REQUIRED` 402 (`:98-102`) | **servie** | la **phrase servie** (`RefusServi.Phrase`), **rien ne s'éteint** |
| `:282` | `Error` TEST-ONLY (injecteur de faute) | `INTERNAL_ERROR` 500 (branche `else`, `envelope.interceptor.ts:236-244`) | **générique** | phrase d'écran « pas de réponse », **rien ne s'éteint** |
| `:311` | `Error` défensive (INSERT sans ligne) | idem | **générique** | idem |

⇒ **Le code discrimine, pas le statut** (`RefusServi.Code`, corps `:43-70`). `RefusServi.Phrase` rend
`null` pour **toutes** les familles génériques (`:25-28`) : 404, 422 et 500 se ressembleraient sinon.
⇒ **Ni « déjà acheté » ni cooldown** : `0101_ia_intel_purchases.sql:20-37` n'a que la PK, 2 FK et 2
index **non uniques**, et aucune garde de temps dans `:185-331`. ⚠️ La table porte **`purchased_at
timestamptz NOT NULL DEFAULT now()`** (`:28`) : un cooldown **ou** la relecture de la dernière bande
sont possibles **sans migration** (MINOR 8 — dit dans TD-1180 et TD-1181).

### 1.3 Le résultat est-il RELISIBLE ? **NON** — forme A

`revealed_band` : **0 SELECT de production** (schéma + commentaires + l'INSERT `:292` ;
`iaIntelPurchase` n'est relu qu'à `ia-test.controller.ts:617`). `listActorStatuses` ne rend que
`{actorRef, actorType, status}` (`ia-projection.service.ts:118-122`) ; `ia-admin.controller.ts`
n'expose aucune lecture d'achat. La maquette le disait déjà (cadre 141 L4 : « *la route retourne un
résultat qu'aucune lecture ne conserve* »). ⇒ **Le lot n'ouvre pas cette lecture** : la bande vit dans
la session, **le mot 7 le dit au joueur**, TD-1180 la porte.

### 1.4 Préconditions comptées PAR MAILLON (V18)

| # | précondition | écrivains de production | geste joueur |
|---|---|---|---|
| M1 | le joueur possède le référent | **1** `legal-case.repository.ts:89` (`lawyers`) · **1** `recruitment.repository.ts:158` (`recruitment_candidates`) — exactement les 2 tables de `_hasReferentAccess` (`ia-target.service.ts:529-543`) | embauche d'avocat · tirage de candidats |
| M2 | une ligne `internal_affairs_targets` | **1** écrivain `_getOrCreateTarget` `:519`, **1** appelant `recordCorruptUse` `:323` | **2** appelants de production : `handleTier3LawyerUsed` `:205` (← `Tier3LawyerUsedEvent`, `lawyer.service.ts:487-497`, tiré par `POST /v1/me/legal/cases/:id/payoff`) · `recruitment-quest.service.ts:358` |
| M3 | `cash_cents >= 800000` | ≥ 10 repositories | la boucle d'argent |
| M4 | la route | vivante, plancher `ia_player_intel_purchase.spec.ts` | — |

⇒ **Aucun maillon à zéro.** L'atteignabilité n'est pas **prouvée par routes joueur** (le plancher sème
en SQL et passe par `/v1/_test/distribution/mark-caught`, `:115-156`) : **TD-1183**, dette, pas
bloquant (tranché par la revue §D.2).

---

## 2. Le changement

### 2.1 Le GESTE (B3 — issue (a) : la maquette ratifiée)

**Mesure qui tranche** : le cadre 156, dont v1 disait que le cadre neuf est « la copie », ne contient
**aucun `.cta6`** ; `boutonAcheter` est un `RectTransform` sans `Button` et n'est actif qu'en vue
PISTES (`:266`, `:420`, `:689`). ⇒ **v1 allumait un bouton sans destinataire : retiré.**

| vue | pied | geste |
|---|---|---|
| **PISTES** | `.cta6` reste **ÉTEINT** (aucun `Button` ajouté, aucune couleur changée), note = clé **DÉJÀ SERVIE** `forensic.bloc.sur_un_acteur_pas_sur_une_piste_on_n_achete_pas_un_dossier` (`string_table.ts:1682`) — la note « éteint : le prix n'est pas servi » est fausse et part | aucun |
| **ACTEURS** | pied **dessiné**, **sans `.cta6`** : la seule note du prix (mot 1) | **le `.rg` de chaque ligne** devient un `Button` |

**Le geste, en entier** (patron `fenPorte`, même fichier `:517,:520`) :
`rg.AddComponent<Button>()` ; `onClick.AddListener(() => StartCoroutine(Acheter(a.actorRef, a.actorType)))`.
`interactable` = `PrixDuRenseignementCents.HasValue && !parti && !achatEnVol && !BandesAchetees.ContainsKey(actorRef)`.

| état | ce que l'écran fait |
|---|---|
| **pendant** | `achatEnVol = true` ⇒ **tous** les `.rg` passent `interactable = false` (un achat à la fois) ; le `.rg` cliqué garde son libellé |
| **après (200)** | `BandesAchetees[actorRef] = band` ; la ligne porte `.rgr` — **le mot de la bande** — **à la place** du `.rg` ; le pied ajoute le mot 7 ; **aucun rechargement** du GET (il ne rendrait rien de neuf, §1.3) |
| **refus `PAYMENT_REQUIRED`** | `.pann` porte `RefusServi.Phrase(corps)` ; la ligne **reste cliquable** |
| **refus `RESOURCE_NOT_FOUND`** (les deux levées) | `.pann` porte le **mot 8** ; **cette ligne-là** passe en `.rg` éteint, définitivement pour la session |
| **tout autre code** (422, 500, réseau) | `.pann` porte la clé **DÉJÀ SERVIE** `forensic.bloc.on_n_a_pas_eu_de_reponse_ce_n_est_pas_tout_va_bien_c_est_on_ne_sait_pas` (`string_table.ts:310`) ; **rien ne s'éteint** |

### 2.2 Fichiers touchés — COMPTÉS

**ATELIER — 1 fichier, 4 cadres neufs** (`ecrans-brennar-6.html`)

Numérotation = **index POSITIONNEL 0-BASÉ** des `class="cadre"` (convention prouvée par
`ecrans-index.json`, ⑯ = `[0,1,2,3]`), vérifiée **identique** à @8f59cf9 et @39818df : cadre **141** =
« Ce qui manque encore » de ㊴ (l. 6196), **155-158** = les quatre ㊴ (l. 6850/6853/6862/6865), total
**175** (indices 0..174). ⇒ confirmé par la revue ⊥ (§C).

**Ancre d'insertion, écrite** (MINOR 7) : un bloc neuf
`<!-- ═══ ㊴ ACHETER DU RENSEIGNEMENT ═══ -->` + `<style>` + `<div class="rangee">` + `<aside>`,
inséré **après la l. 7049** (`<!-- ═══ fin ㉚ … ═══ -->`) et **avant la l. 7051** (le `</div>` final),
produit par un poseur, comme `generateur-dossier-bascule.py` (nommé l. 6849). ⇒ indices **175-178**,
**rien n'est renuméroté**.

| idx | étiquette | ce qu'il montre |
|---|---|---|
| 175 | `㊴ · le renseignement — le prix est servi, le geste s'ouvre` | pied dessiné en vue acteurs, **note du prix seule** (mot 1) ; chaque `.ac` non `parti` porte `.rg.vif` |
| 176 | `㊴ · le renseignement — après l'achat : ce qu'il a donné` | la ligne achetée porte `.rgr` (mot de la bande) **à la place** du `.rg` ; pied = mot 1 + mot 7 |
| 177 | `㊴ · le renseignement — refusé : pas assez d'argent` | `.pann` rouge portant la **phrase SERVIE** du 402 ; toutes les lignes restent `.rg.vif` |
| 178 | `㊴ · le renseignement — refusé : rien à révéler sur cet acteur` | `.pann` orange + mot 8 ; **cette ligne** en `.rg` éteint, les autres `.rg.vif` |

**CSS neuf, 2 règles**, dans le `<style>` du bloc neuf (M7) — **spécificité rendue gagnante par
construction**, pas par l'ordre : la règle de base est `.dos6 .ac .rg` (3 classes, 0,3,0 ;
l. 6844-6845, elle pose `border` **et** `color`), les neuves portent **4** classes (0,4,0) :
`.dos6 .ac .rg.vif{border-color:#b08d3e;color:#f2c96b}` ·
`.dos6 .ac .rgr{flex:none;font:700 5.8px/1 'DejaVu Sans';letter-spacing:.11em;text-transform:uppercase;color:#f2c96b}`
(valeurs de `.dos6 .ac .st` l. 6165 et de `.dos6 .cta6` l. 6140-6143 — **aucune teinte neuve**).

**CLIENT — 4 fichiers** (`DossierCalculs` l. 865 et `ForensicResolvers` l. **1086** vivent *dans*
`ForensicScreenController.cs` : pas un fichier de plus)

| fichier | changement |
|---|---|
| `…/Forensic/ForensicDtos.cs` | **+1 DTO** `AchatRenseignementDto { purchaseId, band, costCents }` + `…Payload/Envelope` : **les 3 clés servies, et rien d'autre** (forme G) |
| `…/Forensic/ForensicClient.cs` | **+1 coroutine** `AcheterRenseignement(bearer, actorRef, actorType, onOk, onRefus)` — patron **`ReputationClient.DeclareHouseRule`** (`ReputationClient.cs:147`+ : `new UnityWebRequest(url, kHttpVerbPOST)`, `UploadHandlerRaw`, `ClientHttp.Json` / `.Idempotent` / `.Authentifier` / `.Delai`), **jamais** un littéral d'en-tête (garde `ClientHttpPlayModeTests` G1, `ClientHttp.cs:9-15`) ; sur échec : `DernierCodeDeRefus = RefusServi.Code(corps)` **et** `DernierePhraseDeRefus = RefusServi.Phrase(corps)` ; `RequetesEmises++` avant l'envoi |
| `…/Forensic/ForensicScreenController.cs` | `RendrePied` : §2.1 · `ConstruireLigneActeur` : `.rg` → `Button` + `.rgr` après achat + extinction après 404 · `+BandesAchetees`, `+achatEnVol`, `+PhraseDeRefus` · `ForensicResolvers` (l. 1086) **+1 résolveur** `MotDeLaBande` (§5) |
| `ShellContracts/DecorsDeSceneFilets.cs` | **+1 recette** `Forensic.RgVif` recopiée du CSS du cadre 175, à côté de `Forensic.Rg` ; **et** mise à jour de `Forensic.Cadres` (M4, §9) |

**Format monétaire — RECOPIÉ** : `Argent.DepuisCentimes` (`Argent.cs:23-30`), **seul formateur**, gardé
par `ArgentPlayModeTests.A3`. Il prend une **chaîne** :
`Argent.DepuisCentimes(PrixDuRenseignementCents.Value.ToString(CultureInfo.InvariantCulture), locale)`.
**Couleurs par jeton, jamais par littéral** (MINOR 2) : `#f2c96b` = `DesignTokens.Current.hudMoneyGold`
(`DesignTokens.cs:253`), `#b08d3e` = `hudHairlineGold`.

**BACK — 0 fichier.** Le prix est servi, le résultat est servi ; la seule chose manquante est la
**relecture** (§1.3), qui demanderait une clé additive **plus** une `*.parcours.spec.ts` **plus** une
revue back ⇒ hors lot (option conservatrice, §4.11), **TD-1180**. Aucune migration : plage 0215-0219
**non entamée**. La réserve de districts n'est pas sollicitée.

---

## 3. La falsifiable

Vue ACTEURS, roster de 4 (3 vivants + 1 `gone`), `intelCostCents = 800000` servi : le pied est dessiné,
sa note contient **exactement** la chaîne rendue par `Argent.DepuisCentimes("800000", "fr")`
— **comparée à l'appel, jamais à un littéral** — et **3** `.rg` sont `interactable` (jamais 4).
Un clic sur l'un d'eux porte `RequetesEmises` à **+1 exactement** ; sur le corps
`{"purchaseId":"…","band":"watching","costCents":800000}`, cette ligne porte `.rgr` avec le mot de
`watching`, et **2** `.rg` restent `interactable`.
**Contrôle positif** : `prixServiCents = null` ⇒ **0** `interactable`, aucun montant, et
`RequetesEmises` **inchangé** après un clic sur chaque ligne.

---

## 4. Les MOTS joueur — à ratifier par f2

Deux mécaniques, et **le corps décide laquelle** : un **littéral statique** passe par `Libelle.De`
(clé = `Slug(litteral)`, `Libelle.cs:59-81`) ; une **BANDE SERVIE** passe par `Libelle.ParValeur`
(clé = `Slug(valeurServie)`, `:91-105`, ⛔ explicite `:85-90` ; précédent maison
`ChaineDApproScreenController.cs:1564`) ; un **trou** passe par `Libelle.Gabarit` (clé explicite,
`:117-135` ; précédent `ForensicScreenController.cs:747-749`). **Toutes les clés ci-dessous sont
calculées par un oracle Python de `Libelle.Slug:165-176`**, pas écrites à la main (M1).
Typographie : apostrophe ’ · U+00A0 avant « : » · U+202F avant « ? » et « ; ».

| # | mécanique | clé | FR (repli, à l'octet) | EN (généré) |
|---|---|---|---|---|
| 1 | `Gabarit` (trou `montant`) | `forensic.bloc.le_renseignement_coute_montant_par_acteur` | le renseignement coûte {montant} par acteur | intel costs {montant} per player |
| 2 | **REUSE servi** | `forensic.bloc.acheter_du_renseignement` (`string_table.ts:1681`) | — | `Buy intelligence` (servi) |
| 3 | `ParValeur("forensic","renseignement","silent", …)` | `forensic.renseignement.silent` | personne ne le regarde | nobody’s looking at him |
| 4 | `ParValeur(…,"watching", …)` | `forensic.renseignement.watching` | on le regarde | they’re watching him |
| 5 | `ParValeur(…,"investigating", …)` | `forensic.renseignement.investigating` | un dossier est ouvert sur lui | a file is open on him |
| 6 | `ParValeur(…,"revealing", …)` | `forensic.renseignement.revealing` | ils savent | they know |
| 7 | `De` | `forensic.bloc.ce_que_vous_venez_d_apprendre_ne_sera_pas_redit_notez_le` | ce que vous venez d’apprendre ne sera pas redit : notez-le *(l'espace avant « : » est **U+00A0**, octet vérifié `0xa0`, pas `0x20` ; `Slug` le plie en `_`, la clé est inchangée)* | what you just learned won’t be repeated: write it down |
| 8 | `De` | `forensic.bloc.personne_n_a_rien_a_dire_sur_lui` | personne n’a rien à dire sur lui | nobody has anything to say about him |

**REUSE, donc PAS demandés à f2** : la phrase du **402** (`error.payment.required`,
`string_table.ts:6445`) · la note des **pistes**
(`forensic.bloc.sur_un_acteur_pas_sur_une_piste_on_n_achete_pas_un_dossier`, `:1682`) · la phrase de
**tout autre refus** (`forensic.bloc.on_n_a_pas_eu_de_reponse_…`, `:310`). Les trois clés ont été
**recalculées par l'oracle** et tombent exactement sur les clés servies.
⚠️ Le mot 5 voisine « Un dossier est ouvert » (`forensic.cran.un_dossier_est_ouvert`,
`ForensicScreenController.cs:1205`) : rôles distincts, **aucune collision de clé** ; deux phrases
proches sur le même écran = **classe C consignée**, arbitrage de f2 avec les mots (MINOR 6).

**Lignes à ajouter à `string_table.ts`** (fichier CHAUD — **listées ici, écrites nulle part ailleurs**,
par le lot back des mots, bloc ㊴, EN+FR) : les clés **1, 3, 4, 5, 6, 7, 8**. Le client les câble avec
le FR du tableau **à l'octet** comme repli, inscrit en `DetteDatee` tant que la pile ne les sert pas
(patron ㉚/TD-1042).

---

## 5. Les gardes

Dans `ForensicScreenPlayModeTests.cs`, catégorie `ScreenB7`, par `MonterEcran()` + `RendrePourTest(...)`
(aucun réseau ; l'achat est joué par un corps fabriqué).

**G0 — le détecteur TD-891b est REMPLACÉ, pas supprimé** (§5 du socle) : `:1011-1012` (« aucun montant
affiché ») ne peut être satisfait qu'en cassant ce qu'il protège. Ce qu'il protégeait — *le pied ne
ment pas* — devient **G1** ; sa branche « prix absent » (`:989-1002`) est **conservée telle quelle**.

| garde | ce qu'elle asserte | contrôle positif |
|---|---|---|
| **G1** le prix | la note du pied **contient** le retour de `Argent.DepuisCentimes("800000","fr")` **appelé** ; plus aucune note « le prix n'est pas servi » | prix `null` ⇒ la note d'avant revient, aucun montant |
| **G2** l'**EFFET** du geste | un clic sur un `.rg` allumé porte `RequetesEmises` à +1 et pose `BandesAchetees[ref]` | prix `null` ⇒ `.rg` non `interactable` **et** `RequetesEmises` **inchangé** après un clic sur chacune des 4 lignes |
| **G3** structurelle | chaque `.rg` allumé a son `Image` **et** son `CanvasRenderer` ; `.rgr` est un `MaskableGraphic` sous le `RectMask2D` (`ForensicScreenController.cs:555`) | retirer le `CanvasRenderer` d'un `.rg` ⇒ rouge |
| **G4** la bande | les **4** valeurs de l'enum rendent **4 mots distincts**, aucun égal à la valeur servie | une 5ᵉ valeur `"inconnue"` ⇒ **« état inconnu »** (`Repli.Etat` `:21` → `EtatInconnu` `:15`), ≠ chacun des 4 mots **et** ≠ `"inconnue"` |
| **G5** le refus discriminé | corps 402 ⇒ `.pann` = phrase **servie**, les 3 `.rg` **restent** `interactable` · corps 404 ⇒ `.pann` = mot 8, **2** restent · corps 500 ⇒ `.pann` = « pas de réponse », **3** restent | corps 402 **sans** `user_facing_i18n_key` ⇒ l'écran garde sa phrase (aucun `message` de dev affiché) |
| **G6** ensemble de clés du **POST** | `typeof(AchatRenseignementDto).GetFields()` = **exactement** `{purchaseId, band, costCents}` (réflexion, patron `ChaineDApproScreenPlayModeTests.cs:693`) | **ajouter un champ au DTO** ⇒ rouge (M3 : ajouter une clé au **corps** ne rougit pas — `JsonUtility` la jette en silence, c'est la forme G) |
| **G7** ensemble de clés du **GET** — détecteur de TD-1180 (M2) | `typeof(GetActeursResponseDto).GetFields()` = exactement `{actors, intelCostCents}` (`ForensicDtos.cs:45-51`) | ajouter `lastPurchasedBand` au DTO ⇒ rouge : **c'est le jour où TD-1180 se ferme** |

**Les huit questions (§5 du socle), G1-G7** : **(1)** l'événement est « prix servi », « clic »,
« corps d'achat », « corps de refus », et chaque garde voit sa classe (chaîne, compte, enum, code,
champs du type) · **(2)** le monde dégénéré « aucun acteur » est **exclu** par l'anti-vacuité (roster de
4 dont 1 `gone`) · **(3)** G2 asserte l'**EFFET** (une requête part, une bande se pose), jamais une
couleur — c'est la correction de B3 · **(4)** chaque garde a son contrôle positif ci-dessus, et la
cible `gone` est **inerte** (jamais de `.rg`) · **(5)** on asserte la **valeur d'une clé présente** (le
mot, le montant, le compte d'`interactable`), jamais une absence seule · **(6)** dimensionné : 3+1 ⇒
« 3 et pas 4 » et « 2 après un achat » discriminent · **(7)** uniquement les objets **actifs**
(`GetComponentsInChildren<T>(false)`, patron `:973-976`) · **(8)** les deux comptes comparés sont sur
la **même clé** (`RequetesEmises` avant/après ; `.rg` par `actorRef`).

**Spec parcours back : AUCUNE** — le lot n'ajoute aucune clé servie.

---

## 6. Statiques à cocher (V14) — aucun E2E, aucun gate

- [ ] `python3 Tools/typecheck-hors-porte.py --tout`, `--frais` par assembly, puis **`--controle`** (faute injectée qui DOIT rougir).
- [ ] Les **4** valeurs du `switch` de `MotDeLaBande` recopiées de `0099_internal_affairs_targets.sql:40-45`.
- [ ] Les **3** clés d'`AchatRenseignementDto` recopiées de `ia-intel-purchase.service.ts:121-134`.
- [ ] Les **2** codes de refus recopiés de `error-codes.ts:98-102` et `:112-116`.
- [ ] Les **8** clés du §4 re-calculées par l'oracle `Libelle.Slug` **au moment du code**, contre le littéral réellement écrit (y compris l'U+00A0 du mot 7).
- [ ] `grep` : **0** littéral `#f2c96b`/`#b08d3e` ajouté dans `Assets/Scripts` (jetons seulement) ; **0** littéral d'en-tête hors `ClientHttp.cs`.
- [ ] G1-G7 verts + chaque contrôle positif rouge **une fois**, sortie collée.

---

## 7. Deviations

1. **La bande achetée n'est pas persistée** (ni `PlayerPrefs`, ni rechargement) : persister
   fabriquerait une vérité que le serveur ne confirme pas. Le mot 7 le dit au joueur. ⇒ TD-1180.
2. **Le GET n'est pas rejoué après l'achat** : il ne rendrait rien de neuf (§1.3), et il effacerait la
   bande affichée.
3. **Un achat à la fois** (`achatEnVol`) : conservateur, évite deux débits concurrents côté joueur.
4. **4 cadres, pas 5** : l'état « après rechargement » est dit par le mot 7, pas dessiné. Classe C si
   f2 veut son cadre.
5. **Les cadres vont au bout de la dernière rangée** (ancre §2.2) : préserver la numérotation
   positionnelle prime sur le regroupement visuel. C'est l'usage de ㉚.

---

## 8. Dettes neuves (plage TD-1180..1189, prise à partir de 1180)

| id | constat | ancre | fermeture |
|---|---|---|---|
| **TD-1180** | **Forme A** : `revealed_band` a **0 lecteur de production** ⇒ une bande achetée n'est relisible par aucune route joueur. ⚠️ `purchased_at` existe déjà (`0101…sql:28`) : servir la dernière bande ne demande **aucune migration** | `ia-intel-purchase.service.ts:287-295` ; `ia-projection.service.ts:118-122` @44a645a2 | clé **additive** sur `GET …/actors` + `*.parcours.spec.ts`. **Détecteur : G7** (épingle sur `GetActeursResponseDto`) — elle rougit le jour où le DTO prend la clé |
| **TD-1181** | L'achat est **répétable et repaie** : ni unicité `(player_id, target_id)` ni cooldown (`0101…sql:20-37` : PK + 2 FK + 2 index non uniques ; aucune garde dans `:185-331`). `purchased_at` rendrait un cooldown possible sans migration | `ia-intel-purchase.service.ts:185-331` | arbitrage produit f2 ; si refus voulu : garde back + mot |
| **TD-1182** | La numérotation 0-basée des cadres **dérive à chaque insertion**, et l'ancienne numérotation ㊴ (131-136/150/151) survit **en population** : mon balayage (motif strict : une ligne portant à la fois un `13x` et un `15x`) = **11 fichiers / 28 occurrences** ; le balayage plus large de la revue ⊥ = 30 fichiers / 98. Le lot **remet à jour les 2 fichiers qu'il touche de toute façon** (`DecorsDeSceneFilets.cs:318,321` → `{136…141,155,156,157,158}` + les 4 neufs ; `ForensicScreenPlayModeTests.cs`) ; **le reste de la population est la dette** | `DecorsDeSceneFilets.cs:318-321` ; `ecrans-index.json` (㊴ `[131…136,150,151]`) | au prochain re-mesurage de la série 6 (TD-1043 le déplace déjà) |
| **TD-1183** | La surface IA joueur n'a **aucune** `*.parcours.spec.ts` : le plancher sème en SQL et passe par `_test` ⇒ M1/M2 ne sont pas prouvés par routes joueur | `ia_player_intel_purchase.spec.ts:115-156` | avec le premier lot back qui touche la surface (TD-1180) |

**Fichiers CHAUDS — lignes listées ici, écrites nulle part ailleurs** : `dettes-client1.md` (les 4
rangées + **TD-988 → FERMÉE**, citant ce design et le SHA du lot) · `docs_int/tech_debt_inventory.md`
(TD-1180, TD-1181, TD-1183) · `back.md` (une ligne pour TD-1180 : « ㊴ relire une bande achetée »,
maillon de `GET …/actors`, avec sa falsifiable) · `error-codes.ts` et `instruments_pins.spec.ts` :
**rien** · `string_table.ts` : les 7 clés du §4, à la ratification de f2.

---

## 9. NON mesuré

- **Aucun corps réel d'achat capturé** : les 3 clés viennent du type et du `return`, pas d'une réponse
  vivante — la forme G n'est fermée que sur la foi du code (G6 la tient par réflexion, pas par un corps).
- **Aucune bande autre que `silent`** observée sur un compte de démo.
- **Le 402, le 404 brut `:217` et les deux `Error`** n'ont pas été provoqués : leur chemin est **lu**
  (`envelope.interceptor.ts:224-244` → `codeForHttpStatus` → `renderError`), pas exécuté.
- **Les px du cadre neuf ne sont pas mesurés** : les 2 règles réemploient `.ac .st` et `.cta6` du même
  fichier ; aucun `mesurer-filets` lancé (TD-1043 explique pourquoi un re-mesurage déplacerait d'autres écrans).
- **La locale EN** n'a pas été regardée sur ce pied (longueur de la note du prix).
- **Conflit avec le canon : aucun.** Rien n'est renommé, aucun tunable inliné, aucune migration
  ouverte, la réserve de districts n'est pas touchée.
