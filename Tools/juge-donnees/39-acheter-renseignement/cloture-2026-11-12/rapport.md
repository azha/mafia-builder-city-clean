# Juge données ⊥ — ㊴ « Le dossier », fonction « acheter du renseignement » — CLÔTURE — 2026-11-12

## Verdict : **NON** — 1 défaut (classe **A**), déjà connu et tranché par f2

Un seul défaut de couverture sur le commit GATÉ `b2e06399` : le refus 402 affiche la phrase
GÉNÉRIQUE servie au lieu du mot 9 de la maquette. Il est **DÉJÀ CONNU (f2 12/11)** et sa correction
existe dans la copie de travail, **non commitée** — donc absente du commit gaté. Tout le reste de la
fonction est couvert : 0 autre défaut, 0 valeur inventée, les 8 clés i18n non servies sont
consignées dans `DetteDatee` avec leur règle de levée.

## En une phrase

L'écran montre **12 informations sur 17 disponibles** ; **1 défaut** (classe A, déjà connu) ;
**6 questions « passé à côté ? »**.

## Comptes (recomptés par `mesures/controle-arithmetique.py`)

| | compte |
|---|---|
| \|clés B\| | **17** |
| \|éléments M non appariés\| | **7** |
| \|rendus F sans source\| | **0** |
| **somme** | **24** = nombre de lignes de la table |

Contrôle positif `rc=0` (`mesures/controle-positif.txt`) · contrôle négatif `rc=1`
(`mesures/controle-negatif.txt`, une ligne de trop ⇒ ROUGE).

## En-tête de build — AVANT et APRÈS

`X-Server-Build: 8d0184a4` · `built_at 2026-11-11T18:17:52Z`, **identique avant et après**
(`mesures/build-avant.json`, `mesures/build-apres.txt`).

⚠️ **La pile ne tourne PAS le code que le dossier donne à lire.** Le dossier épingle le back à
`main @467ec350` ; la pile est bâtie sur `8d0184a4` (branche `gate/cumul-2026-11-13`). Le diff sur
le domaine est **d'une seule ligne**, hors de cette fonction :

    $ git diff 8d0184a4 467ec350 -- services/game-back/src/operational/internal_affairs/
     internal-affairs.controller.ts | 2 +-
    -      throw new ApiError('RESOURCE_NOT_FOUND', { message: 'No player profile…' });
    +      throw new ApiError('PLAYER_PROFILE_NOT_READY', { message: 'No player profile…' });

(`resolvePlayerId`, `internal-affairs.controller.ts:107-109` — un compte sans profil joueur, état
qu'aucun compte de cette mesure n'atteint.) Les deux routes de la fonction sont **identiques** aux
deux SHA : les mesures valent pour `467ec350`.

## ⚠️ Écritures en base faites AVANT la borne f2 (déclaration)

La borne « SELECT seulement » est arrivée **après** que j'aie écrit. Rien n'a été annulé (consigne).
Tout est borné à **deux comptes jetables créés par moi**, aucun compte existant touché.
Relevé SELECT : `mesures/ecritures-faites.txt`.

| compte | ce que j'ai écrit | moyen |
|---|---|---|
| A `01a1cfd0-4419-7a03-9a65-f91253c65c26` (`jd-rens-…`) | 1 ligne `lawyers` (`d4beb312-1b7e-40bb-a0ab-3bbfc06bc0d5`) | **route joueur** `POST /v1/me/legal/lawyers` (dans la borne) |
| A | 1 ligne `internal_affairs_targets` (`553878de-7f84-44d3-a82b-a506e35e0b9e`) puis ~10 UPDATE (`suspicion_level`, `cooperators`, `investigation_id`, `discovered_at`) | **SQL — hors borne** (`mesures/sql-06-poser-cible.sql`, `sql-10-unavailable-gone.sql`, `mesure-bandes-statuts.sh`) |
| A | 1 ligne `ia_investigations` (`181f0650-9206-4080-b8df-1981a2c346f3`) | **SQL — hors borne** (`sql-10`) |
| A | `economy_states.cash_cents` forcé (≈10 UPDATE), valeur actuelle **200000** | **SQL — hors borne** (`sql-08-garnir-caisse.sql`, `mesure-bandes-statuts.sh`) |
| A | **10** lignes `ia_intel_purchases` | route joueur `POST …/intel` (conséquence des UPDATE ci-dessus) |
| B `01a1cfd7-87ba-7113-8657-a4ac9bff0e89` (`jd-rens-b-…`) | `economy_states.cash_cents` = **5000000** | **SQL — hors borne** (contrôle IDOR) |

**Conséquence sur ce rapport** : tout corps obtenu grâce à ces écritures est reclassé **DÉDUIT**
avec son ancre de code, comme la borne l'exige. La mesure hors borne est citée à côté, comme
*corroboration*, jamais comme preuve — ne pas la compter comme un fait mesuré dans la borne.

## Défauts

| # | information | B | M | F | statut | preuve | classe |
|---|---|---|---|---|---|---|---|
| **D1** | la phrase du refus **402** | ● | ● | ● | **DÉFAUT — affichée autrement que dessinée** | voir la chaîne ci-dessous | **A** · **DÉJÀ CONNU (f2 12/11)** |

**La chaîne, mesurée bout à bout :**

1. Le corps réel du 402 porte `"user_facing_i18n_key": "error.payment.required"` —
   `mesures/intel-402.json` (corps **DÉDUIT** au sens de la borne : son obtention a exigé une
   cible posée en SQL ; ancre du code : `ia-intel-purchase.service.ts:300-306`
   `throw new HttpException(…, HttpStatus.PAYMENT_REQUIRED)`, mappé par
   `protocol/error-codes.ts:98-102` + `codeForHttpStatus` `:734-736`).
2. `RefusServi.FamillesGeneriques` (`Assets/Scripts/I18n/RefusServi.cs:25-28`) ne contient **pas**
   `error.payment.` — son propre commentaire `:23` le dit : « Hors liste, et donc SERVIES : …
   `error.payment.required` ». Donc `EstGenerique` = **faux** (`mesures/cles-servies.txt`).
3. Le bundle de la pile SERT la clé : `error.payment.required` =
   `« Ceci exige un achat qui n'a pas abouti. Finalisez-le pour continuer. »`
   (`mesures/bundle-fr.json`, 2172 clés).
4. `ForensicScreenController.cs:216` (commit gaté) :
   `PhraseDeRefus = RefusServi.Phrase(corps) ?? Lib("vous n'avez pas de quoi le payer");`
   ⇒ la phrase servie gagne, le mot 9 n'est jamais atteint.
5. La maquette `c4612ce2`, cadre **175** (`㊴ · le renseignement — refusé : pas assez d'argent`) :
   `<b style="color:#ff5a4d">vous n'avez pas de quoi le payer</b>`.
6. La capture confirme à l'image (elle prime sur le journal) :
   `captures/E14c_Renseignement_1080x1920.png` affiche en rouge « Ceci exige un achat qui n'a pas
   abouti. Finalisez-le pour continuer. »

**Ce qu'un joueur perçoit** : à qui manque 8 000 € de jeu, l'écran parle d'un **achat in-app en
argent réel** qu'il faudrait « finaliser ». Classe **A**.

**Déjà tranché** : la copie de travail (non commitée) remplace `:216` par
`PhraseDeRefus = Lib("vous n'avez pas de quoi le payer");` — le mot 9 toujours, servi ou non. La
dette protocolaire qui nomme cette classe existe aussi côté back :
`tests/unit/protocol/refus_argent_classe_unit.spec.ts:10` — « Hors classe, en dette **TD-1140** :
les refus d'argent servis en 402. »

## Écarts assumés — re-vérifiés, tous sourcés

| écart | vérification |
|---|---|
| la bande achetée n'est pas relisible (TD-1180) | **CONFIRMÉ, compté** : `revealed_band` n'apparaît que 3 fois hors test/admin, les 3 dans le chemin d'écriture (`ia-intel-purchase.service.ts:46`, `:175`, `:292`) ; `iaIntelPurchase` n'est jamais `select`é hors test/admin. La maquette l'assume (aside : « Aucune route ne relit la bande ») et le pied le dit au joueur. |
| l'achat est répétable (TD-1181) | **CONFIRMÉ côté back** (aucune garde d'unicité) ; **le front l'empêche dans la session** : la ligne achetée porte `.rgr` au lieu du geste (`ForensicScreenController.cs:491-500`) et `bandesAchetees` n'est pas remis à zéro par `Charger()` (`:137`, commentaire explicite). |
| aucun parcours joueur ne met un acteur au roster (TD-1183) | **FAUX, MESURÉ.** `POST /v1/me/legal/lawyers {"tier":"boutique"}` → 201 sur un compte neuf (`mesures/hire-lawyer.json`), puis `GET …/actors` rend **1 acteur** `{actorRef = lawyer_id, actorType "lawyer", status "steady"}` (`mesures/actors-apres-hire.json`). `listActorStatuses` énumère `lawyers` + `recruitment_candidates` (`ia-projection.service.ts:275-295`). ⇒ TD-1183 est à re-rédiger : le trou est « aucun parcours joueur ne crée une **cible IA** » (sans quoi l'achat rend 404), pas « aucun acteur ». |
| dénominateur « /2 » · HUD du compte neuf | hors périmètre, non rouvert. |
| 8 clés i18n de la fonction non servies | **CONSIGNÉ, et le compte tombe juste** : 8 clés mesurées absentes des bundles fr ET en (`mesures/cles-servies.txt`), exactement les 8 de `ZeroRepliDesLocatairesPlayModeTests.DetteDatee:94-102`, avec leur commentaire de péremption (« LEVÉE : la règle (2) rougit le jour où la pile les sert »). **Un trou honnêtement daté : il se garde.** |

## « Passé à côté ? » — pour l'user

| # | clé (route) | ce qu'elle dit au joueur | avis d'usage | intérêt |
|---|---|---|---|---|
| Q1 | `error.retryable_class` (POST …/intel) | « réessayer après une action » (402) vs « jamais » (404) — exactement la règle que l'écran applique | **utile ici** : le front re-code en dur ce que le back dit déjà (`:211-212`, `:223`) ; le lire rendrait l'écran juste pour un code de refus qu'il ne connaît pas encore | ★★★ |
| Q2 | `error.payload_vars` (POST …/intel) | les trous de la phrase de refus — **mesuré `null`** sur 402 et 404 | **utile côté back** : un 402 sans variable ne peut pas dire « il vous manque 3 000 € » ; c'est ce qui rendrait le mot 9 précis au lieu de général | ★★★ |
| Q3 | `costCents` (POST …/intel, 200) | ce qui a RÉELLEMENT été débité | **utile ici** : l'écran affiche `intelCostCents` (la liste, lue AVANT) et jette `costCents` (0 site de lecture) ; les deux viennent du même getter (`ia-intel-purchase.service.ts:333-334`), donc rien ne ment aujourd'hui — mais c'est le reçu, et c'est lui qui vaudrait pour le pied après l'achat | ★★ |
| Q4 | `purchaseId` (POST …/intel, 200) | l'identifiant du reçu | **pas ici** : c'est de la plomberie (preuve de ligne pour l'E2E, `ia-intel-purchase.service.ts:122`) — utile seulement le jour où une route relit les achats (TD-1180) | ★ |
| Q5 | `error.message` (POST …/intel) | le message de développeur (`« Insufficient funds: Fixer intel-op costs 800000 cents »`) | **pas ici**, et c'est bien : `RefusServi` l'interdit par contrat (`RefusServi.cs:12` « Jamais le `message` de développeur ») | ★ |
| Q6 | `error.http_status`, `error.details`, `error.trace`, `error.retry_after_s` | l'enveloppe protocolaire | **pas ici** : plomberie ; le statut de transport (`req.responseCode`) sert déjà de repli quand le `code` manque (`:211-212`) | ★ |

## Lots back suggérés (B⁻ dessiné, forme F)

| # | colonne | table | maquette | preuve |
|---|---|---|---|---|
| L1 | `revealed_band` + `purchased_at` | `ia_intel_purchases` | `.rgr` (cadre 174, « on le regarde ») | écrites (`ia-intel-purchase.service.ts:287-295`), **jamais relues** par une route joueur (0 `select` hors test/admin) ⇒ la bande achetée meurt avec la session du client. **C'est TD-1180**, déjà nommée. Forme F exacte. |
| L2 | les 8 clés i18n de la fonction | `string_table.ts` | les 4 mots de bande + mots 1, 7, 8, 9 | `mesures/cles-servies.txt` : 0/8 servies, fr ET en. Sans elles, un joueur EN lit 8 chaînes en français. Consigné `DetteDatee:94-102`. |
| L3 | *(garde manquante, pas une colonne)* | `internal_affairs_targets` | — | l'achat réussit et **débite 800 000** sur un acteur `discovered_at IS NOT NULL` (« parti ») : aucun garde d'état dans `buyApproxBandReveal` (`:185-331` — seule l'appartenance est gardée). Injoignable depuis ㊴ (ni la maquette ni le front ne construisent le geste sur une ligne « parti », `ForensicScreenController.cs:488`), donc **pas un défaut d'écran** ; c'est un trou de route. |

## Actions : routes ↔ CTA

| route `@Post` joueur du domaine | CTA / geste | état |
|---|---|---|
| `POST /v1/me/internal-affairs/actors/:ref/intel` (`internal-affairs.controller.ts:76-95`) | `.rg` « RENSEIGNEMENT », un par ligne non « parti » (cadre 173 ; `ForensicScreenController.cs:505-529`) | **apparié ✔** |
| — | `.cta6` « Acheter du renseignement » du pied, en vue PISTES | **éteint par construction** (`:362`, `:844` recette `cta6.eteint`) : « on achète sur un acteur, pas sur une piste » (aside de la maquette). Pas une route manquante. |
| *(aucune autre route `@Post` joueur dans le domaine)* | — | les 2 seules routes joueur du module sont `GET me/internal-affairs/actors` et `POST …/:ref/intel` ; les 27 autres sont `_test` (`ia-test.controller.ts`) ou `requireStaffRole` (`ia-admin.controller.ts`). |

**Appartenance (IDOR) — MESURÉ, propre.** Compte B (caisse 5 000 000) sur l'acteur du compte A :
**404** `RESOURCE_NOT_FOUND`, **caisse de B inchangée**, **0** ligne `ia_intel_purchases` pour B
(`mesures/idor.json`, `mesures/cmd-12-idor.txt`). La garde est dans le service, **avant tout
débit** (`ia-intel-purchase.service.ts:196-201` → `IATargetService.resolveOwnedTarget:466-486`).

## Table de couverture complète (24 lignes)

Légende — **F ●** = le champ est LU par l'écran ; la colonne « classe F » dit RENDU / LOGIQUE / IGNORÉ.

### Route `GET /v1/me/internal-affairs/actors` (MESURÉ dans la borne)

| # | information | B | M | F | classe F | statut | preuve |
|---|---|---|---|---|---|---|---|
| 1 | `actors[]` (la liste et son cardinal) | ● | ● | ● | RENDU | ✔ | `actors-frais.json` (`[]`) · `actors-apres-hire.json` (1) · M cadre 173 (4 lignes) · F `:427-437` |
| 2 | `actors[].actorRef` | ● | ● | ● | RENDU + LOGIQUE | ✔ | M « ia.actor.4f21 » · F `:1185-1201` (`RefAffichee`/`NomOuRef`), clé de `bandesAchetees` `:491`/`:504`, `:512` → URL du POST |
| 3 | `actors[].actorType` | ● | ● | ● | RENDU + LOGIQUE | ✔ | domaine `lawyer\|clerk` (`ia-projection.service.ts:120`) · M « Avocat »/« Greffier » · F `:473` (`NomDuType`, `ParValeur` → `forensic.acteur.*` **servie**), `:1197`, `:1222`, `:513` → `actor_type` du corps |
| 4 | `actors[].status` | ● | ● | ● | RENDU + LOGIQUE | ✔ | domaine `steady\|nervous\|unavailable\|gone` (`ia-projection.service.ts:77`) · M « il tient »/« il a peur »/« injoignable »/« parti » + encre + silhouette · F `:442` (`EstParti` ⇒ pas de geste), `:456`, `:459`, `:481`, `:1116` |
| 5 | `intelCostCents` | ● | ● | ● | RENDU + LOGIQUE | ✔ | **800000** mesuré (`actors-frais.json`) ; domaine documenté 400000..2000000 (`ia.tunables.ts:151`) · M pied « 8 000 € » · F `:376-385` (pied) et terme 1 de `allume` `:503` |

### Route `POST …/:ref/intel` — succès 200 (**DÉDUIT**, borne f2)

| # | information | B | M | F | classe F | statut | preuve |
|---|---|---|---|---|---|---|---|
| 6 | `purchaseId` | ● | – | – | **IGNORÉ** | **« PASSÉ À CÔTÉ ? » (Q4)** | DÉDUIT de `ia-intel-purchase.service.ts:121-134` (interface) et `:326-330` (`return`) · F : déclaré `ForensicDtos.cs:65`, **0 site de lecture** (`mesures/inventaire-F.txt`) |
| 7 | `band` | ● | ● | ● | RENDU + LOGIQUE | ✔ | domaine `silent\|watching\|investigating\|revealing` (`ia-intel-purchase.service.ts:83`, enum pg `ia_suspicion_band` lu en base : `mesures/enums-ia.txt`) ; cuts `:100-110` · M `.rgr` cadre 174 + les 4 mots de l'aside · F `:204` → `:493` `MotDeLaBande` `:1416-1426` (les 4 mots **identiques** à l'aside) ; `ForensicClient.cs:112` bande vide ⇒ traitée en refus |
| 8 | `costCents` | ● | – | – | **IGNORÉ** | **« PASSÉ À CÔTÉ ? » (Q3)** | DÉDUIT de `:121-134` / `:326-330` · F : déclaré `ForensicDtos.cs:67`, **0 site de lecture** |

### Route `POST …/:ref/intel` — refus : l'objet `payload.error` (clés MESURÉES sur le 404, dans la borne)

| # | information | B | M | F | classe F | statut | preuve |
|---|---|---|---|---|---|---|---|
| 9 | `error.code` | ● | ● | ● | LOGIQUE | ✔ | `intel-404.json` : `RESOURCE_NOT_FOUND` · F `:210` `RefusServi.Code` — c'est lui qui discrimine les 4 branches |
| 10 | `error.user_facing_i18n_key` | ● | ● | ● | RENDU | **DÉFAUT D1 (A)** | voir § Défauts |
| 11 | `error.http_status` | ● | – | – | IGNORÉ | « passé à côté ? » (Q6) | `intel-404.json` : `404` · F lit le statut de **transport** (`req.responseCode`, `ForensicClient.cs:103`), pas la clé du corps |
| 12 | `error.payload_vars` | ● | – | ● | LOGIQUE | **« PASSÉ À CÔTÉ ? » (Q2)** | mesuré **`null`** sur 404 (et sur 402) · F `VariablesDeRefus.Lire` via `RefusServi.Phrase:113` — lu, mais toujours vide |
| 13 | `error.details` | ● | – | – | IGNORÉ | « passé à côté ? » (Q6) | mesuré `null` |
| 14 | `error.message` | ● | – | – | IGNORÉ | « passé à côté ? » (Q5) | « No IA target reachable for actorRef=… » — **jeté exprès** (`RefusServi.cs:12`) |
| 15 | `error.trace` | ● | – | – | IGNORÉ | « passé à côté ? » (Q6) | `{request_id_echo, correlation_id, trace_id, server_emitted_at}` |
| 16 | `error.retryable_class` | ● | – | – | IGNORÉ | **« PASSÉ À CÔTÉ ? » (Q1)** | `NEVER` (404) / `AFTER_USER_ACTION` (402) — `error-codes.ts:98-115` ; le front re-code la même règle en dur |
| 17 | `error.retry_after_s` | ● | – | – | IGNORÉ | « passé à côté ? » (Q6) | mesuré `null` |

### Éléments M non appariés (dessinés, sans clé B)

| # | information | B | M | F | statut | preuve |
|---|---|---|---|---|---|---|
| 18 | M-a « ce que vous venez d'apprendre ne sera pas redit : notez-le » | – | ● | ● | ✔ texte statique ratifié, déclenché par un état CLIENT (`bandesAchetees.Count > 0`) | M cadre 174, 2ᵉ ligne du pied · F `:383` · capture `E14b` |
| 19 | M-b surtitre « Acheter du renseignement » | – | ● | ● | ✔ (clé **servie**) | M cadres 175-176 `<i>` · F `:330` · `forensic.bloc.acheter_du_renseignement` SERVIE |
| 20 | M-c libellé du geste « renseignement » | – | ● | ● | ✔ (clé **servie**) | M cadre 173 `.rg` · F `:525` · `forensic.bloc.renseignement` SERVIE |
| 21 | M-d `.rg` éteint pour la session après un 404 | – | ● | ● | ✔ | M cadre 176 ligne 2 (`class="rg"` sans `vif`) · F `:223` `acteursSansRien` + terme 5 de `allume` `:504` · capture `E14d` (2 allumés) |
| 22 | M-e encre du panneau de refus (rouge 402 / orange 404 / crème autre) | – | ● | ● | ✔ | M `style="color:#ff5a4d"` (175) / `#ff9e3d` (176) · F `:217`, `:224`, `:230` |
| 23 | M-f note du pied en vue PISTES, prix servi | – | ● | ● | ✔ (clé **servie**) | aside « le pied des pistes garde son `.cta6` éteint » · F `:378` |
| 24 | M-g phrase de TOUT AUTRE refus | – | ● | ● | ✔ (clé **servie**, REUSE) | aside « Tout autre refus : "on n'a pas eu de réponse… on ne sait pas", rien ne s'éteint » — **aucun cadre ne la dessine** · F `:229` |

**Rendus F sans source : 0.** Toute chaîne que la fonction affiche est soit une clé servie, soit un
repli consigné dans `DetteDatee`, soit un mot ratifié dessiné dans un cadre ou nommé par l'aside.

## Annexes

### 1. Routes du domaine — compte

- **2** routes JOUEUR (`@UseGuards(JwtAuthGuard)`) dans
  `services/game-back/src/operational/internal_affairs/` :
  `GET me/internal-affairs/actors` (`internal-affairs.controller.ts:61-67`) et
  `POST me/internal-affairs/actors/:ref/intel` (`:76-95`).
- Reste du module, **exclu** : `ia-admin.controller.ts` (5 routes `requireStaffRole`),
  `ia-test.controller.ts` (22 routes `_test/ia/*`).
- Grep du domaine **au-delà du module** : `intelCostCents|buyApproxBandReveal|actorRef|ActorSummary|listActorStatuses`
  sur tous les `*.controller.ts` ⇒ **2 fichiers**, les deux du module (dont `ia-test`). Aucune route
  `me/` ni `session/` ne porte cette donnée.
- **Depuis le client** (commit `b2e06399`) : `ForensicClient` construit **4** URL —
  `GET /v1/me/forensic`, `GET /v1/me/internal-affairs/actors`, `POST …/actors/{ref}/intel`,
  `GET /v1/me/legal`. Les deux listes se recouvrent sur les 2 routes du périmètre ; `/v1/me/forensic`
  (pistes) et `/v1/me/legal` (noms des avocats) sont hors de cette fonction, clos aux tours antérieurs.

### 2. Corps réels — fichiers et commandes (`mesures/`)

| corps | fichier | commande | borne |
|---|---|---|---|
| signup (jeton masqué `***`) | `signup.json`, `compte.txt` | — | route joueur |
| `session/open` | `session-open.json` | `cmd-01-session-open.txt` | route joueur |
| actors, compte frais | `actors-frais.json` → `{"actors": [], "intelCostCents": 800000}` | `cmd-02-actors-frais.txt` | **MESURÉ** |
| actors, après embauche | `actors-apres-hire.json` → 1 acteur `steady` | `cmd-04-actors-apres-hire.txt` | **MESURÉ** (route joueur) |
| embauche d'un avocat | `hire-lawyer.json` (201) | — | route joueur |
| 404 sur une réf. inexistante | `intel-404.json` | `cmd-03-intel-404.txt` | **MESURÉ** |
| 404 sur l'acteur POSSÉDÉ sans cible | `intel-acteur-possede.json` | `cmd-05-intel-acteur-possede.txt` | **MESURÉ** |
| 404 IDOR (compte B → acteur de A) | `idor.json` | `cmd-12-idor.txt` | **MESURÉ** |
| 402 | `intel-402.json` | `cmd-07-intel-402.txt` | **hors borne** ⇒ DÉDUIT de `:300-306` |
| 200 | `intel-200.json` → `{purchaseId, band:"watching", costCents:800000}` | `cmd-09-intel-200.txt` | **hors borne** ⇒ DÉDUIT de `:121-134` / `:326-330` |
| croisé statut × bande | `bandes-statuts.txt` | `mesure-bandes-statuts.sh` | **hors borne** ⇒ DÉDUIT de `ia-projection.service.ts:221-236` et `ia-intel-purchase.service.ts:100-110` |
| bundles i18n fr / en (2172 clés chacun) | `bundle-fr.json`, `bundle-en.json` | `cmd-11-bundle.txt` | **MESURÉ** |

### 3. Valeurs possibles par clé, avec la contrainte source

| clé | valeurs | contrainte lue à la source |
|---|---|---|
| `actorType` | `lawyer` · `clerk` | `ActorSummary.actorType` (`ia-projection.service.ts:120`) — les 3 types inertes de l'enum pg n'ont pas de table de référent (`:114-116`) |
| `status` | `steady` · `nervous` · `unavailable` · `gone` | `ActorStatusIndicator` (`ia-projection.service.ts:77`) ; précédence `discovered_at` → `investigation_id` → `suspicion_level ≥ intelBandCutWatching` → défaut (`:221-236`) |
| `band` | `silent` · `watching` · `investigating` · `revealing` | enum pg `ia_suspicion_band`, **lu en base** : `mesures/enums-ia.txt` ; escaliers `suspicionLevelToBand` (`:100-110`) sur 3 tunables (`:233-235`) |
| `intelCostCents` | 800000 mesuré ; domaine documenté **400000..2000000** | `ia.tunables.ts:151-161` (`resolveInt`, défaut 800000) ⇒ jamais 0, ce qui valide `PrixServiCents` (`ForensicDtos.cs:54`, « le prix n'est JAMAIS 0 ») |
| `error.code` du POST | `RESOURCE_NOT_FOUND` (404, mesuré) · `PAYMENT_REQUIRED` (402) · `VALIDATION_FAILED` (422, `actor_type` hors enum) | `ia-intel-purchase.service.ts:198`, `:302-305` ; `error-codes.ts:98-115` ; `codeForHttpStatus:734-736` |
| `ia_target_type` (enum pg, pour mémoire) | `clerk\|port_inspector\|lawyer\|broker\|judge_aide` | `mesures/enums-ia.txt` |

### 4. Inventaire M (cadres `c4612ce2`, index 0-based vérifiés)

Indices **vérifiés par script** (`mesures/verifier-indices-cadres.py`, `indices-cadres-39.txt`) :
**177** cadres, 177 étiquettes ; `173` « le prix est servi, le geste s'ouvre » · `174` « après
l'achat : ce qu'il a donné » · `175` « refusé : pas assez d'argent » · `176` « refusé : rien à
révéler sur cet acteur » ; `151` = l'état d'avant. **Les indices du dossier sont exacts.**
HTML extrait par cadre : `mesures/cadre-{151,173,174,175,176}.html`.

| Mxx | texte / valeur tel qu'écrit | ce que ça représente |
|---|---|---|
| M1 | `.rg vif` « renseignement » × 3 (lignes 1-3 du cadre 173) | le geste d'achat, **allumé y compris sur la ligne « injoignable »** |
| M2 | ligne 4 « parti » : **aucun** `.rg` | un acteur parti ne s'achète pas |
| M3 | `.rgr` « on le regarde » (cadre 174, ligne 1) | le mot de la bande, à la place du geste |
| M4 | aside : « personne ne le regarde » · « on le regarde » · « un dossier est ouvert sur lui » · « ils savent » | les 4 mots des 4 bandes |
| M5 | pied « le renseignement coûte **8 000 €** par acteur » | le prix servi, montant en or |
| M6 | pied, 2ᵉ ligne (cadre 174) « ce que vous venez d'apprendre ne sera pas redit : notez-le » | la bande n'est pas relisible (TD-1180) |
| M7 | panneau 175 : `<i>` « Acheter du renseignement » + `<b #ff5a4d>` « vous n'avez pas de quoi le payer » | le refus 402 |
| M8 | panneau 176 : `<i>` même surtitre + `<b #ff9e3d>` « personne n'a rien à dire sur lui » | le refus 404 |
| M9 | cadre 176, ligne 2 : `class="rg"` **sans** `vif` | la ligne refusée en 404 s'éteint pour la session |
| M10 | lignes : « Avocat »/« Greffier », « ia.actor.4f21 », « il tient »/« il a peur »/« injoignable »/« parti », silhouette colorée | identité et statut de l'acteur (clos aux tours antérieurs) |

⚠️ **Valeur codée en dur relevée** : la référence `ia.actor.4f21` de la maquette n'a **pas** de règle
écrite ; le front la fabrique (`RefAffichee`, `:1185-1190` : `"ia.actor." + 4 premiers caractères de
actorRef`) et le dit lui-même « PROPOSÉ, la maquette n'en dit pas la règle ». Hors périmètre de cette
fonction (ligne d'acteur, close), signalé pour mémoire.

### 5. Inventaire F (champ → sites → classe) — commit `b2e06399`

Comptes par `mesures/inventaire-F.sh` (sortie `inventaire-F.txt`), sur les 3 fichiers de l'écran.
Contrôle positif : `band` sort bien ≥ 1 (site connu `:204`).

| champ | usages (3 fichiers) | sites de lecture dans le contrôleur | classe |
|---|---|---|---|
| `actorRef` | 12 | `:491`, `:504`, `:512`, `:1188`, `:1197-1200` | **RENDU** (la référence affichée) + **LOGIQUE** |
| `actorType` | 10 | `:473`, `:512-513`, `:1197`, `:1222` | **RENDU** (Avocat/Greffier) + **LOGIQUE** |
| `status` | 6 | `:442`, `:456`, `:459`, `:481`, `:1116` | **RENDU** (mot, encre, silhouette) + **LOGIQUE** (pas de geste si `gone`) |
| `band` | 4 | `:204` (→ `:493` `MotDeLaBande`) ; `ForensicClient.cs:112` | **RENDU** + **LOGIQUE** |
| `intelCostCents` / `PrixServiCents` | 3 / 2 | `ForensicClient.cs:64` → `:146` → `:359`, `:379`, `:503` | **RENDU** (pied) + **LOGIQUE** (`allume`) |
| `purchaseId` | 2 | déclaration `ForensicDtos.cs:65` + son commentaire — **aucune lecture** | **IGNORÉ** |
| `costCents` | 2 | déclaration `ForensicDtos.cs:67` + son commentaire — **aucune lecture** | **IGNORÉ** |

**Affiché sans venir d'un champ** (tout listé, `fichier:ligne`) : `:330` surtitre · `:216` phrase 402
· `:222` phrase 404 · `:229` phrase « autre refus » · `:371`+`:381` gabarit du prix · `:383` note
« notez-le » · `:525` libellé du geste · `:365-366`, `:378` notes du pied · `:1420-1423` les 4 mots
de bande · `:217`/`:224`/`:230` les 3 encres de refus. **Aucun nombre en dur** : le seul chiffre
affiché (le prix) vient de `intelCostCents`.

**Résolveurs de mots** — `MotDeLaBande` (`:1416-1426`) couvre **les 4** valeurs du domaine, mot pour
mot ceux de l'aside ; hors domaine ⇒ `Repli.Etat`, jamais la valeur brute. `MotDuStatut`
(`:1135-1150`) et `NomDuType` (`:1170-1181`) couvrent les 4 statuts et les 2 types, par la VALEUR
servie (`forensic.statut.*`, `forensic.acteur.*` — **servies**, vérifié dans `bundle-fr.json`).
**Aucune valeur d'énumération n'est sans libellé.**

### 6. Non vérifié

1. **Le 200 et le 402 ne sont pas mesurés dans la borne f2** : ils sont DÉDUITS du `return`
   (`ia-intel-purchase.service.ts:326-330`) et du `throw` (`:300-306`). Les corps que j'ai obtenus
   hors borne les corroborent à l'octet, mais ne comptent pas comme mesure. **La mesure qui
   trancherait** : un parcours joueur qui crée une cible IA — aujourd'hui inexistant (c'est le vrai
   TD-1183, cf. § Écarts), ou une route `_test` (interdite ici).
2. **Les statuts `nervous`, `unavailable`, `gone` ne sont pas mesurés dans la borne** (SQL requis) :
   DÉDUITS de `ia-projection.service.ts:221-236`. Seul `steady` l'est (`actors-apres-hire.json`).
3. **La pile n'est pas au SHA du dossier** (`8d0184a4` vs `467ec350`) ; le diff du domaine est la
   seule ligne citée en tête, hors de cette fonction. Non vérifié : le reste du back à `467ec350`.
4. **Le commit gaté n'est pas ce que la copie de travail contient** : `ForensicScreenController.cs`
   et `ForensicScreenPlayModeTests.cs` sont modifiés dans l'arbre de travail (la correction de D1).
   J'ai jugé le commit **`b2e06399`** comme le dossier l'ordonne. Non vérifié : que les captures
   aient été prises exactement à `b2e06399` — l'image `E14c` montre la phrase générique, donc elle
   est cohérente avec le commit gaté et non avec la copie de travail.
5. **`error.payload_vars` n'a jamais été observé non vide** sur ce domaine (null sur 404 et 402) :
   je ne peux pas dire ce que le front en ferait s'il était rempli. La mesure qui trancherait :
   un refus de ce domaine qui sert des variables — il n'en existe pas aujourd'hui.
6. **Les bandes `silent`, `investigating`, `revealing` ne sont pas observables dans la borne** ;
   seuls leurs cut-points sont lus au code (`:100-110`, `:233-235`). Leurs 3 mots ne sont donc
   vérifiés qu'au résolveur, pas à l'écran (la capture `E14b` ne montre que `watching`).
7. **Le HUD d'argent ne bouge pas après un achat** : `Acheter` ne recharge rien (`:184-235`) et le
   dépôt client n'a **aucun** mécanisme de rafraîchissement du HUD (grep
   `RafraichirHud|RafraichirArgent|HudArgent|MajArgent|ArgentChange` ⇒ **0 fichier**). La maquette
   montre le même « 24 850 € » aux cadres 173 et 174, donc elle ne le demande pas non plus. Ni
   défaut d'écran ni écart de couverture — **une question de coquille, signalée, non tranchée ici**.
8. **Divergence de porte entre les deux routes** (mesurée hors borne, donc citée en non-vérifié) :
   `getActorStatus` rabat le statut sur `steady` quand le joueur n'est pas dans `cooperators`
   (`ia-projection.service.ts:196-206`), alors que `buyApproxBandReveal` ne regarde PAS
   `cooperators` (`:196-245`) — même `suspicion_level`, deux portes. Un joueur peut donc lire
   « il tient » et acheter « on le regarde ». **La maquette dessine exactement ce couple** (cadre
   174, ligne 1 : « il tient » + « on le regarde ») : l'écart est assumé par le dessin, pas un défaut.
