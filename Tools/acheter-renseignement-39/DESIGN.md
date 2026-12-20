# ㊴ Acheter du renseignement — DESIGN v4 (lot client1)

Ferme **TD-988** (`Tools/juge-donnees/dettes-client1.md:53`) : cadre 136 de l'atelier (« Ce qui manque
encore » de ㊴), **L3 « Dire le prix »** et **L4 « Dire ce que le renseignement a donné »**. Suite de
TD-891 (prix servi, lu, non affiché).

> ## ⏳ PÉREMPTION — à re-mesurer au moment de poser, jamais à recopier d'ici
> **(1) Tout numéro de cadre et tout numéro de ligne de l'atelier.** L'atelier bouge toutes les nuits :
> ce design a été écrit contre **39818df**, relu contre **73806af8**, et re-mesuré pour la v3 **et la v4** contre
> **454f4b6** (12/11, « ㉟ la vente »). **Le compte de cadres se re-mesure au moment de poser**, avec
> le **motif du dépôt** — `re.finditer(r'<div class="cadre">', s)`, celui de
> `poser-chaine-routes.py:63-69` — jamais `\bcadre\b`, qui ramasse en plus **5** `<div class="cadre-b">`
> (l. 4686-4694) et gonflait v2 de +5.
> **(2) Toutes les ancres de l'atelier sont TEXTUELLES** (un motif à retrouver), jamais un numéro de ligne.
> **(3) Les ancres `fichier:ligne` du client et du back** sont celles de CLIENT @436dd414 et BACK
> @44a645a2 : à revérifier au moment du code (V15), le design n'en est pas la source.

Arbres de mesure de cette **v4** : CLIENT `mafia-unity-design-renseignement` @eef2b28f (code identique
à @436dd414 — `git diff --name-only a28cf6c1..eef2b28f` ne rend que des fichiers sous
`Tools/acheter-renseignement-39/`) · BACK `mafia-cumul-1114` @44a645a2 · ATELIER `atelier3d-mafia`
**@454f4b6** (re-mesuré ce jour : `git rev-parse --short HEAD` ⇒ `454f4b6`, « Fusion
atelier/vente-35-2026-11-12 … ㉟ la vente » — inchangé depuis la v3, lecture seule).

---

## Corrections r3 — périmètre d'une r4 BORNÉE à ce delta et aux 2 B

Revue ⊥ 3 : `REVUE-3.md` @eef2b28f, **NOT_APPROVED** (2 BLOCKING, 5 MAJOR, 4 MINOR ; les 3 B et 6 M de
la r2 y sont confirmés FERMÉS, et **41 ancres sur 41** justes). Tout ce qui suit a été **re-mesuré dans
ce worktree**, appelé par appelé, par sa ligne de **CORPS** — jamais par un commentaire.

| # | ce que la r3 reproche | ce qui a changé | la falsifiable qui le tient |
|---|---|---|---|
| **B1** | G2, G5, G8 et la falsifiable §3 ont besoin d'un `EventSystem.current` ; **aucune des 4 ne dit qui le crée**, et le seul fil existant (`ForensicScreenPlayModeTests.cs:465`) pose un module **legacy** sous `activeInputHandler: 1` | **§0 neuf** : une fixture **NOMMÉE** `FilEventSystem`, **un seul site**, citée par les 4 — module `InputSystemUIInputModule`, `EventSystem.current` posé **par son setter public**, `m_CurrentInputModule` posé **par réflexion** (jamais par élection de frame). `:465` **migre** vers elle | la fixture **assert elle-même** ses 3 postconditions (`current` est bien SON instance ; module présent ; module actif) ⇒ une fixture muette rougit **avant** la garde qui l'emploie |
| **B2** | le §5 G0 inventoriait **une** assertion de `ScreenB7TD891b` ; il y en a **deux** — et `:1016` contredit frontalement la falsifiable §3 | **§5 G0 récrit** : les **8** assertions de `ScreenB7TD891b_…` (`:983-1018`) inventoriées une à une, **3** traitées (`:1011-1012` → vert-vacueux, `:1016` → faux, `:268-270` → prémisse à écrire). ⚠️ **La r3 s'est trompée sur la première** : `:1011` compare avec une espace **0x20** quand `Argent` sépare par **U+202F** ⇒ elle reste **VERTE**, à vide (§0.2) | `:1016` devient `1 == PiedsVisibles()` **d'accord avec §3**, et la propriété de remplacement est un **si-et-seulement-si** porté par G1, pas une absence |
| **M1** | les ÉTATS du geste sont nommés, **jamais le geste de RENDU** qui les installe ⇒ après le premier 402 les 3 `.rg` restent morts pour la session | la méthode est nommée : **`Rendre()`** (`ForensicScreenController.cs:157-168`), et les **4** branches terminales l'appellent (200, 402, 404, autre) — §2.1 | G5 : après chaque branche, le compte d'allumés est asserté (3 / 3 / 2 / 3), **pas seulement** après le 200 |
| **M2** | `RendrePied` : les lignes mêmes que le lot doit inverser ne sont pas récrites | §2.3 écrit les **3** lignes avec leur avant/après : `:265`, `:267`, `:268-270` — et dit que la branche « prix absent » de `:268-270` est **gardée à l'octet** (sans quoi `:993` et `:998` rougissent : 3ᵉ assertion, non vue par la r3) | `:993`/`:998`/`:999` (prix absent) **restent vraies sans y toucher** |
| **M3** | `{montant}` : sur `note6` l'accolade veut déjà dire « emphase », et la composition n'est pas nommée | §4 nomme **la** composition : `Libelle.Gabarit` **nu** (patron `:748-749`), clé **DÉRIVÉE** par `Libelle.CleDe` (`Libelle.cs:160-161`), **jamais** `Riche` — et l'or va sur la **valeur substituée**, mesuré sûr (`IcuFormat.Formater` est un scanner **à une passe**, `I18nCatalog.cs:158-172`) | G1 : la note contient le retour d'`Argent.DepuisCentimes("800000","fr")` **appelé** ⇒ une note qui dorerait le **mot** « montant » rougit · `NbReplis` **inchangé** de +1 exactement ⇒ une clé parasite rougit |
| **M4** | `HasActiveInputModule` transplantée hors de son harnais ne mesure plus qu'elle-même | l'assertion est **dégradée en précondition d'instrument**, dite comme telle dans la fixture (§0.3), et **retirée de G8** ; l'anti-vacuité de G8 devient celle **déjà écrite** dans le fichier (`:481`) | G8 porte l'anti-vacuité `AUnGestionnaireDeClic` sur une cible de **contrôle**, et son contrôle positif reste `raycastTarget = false` ⇒ `Count == 0` |
| **M5** | « à la place de `:371-373` » jette `:373`, la ligne qui pose le filet ; et `Forensic.RgVif` n'a pas de site | §2.1 écrit **7** lignes prescrites, dont le site du filet (`:373` ⇒ `Filets.Poser(rect, allume ? RgVif : Rg)`) et — **non vu par la r3** — la **couleur du TEXTE** (`:379` `EncreEteinte` ⇒ `allume ? hudMoneyGold : EncreEteinte`), la 2ᵉ propriété que la règle CSS `.rg.vif` pose | G3 (structurelle) + la capture du cadre +0 : un `.rg` allumé qui garderait le filet éteint **ou** l'encre éteinte est un écart **B**, pas C |
| **m1** | « 15 sites du dépôt l'emploient » : unité fausse | re-mesuré ici : **43** occurrences dans **15** fichiers (`grep -rn … \| wc -l` ⇒ 43 ; `-l \| wc -l` ⇒ 15) | §5(8) du socle : deux comptes sur la **même clé** |
| **m2** | le détecteur crédité en §1 est aveugle au montant qu'il surveille | §1 ne lui prête plus de portée ; §0.2 porte la mesure d'octets **et le compte de la classe** (1 site, fermé à 0 par le lot) | — (c'est une mesure, pas une garde) |
| **m3** | mot 1 EN garde le nom de trou **français** | §4 le dit **explicitement** : `{montant}` est une **clé de paramètre**, pas un mot ⇒ **ne pas traduire** à la ratification | G1 : le trou est résolu par `Resoudre` (`I18nCatalog.cs:187-196`) ; un `{amount}` dans l'EN rendrait `{montant}` **tel quel** dans le texte ⇒ visible |
| **m4** | REUSE 2 : apostrophes **droites** au client, **U+2019** dans le FR servi | consigné en §9, **classe C** (ruling 07/10) : même clé (oracle vérifié), les deux ne diffèrent **qu'au repli** | — (classe C : ni correctif ni tour de juge) |

⇒ **Rien d'autre n'a bougé.** Les 41 ancres validées par la r3 ne sont pas retouchées.

---

### §0. La fixture d'EventSystem — `FilEventSystem`, UN site, quatre consommateurs (B1, M4)

**Les quatre sites qui en dépendent**, et ce dont chacun a **réellement** besoin :

| site | ce qu'il exige | d'où ça vient |
|---|---|---|
| **G2**, **G5**, falsifiable §3 | `EventSystem.current != null` | `ProductionClickSupport.Click` l'exige par `Assert.IsNotNull(EventSystem.current, …)` — `ProductionClickSupport.cs:83-86` |
| **G8** | `EventSystem.current != null` **et** au moins un `GraphicRaycaster` enregistré | `EventSystem.current.RaycastAll` ; le Canvas du test isolé en porte un (`CanvasRacine.cs:41-50`) |
| la fixture elle-même | un module d'entrée présent **et** actif | `ProductionClickSupport.HasActiveInputModule` — corps `ProductionClickSupport.cs:132-141` |

**§0.1 — ce qu'un module ne sert PAS à prouver ici.** Mesuré dans ce dépôt, par un contrôle négatif
**EXÉCUTÉ**, pas par déduction : `RaycastAll` ne consulte que `RaycasterManager.GetRaycasters()` et **ne
lit jamais** `currentInputModule` (`ProductionClickSupport.cs:126` ; `CharpenteMontageLocatairesPlayModeTests.cs:962` :
`AppShell.EnsureEventSystem()` privée de son `AddComponent<InputSystemUIInputModule>()` ⇒
`passed=20 failed=0`, **inchangé**). Et `Click` ne passe pas davantage par un module : il route par
`ExecuteEvents.Execute(bouton.gameObject, …)` (`:103`). ⇒ **aucune des 4 gardes ne devient fausse sans
module** ; le module est là pour que la **fixture** soit honnête, pas pour porter une propriété de jeu.
C'est la correction de **M4** : sous `MonterEcran()` (`ForensicScreenPlayModeTests.cs:55-60`) l'EventSystem
vient du **test**, donc `HasActiveInputModule` y mesure la **fixture** — elle reste, **comme postcondition
de fixture**, et **sort de G8**.

**§0.2 — le flaky, mesuré, et comment la fixture l'évite.** Le dépôt l'a déjà écrit —
`CharpenteMontageLocatairesPlayModeTests.cs:1171-1180`, **corps recopié** :

```
1171:  // ⛔ REFLEXION SUR LE CHAMP, PAS UN `yield return null` — `EventSystem.
1172:  // currentInputModule` (`com.unity.ugui`, `EventSystem.cs:84-87`) est un getter SANS
1173:  // SETTER (`{ get { return m_CurrentInputModule; } }`) : le champ `m_CurrentInputModule`
1174:  // n'est écrit que par `TickModules()`, dans `Update()`, qui commence par
1175:  // `if (current != this) return;` — dans un domaine PlayMode qui peut déjà porter un
1176:  // EventSystem résiduel d'un test voisin (m3 ci-dessus), RIEN ne garantit que CE
1177:  // synthétique devienne "current", donc un `[UnityTest]` qui yield une frame serait
1178:  // FLAKY, dépendant de l'ordre d'exécution. On pose le CHAMP PRIVÉ directement, comme le
1179:  // ferait `TickModules()`, sans dépendre de l'élection globale — l'instrument mesure
1180:  // alors EXACTEMENT ce que `HasActiveInputModule` LIT, rien de plus.
```

Vérifié **dans le package**, pas sur la foi du commentaire —
`com.unity.ugui@96898ecd6c63/Runtime/UGUI/EventSystem/EventSystem.cs` :
`:472` `protected virtual void Update()` → `:478` `if (current != this)` → `:479` `return;` → `:481`
`TickModules();`. **Donc deux élections, pas une**, et la fixture les ferme séparément :

| élection | pourquoi elle est flaky | ce que la fixture fait | la ligne de corps qui l'autorise |
|---|---|---|---|
| **qui est `current`** | `get` rend `m_EventSystems[0]` (`EventSystem.cs:34`) : un EventSystem **résiduel** d'un test voisin gagne, et `:465` ne crée alors **rien** (`EventSystem.current == null ? … : null`) ⇒ la garde tourne contre le harnais du **voisin** | pose `EventSystem.current = <son instance>` — **le setter est PUBLIC** et déterministe : il **déplace** l'instance à l'index 0 (`:42 m_EventSystems.Insert(0, value)`) | `EventSystem.cs:32-48` |
| **quel module est `currentInputModule`** | écrit **seulement** par `TickModules()` sous `if (current != this) return;` (`:478-481`) ⇒ dépend de l'ordre d'exécution | pose `m_CurrentInputModule` **par réflexion**, patron `CharpenteMontageLocatairesPlayModeTests.cs:1186-1192` (`GetField("m_CurrentInputModule", NonPublic \| Instance)` puis `SetValue`) — **aucun `yield` requis** | `:1186-1192` |

**Prémisse, avec son détecteur** : le setter ne déplace que si l'instance est **déjà** dans
`m_EventSystems` ; sinon il journalise (`:46 Debug.LogError("Failed setting EventSystem.current …")`).
`OnEnable` l'y ajoute (`:409-412`), et `new GameObject(…, typeof(EventSystem))` naît **actif**. Si cette
prémisse était fausse, le `Debug.LogError` ferait **échouer** le test sous le runner Unity : **la prémisse
porte son propre détecteur**, rien à supposer.

**§0.3 — ce que la fixture prescrit** (ordre load-bearing) :

| | ligne prescrite | d'où elle vient |
|---|---|---|
| 1 | `GameObject go = new GameObject("fil_es", typeof(EventSystem), typeof(InputSystemUIInputModule));` | `:465` pour le nom et la forme — **mais `InputSystemUIInputModule`**, jamais `StandaloneInputModule` : `ProjectSettings/ProjectSettings.asset:957` ⇒ **`activeInputHandler: 1`** (Input System **seul**) |
| 2 | `EventSystem es = go.GetComponent<EventSystem>(); EventSystem.current = es;` | `EventSystem.cs:32-48` (setter public, §0.2) |
| 3 | `m_CurrentInputModule` ← le module, **par réflexion** | `CharpenteMontageLocatairesPlayModeTests.cs:1186-1192` |
| 4 | **3 postconditions assertées DANS la fixture** : `ReferenceEquals(EventSystem.current, es)` · `es.currentInputModule != null` · `ProductionClickSupport.HasActiveInputModule(es, out string d)` **vrai** (message : `d`) | `ProductionClickSupport.cs:132-141` — ici **précondition d'instrument**, pas propriété de jeu (M4) |
| 5 | `finally { Object.DestroyImmediate(go); }` — **inconditionnel** : la fixture **possède** son objet | patron `ForensicScreenPlayModeTests.cs:501`, débarrassé du `if (es != null)` de `:465` |

⇒ **CLASSE, et son compte** : `grep -rn "StandaloneInputModule" Assets/Scripts Assets/Tests` ⇒ **1 seul
site dans tout le dépôt**, `ForensicScreenPlayModeTests.cs:465` — celui-ci. Le lot **le migre** vers la
fixture (`ScreenB7D5` est dans le fichier que le lot touche déjà) ⇒ la classe « module legacy sous
`activeInputHandler: 1` » passe de **1 à 0**. Aucun autre fichier n'est ouvert pour ça.
⚠️ `ScreenB7D5` est **vert aujourd'hui** et reste vert après migration : il n'appelle jamais
`HasActiveInputModule`, et §0.1 mesure que ni `RaycastAll` ni `Click` ne lisent le module. La migration
ferme une classe **latente**, elle ne corrige pas un rouge.

---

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
| détecteur en place | **aveugle au montant qu'il surveille** (m2) : `:1011` compare `t.text.Contains("8 000")` avec une espace **0x20** (octets `od -c` de la ligne : `8`, `0x20`, `0 0 0`) et `Contains("8000")`, quand `Argent` sépare par **U+202F** (`Argent.cs:18 EspaceFine = "\342\200\257"`, posé en `NumberGroupSeparator` par `:39`, puis re-concaténé avant « € » par `:40`) ⇒ `8 000 €` ne matche **ni l'un ni l'autre**. Le détecteur reste **VERT** sous le lot, à vide. Aucune portée ne lui est prêtée ici ; son remplacement est **G1** (§5 G0) | `ForensicScreenPlayModeTests.cs:1011-1012` |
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

**Construction** (dans `ConstruireLigneActeur`) — le patron `fenPorte` **en entier**, et **chaque ligne
existante nommée par son numéro** : `:371` est **gardée** (`NouveauUI("Renseignement", …)`), `:372` et
`:373` sont **récrites**, `:379` **gagne un argument**. ⚠️ **M5 — jamais « à la place de `:371-373` »** :
`:373` est `Filets.Poser((RectTransform)rg.transform, DecorsDeScene.Filets.Forensic.Rg);`, **le bord
1 px du `.rg`** — l'écraser perdrait le filet.

| | ligne prescrite | d'où elle vient |
|---|---|---|
| 1 | `:372` ⇒ `Image rgFond = AjouterFond(rg, DesignTokens.Current.hudGaugeFaceOuter);` **garder la référence** (`:372` la jette aujourd'hui) | `:495` `fenetreFond[i] = AjouterFond(...)` — v2 jetait le retour |
| 2 | `var btn = rg.AddComponent<Button>();` | `:517` |
| 3 | `btn.targetGraphic = rgFond;` | `:518` |
| 4 | `btn.transition = Selectable.Transition.None;` | `:519` |
| 5 | `btn.onClick.AddListener(() => StartCoroutine(Acheter(a.actorRef, a.actorType)));` | `:520` |
| 6 | **les deux ensemble, jamais l'une sans l'autre** : `btn.interactable = allume;` **et** `rgFond.raycastTarget = allume;` | `:211` **et** `:212` — `AjouterFond:836` les crée à `false` |
| **7** | `:373` ⇒ `Filets.Poser((RectTransform)rg.transform, allume ? DecorsDeScene.Filets.Forensic.RgVif : DecorsDeScene.Filets.Forensic.Rg);` — **le site que v3 n'écrivait pas** (M5) | recette existante `DecorsDeSceneFilets.cs:353` (`Forensic.Rg`, doc `:352` « `.rg` — cadres 151 ») ; la vive se recopie de **`Forensic.Cta6` `:329`**, même teinte par jeton. ⚠️ **V15** : `Cta6` existe **6 fois** dans ce fichier (`:107`, `:141`, `:329`, `:371`, `:401`, `:471`), une par écran — seule `:329` est sous `public static class Forensic` (`:319`) |
| **8** | `:379` ⇒ `NouveauTexte(…, allume ? (Color)DesignTokens.Current.hudMoneyGold : EncreEteinte, …)` — **la 2ᵉ propriété que la règle CSS pose** : `.dos6 .ac .rg.vif{border-color:#b08d3e;color:#f2c96b}` pose un **bord** (ligne 7) **et** une **couleur de texte** ; `:379` passe `EncreEteinte` (`:398`, `Color32(0x7A,0x83,0x8D)`) en dur. **Non vu par la r3** | jeton `DesignTokens.cs:253` `hudMoneyGold // #f2c96b` — jamais un littéral (§6) |

avec **`allume` à 5 termes** (le 5ᵉ vient de M1, voir plus bas) :
`allume = PrixDuRenseignementCents.HasValue && !parti && !achatEnVol && !BandesAchetees.ContainsKey(a.actorRef) && !ActeursSansRien.Contains(a.actorRef)`.

**Le `.rgr` a son site** : dans `ConstruireLigneActeur`, **à la place** du bloc `.rg` (`:371-382`) quand
`BandesAchetees.ContainsKey(a.actorRef)` — un `NouveauTexte` (donc `raycastTarget = false` par
`:850`), couleur `hudMoneyGold`, texte `ForensicResolvers.MotDeLaBande(bande)`. ⇒ **le bouton n'existe
pas** sur une ligne achetée : il n'est pas « éteint », il n'est pas construit.
Les boutons sont retenus dans **`List<(Button btn, Image fond)> BoutonsDeLigne`**, vidée en tête de
`RendreActeurs` (qui détruit déjà ses enfants, `:312-318`) — sans cette liste, rien ne peut éteindre
les autres lignes (M6). `.rgr` (après achat) est un **texte**, donc jamais raycastable : il **remplace**
le `.rg`, bouton compris.

**Le POST** : `AcheterRenseignement`, patron **`ReputationClient.DeclareHouseRule:147-175`**
(`new UnityWebRequest(url, kHttpVerbPOST)`, `UploadHandlerRaw`, `ClientHttp.Json` / `.Idempotent` /
`.Authentifier` / `.Delai` ; **0 littéral d'en-tête**, garde `ClientHttp.cs:9-15`). `RequetesEmises++`
**avant** `SendWebRequest` (`ForensicClient.cs:35`). Sur échec :
`DernierCodeDeRefus = RefusServi.Code(corps)` **et** `DernierePhraseDeRefus = RefusServi.Phrase(corps)`.

**LE GESTE DE RENDU (M1) — nommé, et ses 4 sites comptés.** v3 nommait les ÉTATS, jamais la méthode qui
les installe : écrit à la lettre, après le premier 402 les 3 `.rg` restaient morts pour la session
(`allume` n'est calculé qu'à la construction). **La méthode est `Rendre()`**, `ForensicScreenController.cs:157-168`,
corps lu :

```
157  private void Rendre()
158  {
159      if (racinePleinEcran == null) return;
160      if (DossierCalculs.EtatVide(DernierChargement, DerniersActeurs)) Vue = VueDossier.Vide;
161      else Vue = veutLesActeurs ? VueDossier.Acteurs : VueDossier.Pistes;
162
163      RendreEnseigne();
164      RendreCompteurs();
165      RendreElast();      ← :228  if (Vue == VueDossier.Acteurs) RendreActeurs();
166      RendrePanneau();    ← le `.pann` du refus
167      RendrePied();       ← la note du prix, le mot 7
168  }
```

⇒ **un seul appel suffit** : `RendreElast()` (`:165`) redescend sur `RendreActeurs()` (`:228`), qui
**détruit tous ses enfants** (`:312-317`) puis les reconstruit (`:319`) — donc `allume` est **recalculé
par ligne**, le `.rgr` prend sa place, `.pann` et la note du pied sont repeints. `Vue` est **préservée**
(`:161` la relit de `veutLesActeurs`). Chaque branche terminale **pose son état, remet `achatEnVol = false`,
puis appelle `Rendre()`** — **4 sites, pas un** :

| état | ce que l'écran fait | `Rendre()` ? |
|---|---|---|
| **pendant** | `achatEnVol = true` est posé **dans `Acheter`, AVANT le premier `yield`** (le corps d'une coroutine court synchroniquement jusque-là : c'est la seule chose qui ferme le double-clic, M6), puis **toute** `BoutonsDeLigne` passe `interactable = false` **et** `fond.raycastTarget = false` | **non** — le vol éteint *sans* reconstruire (une reconstruction détruirait le `Button` dont l'`onClick` est en cours) |
| **après (200)** | `BandesAchetees[actorRef] = band` ; `achatEnVol = false` ; `Rendre()` ⇒ la ligne porte `.rgr` (mot de la bande) **à la place** du `.rg`, le pied ajoute le mot 7, **2** `.rg` se rallument ; **aucun rechargement** du GET (§1.3) | **oui** (site 1/4) |
| **402** | `PhraseDeRefus = RefusServi.Phrase(corps) ?? Lib(<mot 9>)` — `Phrase` rend **null** tant que le bundle ne sert pas `error.payment.required` (`:109-114`, `Gabarit(cle, null, …)`) ; `achatEnVol = false` ; `Rendre()` ⇒ `.pann` peint **et les 3 `.rg` se rallument** | **oui** (site 2/4) |
| **404** (les deux levées) | `PhraseDeRefus` = mot 8 ; `ActeursSansRien.Add(actorRef)` ; `achatEnVol = false` ; `Rendre()` ⇒ **cette** ligne reste éteinte pour la session, les **2** autres se rallument | **oui** (site 3/4) |
| **tout autre code / réseau** | `PhraseDeRefus` = le littéral **REUSE** de `:249` ; `achatEnVol = false` ; `Rendre()` ⇒ les 3 se rallument | **oui** (site 4/4) |

⇒ `allume` gagne donc son 5ᵉ terme : `&& !ActeursSansRien.Contains(actorRef)` — un `HashSet<string>`
neuf, le seul moyen que le 404 « pour la session » survive à une reconstruction. (v3 écrivait
`interactable = false` sur l'objet, que `RendreActeurs` détruit aussitôt.)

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
**CLIENT : 5** — **4 de production + 1 de test**. v3 comptait **4** et oubliait le fichier de tests,
alors que le lot y écrit G1-G8, la fixture §0 et les 2 assertions de B2. (`DossierCalculs` l. **865** et
`ForensicResolvers` l. **1085** vivent *dans* `ForensicScreenController.cs` — MINOR 1.)

| fichier | changement |
|---|---|
| `…/Forensic/ForensicDtos.cs` | **+1 DTO** `AchatRenseignementDto { purchaseId, band, costCents }` + `…Payload/Envelope` : les 3 clés servies, **rien d'autre** (forme G) |
| `…/Forensic/ForensicClient.cs` | **+1 coroutine** `AcheterRenseignement(...)` (§2.1) |
| `…/Forensic/ForensicScreenController.cs` | `RendrePied` : **3 lignes nommées** (ci-dessous, M2) · `ConstruireLigneActeur` : lignes **1-8** de §2.1 · `+BoutonsDeLigne`, `+BandesAchetees`, `+ActeursSansRien`, `+achatEnVol`, `+PhraseDeRefus`, `+DernierCodeDeRefus` · `ForensicResolvers` (l. 1085) **+`MotDeLaBande`** |
| `ShellContracts/DecorsDeSceneFilets.cs` | **+1 recette** `Forensic.RgVif` (**après `:353`**, dans la classe `Forensic` de `:319` — V15 : 6 `Cta6` homonymes dans ce fichier), recopiée du CSS du cadre neuf. **`Forensic.Cadres` (`:321`) n'est PAS touchée** (B2) |
| **`Tests/PlayMode/ForensicScreenPlayModeTests.cs`** *(5ᵉ fichier, oublié par v3)* | **+ la fixture `FilEventSystem`** (§0) · **+ G1-G8** (§5) · **`:465` migré** vers la fixture (`StandaloneInputModule` ⇒ 0 dans le dépôt) · `:1011-1012` **retirée** au profit de G1 · `:1016` **inversée** avec message paraphrasé (V17) · la branche `noteVraie` de `ScreenB7TD891b` **intouchée** |

**M2 — `RendrePied` : les 3 lignes, avant → après.** v3 ne disait que « `RendrePied` (§4) ». Or la
condition en place **éteint le pied des acteurs EXACTEMENT quand le prix est servi** — le cas que le lot
veut montrer. Corps lu, `ForensicScreenController.cs:258-271` :

| ligne | aujourd'hui | après le lot | pourquoi |
|---|---|---|---|
| `:262` | `bool noteVraie = !PrixDuRenseignementCents.HasValue;` | **inchangée** — le nom reste juste : « la note *le prix n'est pas servi* dit vrai » | elle sert les deux branches de `:268-270` |
| `:265` | `pied.gameObject.SetActive(Vue != VueDossier.Vide && !(Vue == VueDossier.Acteurs && !noteVraie));` | `pied.gameObject.SetActive(Vue != VueDossier.Vide);` — **la clause acteurs est SUPPRIMÉE** | le pied des acteurs porte désormais la note du **prix** : il n'est plus vide, donc plus d'écart B à éviter |
| `:266` | `boutonAcheter.gameObject.SetActive(Vue == VueDossier.Pistes);` | **inchangée** | le `.cta6` reste éteint et pistes-seulement (§2.1) |
| `:267` | `note6.gameObject.SetActive(noteVraie);` | `note6.gameObject.SetActive(true);` | `note6` est un **enfant direct de « Pied »** (`:680-681` `NouveauUI("Pied", parent)` → `:702 NouveauTexte(go.transform, "Note", …)`) ⇒ `:265` suffit à la cacher ; elle porte maintenant un mot dans **les 4 mondes** |
| `:268-270` | `note6.text = !noteVraie ? "" : <acteurs ? Riche(…) : Riche(…)>` | **la branche `noteVraie` est gardée À L'OCTET**, les deux `Riche(…)` compris ; la branche `!noteVraie` (aujourd'hui `""`) devient : acteurs ⇒ **mot 1** (§4, `Gabarit` nu), pistes ⇒ **REUSE 1** | ⚠️ **3ᵉ assertion de `ScreenB7TD891b`, non vue par la r3** : `:993` et `:998` comptent la note « le prix n'est pas servi » **quand le prix est ABSENT** (`:971 PrixNonServi`, U+2019). Toucher la branche `noteVraie` les ferait **rougir toutes les deux** |

⇒ **REUSE 1 est la note des PISTES quand le prix EST servi**, pas un remplacement de `:270`. v3 écrivait
« seule sa note change », ambigu : écrit comme un remplacement, il cassait `:993`/`:998`.

**BACK : 0 fichier**, 0 migration (plage 0215-0219 non entamée), 0 spec parcours, réserve de districts
non sollicitée. Preuve : le prix est servi, le résultat est servi ; seule manque la **relecture**
(§1.3) ⇒ TD-1180.

**Format monétaire** : `Argent.DepuisCentimes(PrixDuRenseignementCents.Value.ToString(CultureInfo.InvariantCulture), locale)`
(`Argent.cs:23-30`, seul formateur, gardé par `ArgentPlayModeTests.A3`). **Couleurs par jeton** :
`hudMoneyGold` (`DesignTokens.cs:253`), `hudHairlineGold` (`:252`) — jamais un littéral.

---

## 3. La falsifiable

**Sous la fixture `FilEventSystem` (§0)** — c'est elle qui fournit l'`EventSystem.current` que
`ProductionClickSupport.Click` exige (`ProductionClickSupport.cs:83-86`) ; sans elle cette falsifiable
n'est **ni rouge ni verte**, elle jette.

Semé par `MonterEcran()` (`ForensicScreenPlayModeTests.cs:55-60`) puis
`RendrePourTest(Bandes(…), RosterDe4(), null, 800000L)` — le 4ᵉ paramètre **est** `prixServiCents`
(`ForensicScreenController.cs:133`, posé en `:135`, suivi de `Rendre()` en `:144`).

Vue ACTEURS, roster de **4** (3 vivants + 1 `gone`), `intelCostCents = 800000` servi :
- **`PiedsVisibles() == 1`** — le pied **est dessiné** (`:973` compte les `Transform` **actifs** nommés
  `Pied`). ⚠️ C'est **l'accord avec `:1016`** que v3 contredisait (B2) : `:1016` assertait `0`.
- sa note **contient le retour de `Argent.DepuisCentimes("800000","fr")` APPELÉ** — jamais un littéral
  recopié, et jamais une comparaison avec une espace `0x20` (m2 : c'est la faute de `:1011`).
- **3** `.rg` ont `interactable == true` **et** `targetGraphic.raycastTarget == true`, et un
  `EventSystem.current.RaycastAll` au centre de chacun touche **ce `.rg` en premier**. Les 4 lignes
  sont **dimensionnées pour tomber dans le `RectMask2D`** (`ForensicScreenController.cs:555`) : un
  masque ne pose aucune cible mais **culle** ce qui sort de la fenêtre — un roster trop long rendrait
  `Count == 0` pour une raison qui n'est pas celle qu'on mesure.
- sur l'**ENSEMBLE** `Libelle.ClesEnRepli` (`Libelle.cs:45`, `IReadOnlyCollection<string>` adossé au
  `HashSet` de `:46`), remis à zéro **avant le rendu** par `Libelle.RemettreLesCompteurs()` (`:51`,
  déjà employé dans ce fichier en `:257` ; sa doc `:48-50` dit pourquoi : compteurs **statiques**,
  suites sérielles) : **exactement une** clé y commence par `forensic.bloc.le_renseignement_coute`,
  et c'est `…_montant_par_acteur`. ⇒ un `Riche(Gabarit(…))` y ajouterait
  `…_coute_8_000_par_acteur` ⇒ **2 ⇒ rouge** (M3). Un **ensemble**, jamais un compte : `NbReplis`
  agrège les replis de tout l'écran et ne dirait pas **laquelle** (`:45` le dit : « une 21ᵉ clé ET une
  clé devenue servie se voient »).

Un `ProductionClickSupport.Click` sur l'un d'eux porte `RequetesEmises` à **+1 exactement** ; sur le
corps `{"purchaseId":"…","band":"watching","costCents":800000}`, cette ligne porte `.rgr` avec le mot
de `watching`, et **2** `.rg` restent allumés **après `Rendre()`** (M1).

**Contrôle positif** : `prixServiCents = null` ⇒ **0** allumé, aucun montant, et `RequetesEmises`
**inchangé** après un `ProductionClickSupport.Click` sur chacune des lignes.
**Second contrôle positif (M5, ligne 7)** : sur une ligne allumée, reposer
`Filets.Poser(rect, Forensic.Rg)` au lieu de `RgVif` ⇒ le bord retombe à `#2a3648` (`:353`) ⇒ rouge.

---

## 4. Les MOTS joueur — à ratifier par f2

Le **corps décide de la mécanique** : littéral statique ⇒ `Libelle.De` (clé = `Slug(litteral)`,
`:59-81`) ; **bande servie** ⇒ `Libelle.ParValeur` (clé = `Slug(valeurServie)`, `:91-103`, ⛔ `:85-90`,
précédent `ChaineDApproScreenController.cs:1561-1564`) ; **trou** ⇒ `Libelle.Gabarit` (clé explicite,
`:117-130`, précédent `ForensicScreenController.cs:748-749`). Les clés sont **calculées par un oracle
Python de `Libelle.Slug:165-176`**. Typographie : apostrophe ’ · U+00A0 avant « : » · U+202F avant
« ? » et « ; ».

### M3 — LA composition du mot 1, écrite (et les deux qu'elle écarte)

Sur `note6`, l'accolade veut **déjà** dire « emphase » : les **deux seuls** écrivains existants
(`:269`, `:270`) passent par `Riche`, corps `ForensicScreenController.cs:714-716` :

```
714  private static string Riche(string litteral) =>
715      ReposerLesEmphases(Lib(litteral), litteral)
716          .Replace("{", $"<b><color=#{ColorUtility.ToHtmlStringRGB(DesignTokens.Current.hudMoneyGold)}>").Replace("}", "</color></b>");
```

**Les deux compositions à écarter, et pourquoi** (corps ouverts, pas déduits) :

| composition | ce qu'elle produit | la ligne de corps |
|---|---|---|
| `Riche("le renseignement coûte {montant} par acteur")` | **le MOT « montant » en or**, jamais le montant : `:716` remplace les accolades du littéral par le balisage, et aucune substitution n'a lieu. (La clé, elle, serait **la bonne** — `Slug` rend `_` sur `{` et `}` puis collapse, ⇒ `le_renseignement_coute_montant_par_acteur`.) | `:716` ; `Libelle.cs:165-176` |
| `Riche(Libelle.Gabarit(cle, repli, {montant}))` | la note est juste **mais** `Riche` rappelle `Lib(litteral)` (`:715`) sur la chaîne **déjà remplie** ⇒ **clé parasite** `forensic.bloc.le_renseignement_coute_8_000_par_acteur`, jamais servie, **avec son repli compté** — et c'est le compteur de **`De`**, pas celui de `Gabarit` : `Lib` → `Libelle.De` ⇒ `NbReplis++` en **`:77`**, `clesEnRepli.Add(cle)` en **`:79`**. Invisible à toute garde de texte | `:715` ; `Libelle.cs:59-81`, repli en `:77-79` |

**La composition prescrite — `Gabarit` NU, jamais `Riche`** (patron `:748-749`, le seul `Gabarit` du
fichier) :

```
note6.text = MafiaCleanCity.I18n.Libelle.Gabarit(
    MafiaCleanCity.I18n.Libelle.CleDe("forensic", "bloc", MotDuPrix),   // la clé est DÉRIVÉE, jamais tapée
    MotDuPrix,                                                          // le repli = le littéral, à l'octet
    new Dictionary<string, string> { ["montant"] = MontantOr });
```

- `MotDuPrix` = une **constante privée** portant le littéral du mot 1 **une seule fois** (patron
  `DossierCalculs.CleDeLaPisteNommee` en `:748`). ⇒ **M5 de la r2 tient** : on écrit un **mot**, la clé
  se **dérive** — `Libelle.CleDe` est public, corps `Libelle.cs:160-161` :
  `domaine + "." + role + "." + Slug(litteral)`.
- `MontantOr` = `$"<b><color=#{ColorUtility.ToHtmlStringRGB(DesignTokens.Current.hudMoneyGold)}>{Argent.DepuisCentimes(PrixDuRenseignementCents.Value.ToString(CultureInfo.InvariantCulture), locale)}</color></b>"`
  ⇒ **l'or va sur le MONTANT**, pas sur le mot, et le jeton reste un jeton (`DesignTokens.cs:253`).
- **Mesuré, pas supposé** : un balisage dans une **valeur substituée** est sûr —
  `IcuFormat.Formater` (`I18nCatalog.cs:158-172`) est un scanner **à UNE passe** : `:168`
  `sortie.Append(Resoudre(…))` puis `:169 i = fin + 1`. La valeur rendue par `Resoudre` (`:196`)
  **n'est jamais re-scannée** ⇒ ni le `{`/`}`, ni le `#`, ni les `<…>` ne sont réinterprétés.
- **Les deux branches de `Gabarit` marchent** : bundle muet ⇒ `Remplir(repli, …)` (`Libelle.cs:129` →
  `:152-158`) ; bundle servant la clé ⇒ `I18nCatalog.Traduire(cle, parametres)` (`:123`). Les deux
  passent par `IcuFormat.Formater`, donc l'or survit **dès que la pile servira la clé**.
- **Prix de cette composition, consigné** : la note du prix n'a **pas** d'emphase sur autre chose que le
  montant (`Riche` en aurait doré tout fragment entre accolades). Le cadre +0 de l'atelier est dessiné
  **ainsi** — donc **aucun écart A/B fabriqué** ; rien à consigner en classe C.

| # | mécanique | clé | FR (le **littéral** à écrire, à l'octet) | EN (généré) |
|---|---|---|---|---|
| 1 | `Gabarit`, trou `montant` | `forensic.bloc.le_renseignement_coute_montant_par_acteur` | le renseignement coûte {montant} par acteur | intel costs {montant} **per actor** — ⚠️ **m3 : `{montant}` NE SE TRADUIT PAS** |
| 2 | **REUSE servi** `De` | `forensic.bloc.acheter_du_renseignement` (`string_table.ts:1681`) | Acheter du renseignement *(littéral déjà écrit `:689`)* | `Buy intelligence` (servi) |
| 3 | `ParValeur(…,"silent",…)` | `forensic.renseignement.silent` | personne ne le regarde | nobody’s looking at him |
| 4 | `ParValeur(…,"watching",…)` | `forensic.renseignement.watching` | on le regarde | they’re watching him |
| 5 | `ParValeur(…,"investigating",…)` | `forensic.renseignement.investigating` | un dossier est ouvert sur lui | a file is open on him |
| 6 | `ParValeur(…,"revealing",…)` | `forensic.renseignement.revealing` | ils savent | they know |
| 7 | `De` | `forensic.bloc.ce_que_vous_venez_d_apprendre_ne_sera_pas_redit_notez_le` | ce que vous venez d’apprendre ne sera pas redit : notez-le *(U+00A0 avant « : », octet `0xa0` vérifié)* | what you just learned won’t be repeated: write it down |
| 8 | `De` | `forensic.bloc.personne_n_a_rien_a_dire_sur_lui` | personne n’a rien à dire sur lui | nobody has anything to say about him |
| **9** | `De` — **repli du 402** (M4) | `forensic.bloc.vous_n_avez_pas_de_quoi_le_payer` | vous n’avez pas de quoi le payer | you don’t have enough to pay for it |

**m3 — à l'attention de la ratification f2 : `{montant}` est une CLÉ DE PARAMÈTRE, pas un mot.** Le nom
du trou reste **français dans les deux langues** parce qu'il est la clé du dictionnaire passé au site
d'appel (`["montant"] = …` ci-dessus) : `Resoudre` la cherche telle quelle (`I18nCatalog.cs:187-196`) et
**rend `{nom}` TEL QUEL** quand elle manque (`:196`). ⇒ un `{amount}` dans l'EN ferait apparaître
`{montant}` **littéralement à l'écran** sous locale EN. **Ne pas le traduire.** Même raison pour `{nom}`
du précédent `:748-749`.

**Les trois REUSE à ratifier** = le **mot 2** (REUSE **servi**, `string_table.ts:1681`) + les **deux
littéraux** ci-dessous. Avec les **8** clés neuves (1, 3, 4, 5, 6, 7, 8, 9) ⇒ **11 chaînes** passées à
l'oracle `Slug` (11/11 confirmées par la r2 §M1 et la r3 §D-M5 ; non rejouées ici, aucune n'a bougé).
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

Dans `ForensicScreenPlayModeTests.cs`, catégorie `ScreenB7`, par `MonterEcran()` (`:55-60`) +
`RendrePourTest(...)` (`ForensicScreenController.cs:133-145`). **G2, G5, G8 et la falsifiable §3
s'ouvrent sur la fixture `FilEventSystem` (§0)** — un seul site, jamais un `new GameObject` inline.

**Tout clic passe par `ProductionClickSupport.Click`** (signature `ProductionClickSupport.cs:79`, corps
`:81-113`), **jamais `onClick.Invoke()`**. **m1 — l'unité du compte, corrigée** : re-mesuré dans ce
worktree, `grep -rn "ProductionClickSupport.Click(" Assets/Tests | wc -l` ⇒ **43**, et
`… -l | wc -l` ⇒ **15** : ce sont **43 sites d'appel répartis dans 15 fichiers**, pas « 15 sites »
(§5(8) du socle — deux comptes se comparent sur la **même clé**). `Invoke` court-circuite `IsActive()` /
`IsInteractable()` : écrite avec `Invoke`, la branche « éteint ⇒ aucune requête » serait **rouge par
construction** (r2 M1). `Click` honore les deux gardes et **assert lui-même** qu'un handler existe
(`:104-112`, sur `ExecuteEvents.Execute` en `:103`) ; sur un bouton éteint il rend la main **sans
effet**, et c'est l'**absence d'effet** (`RequetesEmises` inchangé) qu'on observe, jamais un booléen de
retour. Précondition posée par le helper : `EventSystem.current` doit exister (`:83-86`) — **c'est ce
que la fixture §0 fournit**, et rien d'autre (§0.1 : ni `Click` ni `RaycastAll` ne lisent de module).

### G0 — le détecteur TD-891b : LES HUIT ASSERTIONS, inventoriées une à une (B2)

v3 n'en nommait **qu'une**, et **se trompait sur elle**. Les 8 assertions de
`ScreenB7TD891b_PrixServi_LaNoteFausseEstRetiree_ControlePrixAbsent` (`:983-1018`), re-mesurées dans ce
worktree, chacune confrontée au comportement du lot :

| ligne | assertion | sous le lot | traitement |
|---|---|---|---|
| `:993` | `1 == NotesDuPiedVisibles().Count`, **prix absent**, vue pistes | **VRAIE** — *à condition* que la branche `noteVraie` de `:268-270` soit gardée à l'octet (§2.3 M2) | rien |
| `:994` | `1 == PiedsVisibles()`, prix absent, pistes | **VRAIE** | rien |
| `:998` | `1 == NotesDuPiedVisibles().Count`, **prix absent**, vue acteurs | **VRAIE** — même condition que `:993` | rien |
| `:999` | `1 == PiedsVisibles()`, prix absent, acteurs | **VRAIE** — et devient **l'autre moitié** du si-et-seulement-si de G1 | rien |
| `:1008` | `IsEmpty(NotesDuPiedVisibles())`, prix servi, pistes | **VRAIE** — REUSE 1 ne contient pas `PrixNonServi` (`:971`) | rien |
| `:1009` | `1 == PiedsVisibles()`, prix servi, **pistes** | **VRAIE** — le pied des pistes reste (§2.1) | rien |
| **`:1011-1012`** | « aucun montant affiché » | **VRAIE, À VIDE** ⚠️ | **REMPLACÉE par G1** |
| `:1015` | `IsEmpty(NotesDuPiedVisibles())`, prix servi, acteurs | **VRAIE** — mot 1 ne contient pas `PrixNonServi` | rien |
| **`:1016`** | `0 == PiedsVisibles()`, prix servi, **acteurs** | **FAUSSE** | **INVERSÉE : `1 ==`** |
| `:1017` | `RequetesEmises` inchangé après rendu + bascule | **VRAIE** — aucune requête au rendu | rien |

⇒ **2 assertions à traiter** (`:1011-1012`, `:1016`) **+ 1 prémisse à écrire** (`:268-270`, §2.3) ;
v3 en inventoriait **1**.

**⚠️ La r3 et v3 se trompent toutes deux sur `:1011-1012`.** v3 écrivait « ne peut être satisfait qu'en
cassant ce qu'il protège » ; la r3 la classait « FAUSSE ». **Mesuré** (`od -c` sur la ligne) : `:1011`
cherche `"8 000"` avec une espace **0x20** et `"8000"` sans séparateur, alors que le lot affiche
`8`+**U+202F**+`000`+U+202F+`€` (`Argent.cs:18` → `:39-40`). ⇒ **elle reste VERTE sous le lot**, sans
rien voir. Ce n'est donc **pas** « une garde qu'on ne peut satisfaire qu'en cassant ce qu'elle protège »
(socle §5) : c'est une garde **vert-vacueuse**, qui ne voit pas la **CLASSE** qu'elle nomme (§5(1)).
Son remplacement n'est pas moins dû : elle part, **G1** prend sa place, et G1 asserte la **valeur d'une
clé présente** en **appelant** le formateur, jamais en recopiant son rendu (§5(5), V15).
**Compte de la CLASSE** : `grep -rn '"[0-9] [0-9][0-9][0-9]"' Assets/Tests` ⇒ **1 seul site**, `:1011`.
⇒ la classe « montant comparé avec une espace qui n'est pas celle du formateur » passe de **1 à 0**.

**`:1016` — la propriété de remplacement, et l'accord avec §3.** `PiedsVisibles()` (`:973`) compte les
`Transform` **actifs** nommés `Pied`. Le lot rend ce pied actif (`:265`, §2.3) ⇒ `:1016` **rougit**.
Elle protégeait « une bande active et VIDE serait un écart B » (commentaire `RendrePied:263-264`). La
propriété du **nouveau** dispositif n'est pas une **absence**, c'est un **si-et-seulement-si** :
*en vue acteurs, le pied est dessiné **si et seulement si** un prix est servi, et sa note porte alors le
montant.* Les deux mondes sont **déjà dans ce test** — `:999` (prix absent ⇒ 1 pied, note vraie) et
`:1016` (prix servi). ⇒ `:1016` devient `Assert.AreEqual(1, PiedsVisibles(), …)` **et** gagne l'assertion
de **contenu** qui exclut la bande vide que l'ancienne craignait : la note contient le retour de
`Argent.DepuisCentimes("800000","fr")` **appelé**. C'est **G1**, et c'est **mot pour mot la falsifiable
§3**. V17 : le message de `:1016` est **PARAPHRASÉ**, jamais cité, et porte sa péremption (« TD-988
livré : le pied des acteurs porte la note du prix »).

**Ce que le lot ne touche pas dans ce test** : `:985` (roster de **1** acteur) reste — c'est le monde de
`ScreenB7TD891b`. Le roster de **4** (3 vivants + 1 `gone`) est celui de G1/G2/G5/G8, dans **leurs**
tests ; mélanger les deux dimensionnements ferait perdre l'anti-vacuité « 3 et pas 4 » (§5(6)).

| garde | ce qu'elle asserte | contrôle positif |
|---|---|---|
| **G1** le prix — **remplace `:1011-1012`** (B2) | **un si-et-seulement-si** : vue acteurs, prix servi ⇒ `1 == PiedsVisibles()` **et** la note contient le retour de `Argent.DepuisCentimes("800000","fr")` **appelé** ; prix absent ⇒ `1 == PiedsVisibles()` **et** la note est celle d'avant (`PrixNonServi`, `:971`). Plus **un ENSEMBLE** : `Libelle.ClesEnRepli` (`Libelle.cs:45`) ne porte **qu'une** clé en `forensic.bloc.le_renseignement_coute…` (M3) | prix `null` ⇒ **aucun** montant (comparé au retour **appelé**, jamais à `"8 000"` — c'est la faute de `:1011`) ; et une note composée par `Riche` ⇒ **2** clés dans `ClesEnRepli` ⇒ rouge |
| **G2** l'**EFFET** du geste (fixture **§0**) | `ProductionClickSupport.Click` sur un `.rg` allumé ⇒ `RequetesEmises` +1 et `BandesAchetees[ref]` posé | prix `null` ⇒ `interactable == false` **et** `RequetesEmises` **inchangé** après un `Click` sur chacune des 4 lignes |
| **G3** structurelle | chaque `.rg` allumé a son `Image` **et** son `CanvasRenderer` ; `.rgr` est un `MaskableGraphic` sous le `RectMask2D` (`:555`) | retirer le `CanvasRenderer` d'un `.rg` ⇒ rouge |
| **G8** **le hit-testing** (fixture **§0** ; B1, M4) | pour chaque `.rg` allumé : `btn.targetGraphic != null` **et** `targetGraphic.raycastTarget == true` ; puis, au **centre** du rect, `EventSystem.current.RaycastAll` rend `Count > 0` et `resultats[0].gameObject` **est ce `.rg`** — patron `CharpenteMontageLocatairesPlayModeTests.F0_2c_…` (signature `:992`, corps du raycast **`:1040-1050`** : `WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center))` en `:1040`, `RaycastAll` en `:1048`, `Count > 0` en `:1050`). **ANTI-VACUITÉ** : `AUnGestionnaireDeClic(Toucher(porte))` sur la **porte** (cible de contrôle **inerte** vis-à-vis de l'achat), patron **déjà écrit dans ce fichier**, `ForensicScreenPlayModeTests.cs:481` + helpers `:504-511` / `:513-518`. ⚠️ **M4 — plus d'assertion `HasActiveInputModule` ici** : elle est **dans la fixture** (§0.3 ligne 4), comme précondition d'**instrument** ; sous un EventSystem de test elle mesure la fixture, pas le jeu (§0.1) | **repasser `rgFond.raycastTarget = false`** sur une ligne allumée ⇒ `Count == 0` ⇒ **rouge** (mesuré sûr par la r3 §E-2 : fond de ligne `:326`, fond du `.rg` `:372`, texte `:379` et fenêtre passent **tous** par `AjouterFond`/`NouveauTexte` ⇒ `raycastTarget = false` ⇒ **0** cible derrière) |
| **G4** la bande | les **4** valeurs rendent **4 mots distincts**, aucun égal à la valeur servie | 5ᵉ valeur `"inconnue"` ⇒ **« état inconnu »** (`Repli.cs:21` → `:15`), ≠ les 4 mots **et** ≠ `"inconnue"` |
| **G5** le refus discriminé (fixture **§0** ; M1) | **le compte d'allumés est asserté APRÈS chaque branche**, pas seulement après le 200 : 402 ⇒ `.pann` non vide (phrase servie **ou** mot 9) et **3** allumés · 404 ⇒ mot 8 et **2** allumés (celle-ci éteinte **pour la session**) · 500 ⇒ littéral de `:249` et **3** allumés. ⚠️ C'est **la** garde qui détecte M1 : sans l'appel à `Rendre()` (§2.1), le vol a éteint les 3 et aucune branche ne les rallume ⇒ **0 allumé ⇒ rouge** | 402 **sans** `user_facing_i18n_key` ⇒ `.pann` porte le **mot 9** (jamais vide, jamais le `message` de dev) · **et** un **second** 402 sur la même ligne doit repartir (`RequetesEmises` +1) : c'est ce qui distingue « rallumé » de « resté allumé à l'écran mais mort au doigt » (`interactable` **et** `raycastTarget` re-assertés) |
| **G6** clés du **POST** | `typeof(AchatRenseignementDto).GetFields()` = exactement `{purchaseId, band, costCents}` (patron `ChaineDApproScreenPlayModeTests.cs:693`) | **ajouter un champ au DTO** ⇒ rouge (ajouter une clé au **corps** ne rougit pas : `JsonUtility` la jette — c'est la forme G) |
| **G7** clés du **GET** — détecteur de TD-1180 | `typeof(GetActeursResponseDto).GetFields()` = exactement `{actors, intelCostCents}` (`ForensicDtos.cs:45-51` ; `PrixServiCents` est une **propriété**, invisible à `GetFields`) | ajouter `lastPurchasedBand` au DTO ⇒ rouge : **le jour où TD-1180 se ferme** |

**Les huit questions (§5 du socle), G1-G8** : **(1)** les événements qui doivent faire rougir sont
nommés un à un — prix servi (G1), clic (G2), **geste injoignable au doigt** (G8, l'événement que v2
n'avait dans la classe d'aucune garde), corps d'achat (G4, G6), corps de refus (G5), clé de plus (G6,
G7) · **(2)** le monde dégénéré « aucun acteur » est **exclu** par l'anti-vacuité (4 lignes dont 1
`gone`) **et** « le pied n'est pas dans le masque » par le dimensionnement du roster (`RectMask2D` `:555`,
§3) · **(3)** G2 et G8 assertent l'**EFFET** (une requête part ; un raycast touche), jamais une
couleur · **(4)** chaque garde a son contrôle positif ; la cible `gone` est **inerte** ; **l'anti-vacuité
de G8 est en AMONT du filtre** et porte sur une cible de contrôle (`:481`), jamais sur le `.rg` qu'on
mesure · **(5)** on asserte la **valeur d'une clé présente** (mot, montant, compte d'allumés, premier
objet touché, **ensemble `ClesEnRepli`**), **jamais une absence** — c'est précisément le défaut de
`:1011-1012` et de `:1016` (B2) · **(6)** dimensionné : « 3 et pas 4 », « 2 après un achat »,
« 3 après un 402 » discriminent · **(7)** uniquement les objets **actifs**
(`GetComponentsInChildren<T>(false)`, patron `:973-976`) · **(8)** comptes comparés sur la
**même clé** (`RequetesEmises` avant/après ; `.rg` par `actorRef` ; **m1** : 43 appels **≠** 15
fichiers).

**La garde la moins relue, c'est la fixture (§4.14 du socle).** Où mord-elle le plus ? Sur les 4 sites
qui en dépendent — donc elle **assert ses propres postconditions** (§0.3 ligne 4) **avant** de rendre la
main : une fixture muette rougit avant la garde, jamais à sa place. Le jeu est-il complet ? Ses deux
élections sont fermées **séparément** (§0.2), et la seule prémisse restante (`OnEnable` a bien inscrit
l'instance) **porte son détecteur** : `Debug.LogError` de `EventSystem.cs:46` fait échouer le test.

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
- [ ] **B1 / §0** — `grep -rn "StandaloneInputModule" Assets/Scripts Assets/Tests` ⇒ **0** après le lot (il y en a **1** aujourd'hui, `ForensicScreenPlayModeTests.cs:465`) · `grep -n "activeInputHandler" ProjectSettings/ProjectSettings.asset` ⇒ **`:957 activeInputHandler: 1`** recopié **du fichier**, jamais d'ici (V15) · **0** `new GameObject(… typeof(EventSystem) …)` hors la fixture dans ce fichier.
- [ ] **B2** — les **8** assertions de `:983-1018` relues **une à une** après édition : **2** modifiées (`:1011-1012` retirée au profit de G1 ; `:1016` ⇒ `1 ==` avec message **paraphrasé** + péremption, V17), **8 − 2 = 6** intouchées, et la branche `noteVraie` de `:268-270` **diffée à l'octet** (sans quoi `:993`/`:998` rougissent). **Somme = total** (§4.8).
- [ ] **M3** — `grep -n "Riche(" ForensicScreenController.cs` : les écrivains de `note6` par `Riche` restent **2** (`:269`, `:270`), la note du prix **n'en est pas un** ; et `Libelle.ClesEnRepli` ne porte **qu'une** clé en `…le_renseignement_coute…` au rendu du cadre +0.
- [ ] **M5** — `grep -n "Filets.Poser" ForensicScreenController.cs` : le site du `.rg` passe par le ternaire `allume ? RgVif : Rg` ; `RgVif` est déclarée **dans la classe `Forensic` (`:319`)**, pas dans un homonyme (6 `Cta6` dans ce fichier).
- [ ] G1-G8 vertes + chaque contrôle positif rouge **une fois**, sortie collée. **La fixture §0 compte comme une garde** : son contrôle positif est de lui retirer la ligne 2 (`EventSystem.current = es`) sur un domaine portant un EventSystem résiduel ⇒ la postcondition `ReferenceEquals` **doit** rougir.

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
   `ReputationClient`), hors lot : **consigné**, pas traité (MINOR 9 de la revue 2 ; **Deviation
   acceptée** par la r3 §E-4 : aucun état joueur n'est écrit côté client).
7. **Le vol n'appelle PAS `Rendre()`** (M1) : reconstruire pendant que l'`onClick` du `Button` court
   détruirait l'objet qui exécute le listener. Le vol éteint donc **en place**, par `BoutonsDeLigne` ;
   seules les **4 branches terminales** reconstruisent. Conservateur, et c'est ce qui rend
   `achatEnVol` nécessaire **en plus** de `interactable = false`.
8. **Le 404 « pour la session » passe par un `HashSet`, pas par l'objet** (`ActeursSansRien`) : v3
   écrivait `interactable = false` sur un `Button` que `RendreActeurs` détruit (`:312-317`) au rendu
   suivant. Un état qui doit survivre à une reconstruction vit dans un **champ**, jamais dans la
   hiérarchie.
9. **La fixture §0 pose `m_CurrentInputModule` par RÉFLEXION**, donc contre un **champ privé** de
   `com.unity.ugui` : si le package renomme ce champ, le `GetField` rend `null` et l'`Assert.IsNotNull`
   du patron (`CharpenteMontageLocatairesPlayModeTests.cs:1188-1190`) le **dit**, au lieu de passer en
   silence. Patron **pré-existant** et déjà sous revue ⊥ (round 9) — repris tel quel, pas inventé ici.

---

## 8. Dettes neuves — **TD-1180..1183** (v3, inchangées) + **TD-1216..1217** (v4)

⚠️ **Plages** : les quatre de la v3 restent **TD-1180..1183**. Les dettes **neuves de cette v4** prennent
**TD-1216..1219** et **rien d'autre** (arbitrage f2 ; V10 — un « max + 1 » collisionne entre branches).
**2 des 4 sont prises** ; 1218 et 1219 restent libres pour le `coder` de ce lot.

| id | constat | ancre | fermeture |
|---|---|---|---|
| **TD-1180** | **Forme A** : `revealed_band` a **0 lecteur de production** ⇒ une bande achetée n'est relisible par aucune route joueur. ⚠️ `purchased_at` existe (`0101…sql:26`) : servir la dernière bande ne demande **aucune migration** | `ia-intel-purchase.service.ts:287-295` ; `ia-projection.service.ts:118-122` @44a645a2 | clé **additive** sur `GET …/actors` + `*.parcours.spec.ts`. **Détecteur : G7** |
| **TD-1181** | L'achat est **répétable et repaie** : ni unicité `(player_id, target_id)` ni cooldown (`0101…sql:20-39` ; aucune garde dans `:185-331`). `purchased_at` rendrait un cooldown possible sans migration | `ia-intel-purchase.service.ts:185-331` | arbitrage produit f2 ; si refus voulu : garde back + mot |
| **TD-1182** *(refondée — v2 était un artefact d'instrument)* | `Forensic.Cadres` (`DecorsDeSceneFilets.cs:321`) et `ecrans-index.json` listent ㊴ = `{131…136,150,151}` : **justes** sous le motif du dépôt, mais ils **ignorent les cadres ㊴ ajoutés depuis le 07/10** — 152, 153 (lot Q5) et les 4 neufs de ce lot. C'est un index de **provenance de mesure**, pas une numérotation fausse : **le lot n'y touche pas** (le réécrire casserait une constante correcte) | `DecorsDeSceneFilets.cs:318,321` ; `Tools/decor-de-scene-2026-10-07/ecrans-index.json` | au prochain re-mesurage de la série 6 (TD-1043 le déplace déjà) : y ajouter 152, 153 et les 4 neufs |
| **TD-1183** | La surface IA joueur n'a **aucune** `*.parcours.spec.ts` : le plancher sème en SQL et passe par `_test` ⇒ M1/M2 non prouvés par routes joueur | `ia_player_intel_purchase.spec.ts:115-156` | avec le premier lot back qui touche la surface (TD-1180) |
| **TD-1216** *(neuve, v4 — née de M4)* | **㊴ n'a aucune garde de hit-testing contre un EventSystem de PRODUCTION.** `grep -n "EventSystem" ForensicScreenController.cs` ⇒ **0 hit** : l'écran ne pose aucun `EnsureEventSystem()`, là où **12** en définissent un, re-mesuré ici — `grep -rn "private void EnsureEventSystem" Assets/Scripts | wc -l` ⇒ **12**, `-l | wc -l` ⇒ **12** (donc **12 définitions dans 12 fichiers**, même clé ; dont `AppShell.cs:2791`) — et ses tests le montent **hors scène** (`MonterEcran`, `ForensicScreenPlayModeTests.cs:55-60`). ⇒ **G8 prouve la géométrie du raycast et la fabrique du `.rg`** (le `.rg` est bien la 1ʳᵉ cible touchée, le fond est bien raycastable) — **jamais** que le module d'entrée du jeu est actif quand ㊴ est à l'écran. Cette propriété-là n'est tenue que par `F0_2c` sur la scène de démarrage, qui ne monte pas ㊴ | `ForensicScreenController.cs` (0 hit `EventSystem`) · `ForensicScreenPlayModeTests.cs:55-60` · `CharpenteMontageLocatairesPlayModeTests.cs:992` | **au montage de ㊴ dans la scène de démarrage** (hors lot) : une garde de la forme `F0_2c` — `HasActiveInputModule(EventSystem.current, …)` sur l'EventSystem **de production**, là où elle mesure une propriété du jeu. **Détecteur** : la postcondition 4 de la fixture §0 nomme explicitement qu'elle est une précondition d'**instrument** ⇒ le jour où ㊴ est monté, le mot « instrument » est le motif à chercher |
| **TD-1217** *(neuve, v4 — née de m2)* | **La CLASSE « une garde compare un montant/format par un LITTÉRAL recopié au lieu d'APPELER le formateur » n'est mesurée que sur UN motif.** Ce qui est compté : `grep -rn '"[0-9] [0-9][0-9][0-9]"' Assets/Tests` ⇒ **1 site**, `:1011`, fermé par ce lot ⇒ **0**. Ce qui n'est **pas** compté (§4.1 : énumérer les chemins) : les littéraux portant **U+202F**, le symbole **€**/**$** seul, un `"C0"` anglais (`Argent.cs:42`), une date, un pourcentage — chacun pourrait rendre une garde verte à vide de la même façon. Non balayé : **GEL MACHINE** (un gate E2E tournait), et un balayage de `Assets/Tests` sur 6 motifs n'est pas une lecture bornée | `Argent.cs:18`, `:39-40`, `:42` · `ForensicScreenPlayModeTests.cs:1011` | un balayage de `Assets/Tests` sur les **6** motifs énumérés ci-dessus, hors gel, avec la règle qui le ferme : **toute garde sur un montant APPELLE `Argent`**, jamais un littéral. **Détecteur** : la case §6 « 0 littéral `#f2c96b`/`#b08d3e` » a la même forme — y ajouter « 0 montant littéral » le jour du balayage |

**Fichiers CHAUDS — lignes listées ici, écrites nulle part ailleurs** : `dettes-client1.md` (les **6**
rangées + **TD-988 → FERMÉE**, citant ce design et le SHA du lot) · `docs_int/tech_debt_inventory.md`
(TD-1180, TD-1181, TD-1183, **TD-1216**, **TD-1217**) · `back.md` (une ligne pour TD-1180) ·
`error-codes.ts` et `instruments_pins.spec.ts` : **rien** · `string_table.ts` : les **8** clés neuves du
§4, à la ratification de f2.
⚠️ **Une dette CITÉE n'est pas une dette INSCRITE** : re-mesuré ce jour,
`grep -rn "TD-118[0-3]\|TD-121[6-9]" docs_int/tech_debt_inventory.md` ⇒ **0 hit** — aucune des six n'est
encore inscrite, et la plage **TD-1216..1219 est donc libre**. C'est au `coder` de ce lot de les écrire,
pas à ce design.

---

## 9. NON mesuré

- **Aucun corps réel d'achat capturé** : les 3 clés viennent du type et du `return`, pas d'une réponse
  vivante (G6 les tient par réflexion, pas par un corps).
- **Aucune bande autre que `silent`** observée sur un compte de démo.
- **Les 5 levées n'ont pas été provoquées** : leur chemin est **lu** (`envelope.interceptor.ts:224-244`
  → `codeForHttpStatus` → `renderError`), pas exécuté.
- **Aucun rendu Unity** : ni G8 ni aucune garde n'a tourné ; `RaycastAll` au centre est prescrit sur la
  foi du patron `F0_2c`, pas d'une exécution. **GEL MACHINE pour cette v4** : un gate E2E tournait —
  aucune commande lourde (ni Unity, ni `tsc`, ni `node`, ni `docker`, ni `python3` sur l'arbre) ;
  **lecture et écriture seulement** (`grep`, `rg`, `sed`, `od`, `git`). Tout chiffre de cette v4 vient
  d'un `grep … | wc -l` ou d'un `od -c` sur **une** ligne.
- **La fixture §0 n'a pas tourné.** Les deux leviers qu'elle emploie sont lus **dans le corps du
  package** (`EventSystem.cs:32-48` pour le setter public, `:472-481` pour l'écriture du module) et
  **dans un patron déjà sous revue ⊥** (`CharpenteMontageLocatairesPlayModeTests.cs:1186-1192`) — jamais
  exécutés ici. Ce qui pourrait encore surprendre : l'ordre `OnEnable` → `EventSystem.current = es` sur
  un `new GameObject(…, typeof(EventSystem))`. **Il porte son détecteur** (`:46 Debug.LogError`), c'est
  pour ça qu'il est différé et non deviné.
- **m4, classe C consignée (ruling 07/10)** : le littéral REUSE 2 du design porte des apostrophes
  **droites**, conformes à l'octet au site d'appel `ForensicScreenController.cs:249` (vérifié r3) ; le
  FR **servi** (`string_table.ts:3368`) porte des **U+2019**. Même clé (oracle vérifié) ⇒ aucun effet
  fonctionnel ; les deux ne diffèrent **qu'au repli**. **Ni correctif ni tour de juge.**
- **Les 11 slugs n'ont pas été rejoués dans cette v4** : aucun des 11 littéraux n'a bougé entre v3 et
  v4 (le seul mot touché est le **mot 1**, dont la **clé est désormais DÉRIVÉE** par `Libelle.CleDe`
  (`Libelle.cs:160-161`) au lieu d'être écrite — donc elle ne peut plus dériver du littéral). L'oracle
  reste une **case §6**, due au moment du code.
- **Les px du cadre neuf** ne sont pas mesurés (les 2 règles réemploient `.ac .st` et `.cta6`) ; aucun
  `mesurer-filets` lancé (TD-1043).
- **La locale EN** n'a pas été regardée sur ce pied (longueur de la note du prix dans `.note6`).
- **L'atelier bouge** : le compte de 172 et les 4 indices valent @454f4b6 et **doivent être
  re-mesurés** au moment de poser (péremption en tête).
- **Conflit avec le canon : aucun.** Rien n'est renommé, aucun tunable inliné, aucune migration
  ouverte, la réserve de districts n'est pas touchée.
