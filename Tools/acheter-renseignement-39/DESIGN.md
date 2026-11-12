# ㊴ Acheter du renseignement — DESIGN (lot client1)

Ferme **TD-988** (`Tools/juge-donnees/dettes-client1.md:53`) et le reste du cadre 141 de l'atelier :
**L3 « Dire le prix du renseignement »** et **L4 « Dire ce que le renseignement a donné »**.
Suite de TD-891 (prix servi, lu, non affiché).

Arbres de mesure : CLIENT `mafia-unity-design-renseignement` @a28cf6c1 · BACK `mafia-cumul-1114`
@44a645a2 (lecture seule) · ATELIER `atelier3d-mafia` @39818df (lecture seule).

---

## 1. Le problème, mesuré

| | mesuré | où |
|---|---|---|
| le prix est SERVI | `{ actors, intelCostCents }` à la racine de `GET /v1/me/internal-affairs/actors` | `internal-affairs.controller.ts:63,66` @44a645a2 |
| il est LU | `GetActeursResponseDto.intelCostCents` → `PrixServiCents` → `ForensicScreenController.PrixDuRenseignementCents` | `ForensicDtos.cs:48-50`, `ForensicScreenController.cs:45,112` |
| il n'est PAS AFFICHÉ | `RendrePied` n'écrit aucun montant ; le détecteur l'asserte | `ForensicScreenController.cs:258-271` ; `ForensicScreenPlayModeTests.cs:1011-1012` |
| le geste est ÉTEINT | `.cta6.eteint` (vue pistes), `.rg` non cliquable (vue acteurs) | `ForensicScreenController.cs:692`, `:370-382` |
| la valeur du prix | `internal_affairs.intel_purchase_cost_cents`, env `IA_INTEL_PURCHASE_COST_CENTS`, **défaut 800000 ¢** | `ia.tunables.ts:155-161` |

⇒ Le joueur voit « éteint tant que **le prix n'est pas servi** » **faux** depuis TD-891, puis — depuis le
ruling f2 du 11/11 — **rien du tout** en vue acteurs (le pied n'est plus dessiné). **Il ne reste que le montant
et le geste.**

### 1.1 Ce que rend l'achat (L4) — corps RÉEL

`POST /v1/me/internal-affairs/actors/:ref/intel` (`internal-affairs.controller.ts:76`), corps
`{ actor_type }`, réponse `IAIntelPurchaseResult` — **trois clés, pas une de plus**
(`ia-intel-purchase.service.ts:121-134, 326-330`) :

```
{ purchaseId: uuid, band: 'silent'|'watching'|'investigating'|'revealing', costCents: number }
```

- **`band` est une BANDE, pas un scalaire** (R2.2/P5 tenu par le serveur) : `suspicionLevelToBand`
  (`:100-110`) consomme le flottant et le jette ; les 3 coupes viennent du registre (`:233-235`).
  **Domaine RECOPIÉ de la migration** `db/migrations/0099_internal_affairs_targets.sql:40-45` :
  `CREATE TYPE "ia_suspicion_band" AS ENUM ('silent','watching','investigating','revealing');`
  (identique au `pgEnum` `db/schema/internal_affairs.ts:137-141` — les deux relus, V15).
- **`costCents`** est le seul scalaire : valeur de transaction, clair par DD-P5 (`:129-133`).
- **Aucun autre champ** : ni `suspicion_level`, ni `target_id`, ni date.

### 1.2 Les refus possibles, RECOPIÉS du registre

Deux seulement, plus les refus de protocole. **Mesuré ligne à ligne dans le corps de la méthode**
(`ia-intel-purchase.service.ts:185-331`) :

| refus | levée | code (enveloppe) | clé servie | pour le client |
|---|---|---|---|---|
| acteur non possédé **ou** aucune ligne de soupçon | `ApiError('RESOURCE_NOT_FOUND')` `:198` | `RESOURCE_NOT_FOUND` **404** | `error.resource.not_found` (`error-codes.ts:112-116`) | **GÉNÉRIQUE** (`RefusServi.FamillesGeneriques` contient `error.resource.`) ⇒ `RefusServi.Phrase` rend **null** ⇒ **l'écran garde SA phrase** (mot neuf, §5) |
| fonds insuffisants | `HttpException(…, PAYMENT_REQUIRED)` `:302-305` | `PAYMENT_REQUIRED` **402** (`codeForHttpStatus(402)`, `error-codes.ts:719-720`) | `error.payment.required` (`:98-102`) | **SERVIE** (hors familles génériques, `RefusServi.cs:23`) ⇒ la phrase servie passe : FR « Ceci exige un achat qui n'a pas abouti. Finalisez-le pour continuer. » (`string_table.ts:6445`) |

⇒ **Il n'existe NI « déjà acheté » NI cooldown.** Mesuré deux fois : aucune garde d'unicité ni de temps
dans le corps de la méthode, et la table n'en porte pas — `migrations/0101_ia_intel_purchases.sql:20-37`
n'a que la PK, deux FK et deux index **non uniques** (`ia_intel_purchases_player_idx`,
`…_target_idx`). **Un achat est répétable à l'identique, et il repaie.** ⇒ dette TD-1181.
⇒ Le 402 passe par `GlobalExceptionFilter` (`envelope.interceptor.ts:224-234`) : c'est bien une
enveloppe `payload.error` normale, pas un corps nu.

### 1.3 Le résultat est-il RELISIBLE après l'achat ? **NON** — forme A

`revealed_band` est **écrit et jamais relu en production** :

```
grep -rn "revealed_band" --include='*.ts' services/game-back/src | grep -v ia-test.controller
  db/schema/internal_affairs.ts:383,426,428,430   (déclaration)
  ia-intel-purchase.service.ts:46,175,292         (commentaires + l'INSERT)
⇒ 0 SELECT de production.   `iaIntelPurchase` n'est lu que par `ia-test.controller.ts:617`.
```

`listActorStatuses` ne rend que `{ actorRef, actorType, status }` (`ia-projection.service.ts:118-122`) ;
`ia-admin.controller.ts` n'expose que `ia/targets`, `ia/investigations/active`,
`ia/discovery-rate-distribution`, `ia/force-discovery` — **aucune lecture d'achat**.
⇒ **Forme A** d'`audit-route` : la ligne a un écrivain, **aucune lecture**. La maquette le disait déjà,
cadre 141 L4 : « *la route retourne un résultat qu'aucune lecture ne conserve* ». **Confirmé.**

**Décision :** le lot **n'ouvre pas** cette lecture (back non touché, §4). La bande vit dans la session de
l'écran, le cadre le **DIT** au joueur (mot 7, §5), et la dette **TD-1180** porte la lecture.

### 1.4 La chaîne des préconditions — comptée PAR MAILLON (V18)

Pour que le POST rende 200, il faut, dans cet ordre (`:196-202`, `ia-target.service.ts:466-487`) :

| # | précondition | écrivains de PRODUCTION | geste joueur / tick qui l'écrit |
|---|---|---|---|
| M1 | le joueur possède le référent (`lawyers.player_id` **ou** `recruitment_candidates.player_id`) | **1** `legal-case.repository.ts:89` · **1** `recruitment.repository.ts:158` | embauche d'avocat (㊳/legal) · tirage de candidats (recrutement) |
| M2 | une ligne `internal_affairs_targets` existe pour ce référent | **1** écrivain : `_getOrCreateTarget` `ia-target.service.ts:519`, **1** seul appelant `recordCorruptUse` `:323` | **2** appelants de production de `recordCorruptUse` : `handleTier3LawyerUsed` `:205` (abonné à `Tier3LawyerUsedEvent`, émis par `lawyer.service.ts:487-497` dans `issueTier3Payoff`, tiré par la route joueur `POST /v1/me/legal/cases/:id/payoff`) · `recruitment-quest.service.ts:358` (étape d'approche d'une quête) |
| M3 | `economy_states.cash_cents >= 800000` | ≥ 10 repositories de production (`update(economyState)`) | toute la boucle d'argent |
| M4 | la route elle-même | vivante, plancher E2E `tests/e2e/operational/internal_affairs/ia_player_intel_purchase.spec.ts` | — |

⇒ **Aucun maillon à zéro** : la chaîne est atteignable par gestes joueur. ⚠️ Elle n'est **pas PROUVÉE par
une spec parcours** : le plancher existant sème `courier_shift` en SQL et passe par
`/v1/_test/distribution/mark-caught` (`ia_player_intel_purchase.spec.ts:115-156`) — une route `_test`
n'est jamais une atteignabilité. Le lot n'ajoute **aucune clé back** (§4) donc **n'écrit pas** de spec
parcours ; l'atteignabilité reste ouverte en **TD-1183**.

---

## 2. Le changement

### 2.1 Fichiers touchés — COMPTÉS

**ATELIER — 1 fichier, 4 cadres neufs** (`atelier3d-mafia/ecrans-brennar-6.html`)

⚠️ **Numérotation mesurée.** Les numéros de cadre sont l'**index POSITIONNEL 0-BASÉ** des
`class="cadre"` dans `ecrans-brennar-6.html` — convention vérifiée sur
`Tools/decor-de-scene-2026-10-07/ecrans-index.json` (⑯ = `[0,1,2,3]` = les quatre premiers cadres).
Au **même** index, à @8f59cf9 **et** à @39818df : cadre **141** = « Ce qui manque encore » de ㊴
(l. 6196) ; cadres **155-158** = les quatre ㊴ (l. 6850, 6853, 6862, 6865) ; total **175** cadres
(indices 0..174). ⇒ Les numéros de la dette sont **justes**, et mon comptage 1-basé initial les
décalait de 1 : la convention est 0-basée. ⚠️ `ecrans-index.json` (07/10) liste ㊴ `[131…136,150,151]` :
**périmé de 5** (5 cadres insérés avant ㊴ depuis) ⇒ **TD-1182**.

⇒ **Les 4 cadres s'AJOUTENT À LA FIN du fichier** (indices 175-178), jamais au milieu : un cadre inséré
au milieu **renumérote** tous les suivants et périme `ecrans-index.json` et les ancres de dettes. C'est
déjà la convention de la maison (les 10 cadres de gestes ㉚ du 11/11 sont à la fin).

| idx | étiquette | ce qu'il montre, en plus du cadre 156 (㊴ les acteurs) dont il est la copie |
|---|---|---|
| 175 | `㊴ · le renseignement — le prix est servi, le geste est allumé` | pied **dessiné** en vue acteurs, `.cta6` **allumé** (or `#b08d3e`/`#f2c96b`), libellé `ACHETER DU RENSEIGNEMENT` · au-dessus la **note du prix** (mot 1) · chaque `.ac` non `parti` porte `.rg.vif` (même or) |
| 176 | `㊴ · le renseignement — après l'achat : ce qu'il a donné` | la ligne achetée porte, **à la place de `.rg`**, `<span class="rgr">` : le mot de la bande (mot 3-6) en `#f2c96b` ; le pied porte la **note de session** (mot 7) ; les autres lignes gardent `.rg.vif` |
| 177 | `㊴ · le renseignement — refusé : pas assez d'argent` | `.pann` rouge (`#ff5a4d`) portant la **phrase SERVIE** du 402 (jamais un mot du client) ; le geste reste allumé |
| 178 | `㊴ · le renseignement — refusé : rien à révéler sur cet acteur` | `.pann` orange (`#ff9e3d`) portant le mot 8 (le 404 est générique : l'écran garde sa phrase) ; cette ligne-là passe en `.rg` éteint |

CSS neuf, **2 règles** (mêmes jetons que `.cta6` déjà mesuré l. 6140-6143, aucune teinte neuve) :
`.dos6 .rg.vif{border-color:#b08d3e;color:#f2c96b}` ·
`.dos6 .rgr{font:700 5.8px/1 'DejaVu Sans';letter-spacing:.11em;text-transform:uppercase;color:#f2c96b}`.

**CLIENT — 4 fichiers** (`DossierCalculs` et `ForensicResolvers` vivent **dans**
`ForensicScreenController.cs`, l. 865 et 1085 : ce n'est pas un fichier de plus)

| fichier | changement |
|---|---|
| `Assets/Scripts/Operational/Forensic/ForensicDtos.cs` | **+1 DTO** `AchatRenseignementDto { purchaseId, band, costCents }` + `…Payload/Envelope` — **les 3 clés servies déclarées** (forme G : une clé non déclarée est jetée par `JsonUtility`). Rien d'autre n'est déclaré : le corps n'a rien d'autre. |
| `…/ForensicClient.cs` | **+1 coroutine** `AcheterRenseignement(bearer, actorRef, actorType, onOk, onRefus)` — `UnityWebRequest.Post` + `Idempotency-Key` (patron `ForensicClient` l. 49-70 et `ChaineDApproClient.cs:46`) ; `DernierePhraseDeRefus = RefusServi.Phrase(corps)` **à l'identique de `ChaineDApproClient.cs:46`**, `RequetesEmises++` avant l'envoi. |
| `…/ForensicScreenController.cs` | `RendrePied` : prix servi ⇒ pied dessiné dans **les deux** vues, `.cta6` **allumé** via `PiedDEcran.Couleurs(Forme.Cta6, Etat.Allume)` + `Filets.Forensic.Cta6` (déjà défini, `DecorsDeSceneFilets.cs:329`), note = mot 1 avec le montant · `ConstruireLigneActeur` : `.rg` devient un `Button` **actif seulement si** `PrixDuRenseignementCents.HasValue && !parti` · +`BandesAchetees` (`Dictionary<actorRef, band>`, mémoire de session) · +`PhraseDeRefus` rendue dans `.pann`. |
| `…/ForensicScreenController.cs` (`ForensicResolvers`, l. 1085) | **+1 résolveur** `MotDeLaBande(band)` : `switch` **exhaustif sur les 4 valeurs recopiées de la migration**, défaut = `Repli.Etat(band)` (patron **exact** de `ForensicResolvers.Phrase`, `:1198-1223` : *une bande inconnue s'affiche telle quelle*). |
| `Assets/Scripts/ShellContracts/DecorsDeSceneFilets.cs` | **+1 recette** `Forensic.RgVif`, **recopiée du CSS du cadre 175** (1 px `#b08d3e`), à côté de `Forensic.Rg` existante. |

**Format monétaire — RECOPIÉ, pas réinventé** : `MafiaCleanCity.Shell.Argent.DepuisCentimes(centimes, locale)`
(`Assets/Scripts/ShellContracts/Argent.cs:23-30`), **le seul formateur du client**, gardé par
`ArgentPlayModeTests.A3`. Il prend une **chaîne** de centimes : l'appel est
`Argent.DepuisCentimes(PrixDuRenseignementCents.Value.ToString(CultureInfo.InvariantCulture), locale)`
⇒ « 8 000 € » (U+202F milliers **et** avant « € », sans centimes, tronqué). **Aucun format local.**

**BACK — 0 fichier** (§4).

### 2.2 Ce qui ne bouge pas

Les trois vues, les compteurs, les pistes, le panneau, la bascule, l'état vide. Le `GET` des acteurs
n'est pas rechargé après l'achat (rien de neuf à y lire : §1.3).

---

## 3. La falsifiable

**Au rendu de ㊴, vue ACTEURS, roster de 4 (3 vivants + 1 `gone`), `intelCostCents = 800000` servi :**
le pied est dessiné (`PiedsVisibles() == 1`), sa note contient **exactement** la chaîne rendue par
`Argent.DepuisCentimes("800000", "fr")` — **comparée à l'appel, jamais à un littéral** — et
**3** `.rg` sont `interactable` (jamais 4 : la ligne `gone` n'en porte pas).
**Puis**, sur un corps d'achat `{"purchaseId":"…","band":"watching","costCents":800000}` :
la ligne visée porte le mot de `watching`, **2** `.rg` restent `interactable`, et `RequetesEmises`
a bougé de **+1 exactement**.

**Contrôle positif (le régime d'avant, qui DOIT tenir)** : `prixServiCents = null` ⇒ 0 `.rg`
`interactable`, aucun montant, `RequetesEmises` **inchangé** après un clic sur chaque ligne.

---

## 4. Faut-il toucher au back ? **NON** — la preuve

1. **Le prix est déjà servi** et déjà lu : `internal-affairs.controller.ts:63,66` @44a645a2 ↔
   `ForensicDtos.cs:48`. Rien à ajouter pour L3.
2. **Le résultat est déjà servi** : `band` + `costCents` + `purchaseId` sont dans le corps du POST
   (`ia-intel-purchase.service.ts:326-330`). Rien à ajouter pour L4 **au moment de l'achat**.
3. La seule chose que le back ne sert pas est la **relecture** d'une bande déjà achetée (§1.3, forme A).
   Elle demanderait une clé additive sur `GET …/actors` (p. ex. `lastPurchasedBand`) **plus** une
   `*.parcours.spec.ts` neuve, **plus** une revue back. **Hors du lot** (ruling 11/11, design
   proportionné ; option conservatrice §4.11 du socle) ⇒ **TD-1180**, avec son détecteur.
4. **Aucune migration** : plage 0215-0219 **non entamée** par ce lot.
5. Les 4 valeurs de bande sont **déjà** dans l'enum de la migration 0099 : rien à migrer pour les mots
   (les mots sont des clés i18n, §5, servies par BACK sur demande de f2 — le client porte le repli).

---

## 5. Les MOTS joueur — à ratifier par f2

Clés du client : `Libelle.De("forensic", "<domaine>", "<FR>")` — **le FR EST le slug** (convention
mesurée : `string_table.ts:301-316` ↔ `ForensicScreenController.Lib`, `:736-737`).
⚠️ **Domaine neuf `forensic.renseignement.*`** pour les 4 bandes : ne JAMAIS réemployer
`forensic.gravite.*` / `forensic.statut.*`, dont certaines valeurs se ressemblent (leçon TD-1016 :
collision de slug entre domaines). Typographie : apostrophe ’ · U+00A0 avant « : » · U+202F avant
« ? » et « ; ».

| # | clé | FR (littéral de la maquette quand il existe) | EN (généré, à ratifier) |
|---|---|---|---|
| 1 | `forensic.bloc.le_renseignement_coute_montant_par_acteur` | le renseignement coûte {montant} par acteur | intel costs {montant} per player |
| 2 | — (REUSE) | `Acheter du renseignement` — **déjà servi** `forensic.bloc.acheter_du_renseignement` (`string_table.ts:1681`) | `Buy intelligence` (servi) |
| 3 | `forensic.renseignement.personne_ne_le_regarde` | personne ne le regarde | nobody’s looking at him |
| 4 | `forensic.renseignement.on_le_regarde` | on le regarde | they’re watching him |
| 5 | `forensic.renseignement.un_dossier_est_ouvert_sur_lui` | un dossier est ouvert sur lui | a file is open on him |
| 6 | `forensic.renseignement.ils_savent` | ils savent | they know |
| 7 | `forensic.bloc.ce_que_vous_venez_d_apprendre_ne_sera_pas_redit` | ce que vous venez d’apprendre ne sera pas redit : notez-le | what you just learned won’t be repeated: write it down |
| 8 | `forensic.bloc.personne_n_a_rien_a_dire_sur_lui` | personne n’a rien à dire sur lui | nobody has anything to say about him |

**Non demandé à f2** (REUSE, sourcé) : la phrase du **402** est la phrase SERVIE
`error.payment.required` (`string_table.ts:6445`), rendue par `RefusServi.Phrase` — le client n'en
écrit aucune. Mots 3-6 : traduction des 4 valeurs de `ia_suspicion_band`, dans l'ordre de la migration.
Mot 8 : le 404 est générique (§1.2), l'écran doit avoir sa phrase.

**Lignes à ajouter dans `string_table.ts`** (fichier CHAUD — **ne pas écrire ici**, à poser par le lot
back des mots, bloc ㊴, EN et FR) : les clés 1, 3, 4, 5, 6, 7, 8 ci-dessus. Le client les câble en
`Libelle.De(...)` avec le **FR du tableau à l'octet** comme repli, inscrit en `DetteDatee` tant que la
pile ne les sert pas (patron ㉚/TD-1042).

---

## 6. Les gardes

Toutes dans `Assets/Tests/PlayMode/ForensicScreenPlayModeTests.cs`, catégorie `ScreenB7`, montées par
`MonterEcran()` + `RendrePourTest(...)` (aucun réseau). **Les huit questions du §5 du socle, une ligne
chacune.**

**G0 — le détecteur TD-891b est REMPLACÉ, pas supprimé.** `ScreenB7TD891b_…:1011-1012` asserte
« aucun montant affiché » : on ne peut le satisfaire qu'en cassant ce qu'il protège ⇒ **remplacé par la
propriété du nouveau dispositif** (§5 du socle). Ce qu'il protégeait vraiment — *le pied ne ment pas* —
devient **G1**. Sa branche « contrôle positif, prix absent » (`:989-1002`) est **conservée telle quelle**
dans G1 : c'est le régime d'avant, qui doit continuer de tenir.

| garde | ce qu'elle asserte | contrôle positif |
|---|---|---|
| **G1** prix servi ⇒ montant | la note du pied contient `Argent.DepuisCentimes("800000","fr")` **appelé**, dans les deux vues ; aucune note « le prix n'est pas servi » | prix `null` ⇒ aucune note de montant, la note « le prix n'est pas servi » revient, `PiedsVisibles()==1` en pistes |
| **G2** le geste s'allume | 3 `.rg` `interactable` sur un roster 3 vivants + 1 `gone` ; le `.cta6` porte `Etat.Allume` | prix `null` ⇒ **0** `interactable` et `RequetesEmises` inchangé après un clic sur chacun |
| **G3** structurelle (client) | chaque `.rg` allumé a son `Image` **et** son `CanvasRenderer` ; `.rgr` est un `MaskableGraphic` sous le masque de la liste | retirer le `CanvasRenderer` d'un `.rg` ⇒ la garde rougit |
| **G4** la bande rendue | pour chacune des **4** valeurs de l'enum, le mot rendu ≠ la valeur brute et ≠ le mot des 3 autres (4 mots **distincts**) | une 5ᵉ valeur `"inconnue"` ⇒ affichée **telle quelle** (`Repli.Etat`), jamais « personne ne le regarde » |
| **G5** le refus | corps 402 ⇒ `.pann` porte la phrase **servie** de `error.payment.required` ; corps 404 ⇒ `.pann` porte le mot 8 **et pas** « Ce n'est plus là » | corps 402 **sans** `user_facing_i18n_key` ⇒ l'écran garde sa phrase (aucun `message` de dev affiché) |
| **G6** épingle sur l'ENSEMBLE DE CLÉS | `AchatRenseignementDto` déclare **exactement** `{purchaseId, band, costCents}` ; aucune autre clé du corps mesuré n'est jetée (forme G) | un corps avec `suspicion_level` ⇒ la garde rougit (le mur P5 ne doit jamais être déclaré ici) |

**Les huit questions, G1-G6 :** **(1)** l'événement est « un prix servi / un corps d'achat rendu », et
chaque garde voit sa classe (chaîne formatée, compte d'`interactable`, enum, clé) · **(2)** le monde
dégénéré « aucun acteur » est exprimable et **exclu** par l'anti-vacuité (roster de 4, dont 1 `gone`) ·
**(3)** G2/G3 assertent l'**effet** (cliquable, rendu), pas le réglage · **(4)** chaque garde a son
contrôle positif ci-dessus, et la cible `gone` est **inerte** (jamais de `.rg`) · **(5)** on asserte la
**valeur d'une clé présente** (le mot, le montant), jamais une absence — sauf G1 où l'absence de la note
fausse est **doublée** de la présence du montant · **(6)** dimensionné : 3 vivants + 1 `gone` ⇒ « 3 et
pas 4 » discrimine · **(7)** les gardes ne mordent que sur les objets **actifs**
(`GetComponentsInChildren<T>(false)`, patron `:973-976`) · **(8)** les deux comptes comparés sont sur la
**même clé** (`RequetesEmises` avant/après, `.rg` par `actorRef`).

**Spec parcours back : AUCUNE.** Le lot n'ajoute aucune clé servie (§4) ⇒ rien à épingler côté back.
La réserve de districts (1..18 prise) n'est donc **pas** sollicitée.

---

## 7. Les statiques à cocher (V14) — aucun E2E, aucun gate

- [ ] `python3 Tools/typecheck-hors-porte.py --tout`, puis `--frais` sur les assemblies touchées, puis
      **`--controle <fichier>`** (une faute injectée qui DOIT rougir — non optionnel).
- [ ] Les **4** valeurs du `switch` de `MotDeLaBande` **recopiées** de
      `db/migrations/0099_internal_affairs_targets.sql:40-45` (`silent, watching, investigating,
      revealing`), relues au moment du code, pas de ce design.
- [ ] Les **3** clés de `AchatRenseignementDto` recopiées de `ia-intel-purchase.service.ts:121-134`.
- [ ] Le montant attendu par G1 **appelle** `Argent.DepuisCentimes`, et n'écrit pas « 8 000 € ».
- [ ] Les deux clés de refus recopiées de `protocol/error-codes.ts:98-102` et `:111-115`.
- [ ] Unitaires PlayMode G1-G6 verts + chaque contrôle positif rouge **une fois**, collé au rapport.
- [ ] Les 2 règles CSS neuves du cadre ne portent **aucune teinte neuve** (`#b08d3e`, `#f2c96b` déjà au
      fichier, l. 6140-6143).

---

## 8. Deviations

1. **La bande achetée n'est pas persistée côté client** (ni `PlayerPrefs`, ni rechargement) : elle vit
   dans `BandesAchetees`, mémoire de session. Option **conservatrice** : persister côté client
   fabriquerait une vérité que le serveur ne confirme pas (le joueur verrait une bande périmée). Le mot 7
   le dit au joueur. ⇒ TD-1180.
2. **Le `GET …/actors` n'est pas rejoué après l'achat** : il ne rendrait rien de neuf (§1.3), et un
   rechargement effacerait la bande affichée.
3. **4 cadres, pas 5** : l'état « après rechargement, la bande n'est plus là » n'a pas son cadre —
   il est dit par le mot 7 dans le cadre 176. Classe C si f2 veut son cadre.
4. **Les cadres vont à la FIN du fichier** (§2.1) et non près des ㊴ : préserver la numérotation
   positionnelle vaut mieux que le regroupement visuel. C'est déjà l'usage de ㉚.

---

## 9. Dettes neuves (plage TD-1180..1189 — prise à partir de 1180)

| id | constat | ancre | fermeture |
|---|---|---|---|
| **TD-1180** | **Forme A** : `ia_intel_purchases.revealed_band` a **0 lecteur de production** (seul `ia-test.controller.ts:617` le relit) ⇒ une bande achetée n'est relisible par aucune route joueur ; elle disparaît au rechargement de ㊴ | back `ia-intel-purchase.service.ts:287-295` @44a645a2 ; `ia-projection.service.ts:118-122` | clé **additive** sur `GET …/actors` (jamais un renommage) + `*.parcours.spec.ts` ; détecteur : G6 rougit le jour où le corps porte une clé de plus |
| **TD-1181** | L'achat est **répétable à l'identique et repaie** : ni unicité `(player_id, target_id)` ni cooldown (`0101_ia_intel_purchases.sql:20-37` : PK + 2 FK + 2 index **non uniques** ; aucune garde dans `buyApproxBandReveal`) | `ia-intel-purchase.service.ts:185-331` | arbitrage produit f2 (re-payer est-il voulu ?) ; si non : garde back + mot de refus |
| **TD-1182** | `Tools/decor-de-scene-2026-10-07/ecrans-index.json` liste ㊴ `[131…136,150,151]` : **périmé de 5** contre l'atelier @39818df (㊴ = `[136…141,155,156,157,158]`) — l'index des cadres dérive à chaque insertion | `ecrans-index.json` (㊴) ; atelier `ecrans-brennar-6.html` | au prochain re-mesurage de la série 6 (TD-1043 le fait déjà bouger) |
| **TD-1183** | La surface IA joueur n'a **aucune** `*.parcours.spec.ts` : le plancher sème `courier_shift` en SQL et passe par `/v1/_test/distribution/mark-caught` ⇒ l'atteignabilité de M1/M2 n'est pas prouvée par des routes joueur | `tests/e2e/operational/internal_affairs/ia_player_intel_purchase.spec.ts:116-152` | avec le premier lot back qui touche la surface (TD-1180) |

**Lignes à ajouter aux fichiers CHAUDS** (listées ici, **écrites nulle part ailleurs**) :
`Tools/juge-donnees/dettes-client1.md` — les 4 rangées ci-dessus, plus **TD-988 → FERMÉE** (citant ce
design et le SHA du lot) · `docs_int/tech_debt_inventory.md` — TD-1180, TD-1181, TD-1183 ·
`back.md` — une ligne pour TD-1180 (« ㊴ relire une bande achetée », maillon de `GET …/actors`, avec sa
falsifiable) · `error-codes.ts`, `string_table.ts`, `instruments_pins.spec.ts` — **rien de ce lot**, sauf
les 7 clés de mots du §5 quand f2 les ratifie.

---

## 10. NON mesuré

- **Aucun corps réel d'achat capturé** : les 3 clés viennent du **type de retour** et du `return`
  (`ia-intel-purchase.service.ts:326-330`), pas d'une réponse vivante. La forme G n'est donc fermée que
  sur la foi du code ; un corps réel (créneau ou `corps-reels`) la fermerait sur une réponse.
- **Aucune bande autre que `silent` observée** sur un compte de démo : l'ordre des 4 mots à l'écran n'a
  pas été vu en jeu.
- **Les px du cadre neuf ne sont pas mesurés** : les 2 règles CSS réemploient les valeurs de `.cta6` et
  de `.ac .st` déjà au fichier ; aucune mesure de filets n'a été lancée (TD-1043 explique pourquoi un
  re-mesurage déplacerait les autres écrans).
- **Le 402 n'a pas été vu** : son chemin (`HttpException` → `GlobalExceptionFilter` →
  `codeForHttpStatus(402)` → `error.payment.required`) est lu dans le code, pas provoqué.
- **La locale EN n'a pas été regardée** sur ce pied (longueur des mots dans `.cta6`).
- **Conflit avec le canon : aucun.** Rien dans ce lot ne renomme une clé ni n'inline un tunable ; la
  réserve de districts n'est pas touchée ; aucune migration n'est ouverte.
