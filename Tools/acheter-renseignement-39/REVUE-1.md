# ㊴ Acheter du renseignement — REVUE ⊥ 1 · **NOT_APPROVED**

Cible : `Tools/acheter-renseignement-39/DESIGN.md` @bb3f866f (319 l., 25 720 o), lu par
`git show bb3f866f:<chemin>`. Relecteur ≠ auteur (V3), contexte neuf, **aucun test lancé**
(lecture + commandes statiques seulement).

Arbres de mesure (`git rev-parse` collé) :
```
client  /home/erutheone/project/mafia-unity-design-renseignement  bb3f866f  design/acheter-renseignement-39
back    /home/erutheone/project/mafia-cumul-1114                  44a645a286cbd3c982d500fe0a590230dd6d8c80
atelier /home/erutheone/project/atelier3d-mafia                   39818df6fe7f2c32ee0a07398e3cb81247eec51b  master
```

**Verdict : NOT_APPROVED — 4 BLOCKING, 7 MAJOR, 8 MINOR.**
Le design est honnête et bien mesuré sur le BACK (tout ce que j'ai re-compté y est exact, §C).
Les quatre BLOCKING sont tous **côté client**, et tous de la même nature : une valeur de retour, une
API de libellé ou un geste **déduits** d'un commentaire au lieu d'être lus dans le corps appelé
(§4.7 du socle : « suivre le pointeur jusqu'à la VALEUR »).

---

## A. BLOCKING

### B1 — `Repli.Etat` ne rend PAS la valeur servie « telle quelle » : G4 est insatisfiable

Le design l'affirme deux fois :

* `DESIGN.md:138` — « défaut = `Repli.Etat(band)` (patron **exact** de `ForensicResolvers.Phrase`,
  `:1198-1223` : *une bande inconnue s'affiche telle quelle*) »
* `DESIGN.md:236` (G4, contrôle positif) — « une 5ᵉ valeur `"inconnue"` ⇒ affichée **telle quelle**
  (`Repli.Etat`), jamais « personne ne le regarde » »

Le corps, lu :

```
$ sed -n '14,22p' Assets/Scripts/I18n/Repli.cs
15:        public static string EtatInconnu => Libelle.De("commun", "repli", "état inconnu");
...
20:        /// <summary>Le repli d'une BANDE : « — » si elle est absente, « état inconnu » si elle est présente hors domaine.</summary>
21:        public static string Etat(string valeurServie) => string.IsNullOrWhiteSpace(valeurServie) ? "—" : EtatInconnu;
```

`Repli.Etat("inconnue")` rend **« état inconnu »**, jamais `"inconnue"`. C'est d'ailleurs la règle
tranchée par f2 le 23/09, écrite en tête du même fichier (`Repli.cs:3-4`) : « un joueur ne voit
**JAMAIS** une valeur machine brute ».

Le design a recopié le **mauvais** des deux commentaires de `ForensicScreenController.cs` : le
résumé l.1195-1197 dit « s'affiche TELLE QUELLE », mais la ligne qui appelle réellement `Repli.Etat`
dit le contraire, à 25 lignes de là :

```
$ sed -n '1222p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
                default: return MafiaCleanCity.I18n.Repli.Etat(bande);   // hors domaine : le mot de la famille (atelier 28) ; absent : « — » ; jamais la valeur brute
```

**Conséquence code** : une garde G4 écrite d'après son contrôle positif (`Assert` que le texte rendu
vaut `"inconnue"`) est **ROUGE par construction**. Le coder n'a que deux issues, toutes deux
fausses : casser la garde, ou casser `Repli.Etat` (donc la règle f2 du 23/09).

**CLASSE** : 2 énoncés dans le design (`:138` et `:236`), 1 résolveur à spécifier
(`MotDeLaBande`), 1 contrôle positif à réécrire. Le contrôle juste est : une 5ᵉ valeur ⇒ **« état
inconnu »**, ≠ chacun des 4 mots.

---

### B2 — Mots 3-6 : une BANDE SERVIE se câble par `ParValeur`, jamais par `De` (⛔ explicite ×2)

`DESIGN.md:189` : « Clés du client : `Libelle.De("forensic", "<domaine>", "<FR>")` — **le FR EST le
slug** », appliqué aux 8 mots, dont les 4 valeurs de `ia_suspicion_band` (mots 3-6).

Le canon dit l'inverse, **deux fois**, dont une dans le fichier que le lot modifie :

```
$ sed -n '85,90p' Assets/Scripts/I18n/Libelle.cs
        /// <summary>⛔ LA CLÉ SE DÉRIVE DE LA VALEUR SERVIE, JAMAIS DU MOT AFFICHÉ (lot E, 2026-09-22). Pour
        /// une BANDE (valeur d'un domaine fermé que le back sert : `DISTRIBUTION_HUB`, `MAJOR`, `normal`),
        /// la clé est `domaine.role.slug(valeurServie)` — exactement la forme que le back a posée dans
        /// `string_table.ts` (`building.type.distribution_hub`). `De` ne convient pas : il dérive la clé
        /// du LITTÉRAL, donc d'un mot, et un mot traduit changerait la clé. Tant que la clé n'est pas
        /// servie, le REPLI (français, écrit par l'atelier) s'affiche — et il se COMPTE, comme dans `De`.</summary>

$ sed -n '733,737p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
        /// <summary>Item 0.6 — un littéral STATIQUE de ㊴ passe par `forensic.bloc.<slug>`, repli sur le littéral.
        /// ⛔ N'Y PASSE PAS : la BANDE SERVIE. `Phrase()` rend le mot du serveur tel quel quand il n'est pas reconnu — délibéré.</summary>
        private static string Lib(string litteral) =>
            MafiaCleanCity.I18n.Libelle.De("forensic", "bloc", litteral);
```

Le précédent maison, pour exactement la même forme (bande d'un domaine fermé servi) :

```
$ sed -n '1564p' Assets/Scripts/Operational/ChaineDAppro/ChaineDApproScreenController.cs
                case "silent": return MafiaCleanCity.I18n.Libelle.ParValeur("appro", "pression", "silent", "Rien ne bloque");
```

**Conséquence code** : `MotDeLaBande` écrit avec `De` pose dans `string_table.ts` (fichier CHAUD,
§9 du design) 4 clés dérivées du **mot français** —
`forensic.renseignement.personne_ne_le_regarde`… — au lieu des 4 clés dérivées de la **valeur
servie** — `forensic.renseignement.silent|watching|investigating|revealing`. Toute retouche du FR
(classe C ou ruling f2) périme silencieusement les 4 clés EN, sans un seul rouge.

**CLASSE** : 4 clés (mots 3-6). Les mots 1, 7, 8 sont des littéraux statiques : `De` y est correct.

---

### B3 — `.cta6` allumé en vue ACTEURS : un geste sans effet défini, dans une vue où la maquette ratifiée n'en porte aucun

`DESIGN.md:137` : « `RendrePied` : prix servi ⇒ pied dessiné dans **les deux** vues, `.cta6`
**allumé** via `PiedDEcran.Couleurs(Forme.Cta6, Etat.Allume)` + `Filets.Forensic.Cta6` ».
`DESIGN.md:121` (cadre 175) : « pied **dessiné** en vue acteurs, `.cta6` **allumé** […] libellé
`ACHETER DU RENSEIGNEMENT` ».

Trois mesures contre cet énoncé :

**(1)** Le cadre 156 — celui dont le design dit que 175 est « la copie » (`DESIGN.md:119`) — ne
contient **aucun** `.cta6` :

```
$ python3 -c "...  b = cadre[156] ...; print('cta6 count:', b.count('cta6'))"
cadre156 len 3957
  rg | renseignement
  rg | renseignement
  rg | renseignement
  pied |
  note6 | le renseignement s’achète
--- cta6 count in cadre156: 0
```

**(2)** La production dit la même chose — le CTA n'existe qu'en vue PISTES :

```
$ grep -n "boutonAcheter" Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
266:            boutonAcheter.gameObject.SetActive(Vue == VueDossier.Pistes);
420:        private RectTransform boutonAcheter;
689:            boutonAcheter = (RectTransform)cta.transform;
692:            Filets.Poser(boutonAcheter, DecorsDeScene.Filets.Forensic.Cta6Eteint);
```

`boutonAcheter` est un **`RectTransform`** : aucun `Button`, aucun `onClick`. Le design n'en ajoute
nulle part (le geste qu'il définit est par ligne, sur `.rg`).

**(3)** La note même de la maquette dit que ce bouton ne peut pas agir : `ForensicScreenController.cs:270`
— « sur un acteur, pas sur une piste ».

**Conséquence code** : le coder allume un bouton or, plein cadre, libellé « ACHETER DU
RENSEIGNEMENT », **sans destinataire et sans handler**. Un joueur qui clique n'obtient rien. C'est
exactement l'écran qui ment que le détecteur TD-891b protégeait — et que G0 prétend **remplacer** par
« le pied ne ment pas » (`DESIGN.md:226-229`).

Et la garde ne le rattrape pas : G2 n'asserte que « le `.cta6` porte `Etat.Allume` » (`:234`) — une
**couleur**, donc un **paramètre**, alors que `DESIGN.md:243` affirme « **(3)** G2/G3 assertent
l'**effet** (cliquable, rendu), pas le réglage ». Question (3) des huit : **non traitée** pour `.cta6`.

Trois issues possibles, toutes à trancher par le design, aucune par le coder : (a) le pied acteurs ne
porte que la note du prix, pas de CTA (= la maquette ratifiée) ; (b) le CTA reste **éteint** en
acteurs avec sa note « sur un acteur » ; (c) le CTA agit sur une **sélection** de ligne — ce qui est
un geste neuf, à dessiner.

---

### B4 — Mot 1 porte un trou `{montant}` et `Libelle.De` ne remplit aucun paramètre

`DESIGN.md:198` : mot 1 = `forensic.bloc.le_renseignement_coute_montant_par_acteur` / FR « le
renseignement coûte **{montant}** par acteur ». `DESIGN.md:189` câble tous les mots par
`Libelle.De(domaine, role, litteral)`. `DESIGN.md:137` : « note = mot 1 **avec le montant** ».

```
$ sed -n '59,81p' Assets/Scripts/I18n/Libelle.cs
        public static string De(string domaine, string role, string litteral)
        {
            if (string.IsNullOrEmpty(litteral)) return litteral;
            string slug = Slug(litteral);
            if (slug.Length == 0) return litteral;
            string cle = domaine + "." + role + "." + slug;
            NbAppels++;
            if (I18nCatalog.Connait(cle)) return I18nCatalog.Traduire(cle);
            ...
            return litteral;
        }
```

`De` n'a **pas de paramètre `parametres`** : ni `I18nCatalog.Traduire(cle)` ni le repli ne
remplissent le trou. Le pied afficherait littéralement `le renseignement coûte {montant} par acteur`.

Le précédent correct est dans le **même fichier**, pour la phrase à trou de Q5 :

```
$ sed -n '747,749p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
            return MafiaCleanCity.I18n.Libelle.Gabarit(DossierCalculs.CleDuTitreNomme, "le train de vie de {nom}",
                                                       new Dictionary<string, string> { ["nom"] = nom.Trim() });
```

**Conséquence code** : écrit tel que spécifié, G1 (« la note du pied contient
`Argent.DepuisCentimes("800000","fr")` **appelé** », `DESIGN.md:233`) est **ROUGE**. Il faut nommer
`Libelle.Gabarit` (ou `GabaritExigeant`, qui existe pour un trou **obligatoire**, `Libelle.cs:137`)
et le nom du trou (`montant`).

---

## B. MAJOR

### M1 — La clé du mot 7 est TRONQUÉE par rapport au slug que `Libelle.Slug` produit

L'algorithme, recopié (`Libelle.cs:165-176`) : minuscules, accents pliés, tout non-alphanumérique ⇒
`_` (collapsé), `Trim('_')`. Oracle Python de ce même algorithme sur les 7 FR :

```
OK  1 | declaree: forensic.bloc.le_renseignement_coute_montant_par_acteur | calculee: idem
OK  3 | declaree: forensic.renseignement.personne_ne_le_regarde           | calculee: idem
OK  4 | declaree: forensic.renseignement.on_le_regarde                    | calculee: idem
OK  5 | declaree: forensic.renseignement.un_dossier_est_ouvert_sur_lui    | calculee: idem
OK  6 | declaree: forensic.renseignement.ils_savent                       | calculee: idem
MISMATCH 7 | declaree: forensic.bloc.ce_que_vous_venez_d_apprendre_ne_sera_pas_redit
             | calculee: forensic.bloc.ce_que_vous_venez_d_apprendre_ne_sera_pas_redit_notez_le
OK  8 | declaree: forensic.bloc.personne_n_a_rien_a_dire_sur_lui          | calculee: idem
```

`DESIGN.md:204` déclare `…_ne_sera_pas_redit` ; `Lib("ce que vous venez d'apprendre ne sera pas redit
: notez-le")` demandera `…_ne_sera_pas_redit_notez_le`. Le lot back des mots (§9) poserait donc dans
`string_table.ts` une clé que le client **ne demandera jamais** : repli silencieux, compté dans
`NbReplis` mais jamais rouge, et l'EN du mot 7 n'arrive jamais au joueur (la classe « le bundle
résolu retombe sur l'anglais »).

### M2 — Le détecteur de TD-1180 vise la mauvaise route

`DESIGN.md:291` — fermeture : « clé **additive** sur `GET …/actors` » ; détecteur : « **G6** rougit
le jour où le corps porte une clé de plus ». Or G6 (`DESIGN.md:238`) épingle
`AchatRenseignementDto`, c'est-à-dire le corps du **POST** `…/actors/:ref/intel`. Une clé
`lastPurchasedBand` ajoutée au **GET** ne traverse jamais ce DTO : G6 resterait vert.
§4.12 du socle (« un différé porte un détecteur ») n'est donc pas tenu. Le détecteur juste est une
épingle sur l'ensemble de clés de `GetActeursResponseDto` (`ForensicDtos.cs:45-51`).

### M3 — Le contrôle positif de G6 ne peut pas rougir

`DESIGN.md:238`, contrôle : « un **corps** avec `suspicion_level` ⇒ la garde rougit ». `JsonUtility`
**ignore silencieusement** une clé non déclarée (c'est la prémisse même de la forme G, que le design
énonce correctement l.135). Ajouter `suspicion_level` au JSON ne change **rien d'observable** : la
garde reste verte. Question (4) des huit : non tenue pour G6.

Le précédent exploitable existe, par réflexion sur le TYPE :

```
$ sed -n '693p' Assets/Tests/PlayMode/ChaineDApproScreenPlayModeTests.cs
            string[] champs = System.Array.ConvertAll(typeof(SupplyChainRouteDto).GetFields(), f => f.Name);
```

⇒ le contrôle positif juste est « **ajouter un champ au DTO** ⇒ rouge », pas « ajouter une clé au
corps ».

### M4 — TD-1182 compte UNE instance là où la classe en a ≥ 5 fichiers, dont deux que ce lot écrit

`DESIGN.md:293` scope la dérive de numérotation au seul
`Tools/decor-de-scene-2026-10-07/ecrans-index.json`. Balayage de l'ancienne numérotation ㊴
(131-136 / 150 / 151) dans le worktree client :

```
22 ./Tools/juge-donnees/screen_b7/maquette-2026-09-06/rapport.md
17 ./Assets/Scripts/ShellContracts/DecorsDeSceneFilets.cs      ← le lot y ajoute Forensic.RgVif
 8 ./Assets/Scripts/Operational/Forensic/ForensicScreenController.cs  ← le lot le modifie
 8 ./Assets/Tests/PlayMode/PlanchesParEcranCapturePlayModeTests.cs
 4 ./Assets/Tests/PlayMode/ForensicScreenPlayModeTests.cs      ← le lot y ajoute G1-G6
 … (30 fichiers, 98 occurrences au total)
```

Dont, dans le fichier que §2.1 modifie :

```
$ sed -n '318,321p' Assets/Scripts/ShellContracts/DecorsDeSceneFilets.cs
            /// <summary>㊴ — cadres 131, 132, 133, 134, 135, 136, 150, 151 : 16 recette(s).</summary>
            ...
                public static readonly int[] Cadres = { 131, 132, 133, 134, 135, 136, 150, 151 };
```

Le lot écrirait « cadre 175 » dans `DecorsDeSceneFilets.cs` et `ForensicScreenPlayModeTests.cs` à
côté de « cadres 131…151 » pour le même écran : **deux millésimes de numérotation dans le même
fichier**. §5 du socle : « un correctif de revue porte le compte de la **CLASSE** sur toute la
population ». La dette doit nommer la population, ou le lot doit remettre à jour les deux fichiers
qu'il touche de toute façon.

### M5 — Le 404 ne se distingue pas d'un 422 ni d'un 500 : le mot 8 et l'extinction de ligne s'appliqueraient à tort

Le cadre 178 (`DESIGN.md:124`) : « cette ligne-là passe en `.rg` éteint » + mot 8. Le client spécifié
(`DESIGN.md:136`) ne lit que `RefusServi.Phrase(corps)`, qui rend `null` pour **toute** clé
générique :

```
$ sed -n '25,28p' Assets/Scripts/I18n/RefusServi.cs
        public static readonly string[] FamillesGeneriques =
        {
            "error.envelope.", "error.idempotency.", "error.http.", "error.internal.", "error.resource.", "error.validation.",
        };
```

404 (`error.resource.not_found`), 422 (`error.validation.*`) et 500 (`error.internal.*`) rendent donc
tous `null` ⇒ le même mot 8 « personne n'a rien à dire sur lui » et, si la règle du cadre 178 est
appliquée, la **même extinction définitive de la ligne** sur un simple 500 transitoire.

Le discriminant existe et le design ne le nomme pas :

```
$ sed -n '39,43p' Assets/Scripts/I18n/RefusServi.cs
        /// <summary>Le `code` du refus (`payload.error.code`) — c'est LUI qui discrimine, pas le statut : trois codes différents partagent
        /// le 409 ...
        public static string Code(string corps)
```

Par ailleurs §2.1 ne donne à `ConstruireLigneActeur` que `PrixDuRenseignementCents.HasValue &&
!parti` : ni l'extinction après 404, ni le remplacement de `.rg` par `.rgr` après achat (exigé par le
cadre 176 **et** par la falsifiable §3 « **2** `.rg` restent `interactable` ») n'y figurent.

### M6 — §1.2 se dit « mesuré ligne à ligne » et manque trois chemins de levée

`DESIGN.md:46` : « **Mesuré ligne à ligne dans le corps de la méthode** (`:185-331`) ». Le corps en
porte trois de plus que les deux listés :

```
$ sed -n '214,221p;281,285p;307,312p' .../ia-intel-purchase.service.ts
217:      throw new HttpException(`IA target ${targetId} not found`, HttpStatus.NOT_FOUND,);   ← 404 BRUT, pas ApiError
282:        throw new Error('lot/rebuild-sans-debit — TEST-ONLY forced failure ...');          ← 500
311:      throw new Error(`IaIntelPurchaseService.buyApproxBandReveal: insert returned no row ...`); ← 500
```

Les deux `Error` tombent dans la branche `else` du `GlobalExceptionFilter`
(`envelope.interceptor.ts:236-244`) ⇒ `INTERNAL_ERROR`, famille **générique** ⇒ cf. M5. Le 404 brut
rend bien `RESOURCE_NOT_FOUND` (`codeForHttpStatus(404)`, `error-codes.ts:731-732`), donc il est
inoffensif pour le client — mais il devait être **compté**.

### M7 — Les 2 règles CSS neuves ont la MÊME spécificité que la règle de base : seul l'ordre tranche, et le design ne dit pas où elles vont

`DESIGN.md:127` pose `.dos6 .rg.vif{border-color:#b08d3e;color:#f2c96b}` (3 classes ⇒ 0,3,0). La
règle existante :

```
$ sed -n '6843,6845p' ecrans-brennar-6.html
/* ── le geste par ligne, éteint ── */
.dos6 .ac .rg{flex:none;font:700 5.4px/1 'DejaVu Sans';letter-spacing:.12em;text-transform:uppercase;
  padding:4px 5px;border:1px solid #2a3648;color:#7a838d;background:#0a0e16}
```

`.dos6 .ac .rg` = 3 classes aussi (0,3,0), et elle pose `border` **et** `color`. Posée AVANT la
l.6845 (p. ex. dans le `<style>` principal, qui se ferme l.6177), la règle `.rg.vif` est **perdante**
et le cadre « allumé » rendrait un `.rg` **éteint** — la maquette que f2 ratifie montrerait le
contraire de ce qu'elle annonce. Le design doit écrire l'ancre d'insertion.

---

## C. Ce que j'ai re-mesuré et qui est EXACT (à ne pas re-litiger)

| affirmation du design | ma mesure |
|---|---|
| numérotation = index POSITIONNEL 0-BASÉ, 175 cadres, 141 = l.6196, 155-158 = l.6850/6853/6862/6865 | `python3` sur `class="cadre"` : `TOTAL 175`, `141 -> line 6196`, `155 -> 6850`, `156 -> 6853`, `157 -> 6862`, `158 -> 6865`. **EXACT** |
| cadre 141 = « Ce qui manque encore » de ㊴, L3 + L4 | extrait : `('L3','Dire le prix du renseignement','on achète sans savoir combien ; aucun champ ne le porte')` · `('L4','Dire ce que le renseignement a donné','la route retourne un résultat qu'aucune lecture ne conserve')`. **EXACT**, et `dettes-client1.md` TD-988 emploie la même numérotation (« cadres 155-158 », « cadre 141 ») |
| ⑯ = `[0,1,2,3]` (preuve de la convention) | `ecrans-index.json` : `["⑯","Daily Review `screen_11`",…,{"cadres":[0,1,2,3],…}]`. **EXACT** |
| `ecrans-index.json` ㊴ = `[131…136,150,151]`, périmé de 5 | **EXACT** (et ㊵ y est `[137…142]`, cohérent avec le décalage) |
| enum `ia_suspicion_band` = silent/watching/investigating/revealing | `0099_internal_affairs_targets.sql:40-45` recopié : `CREATE TYPE "ia_suspicion_band" AS ENUM ('silent','watching','investigating','revealing');`. **EXACT** (V15 tenu) |
| corps de l'achat = `{purchaseId, band, costCents}`, rien d'autre | `ia-intel-purchase.service.ts:121-134` (interface) et `:326-330` (`return`). **EXACT**. Enveloppe : `payload: { data }` (`envelope.interceptor.ts:148`) ⇒ `…Payload/Envelope` justes |
| 402 ⇒ clé SERVIE `error.payment.required` | chaîne complète relue : `HttpException(…, 402)` `:302-305` → `GlobalExceptionFilter` `:224-226` → `codeForHttpStatus(402)` = `'PAYMENT_REQUIRED'` (`error-codes.ts:719-720`) → `renderError` pose `user_facing_i18n_key: spec.user_facing_i18n_key` (`:168`) = `error.payment.required` (`:98-102`) → hors `FamillesGeneriques` ⇒ `RefusServi.Phrase` la rend. FR servi : `string_table.ts:6445-6446` « Ceci exige un achat qui n'a pas abouti. Finalisez-le pour continuer. ». **EXACT** |
| 404 générique ⇒ l'écran garde sa phrase | `RESOURCE_NOT_FOUND` `error-codes.ts:112-116`, `error.resource.` ∈ `FamillesGeneriques` ⇒ `Phrase` = null. FR servi = « Ce n'est plus là. » (`string_table.ts:6449-6450`), que G5 exige de **ne pas** montrer. **EXACT** |
| NI « déjà acheté » NI cooldown | `0101_ia_intel_purchases.sql` relu : PK + 2 FK + 2 `CREATE INDEX` **non uniques**, aucune contrainte d'unicité, aucune garde de temps dans `:185-331`. **EXACT** (TD-1181 fondée) |
| forme A : `revealed_band` 0 lecteur de production | mon propre `grep -rn "revealed_band" --include='*.ts'` : schéma (383,426,428,430), service (46,175,292 — commentaires + INSERT), `ia-test.controller.ts` (528,531,572,601). `iaIntelPurchase` n'est SELECTé qu'à `ia-test.controller.ts:617`. **0 SELECT de production. EXACT** |
| M1 = `lawyers.player_id` ou `recruitment_candidates.player_id` | `_hasReferentAccess` (`ia-target.service.ts:529-543`) : `lawyer` → `lawyers`, `clerk` → `recruitment_candidates`, deny-by-default sur les 3 types inertes. **EXACT** |
| `Argent.DepuisCentimes(chaîne, locale)` est le seul formateur | `Argent.cs:23-30` : signature `(string centimesServis, string locale)`, `decimal.Truncate`, `Montant` pose U+202F milliers **et** avant « € ». **EXACT** |
| `Filets.Forensic.Cta6` existe à `DecorsDeSceneFilets.cs:329` · `.dos6 .cta6` à l.6140-6143 · `.ac .st` réutilisable pour `.rgr` | **EXACT** les trois (`.dos6 .ac .st` l.6165 : `font:700 5.8px/1 'DejaVu Sans';letter-spacing:.11em;text-transform:uppercase`) |
| `RectMask2D` présent (G3 « sous le masque ») | `ForensicScreenController.cs:555`. **EXACT**, G3 est satisfiable |
| mot 2 REUSE `forensic.bloc.acheter_du_renseignement` | `string_table.ts:1681` : `'forensic.bloc.acheter_du_renseignement': 'Buy intelligence',`. **EXACT** |
| plage TD-1180..1189 libre | plus haut id existant dans `dettes-client1.md` = **TD-1080** ; `grep -rn "TD-118[0-9]"` ne trouve que le design lui-même. **LIBRE** |

**IDOR / authz** : rien à signaler. `resolveOwnedTarget` tourne **avant** le débit
(`ia-intel-purchase.service.ts:196-201`), la route ne prend jamais un `target_id`
(`internal-affairs.controller.ts:70-75`), `playerId` vient du JWT seul (`:90`), et
`rejectUnknownFields` + `enumField` gardent le corps (`:88,93`).
**V12** : rien à signaler non plus — débit et INSERT sont **tous deux** sur le `tx` de
`this.db.transaction` (`:259-298`), les deux lectures précédentes sont hors transaction mais ne sont
que des lectures.

---

## D. Les trois questions tranchées (pour qu'elles ne reviennent pas)

**1. L4 est-il un TROU ÉNORME ou une dette légitime ? ⇒ DETTE LÉGITIME.** La chaîne n'est pas morte :
la route rend la bande, l'écran la montre, le mot 7 **dit au joueur** qu'elle ne sera pas redite. La
prémisse qui porte le lot (« le résultat n'est relisible nulle part ») est **mesurée**, pas déduite —
je l'ai recomptée moi-même (§C). La maquette ratifiée formule L4 exactement ainsi (« la route
retourne un résultat qu'aucune lecture ne conserve ») : l'ouvrir demanderait une clé additive sur le
GET **plus** une `*.parcours.spec.ts` **plus** une revue back, c'est-à-dire un second lot, ce que le
ruling 11/11 (design proportionné) et §4.11 (option conservatrice, consignée) écartent. ⇒ TD-1180
tient — **sous réserve de M2** (son détecteur vise la mauvaise route).

**2. TD-1183 (atteignabilité non prouvée) est-il un doute qui changerait la décision (§4.12) ? ⇒ NON.**
La chaîne est comptée **par maillon** et aucun maillon n'est à zéro ; j'ai vérifié les deux maillons
critiques (M1 : les deux tables de référents ; M2 : `recordCorruptUse`). Ce qui manque est la
**preuve par routes joueur**, pas l'atteignabilité elle-même. Et le lot **n'ajoute aucune clé back**,
donc il n'ouvre aucune surface qu'une spec parcours devrait fermer. Résolu défavorablement, ce doute
ne changerait **aucune** décision de ce lot : il changerait celle du lot back de TD-1180. ⇒ dette, pas
BLOCKING.

**3. Proportionnalité (ruling 11/11) ? ⇒ SURDIMENSIONNÉ, sans conséquence.** 319 lignes / 25,7 Ko pour
un ticket qui ne touche **ni surface ni schéma neufs** (back 0 fichier, 0 migration, 4 fichiers
client). Le ruling demande « petit ticket = 1 page ». Ce n'est pas un finding — la densité de mesure
du §1 est précisément ce qui a rendu cette revue possible — mais §4 et §10 répètent §1 et §2 presque
intégralement et pourraient fondre de moitié.

---

## E. MINOR (8, consignés, aucun tour de revue)

1. `DESIGN.md:265` (checklist statique) cite `protocol/error-codes.ts:111-115` pour
   `RESOURCE_NOT_FOUND` ; le bloc réel est **:112-116** (§1.2 l.51 l'a juste). V15 : la checklist est
   justement l'endroit où l'ancre doit être exacte.
2. `#f2c96b` n'est jamais nommé par son **jeton client** : `DesignTokens.cs:253`
   `public Color hudMoneyGold;      // #f2c96b — --or-vif`. Le lot dessine `.rgr` dans cette couleur ;
   un littéral `Color` dans le code est ce que `LitterauxDeCouleurPlayModeTests` et la garde Palette
   mordent (cf. `JournalScreenController.cs:943` : « `#f2c96b` EST hudMoneyGold »).
3. `DESIGN.md:136` donne comme patron du POST « `ForensicClient` l. 49-70 » : c'est `GetActeurs`, un
   **GET**. `ForensicClient` n'a **aucune** mutation ni aucun `Idempotency-Key` posé (seulement
   l'idiome annoncé en tête, `:10`). Le vrai patron est ailleurs (`DailyReviewClient` /
   `ReputationClient`, nommés `:11`).
4. Mot 7 : l'espace avant « : » est un espace **ordinaire** (`0x20`), pas U+00A0 — contre la règle que
   le design pose lui-même `:193`. Mesure : `[… '0x74','0x20','0x3a','0x20','0x6e' …]`, et ni U+00A0
   ni U+202F nulle part dans la ligne 204. Le design exige par ailleurs « le FR du tableau **à
   l'octet** » comme repli (`:214`) : l'octet compte donc ici.
5. `ForensicResolvers` est déclaré **l.1086** (`public static class ForensicResolvers`), pas 1085
   (`DESIGN.md:130,138`) ; `DossierCalculs` l.865 est juste.
6. Mot 5 « un dossier est ouvert sur lui » voisine, **sur le même écran**, « Un dossier est ouvert »
   déjà servi pour la bande `flagged` (`ForensicScreenController.cs:1205`,
   `forensic.cran.un_dossier_est_ouvert`). Pas de collision de **clé** (rôles distincts), mais deux
   phrases quasi identiques pour deux sens différents. Classe C — à consigner, pas à traiter.
7. « Les 4 cadres s'AJOUTENT À LA FIN du fichier » (`DESIGN.md:115`) : le dernier `class="cadre"` est
   l.**7027**, suivi d'un `<aside>` (7030-7047) puis de trois `</div>` (7048, 7051) ; le fichier fait
   **7052** lignes. La fin du *fichier* n'est pas la fin de la *rangée* — l'ancre d'insertion doit
   être écrite (même remarque que M7 pour le CSS).
8. `DESIGN.md:55-57` : « la table n'en porte pas — […] n'a que la PK, deux FK et deux index non
   uniques ». Elle porte aussi `purchased_at timestamptz NOT NULL DEFAULT now()`
   (`0101_ia_intel_purchases.sql:28`) — précisément la colonne qui rendrait un cooldown **ou** une
   relecture de la dernière bande possibles **sans migration**. À dire dans TD-1180/TD-1181 : la
   fermeture est moins chère que le design ne le laisse croire.

---

## F. Auto-audit du verdict

J'atteste avoir **ouvert et lu le corps** de chaque chose que j'asserte ci-dessus, et non un
commentaire ou un design voisin : `Repli.cs` (26 l., entier), `Libelle.cs:55-124` et `:155-176`,
`Argent.cs` (45 l., entier), `RefusServi.cs` (116 l., entier), `ForensicClient.cs` (94 l., entier),
`ForensicScreenController.cs` (extraits bornés : 40-50, 108-118, 250-280, 355-395, 680-700, 732-775,
860-870, 1080-1095, 1190-1227), `ia-intel-purchase.service.ts:90-335`,
`internal-affairs.controller.ts` (113 l., entier), `envelope.interceptor.ts:150-260`,
`error-codes.ts:94-118` et `:715-745`, `ia-target.service.ts:460-555`, `ia-projection.service.ts:112-126`,
`ia.tunables.ts:150-165`, les deux migrations, `ecrans-brennar-6.html` (par extraction `python3`, pas
par lecture de terminal), `ecrans-index.json` (par `json.load`), `dettes-client1.md:48-58`.

Les **quatre** comptes qui décident sont passés par `python3` ou `$( )`, jamais par une sortie lue au
terminal (V2) : le nombre de cadres (175), la position des indices 141/155-158, les 7 slugs contre
les 7 clés déclarées, et le balayage de la classe TD-1182 (30 fichiers / 98 occurrences).

**Aucun test lancé** : ni Unity, ni E2E, ni docker, ni `tsc` (mandat de la revue).
Les attestations R4.1 que je n'ai **pas** pu vérifier, et que je ne couvre donc pas : la checklist
statique §7 du design est une liste de cases **à cocher au moment du code**, pas une mesure faite —
elle n'est pas opposable comme evidence aujourd'hui, et je ne l'ai pas comptée comme telle.

**Reste à faire pour APPROVED** : B1-B4 corrigés (ils sont tous les quatre locaux — une phrase de
design chacun, plus une décision produit pour B3), M1-M7 traités ou explicitement reclassés en dette
par l'auteur. Tour suivant : **delta + BLOCKING ouverts seulement**.
