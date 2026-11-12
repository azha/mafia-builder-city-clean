# REVUE ⊥ n°1 — TD-955 `shell.entree` sur les surimpressions

Cible : `Tools/anim-l1/td-955-surimpression-entree/DESIGN.md` @ **7684d535** (270 lignes),
branche `design/td-955-surimpression-entree`, worktree `~/project/mafia-unity-design-surimpression`,
base `c70d6040`. Relecteur ⊥ : contexte neuf, n'a pas écrit le design.
**Aucun test joué** (ni Unity, ni E2E) : lecture + commandes statiques seulement, toutes lancées
depuis ce worktree.

## VERDICT : **NOT_APPROVED** — 1 BLOCKING, 4 MAJOR, 5 MINOR.

Le design est, sur sa **classification** et sur ses **ancres**, d'une exactitude que j'ai vérifiée
site par site et qui tient (§6 ci-dessous : 20+ comptes recomptés, tous justes). Le BLOCKING n'est
pas une erreur de raisonnement : c'est **un quatrième chemin de lecture des enfants directs de
`ContentSlot` que les deux balayages du design ne pouvaient pas voir**, et qui rend 4 planches
rouges. Le design NOMME ce trou en NON MESURÉ #4 — mais un trou qui, mesuré, rougit 4 tests n'est
plus un trou documenté : c'est la mesure suivante, due maintenant (socle §4.12).

---

## 1. BLOCKING

### B1 — `CaptureSousShell` résout `nomFeuille` parmi les FRÈRES de l'hôte : 4 planches sur 5 deviennent rouges

**CLASSE** : *lecture des enfants directs de `ContentSlot` obtenue par `ecran.transform.parent`* —
ni un `ContentSlot.Find(`, ni un `ContentSlot.childCount|GetChild`, donc **invisible aux deux
balayages du §2(c) et à la case statique du §6**.

**Le code** — `Assets/Tests/PlayMode/CaptureSousShell.cs:292-317` :

```csharp
if (!string.IsNullOrEmpty(nomFeuille))
{
    Transform parentHote = ecran.transform.parent;          // :294  ← ContentSlot
    Transform feuille = null;
    float rechercheFeuille = 0f;
    while (rechercheFeuille < 10f && feuille == null)
    {
        if (parentHote != null)
            for (int k = 0; k < parentHote.childCount; k++)  // :300  ← enfants DIRECTS
                if (parentHote.GetChild(k).name == nomFeuille) { feuille = parentHote.GetChild(k); break; }
        ...
    }
    if (feuille == null)
    {
        ...
        echecs.Add($"{nom} : feuille « {nomFeuille} » introuvable parmi les frères de "
                   + $"l'hôte — la garde mesurerait un hôte sans pixel. Fratrie :{fratrie}");
        yield break;                                        // :314
    }
    racineT = feuille;                                      // :316
}
```

Après le changement, la feuille d'un locataire **F2** n'est plus un **frère** de l'hôte mais son
**enfant** (c'est tout l'objet du lot). La boucle `:300` ne la trouve donc **jamais**, la recherche
expire au bout de 10 s, et `echecs.Add(...) ; yield break` tombe — la planche échoue, avec un
message qui accuse l'écran au lieu du harnais.

**Le dépôt écrit lui-même le mécanisme**, deux fois, et le design est passé devant :
- `PlancheEcransCapturePlayModeTests.cs:182-186` : « ⑧ est du côté « dessine dans un FRÈRE de son
  hôte » de la frontière que ce harnais nomme … cet écran pose DEUX objets en enfants directs de
  `ContentSlot`, le fond puis la feuille. »
- `PlancheChantierCCapturePlayModeTests.cs:109` : « `nomFeuille` cherche parmi les FRÈRES de
  l'hôte — le passer ici ferait [échouer la capture] ».
- `PlancheEcransManquantsCapturePlayModeTests.cs:110` : « ⚠️ `nomFeuille` : **ces sept-là**
  dessinent dans un FRÈRE de leur hôte, pas sous eux ». *Les mêmes sept que le design énumère en
  §2 « Options écartées ».*

**LE COMPTE DE LA CLASSE SUR TOUTE LA POPULATION** — 5 sites passent `nomFeuille`, **4 rougissent** :

```
$ rg -n 'nomFeuille' Assets/Tests | grep -v CaptureSousShell.cs | grep 'nomFeuille:'
Assets/Tests/PlayMode/PlancheEcransCapturePlayModeTests.cs:207:            }, echecs, nomFeuille: "LieutenantSheet");
Assets/Tests/PlayMode/PlancheEditeurDeReglesCapturePlayModeTests.cs:136:                nomFeuille: "LieutenantSheet",
Assets/Tests/PlayMode/PlancheEcransManquantsCapturePlayModeTests.cs:121:                nomFeuille: "AccueilHlCard",
Assets/Tests/PlayMode/PlancheEcransManquantsCapturePlayModeTests.cs:127:                nomFeuille: "AutonomyInboxSheet");
Assets/Tests/PlayMode/PlancheEcransManquantsCapturePlayModeTests.cs:176:                nomFeuille: "LieutenantSheet");
```

| site | feuille nommée | écran | famille | après le lot |
|---|---|---|---|---|
| `PlancheEcransCapturePlayModeTests.cs:207` | `LieutenantSheet` | `LieutenantScreenController` | **F2** | **ROUGE** |
| `PlancheEditeurDeReglesCapturePlayModeTests.cs:136` | `LieutenantSheet` | `LieutenantScreenController` | **F2** | **ROUGE** |
| `PlancheEcransManquantsCapturePlayModeTests.cs:176` | `LieutenantSheet` | `LieutenantScreenController` | **F2** | **ROUGE** |
| `PlancheEcransManquantsCapturePlayModeTests.cs:127` | `AutonomyInboxSheet` | `AutonomyInboxController` | **F2** | **ROUGE** |
| `PlancheEcransManquantsCapturePlayModeTests.cs:121` | `AccueilHlCard` | `DashboardController` | panneau du **shell** | VERT (intouché) |

Les deux feuilles concernées sont bien bâties sur la racine `mountParent` :

```
$ rg -n 'NewUI\("LieutenantSheet"|NewUI\("AutonomyInboxSheet"' Assets/Scripts
Assets/Scripts/Operational/Autonomy/AutonomyInboxController.cs:429:  GameObject card = NewUI("AutonomyInboxSheet", root);
Assets/Scripts/Operational/Lieutenant/LieutenantScreenController.cs:1304: GameObject card = NewUI("LieutenantSheet", root);
```
avec `Transform root = mountParent != null ? mountParent : canvas.transform;`
(`AutonomyInboxController.cs:417`, `LieutenantScreenController.cs:1296`).

Et `AccueilHlCard` survit bien parce qu'il est posé par le shell, pas par un locataire :
`AppShell.cs:1872` et `:1895` (`NouveauPanneauAccueil<HighestLeverageCardController>("AccueilHlCard", …)`),
donc enfant **direct** de `ContentSlot` (`:1923`). Le design a raison sur ce point précis (§3, témoin
`CaptureSousShell.cs:441-443`) — ce qui rend l'omission des quatre autres d'autant plus coûteuse.

**Pourquoi c'est BLOCKING et pas IMPORTANT.** Le code écrit d'après ce design **serait faux** :
§2 annonce « 9 sites de test à requalifier » et §3 déclare le harnais de capture **amélioré**
(« l'extinction des voisins devient exacte au lieu d'être nominale ») alors que sa **résolution de
racine** est cassée en amont. Aucun des deux recomptes du §6
(`ContentSlot\??\.Find\(` = 13 → 4, `transform\.SetParent\(` = 3) ne peut le voir, et `tsc`/typecheck
non plus : la case statique de V14 sortirait **verte** avec 4 planches rouges derrière.

**Ce qu'il faut au design** (je ne corrige pas, je dis ce qui manque) : porter
`CaptureSousShell.cs:292-317` dans l'inventaire du §2(c) ; dire si la recherche descend d'un cran
(`ecran.transform` au lieu de `ecran.transform.parent`), cherche **des deux côtés**, ou si les 4
sites perdent `nomFeuille` (la racine redevenant l'hôte, qui porte désormais un `RectTransform` —
ce qui ferme aussi l'autre moitié du défaut nommé à `PlancheEcransCapturePlayModeTests.cs:180-183`,
« `Tenant_LieutenantScreenController` n'est pas un RectTransform ») ; et **recompter la classe**
plutôt que les 4 instances : toute lecture de `ContentSlot` obtenue autrement que par le nom
`ContentSlot` (ici `ecran.transform.parent`) est hors des deux motifs balayés.

---

## 2. MAJOR

### M1 — La plage de dette TD-1170..1179 n'est attribuée par aucun registre (V10)

§7 : « **Dette ouverte par ce lot** (plage attribuée : TD-1170..1179) ». Mesure :

```
$ rg -n 'TD-117[0-9]' .
./Tools/anim-l1/td-955-surimpression-entree/DESIGN.md:112   (…)
./Tools/anim-l1/td-955-surimpression-entree/DESIGN.md:239
./Tools/anim-l1/td-955-surimpression-entree/DESIGN.md:240
./Tools/anim-l1/td-955-surimpression-entree/DESIGN.md:243
./Tools/anim-l1/td-955-surimpression-entree/DESIGN.md:246
```
⇒ **TD-1170, TD-1171, TD-1172 n'existent que dans ce design.** Les seules plages client réellement
attribuées dans le dépôt :

```
$ rg -n 'plage TD-' Tools/juge-donnees/*.md
Tools/juge-donnees/dettes-client1.md:1:# Dettes client — CLIENT-1 (plage TD-751 à TD-759)
Tools/juge-donnees/dettes-client2.md:47:> Numérotation : plage TD-950/959 attribuée par f2 le 11/11
   (TD-940 collisionnait avec la plage de BACK-1, 940-949) ; TD-940 renuméroté TD-950.
```

« Plage **attribuée** » est un COMPTÉ présenté sans mesure : rien n'attribue 1170-1179, et le
registre voisin documente justement une collision 940/949 payée pour la même raison. V10 et la
leçon « les plages d'ids sont l'INDEX D'ATTRIBUTION » s'appliquent telles quelles. ⇒ dire d'où vient
la plage, ou prendre la suite de `dettes-client2.md` (TD-957/958/959, trois libres pour trois
dettes), et **inscrire** les trois entrées dans `dettes-client2.md` — une dette citée dans un design
n'est pas une dette inscrite.

### M2 — Énoncés rendus FAUX par le lot, non amendés — 6 sites, dont le §2 en déclare un « ligne 192 seule »

Le design amende 2 documents et **une ligne** de `CatalogueHud.cs`. Or le changement rend faux, dans
le code lui-même, au moins 6 énoncés porteurs (V17 : amender un énoncé faux ; socle « ce qui MENT ») :

1. **`CatalogueHud.cs:189-190`** — le `<summary>` de `ShellEntree` : « Cible : `ContentSlot` (le
   locataire n'a pas encore de racine : son UI naît au `Start()` suivant). **Montages d'ONGLET
   seulement** ». Le design n'amende que `:192` (la chaîne `Source`) et écrit explicitement
   « `CatalogueHud.cs` — **ligne 192 seule** » (§2, Fichiers chauds). Les deux lignes juste
   au-dessus disent la même chose devenue fausse.
2. **`AppShell.cs:481`** — « le contenu d'une surimpression est bâti dans `ContentSlot` au `Start()`
   suivant, **mêlé à celui de la racine** ». Le design cite ce bloc (TD-1172, « sa précondition est
   remplie ») mais laisse l'énoncé.
3. **`AppShell.cs:2039-2042`** (docstring d'`UnmountCurrentTenant`) — « **the host itself carries no
   visual children** ; every controller creates fresh UI objects and parents them to the injected
   `root` ». Faux pour les 11 F2 après le lot, et c'est la doc du chemin de destruction que le §3
   invoque.
4. **`AppShell.cs:964-966`** — « `DashboardController.BuildLayout()` … parente SON PROPRE fond plein
   écran opaque (`DashboardBackdrop`) **DIRECTEMENT sous `ContentSlot`** (comme tout tenant hors
   confinement de son propre host) ».
5. **`AppShell.cs:1091-1092`** — « pour qu'ils deviennent **les frères CADETS** de
   `DashboardBackdrop`/`DashboardSheet` ». Après le lot ils ne sont plus frères du tout (le §3 le
   démontre, et conserve la frame de marge — correctement — mais laisse la phrase).
6. **`catalogue-mouvements.md:80`** — « le **PREMIER** montage de la session est exclu de
   `shell.entree` ». Avec `premiereSurimpressionFaite`, **deux** montages sont exclus au cold-open.
   Le §7 s'appuie sur cette ligne pour conclure « Conflit avec le canon : aucun » sans l'amender.

Vérifié : `:189-190`, `:192`, `:240-245` par lecture de `CatalogueHud.cs` ; `:481`, `:964-966`,
`:1091-1092`, `:2039-2042` par lecture d'`AppShell.cs` ; `catalogue-mouvements.md:80` par `sed -n '80p'`.

(Je ne compte PAS comme faux `ReputationScreenController.cs:35` « On bâtit sous `mountParent` » :
littéralement vrai après le lot, `mountParent` devenant l'hôte. Idem pour les 9 commentaires
« SOUS L'HÔTE, PAS SOUS `mountParent` » de F1 : ils restent vrais, mais la distinction qu'ils
nomment disparaît — à signaler, pas à corriger.)

### M3 — `Tools/lister-parties-propres-des-ecrans.py` : un instrument dont la prémisse devient fausse, et qui ne peut pas s'en apercevoir

Le brief demandait les outils `Tools/*.py` ; l'inventaire du design (« 5 fichiers de production,
9 sites de test, 2 documents ») n'en porte aucun.

`Tools/lister-parties-propres-des-ecrans.py:2` : « *Quels écrans parentent leurs PARTIES sous
`mountParent` — **donc en FRÈRES de leur host** ?* » et `:11-12` : « une garde de RANG DE FRATRIE lit
« ce qui vient après moi » et compte l'écran comme son propre fossoyeur ». Après le lot, bâtir sous
`mountParent` **est** bâtir sous l'hôte : les 11 écrans que son motif `:35`
(`Transform\s+(\w+)\s*=\s*mountParent\s*!=\s*null\s*\?\s*mountParent`) continue de trouver ne sont
plus « frères de leur host » du tout. L'outil rendra la même liste avec un titre devenu faux.

Aggravant : son **témoin** (`:31`, `TEMOIN = ('LieutenantScreenController', 'LieutenantBackdrop')`)
matche toujours — le contrôle positif qu'il porte pour se protéger d'un motif faux **ne peut pas
voir ce changement-ci**, parce qu'il vérifie le motif, pas la propriété. Aucun appelant dans le
dépôt (`rg -n 'lister-parties-propres' .` = 0 hit) ⇒ ce n'est pas une garde de la suite, donc pas un
BLOCKING ; c'est un instrument qui mentira à la prochaine session qui l'ouvrira.

### M4 — La raison donnée pour remplacer `P3a` est mesurablement fausse (la garde resterait VERTE)

§5 : « son assertion « une surimpression ne pose pas `shell.entree` » est **ce que TD-955
renverse** ⇒ §5 du socle, elle est **remplacée** ». Le corps dit autre chose —
`PassagesL1PlayModeTests.cs:293-307` :

```csharp
shell.MonterLocataireEnSurimpression<DashboardController>();
yield return null;
A(r, 100f);
Assert.IsTrue(shell.EntreeOngletPourTest.EstNul, "une surimpression ne pose pas `shell.entree`");   // :303
Assert.IsFalse(RegieMouvement.ValeurEcrite(shell.ContentSlot, Propriete.Alpha, out _));             // :304
Assert.AreEqual(1f, AlphaDeContentSlot(), 1e-4f, "l'écran visible dessous reste à α = 1");          // :305
```

`EntreeOngletPourTest` est le handle de **l'onglet** (`AppShell.cs:1495-1496`,
`public Handle EntreeOngletPourTest => entreeOnglet;`). La sœur proposée au §2(a).5 est « **sans
handle mémorisé** » : elle n'écrit donc jamais `entreeOnglet`. ⇒ **les trois assertions de P3a
passeraient telles quelles après le lot.** La règle du §5 invoquée (« une garde qu'on ne peut
satisfaire qu'en cassant ce qu'elle protège se REMPLACE ») **ne s'applique pas** : la garde est
satisfaisable.

Ce qui devient faux, c'est son **message** (`:303`, « une surimpression ne pose pas `shell.entree` »)
— un commentaire-assertion devenu mensonger, exactement la classe M2. La décision (remplacer par
F2+F3) peut rester la bonne, mais elle doit s'appuyer sur « la garde dirait le faux en restant
verte », pas sur « TD-955 la renverse ». Un correctif gratuit : F2 reprend
`Assert.IsFalse(RegieMouvement.ValeurEcrite(shell.ContentSlot, Alpha, out _))` (`:304`) et pas
seulement l'α — un α à 1 n'exclut pas une piste qui écrit 1.

---

## 3. MINOR — 5, comptés, aucun ne demande de tour

| # | finding | evidence |
|---|---|---|
| m1 | §2(a).1 et « Fichiers chauds » datent `new GameObject($"Tenant_…")` de **:1169** ; il est à **:1168** (`:1169` est le commentaire « Parent the HOST itself… »). | `grep -n 'host = new GameObject' Assets/Scripts/Shell/AppShell.cs` → `1168:` |
| m2 | §2(d) : « aucune garde ne [lit la chaîne `Source`] : balayage des tests = 0 ». G1 la lit, en **production**. Conclusion inchangée (contrôle de non-vacuité seulement), mais l'« aucun » porte sur une population restreinte (§4.1). | `Gardes.cs:57` : `if (string.IsNullOrWhiteSpace(e.Source)) v.Add("G1 " + id + " : Source vide");` |
| m3 | §4 (Q-d) cite `Gardes.G4` à `Gardes.cs:95-116` ; la méthode est à `:98-117`. | `grep -n 'public static List<string> G4'` → `98:` |
| m4 | §6 cite `CatalogueHud.Entrees` à `:243-245` ; le champ est déclaré `:240`, la liste court `:240-245`. Le **compte** (15) est juste. | `grep -n 'Entrees' …/CatalogueHud.cs` → `240:` ; 10 + 2 + 3 = 15 |
| m5 | « Fichiers chauds, pour le fusionneur » donne des numéros **absolus** sans texte d'ancrage. Le lot `lot/client1-couts-30-v15-2026-11-11` insère 44 lignes à `AppShell.cs:580` : après sa fusion, 1168/1177/1187/1497/1612/1693 deviennent 1212/1221/1231/1541/1656/1737. | `git diff c70d6040...lot/client1-couts-30-v15-2026-11-11 -- Assets/Scripts/Shell/AppShell.cs \| grep '^@@'` → `@@ -580,6 +580,50 @@` |

---

## 4. Ce que j'ai éprouvé et qui TIENT — recompté, pas relu

Je le consigne pour que l'auteur ne remesure pas : chaque ligne ci-dessous a été recomptée par
commande depuis ce worktree.

**Le rayon (point 1 du brief) — re-classé entièrement, corps de chaque `SetMountParent` ouvert.**

```
$ rg -c 'class \w+ : MonoBehaviour, (MafiaCleanCity\.Shell\.)?IShellTenant' Assets/Scripts | …  → 30
$ rg -c 'public void SetMountParent' Assets/Scripts | …                                        → 30
$ rg -n 'mountParent != null \? mountParent' Assets/Scripts | wc -l                            → 11   (F2)
$ rg -n 'mountParent != null \? transform'   Assets/Scripts | wc -l                            →  9   (F1)
```
⇒ F1 = 9, F2 = 11, F3 = 30 − 20 = 10. **Les trois comptes du §1 sont exacts.** J'ai ouvert les 30
corps (`smp.txt`, 360 lignes) : la frontière passe bien où le design la met.

**Les 13 `ContentSlot.Find` — 9 / 4, site par site : exact.**
`rg -o 'ContentSlot\??\.Find\(' Assets/ | wc -l` → **13**. Requalifient : `CityMapRoot`
(`AppShellPlayModeTests.cs:219`, `:241`, `VuePrincipaleCapturePlayModeTests.cs:317`,
`ParcoursJoueurNeufCapturePlayModeTests.cs:176`), `DetailPanel` (`AppShellPlayModeTests.cs:388`,
`NavigationPlayModeTests.cs:119`, `CharpenteMontageLocatairesPlayModeTests.cs:213`),
`LieutenantBackdrop` (`AppShellPlayModeTests.cs:236`), `DistrictInteriorRoot`
(`DistrictInteriorDioramaPlayModeTests.cs:137`) = **9**. Survivent : `AccueilExceptionQueue`
(`ParcoursJoueurNeufCapturePlayModeTests.cs:324`), `CoffreFerme` (`RetourGpLotBPlayModeTests.cs:753`,
`CoffrePlayModeTests.cs:64`), `MenuPlus` (`MenuPlusGeometriePlayModeTests.cs:115`) = **4**. ✔

**Les autres lecteurs d'enfants directs, classés un par un (§4.5) — tous saufs, sauf B1.**
`CarteVillePlayModeTests.cs:210` et `FamilleCapturePlayModeTests.cs:105` : attente de
**stabilité** du compte, aucune égalité assertée ⇒ sauf. `ConflitDesignSystemCapturePlayModeTests.cs:82-86` :
éteint tout sauf `ecran.transform` (Conflit = F1, l'hôte EST la racine) ⇒ sauf, et plus exact après.
`MenuPlusGeometriePlayModeTests.cs:237/263` : compare des `GetInstanceID` avant/après, le compte
post-clic est informatif ⇒ sauf. `RetourGpLotBPlayModeTests.cs:799`, `RetourSerie6PlayModeTests.cs:105` :
cherchent `MenuPlus`, posé par le shell (`AppShell.cs:1394`) ⇒ sauf. `CoffrePlayModeTests.cs:66`
(`childCount == 1`) : panneau du shell ⇒ sauf, le design a raison. `CaptureSousShell.cs:243`,
`:487-492`, `:609-614` : différence sur les enfants directs, l'hôte porte tout ⇒ sauf, et
effectivement **plus exact** (le design a raison). `CaptureSousShell.cs:480-484` : branche morte pour
F2 ⇒ TD-1170, bien vu. **`CaptureSousShell.cs:292-317` : ROUGE ⇒ B1.**

**L'option de rayon plus petit (point 5 du brief) est réfutée PAR LA MESURE, et la mesure est juste.**
13 types distincts montés en surimpression (`rg -o 'MonterLocataireEnSurimpression<([A-Za-z]+)>' -r '$1' | sort -u`).
Les 7 F2 qui « ne feraient rien en silence » sont **exactement** la liste du design : `DashboardController`,
`CityMapController`, `ExceptionQueueController`, `AutonomyInboxController`, `BuildingCardController`,
`ExceptionDetailController`, `LieutenantScreenController`. 13 − 7 = 6 qui fondraient. ✔ La variante
« racine seulement dans `MonterLocataireEnSurimpression` » est donc bien réfutée, pas écartée par goût.
**Réponse au point 5 : oui, le rayon est proportionné** — le ticket est « animer l'entrée des
surimpressions », et 7 des 13 écrans concernés ne peuvent pas l'être sans ce changement de contrat.
Le ruling 11/11 (petit ticket = 1 page) ne mord pas : 270 lignes pour un changement de contrat de
montage de 30 locataires est le cas « surface neuve », pas le petit ticket.

**La régie (point 2 du brief) — tout vérifié dans le corps, rien à redire.**
`PistesMax = 48` (`MouvementTunables.cs:13`), `PistesParEcranMax = 16` (`:28`), `CanauxParPisteMax = 6`
(`:32`), `HorsChampLibereS = 30f` (`:42`) : **les quatre ancres sont exactes au numéro**. `G4` est un
contrôle **statique du catalogue** (`Gardes.cs:98-117` : somme des `Pistes` par écran résolu), donc
réutiliser `shell.entree` sur une seconde cible ne l'alourdit pas — et `P3f`
(`PassagesL1PlayModeTests.cs:401-407`) asserte bien `AreEqual(PistesParEcranMax, sommeUn)`, marge 0 :
**une entrée sœur `"*"` ferait rougir les deux. Le REUSE est la bonne décision, et il est prouvé.**
`Attacher(Entree, RectTransform, Reglage, …)` (`RegieMouvement.cs:70`) exige bien un `RectTransform`
⇒ le cast du §2(a).4 est nécessaire. `RegieInterne.cs:119-120` pose le `CanvasGroup` si absent ;
`:348` le rend à 1 (`cgPose ? 1f : baseF`) ⇒ Q-a juste. `Regie.cs:234` est bien
`LibererCiblesNulles(); // (1)` en tête de `Tick` ⇒ la piste orpheline se libère seule, Q-b juste.
`Detacher` `:205-208`, `DetacherSous` `:210` ⇒ rien à écrire, juste. Q-c (deux fondus sur deux
racines) : `ValeurEcrite` (`Regie.cs:152-164`) montre bien un couple (cible, propriété) par
occupant ⇒ pas de dispute. **TD-956 laissé ouvert : acceptable** — `Modele.cs:12` dit mot pour mot
« Aucune n'écrit `blocksRaycasts` ni `interactable` (G8) », la 3ᵉ issue exige un chemin de
restitution qui tienne sur handle nul, et le design le dit au lieu de le cacher.

**F4 / cold-open (point 2) : le raisonnement tient.** `AcquireSessionThenActivateHome` fait bien
`ActivateTab(Tab.Empire)` **puis** `MonterLAccueil()` sur ses **deux** branches (`AppShell.cs:944-945`
et `:1078-1079`) ⇒ `premierMontageFait` est déjà consommé quand l'Accueil monte : le drapeau sœur est
**nécessaire**, pas une commodité. `RouvrirLeCoffre` remet `premierMontageFait = false` à `:1693` ⇒
même ligne, la relance est couverte. ✔

**Ordre de fratrie / insets (point 1) : le « renforcement » du §3 est réel, je l'ai refait.**
Aujourd'hui les 4 panneaux arrivent après `DashboardBackdrop`/`DashboardSheet` grâce à la frame de
marge (`AppShell.cs:1087`) ; après le lot, l'hôte du Dashboard a son index figé au montage (`:1177`),
donc **avant** `NouveauPanneauAccueil` (`:1922-1923`) ⇒ les panneaux restent cadets **sans dépendre du
timing**. Garder la frame de marge (§7 Deviations) est la bonne option conservatrice.
`PublierInsetsDuChrome()` est bien appelée `:1183`, **avant** `AddComponent<T>` (`:1186`) et publie
dans un statique (`:2080`) ⇒ rien à déplacer, juste. Ne pas porter les insets sur la racine est juste
et le dépôt le dit déjà à `AppShell.cs:1179-1182` (« `ContentSlot` couvre tout le canvas par
conception … s'y étirer met le titre derrière le bandeau »). `CanvasRacine.Resoudre` (`:24-26`)
remonte depuis une racine toujours sous `ContentSlot` ⇒ même Canvas, juste.

**Les 6 appelants d'`UnmountCurrentTenant` sont exacts** : `:244`, `:275`, `:368`, `:1387`, `:1584`,
`:1648` (`grep -n 'UnmountCurrentTenant'`), et `:2035-2050` détruit bien `MountedTenantGameObject`
**et** tous les enfants de `ContentSlot` ⇒ « aucun chemin de destruction à créer » est juste.

**Les 3 sites d'auto-parentage sont exacts et exhaustifs** :
`rg -n '^\s+transform\.SetParent\(' Assets/Scripts` → `DailyReviewScreenController.cs:141`, `:1025`,
`DecisionDetailScreenController.cs:194` — **3**, aux lignes dites. La garde locale
`parent != transform` est la bonne forme ; le NON MESURÉ #1 (`SetParent(self)`) est honnêtement
déclaré **et** rendu sans objet, ce qui est la bonne manière de le laisser ouvert.

**Toutes les autres ancres `AppShell.cs` citées sont exactes** (vérifiées une par une par `sed -n`) :
413, 468, 480-483, 579, 586, 594, 620, 973, 1153, 1177, 1183, 1187, 1394, 1484, 1497-1504, 1588,
1612-1623, 1654, 1693, 1909, 2035-2050. Idem `dettes-client2.md:45` (TD-955),
`catalogue-mouvements.md:439` et `:80`. C'est un design qui a lu ce qu'il cite.

**Point 4 du brief — le conflit avec `lot/client1-couts-30-v15-2026-11-11` : je l'ai TRANCHÉ PAR LA
COMMANDE, et il se résout favorablement.** Le NON MESURÉ #5 du design peut être fermé :

```
$ git diff c70d6040...lot/client1-couts-30-v15-2026-11-11 | grep -E '^\+.*class .*IShellTenant'        → 0
$ git diff c70d6040...lot/client1-couts-30-v15-2026-11-11 | grep -E '^\+' \
      | grep -E 'ContentSlot\??\.(Find|childCount|GetChild)'                                            → 0
$ git diff c70d6040...lot/client1-couts-30-v15-2026-11-11 | grep -E '^\+' \
      | grep -E 'mountParent != null \? mountParent'                                                    → 0
$ git diff c70d6040...lot/client1-couts-30-v15-2026-11-11 -- Assets/Scripts/Shell/AppShell.cs | grep '^@@'
  @@ -580,6 +580,50 @@      @@ -1841,14 +1885,14 @@      @@ -1860,7 +1904,7 @@
```
⇒ **0 nouveau locataire, 0 nouvelle lecture d'enfant direct, 0 nouveau F2.** Ses 5 nouveaux sites de
surimpression (`SuivreLaNavigationCo` ×3, `DecisionDetail`, un `AutonomyInbox`) héritent du
changement sans modification — le design a raison sur ce point. Ses nouvelles lectures sont toutes
**récursives** (`ContentSlot.GetComponentsInChildren<T>(false)`, 4 sites) et trouvent le composant
**sur l'hôte**, inchangé. Et **aucun hunk ne chevauche les lignes du design** (580-630 et 1841-1866
contre 1168-1187 / 1497-1504 / 1612-1623 / 1693) ⇒ pas de conflit textuel, seulement le décalage m5.

**Les 8 questions du §5 (point 3 du brief), par garde.** Chaque garde S1-S6 porte bien une colonne
« contrôle positif » nommant une faute injectée qui DOIT rougir ; j'ai vérifié que les trois patrons
cités existent et disent ce qu'on leur fait dire : `P3b` (`:311-330`) pour l'horloge figée et
l'anti-vacuité `Assert.Greater(…GetComponentsInChildren<Graphic>(true).Length, 0)` (`:321`), `P3e`
(`:372-398`) pour la saturation **relue** jusqu'au refus (« le quota est un plafond de la régie, pas
un nombre recopié ici », `:377`), `EntreesL1CapturePlayModeTests.cs:104` pour le `null` d'Unity.
(2) est traitée, (3) lit l'α réel, (6) nomme 3 instants, (8) compare `ContentSlot.childCount` à
lui-même. **Une réserve, non bloquante** : S4 asserte à la fois une profondeur
(`Find("Tenant_…").Find("CityMapRoot")`) et un delta de `childCount` — deux grandeurs dans une
garde ; les séparer rendrait le rouge attribuable. Et **F0_4c est correctement traitée** : son motif
`MotifCorpsDeMontage = "tenant.SetMountParent(ContentSlot)"`
(`CharpenteMontageLocatairesPlayModeTests.cs:511`) tomberait bien à 0, le test dit lui-même qu'un 0
« signalerait que le motif est devenu FAUX » (`:565-567`), et la propriété protégée est bien « **un
seul** corps de montage » — le motif amendé `"tenant.SetMountParent("` reste qualifié par son
receveur, donc exclut toujours la prose (`IShellTenant.…`, contrôle négatif `:534`). **Ce n'est pas
une garde de syntaxe laissée en garde de syntaxe** : c'est une garde de syntaxe dont le design a
identifié la propriété et recentré le motif dessus, avec ses 4 `[TestCase]` à recopier. Bien joué.

**Point 6 — le NON MESURÉ.** Sur les 5 points nommés : #1 (SetParent(self)) rendu sans objet par une
garde ⇒ se garde. #2 (récursivité d'`IsChildOf`) contourné par une assertion de profondeur explicite
⇒ se garde, et se salue. #3 (F3 et la conversion implicite) ⇒ se garde, le changement ne peut que
l'améliorer. #5 ⇒ **fermé par ma mesure ci-dessus**. **#4 ne se garde pas** : c'est lui qui portait
B1. « Un test qui obtiendrait le slot par un autre chemin n'est pas couvert » décrit **exactement**
`ecran.transform.parent` de `CaptureSousShell.cs:294` — le design a nommé le trou et ne l'a pas
mesuré, alors qu'une seule commande (`rg -n 'transform\.parent' Assets/Tests`) le montrait, et que
le résultat change la liste des sites à requalifier. §4.12 : due maintenant ⇒ BLOCKING.

---

## 5. Auto-audit du verdict

J'affirme avoir **ouvert le corps** de tout ce que j'asserte ici : les 30 `SetMountParent`,
`ConstruireLocataire` et `MonterLocataireEnSurimpression`, `AnimerEntreeDeLOnglet`, `Regie`/`RegieInterne`/
`Gardes.G4`/`MouvementTunables`/`CatalogueHud`, `PassagesL1PlayModeTests` (P3a/P3b/P3e/P3f),
`CharpenteMontageLocatairesPlayModeTests.F0_4c`, `CaptureSousShell` (:216-232, :243, :286-345,
:360-392, :438-445, :455-500, :600-618, :1345-1365), les 5 sites `nomFeuille` et les 13 sites
`ContentSlot.Find`. Les comptes de B1 (5 sites, 4 rouges) et du §4 (30 / 9 / 11 / 10 / 13 / 9 / 4 /
3 / 15 / 1) sont des sorties de commande collées, pas des lectures de terminal.

**Je n'ai PAS** lu `global_conventions_core.md:126` (absent de cet arbre, comme le design le dit) ;
je n'ai donc pas vérifié F4 **au canon**, seulement à son relais `catalogue-mouvements.md:80`. Je ne
transforme pas ce trou en BLOCKING : les deux lectures possibles du canon (« le premier montage » ou
« le chemin critique cold-open ») rendent le drapeau sœur **plus** conservateur, pas moins — la
décision ne change pas. Je n'ai lancé **aucun** test : B1 est établi par lecture de flot de
contrôle (`feuille` reste null ⇒ `echecs.Add` + `yield break`), pas par un run.

**Pour lever ce verdict** : traiter B1 (le seul), et dire en une ligne ce qui est fait de M1-M4.
M2, M3 et les 5 MINOR sont des notes — pas de tour de revue dû pour eux.
