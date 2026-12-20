# ㉚ la CAUSE du bouchon — REVUE ⊥ 1 (contexte neuf, auteur ≠ relecteur)

**Cible** : `Tools/chaine-cause-30/DESIGN.md` @ `6f3e8282`, branche `design/chaine-cause-client-30`,
worktree `/home/erutheone/project/mafia-unity-design-cause` (base `a28cf6c1`).
**Contrat back** : `mafia-design-bouchon` @ `77094fde`, `docs/superpowers/specs/2026-11-12-graphe-cause-bouchon.md` (lu en entier, 214 l.).
**Back de base** : `/home/erutheone/project/mafia-cumul-1114` @ `44a645a2`. **Atelier** : `/home/erutheone/project/atelier3d-mafia` (master).
**Régime** : statique seulement — aucun test, aucun run Unity, aucun docker, aucune écriture hors de ce fichier.

## VERDICT : **NOT_APPROVED** — 1 BLOCKING · 3 MAJOR · 4 MINOR

Auto-audit : chaque finding ci-dessous porte la commande qui l'a produit et sa sortie collée. Les
affirmations du design que je déclare VÉRIFIÉES (§6) ont été ouvertes **dans le corps du fichier**,
jamais depuis un commentaire ni depuis un design voisin.

---

## 1. BLOCKING

### B1 — G-C1 : la valeur attendue n'est pas rejouée par le corps que §2 prescrit

`DESIGN.md:31` (§2) pose littéralement le code à écrire :

```
if (m.EstLaCause) { TextMeshProUGUI c = NouveauTexteFiche(n.transform, "Cause", "↳ " + Libelle.Gabarit("appro.etiquette.c_est_ici_que_ca_bouche", "C’est ici que ça bouche"), 6.4f, EncreFleche, false); … }
```

Le texte rendu vaut donc **`"↳ C’est ici que ça bouche"`**.

`DESIGN.md:49` (G-C1) asserte :

> « et le texte de chacun == `ValeurAttendue.Cle("appro.etiquette.c_est_ici_que_ca_bouche", "C’est ici que ça bouche")` — l'**EFFET**, pas la recette »

— **sans le `"↳ "`**. Et `DESIGN.md:53` q.(3) fixe bien l'objet de la lecture : « l'EFFET : le texte
rendu, **lu sur le `TextMeshProUGUI`**, pas les paramètres de l'appel ».

⇒ La garde écrite telle quelle est **ROUGE sur du code JUSTE**. Le coder doit dévier du design pour
la faire passer, et la direction de la déviation n'est pas écrite (ajouter le glyphe à l'attendu, ou
le retirer du rendu — ce second choix casserait l'argument d'indentation de `DESIGN.md:34`).

**Le dépôt a déjà le patron exact**, et il inclut le glyphe —
`Assets/Tests/PlayMode/ChaineDApproScreenPlayModeTests.cs:525` :

```
525:            CollectionAssert.Contains(ecran.RenderedTexts, "↳ " + ValeurAttendue.Cle("appro.etiquette.refoule_vers", "refoule vers") + " " + Nom("Soudure Varne", "1501"),
```

**CLASSE** : « valeur attendue d'une épingle de texte **non rejouée** par le corps que le design
prescrit d'appeler ». **Population dans ce design** : 1 épingle de texte (G-C1). Les deux autres
gardes n'assertent pas de texte (G-C2 = comptes et porteur ; G-C3 = noms de champs + valeur
booléenne), donc 1/1 touchée. La classe est fermée en changeant **un** jeton.

Commandes :

```
$ cd /home/erutheone/project/mafia-unity-design-cause
$ grep -n 'ValeurAttendue.Cle("appro.etiquette.refoule_vers"' Assets/Tests/PlayMode/ChaineDApproScreenPlayModeTests.cs
525:            CollectionAssert.Contains(ecran.RenderedTexts, "↳ " + ValeurAttendue.Cle("appro.etiquette.refoule_vers", "refoule vers") + " " + Nom("Soudure Varne", "1501"),
$ grep -n '' Assets/Scripts/Operational/ChaineDAppro/ChaineDApproScreenController.cs | sed -n '838,842p'
838:                TextMeshProUGUI fl = NouveauTexteFiche(n.transform, "Refoule",
839:                    "↳ " + Libelle.Gabarit("appro.etiquette.refoule_vers", "refoule vers") + " " + balise, 6.4f, EncreFleche, false);
840:                fl.richText = true;
841:                fl.enableWordWrapping = true;
842:                TrackText("↳ " + Libelle.Gabarit("appro.etiquette.refoule_vers", "refoule vers") + " " + m.Vers);
```

**Correctif** : `DESIGN.md:49` → `le texte de chacun == "↳ " + ValeurAttendue.Cle("appro.etiquette.c_est_ici_que_ca_bouche", "C’est ici que ça bouche")`.

*(Note : je ne retiens PAS contre le design la phrase « Le `↳ ` est gardé » de `DESIGN.md:34` — en
contexte elle dit « conservé », pas « asserté ». Finding lâché.)*

---

## 2. MAJOR

### M1 — Atelier : le HEAD mesuré a péri 15 min après le commit du design ; l'indice 171 est PRIS

`DESIGN.md:5` : « Atelier `~/project/atelier3d-mafia` master **@a3e02c2** » · `DESIGN.md:14` :
« **171** cadres, ㉚ graphe = indice **154**, l. 6892 » · `DESIGN.md:24` et `:71` : « cadre NEUF
d'indice **171**, en fin de fichier » · `DESIGN.md:66` (D1) : « HEAD est **a3e02c2** ».

HEAD réel :

```
$ cd /home/erutheone/project/atelier3d-mafia && git log --oneline --format='%h %ad %s' --date=iso a3e02c2..HEAD
73806af 2026-11-12 01:54:04 +0100 Fusion atelier/vente-35-2026-11-12 @0c701c3 dans master : ㉟ la vente, marges des cadres 107-110 …
0c701c3 2026-11-12 01:54:01 +0100 atelier : ㉟ la vente — marges des cadres 107-110 relues aux DÉFAUTS des tunables …
17660e3 2026-11-12 01:52:56 +0100 Fusion atelier/vente-35-2026-11-12 @99e40af dans master : ㉟ la vente, l'écoulement et la clientèle (cadre neuf 171, cadres 109 et 110 corrigés ; 172 cadres) …
99e40af 2026-11-12 01:52:22 +0100 atelier : ㉟ la vente — l'écoulement et la clientèle … cadre neuf 171 … ; 172 cadres
$ git log -1 --format='%h %ad' --date=iso a3e02c2
a3e02c2 2026-11-12 01:23:01 +0100
```

Le design est commité à **01:37:14** ; `a3e02c2` (01:23) était bien HEAD à ce moment — la mesure
était JUSTE, elle est **périmée** depuis 01:52.

Comptes sous le motif DURCI du dépôt (`poser-chaine-routes.py:63-69`, `re.finditer(r'<div class="cadre">')`),
oracle python indépendant :

```
at/a3e02c2.html DURCI=171 LACHE=176
   idx1=155 idx0=154 ligne=6892 ㉚ La chaîne vue du graphe — GET /v1/supply-chain/graph + GET /v1/me/buildings …
   idx1=171 idx0=170 ligne=7051 Le journal — les trois fraîcheurs
at/head.html DURCI=172 LACHE=177
   idx1=155 idx0=154 ligne=6892 ㉚ La chaîne vue du graphe — GET /v1/supply-chain/graph + GET /v1/me/buildings …
   idx1=171 idx0=170 ligne=7051 Le journal — les trois fraîcheurs
   idx1=172 idx0=171 ligne=7080 La vente — l’écoulement et la clientèle
```

⇒ **l'indice 0-based 171 est DÉJÀ occupé** par « La vente — l'écoulement et la clientèle » (l. 7080).
Le cadre neuf de ㉚ est l'indice **172**, et la garde du poser (« les cadres d'avant identiques,
exactement +1 », `DESIGN.md:71`) va de **172 → 173**, pas de 171 → 172. Un coder qui écrit la garde
avec les chiffres du design produit un **rouge sur du travail juste**.

Ce qui reste VRAI et que j'ai vérifié (pour que le correctif soit borné) :

```
indices 0-based qui diffèrent a3e02c2 -> HEAD : [107, 108, 109, 110]
  idx0=107 : La vente — qui vend et ce qu’il y a dans la caisse
  idx0=108 : La caisse de Oskar — pleine à ras
  idx0=109 : Ramasser — nulle part où la porter
  idx0=110 : Ilse s’est fait prendre
cadre idx0=154 identique a3e02c2 vs HEAD : True
$ grep -c 'bouche' ecrans-brennar-6.html        # HEAD
0
$ git show a3e02c2:ecrans-brennar-6.html | grep -c 'bouche'
0
```

— la zone ㉚ n'a pas bougé (cadre 154 byte-identique), seuls les 4 cadres ㉟ 107-110 ont changé, et le
`grep -c bouche = 0` de `DESIGN.md:15` tient toujours. Le motif qui fait foi (171 DURCI contre 176
LÂCHE, +5 `div.cadre-b`) est **confirmé** : à a3e02c2, DURCI=171 / LACHE=176 ; à HEAD, 172 / 177.
`39818df` est bien ancêtre de HEAD (`git merge-base --is-ancestor` : exit 0).

**Correctif** : re-ancrer §0.3, §1 ligne 5, D1 et §7(4) sur `73806af` (ou le HEAD du jour, **re-mesuré**),
cadre neuf = **172**, garde 172 → 173 ; et écrire le détecteur de péremption (l'atelier bouge à la
minute : le compte se re-mesure au moment de poser, jamais depuis le design).

### M2 — V17 §5 : le motif M3 est compté par un `grep` de LIGNE, et la 4ᵉ occurrence est celle qu'on efface

`DESIGN.md:58` : « Motif M3 « `nodes` est VIDE sur le compte de démo » = **3** sites
(`ChaineDApproClient.cs:94`, `…Controller.cs:29`, `:633`) : énoncé **DATÉ et toujours vrai** … ⇒
relus, **laissés**, 3 avant / 3 après. »

Le motif, tel que grep le voit, rend bien 3 :

```
$ cd /home/erutheone/project/mafia-unity-design-cause
$ grep -rni 'est vide sur le compte de d' Assets/ --include='*.cs'
Assets/Scripts/Operational/ChaineDAppro/ChaineDApproScreenController.cs:29:    ///  3. `nodes` de `GET /v1/supply-chain/graph` est VIDE sur le compte de démo — confirmé, et
Assets/Scripts/Operational/ChaineDAppro/ChaineDApproScreenController.cs:633:        // ⛔⛔ `nodes` EST VIDE SUR LE COMPTE DE DÉMO (mesuré 2026-09-03, `GET /v1/supply-chain/
Assets/Scripts/Operational/ChaineDAppro/ChaineDApproClient.cs:94:        /// (voir `GetSupplyChainGraphResponseDto`). ⛔ `nodes` est VIDE sur le compte de démo —
```

Mais le **docblock que §5 réécrit porte le même énoncé**, coupé par un retour à la ligne — donc
invisible à un motif de ligne :

```
$ grep -n '' Assets/Scripts/Operational/ChaineDAppro/ChaineDApproDtos.cs | sed -n '64,68p'
64:    /// <summary>Un nœud de la chaîne d'appro. ⛔⛔ FORME JAMAIS MESURÉE : `nodes` est VIDE sur le
65:    /// compte de démo (mesuré 2026-09-03 — voir `ChaineDApproScreenController.AppliquerChaine`,
66:    /// c'est le fait le plus important de cet écran). Ce type sert seulement à ce que
67:    /// `JsonUtility` désérialise un `nodes: []` sans erreur ; ses champs sont à mesurer le jour où
68:    /// un compte porte au moins un nœud. Jamais utilisé pour construire une UI cette passe.</summary>
```

`:64` finit par « est VIDE sur le » et `:65` commence par « compte de démo ». **Population réelle du
motif = 4**, pas 3 — et la 4ᵉ est précisément celle que le lot efface.

Conséquence : le contrôle « 3 avant / 3 après » de `DESIGN.md:58` passe **à VIDE** (il compte 3 des
deux côtés quoi qu'il arrive), pendant qu'un énoncé **daté et toujours vrai** — « le fait le plus
important de cet écran », dit par le code lui-même `:66` — disparaît **de la seule classe qui décrit
`nodes`**. C'est exactement le défaut que V17 et §4.2 du socle nomment : un motif qui rend le
résultat espéré est le moment de le DURCIR (ici : l'élision par retour à la ligne).

**Correctif** : durcir le motif (balayage multiligne, p. ex. `python3` sur le texte joint, ou
`grep -z`), écrire **4** comme population, et dire explicitement si le docblock neuf **reprend**
l'énoncé. Option conservatrice (§4.11) : le reprendre ⇒ **4 avant / 4 après**, et le contrôle au même
commit devient falsifiable.

### M3 — D4 : « l'ordre est **fixé et gardé** » — aucune des 3 gardes n'exerce le couple flèche + cause

`DESIGN.md:66` (D4) : « la ligne de cause est posée **après** « refoule vers » ; les deux ne sont pas
exclusives et aucune mesure ne dit qu'un nœud-cause n'a jamais de flèche — l'ordre est donc **fixé**
et **gardé**, pas supposé. »

Le corpus fixe de `DESIGN.md:45` ne contient **aucun** nœud portant les deux :

| nœud | bande | flèche | cause |
|---|---|---|---|
| A `b1501` | warm | non | **true** |
| B `b1505` | warm | non | false |
| C `b1502` | silent | non | **true** |
| D `b1503` | warm | **→ b1501** | false |

G-C1 compte « 4 maillons rendus, **1 seul** `Refoule` » (sur D, cause=false) ; G-C2 ne tourne que sur
A+B (« 0 `Refoule` ») ; G-C3 ne rend rien. ⇒ **l'ordre `Nom → Refoule → Cause` n'est asserté par
aucune garde**. `DESIGN.md:71` NON-mesuré (2) le dit d'ailleurs (« le comportement d'un maillon
portant à la fois une flèche et la cause … l'ordre est fixé par §2, pas mesuré ») — **D4 affirme le
contraire dans le même document**.

Est-ce un doute dû maintenant (§4.12) ? Oui, et il coûte **zéro** : le contrat back ne l'exclut pas
(`spec back §1` : `applyRelief` remet `is_blocked_output` ET `arrow_to_building_id` ensemble, donc
rien n'interdit qu'un nœud porte les deux **avant** le relief), et le corpus est déjà fabriqué à la
main. Remède : un 5ᵉ nœud `E = b1504 warm, flèche → b1501, true`. L'ordre d'affichage se recalcule
par `RangPression` (`ChaineDApproScreenController.cs:1533-1543` : critical 0, warm 1, mild 2,
silent 3) puis nom fr-FR (`ParNom`, `:1656`) :

```
warm   : Billard Marr(1505) · Clés-Minute Rook(1503) · Consigne de la Threnny(1504) · Soudure Varne(1501)
silent : Réserve Nock(1502)
⇒ maillons avec Cause, dans l'ordre : [Consigne de la Threnny(1504), Soudure Varne(1501), Réserve Nock(1502)]
⇒ anti-vacuité : 5 maillons rendus, 2 Refoule (D et E), dont 1 qui porte AUSSI la cause
```

(À recalculer par l'auteur, pas à recopier d'ici : V15.) Le cadre d'atelier §7(4) devrait montrer le
même maillon à deux lignes, sinon la maquette ne dit pas l'ordre qu'elle est censée fixer.

---

## 3. MINOR

### m1 — `DESIGN.md:39` : « les **11** sites `appro.etiquette.*`/`appro.titre.*` passent tous par `Gabarit` »

Mesuré : les 11 `Libelle.Gabarit("appro.…` du **contrôleur** sont bien 11, mais se répartissent
4 `titre`, 1 `sous_titre`, **5** `etiquette`, 1 `etat` :

```
$ grep -no 'Libelle\.[A-Za-z]*("appro\.[a-z_.]*' Assets/Scripts/Operational/ChaineDAppro/ChaineDApproScreenController.cs
675:Libelle.Gabarit("appro.titre.les_maillons      681:…les_liaisons      687:…les_routes      736:…la_chaine
740:Libelle.Gabarit("appro.sous_titre.chaque_maillon_sa_pression_chaque_liaison_son_entretien
839:…appro.etiquette.refoule_vers   842:…refoule_vers   898:…contournee   906:…en_entretien   1615:…un_batiment_detruit
983:Libelle.Gabarit("appro.etat.en_reconstruction
```

Et **hors contrôleur**, la famille `appro.etiquette.*` sort AUSSI par `De` :
`ChaineDApproGestes.cs:143-145` (`Libelle.De("appro", "etiquette", "tout de suite")`, …) et
`ChaineDApproFeuille.cs:212`. L'argument décisif du design reste **vrai et vérifié** (la ligne sœur
`:839` passe par `Gabarit`, et la clé est identique dans les deux formes — voir §6), mais l'intitulé
« les 11 sites `appro.etiquette.*` » déborde son périmètre.

### m2 — `DESIGN.md:51` (G-C3) : « `typeof(SupplyChainNodeDto).GetFields()` **==** `ClesDUnNoeudServi` »

`Type.GetFields` ne garantit **aucun ordre**. Le jumeau que le design cite compare par **ENSEMBLE** :

```
$ grep -n '' Assets/Tests/PlayMode/ChaineDApproScreenPlayModeTests.cs | sed -n '681,688p;694p'
681:        private static List<string> Ecarts(IEnumerable<string> champs, IEnumerable<string> servies)
684:            var c = new HashSet<string>(champs); var s = new HashSet<string>(servies);
685:            foreach (string k in s) if (!c.Contains(k)) e.Add("servie mais non déclarée : " + k);
686:            foreach (string k in c) if (!s.Contains(k)) e.Add("déclarée mais non servie : " + k);
694:            Assert.IsEmpty(Ecarts(champs, ClesDUneRouteServie), "le DTO déclare EXACTEMENT les 7 clés servies (sinon JsonUtility en jette : forme G)");
```

Écrire « ensemble, via `Ecarts` » plutôt que « == », pour qu'un `CollectionAssert.AreEqual` **ordonné**
ne soit jamais écrit.

### m3 — `DESIGN.md:71` : la spec du cadre neuf nomme la BANDE, pas le MOT d'état ni la pastille

« Billard Marr `warm` nu · … · Soudure Varne `warm` + ↳ … · Réserve Nock `silent` + ↳ … » : le poser
doit émettre, par maillon, un `.gr30-pt` coloré **et** un `.etat` avec son mot. Le cadre 154 les
porte (`warm` = « Engorgé » / `#e08a4a`, `silent` = « Rien ne bloque » / `#8fb59a`) mais **Soudure
Varne y est `critical`** (« Ne livre plus » / `#d97a6a`) : la recopie n'est pas littérale, elle se
dérive de la bande. À écrire pour que le poser n'ait rien à deviner.

### m4 — portée §5 : `ChaineDApproDtos.cs:9` porte aussi « `nodes` vide »

```
$ grep -n '' Assets/Scripts/Operational/ChaineDAppro/ChaineDApproDtos.cs | sed -n '7,9p'
 7:    // TypeScript back lue seule. Le brief qui a livré ces mesures se trompait sur trois contrats
 8:    // (voir implementation-notes.md § Deviations : `building_id` obligatoire, 9 clés et non 5,
 9:    // `nodes` vide) — ce fichier suit les mesures, pas la note qui les précédait.
```

Hors des 3 motifs indexés, non couvert par la **portée** écrite en §5. Il est VRAI et doit rester ;
le dire évite qu'un coder zélé « harmonise » l'en-tête du fichier avec le docblock neuf.

---

## 4. Les points du mandat, tranchés

| # | question | réponse |
|---|---|---|
| 1 | corps de `Libelle.Gabarit`, `De`, `Slug`, style/jetons de `:839`, `ConstruireMaillon` — classe « valeur tirée d'un commentaire » | **1 instance trouvée** = B1 (l'attendu de G-C1). Tout le reste : corps ouvert, conforme (§6) |
| 2 | forme G, `JsonUtility`, clé absente ⇒ false, honnêteté de la fenêtre, V17 par paraphrase | forme G et `false` par défaut : **justes**. V17 : **M2** (motif de ligne, 4ᵉ occurrence masquée, énoncé daté-vrai effacé en silence) |
| 3 | gardes, contrôle positif par réflexion, 8 questions, corps fixe tiré de la forme SERVIE, maillon flèche+cause | corps fixe **fidèle** (§6) ; contrôles positifs **réels** ; **M3** : D4 dit « gardé », rien ne garde |
| 4 | atelier : motif qui fait foi, cadre complet, HEAD mesuré | motif **confirmé** (171 DURCI / 176 LÂCHE à a3e02c2) ; **M1** : HEAD a péri, indice 171 pris, cadre neuf = 172 ; **m3** : cadre incomplet sur les mots d'état |
| 5 | `string_table.ts` :770 / :3811, conflit avec les lots client1 empilés, ordre de fusion | ancres **exactes** ; **zéro** conflit client mesuré ; ordre de fusion **écrit** (§6 et le message de commit) |
| 6 | régression joueur sur ㉚ (rendu, défilement, fratrie) | **aucune** régression trouvée (§6, dernier bloc) |

---

## 5. Ce que j'ai VÉRIFIÉ et qui TIENT (corps ouverts, comptes collés)

**Ancres client** — toutes exactes :
`ChaineDApproDtos.cs` docblock `:64-68`, classe `:70-77` (4 champs `building_id`/`bucket`/`has_arrow`/`arrow_to_building_id`),
`:94` « ne distingue pas l'absent du faux », `:96-98` `MaintainingServi` ·
`ChaineDApproScreenController.cs` `Maillon` `:1629-1633` (`Id, Nom, Bande, Mot, Vers` + `Rang` — **aucun** champ de cause),
`Maillons` `:1660-1685` dont le `l.Add` `:1667-1675`, `ConstruireMaillon` `:801-845`, bloc `if (m.Vers != null)` `:829-843`,
ligne sœur `:838-841`, `v.spacing = Px(4f)` `:822`, `EncreFleche => Hex("#91876e")` `:705`,
`MotPression` `:1557-1567` (ne lit que `bucket`), `RangPression` `:1533-1543`, `:617` (« cause 3 »), `:633`, `:29` ·
`ChaineDApproClient.cs` `LireGraphe` `:173-185`, `:94` ·
`ChaineDApproScreenPlayModeTests.cs` `BatimentsDuCadre()` `:417-421`, `Noeud` `:423-424`, jumeau TD-1013 `:690-707` avec son contrôle `:703` ·
`ChaineDApproGestesPlayModeTests.cs` GestesD4 `:557-581` ·
`ZeroRepliDesLocatairesPlayModeTests.cs` `DetteDatee` `:43`, bloc ㉚ cadre 154 `:67-75` ·
`LitterauxNommesPlayModeTests.cs:51-55` (`ChaineDApproScreenController.cs` → **1**).

**`NouveauTexteFiche`** — signature ouverte, 6 paramètres, l'appel du design la respecte :

```
$ grep -n '' Assets/Scripts/Operational/ChaineDAppro/ChaineDApproScreenController.cs | sed -n '1321,1333p'
1321:        private TextMeshProUGUI NouveauTexteFiche(Transform parent, string nom, string texte,
1322:                                                   float corpsCss, Color couleur, bool gras)
1325:            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
1329:            t.fontSize = Px(corpsCss);
```

(le `CanvasRenderer` est posé par l'usine ⇒ la garde de structure G4 reste satisfaite.)

**Le mot et sa clé** — `Gabarit` vs `De` vs `ParValeur`, corps ouverts (`Libelle.cs`) :
`De` `:59-81` (slug du littéral `:62`, clé `:64`, repli compté `:77-79`) ·
`ParValeur` `:91-103` (slug de la **valeur servie** `:94` ⇒ `appro.etiquette.true` sur un booléen : **exclusion justifiée**) ·
`Gabarit` `:117-130` (clé explicite, repli compté `:126-128` — **identique** à `De`, et un bonus : `:124` traite une valeur servie blanche comme non servie) ·
`Remplir` `:152-158` : `parametres == null` ⇒ rend le gabarit **tel quel** ⇒ l'apostrophe U+2019 n'est pas touchée, `Gabarit` **sans trou** est le bon choix ·
`Slug` `:165-176` (NFD, `Mn` sautés, `IsLetterOrDigit` minusculé, reste en `_`, bords élagués).

Slug **rejoué** par un oracle python indépendant :

```
FR  = 'C’est ici que ça bouche' len= 23
slug= c_est_ici_que_ca_bouche
cle = appro.etiquette.c_est_ici_que_ca_bouche
attendu == ratifiee : True
EN len= 21 FR len= 23
```

⇒ la clé explicite de `Gabarit` **est exactement** celle que `De` produirait : **aucun conflit** avec
la spec back §6. D3 est une déviation légitime et conservatrice.

**Forme G, rien à supprimer** — le balayage du design rejoué à l'identique :

```
$ grep -rniE 'cause|bouche|bouchon|at_source|sans flèche' Assets/Scripts/Operational/ChaineDAppro/ Assets/Tests/PlayMode/ChaineDApproScreenPlayModeTests.cs Assets/Tests/PlayMode/ChaineDApproGestesPlayModeTests.cs | wc -l
1
…ChaineDApproScreenController.cs:617:            // cause 3 (CLIENT-3 ㉚ M4, 07/10) : « CTA sombre cerné d'or, …
```

1 hit, faux positif (le mot français d'un rapport de juge). La règle réfutée n'a **jamais** été codée
côté client : **rien à supprimer**, comme annoncé.

**Le non-recours à `CleBooleenneAuPremierNiveau` est JUSTE.** `LireGraphe:179-183` ne pose
`MaintainingServi` que pour les `legs`, parce que là « absent » et « faux » se dessinent
**différemment** (`Dtos.cs:96-98`). Pour la cause, les trois mondes (clé absente, `false` servi,
`false` après `applyRelief`) rendent **le même écran** : aucune ligne. Un maillon de plus ne dirait
rien. Argument **vérifié dans le corps**, pas accepté sur parole.

**Recopies back (V15)** — confrontées à la source, à l'octet :

```
$ cd /home/erutheone/project/mafia-cumul-1114 && sed -n '156p' services/game-back/src/db/migrations/0125_supply_chain.sql
  "is_blocked_output"       boolean       NOT NULL DEFAULT false,
$ sed -n '22p' services/game-back/src/core_loops/supply_chain/backpressure-bucket.ts
export type BackpressureBucket = 'silent' | 'mild' | 'warm' | 'critical';
```

⇒ `bool` non nullable **justifié**. Et le corps fixe est bien une **projection** de la forme servie :
`backpressureBucket` (`:29-38`) avec `warmThreshold` 0.40 / `mildThreshold` 0.10 envoie les
`backpressure_index` du contrat back (A/B/D = 0.50, C = 0.08) sur `warm, warm, warm, silent` —
exactement les bandes du §4. **Aucune entité fabriquée.**

**`string_table.ts` @44a645a2** — les deux ancres d'insertion sont justes, et mettent la clé en fin
de bloc `appro.etiquette.*` :

```
770:  'appro.etiquette.un_batiment_detruit': 'a demolished building',
771:  'boutique.bloc.jetons': '— Marks',
3811:  'appro.etiquette.un_batiment_detruit': 'un bâtiment détruit',
3812:  'boutique.bloc.jetons': '— Marks',
$ grep -c "'appro\.etiquette\." services/game-back/src/i18n/string_table.ts
26
$ grep -c 'c_est_ici_que_ca_bouche' services/game-back/src/i18n/string_table.ts
0
```

26 lignes = 13 clés × 2 langues (conforme au contrat back §6). La clé n'existe pas encore.

**Garde des libellés courts** — `_en-egal-fr.py:70-74` contient bien `'etiquette'`, `:83` rougit sur
`«`, `»`, `;`, `**`, ` — ` ou `len > 40` ; 23 et 21 caractères, aucun motif interdit. Population
recomptée par un **oracle indépendant** (même `CLE`/`ROLES_COURTS`, sans lancer leur script) :
`population ROLES_COURTS = 362` — **identique** au chiffre du design ⇒ `362 → 364` attendu. ✓

**`DetteDatee` 51 → 52** — compté par python sur le corps du `HashSet`, commentaires retirés :

```
DetteDatee total = 51 | uniques = 51
appro.* = 41
deja present c_est_ici... : False
```

⇒ `51 → 52` et `appro.* 41 → 42` : **exact**. Insertion après `:75` (fin du bloc ㉚ cadre 154) :
cohérente.

**Ordre d'affichage de G-C1 / G-C2** — recalculé depuis `RangPression` + `ParNom` (fr-FR), **pas
recopié du design** : warm = Billard Marr(1505) · Clés-Minute Rook(1503) · Soudure Varne(1501), puis
silent = Réserve Nock(1502). ⇒ maillons avec cause, dans l'ordre : **[Soudure Varne(1501), Réserve
Nock(1502)]** ✓ ; inversés : **[Billard Marr(1505), Clés-Minute Rook(1503)]** ✓ ; G-C2 sur A+B :
affichage [Billard Marr(1505), Soudure Varne(1501)], cause sur Soudure Varne ✓. Les trois listes du
design sont **justes**. Le contrôle positif de G-C1 (valeurs **absolues** des deux côtés) survit bien
à l'objection « une inégalité A≠B survivrait à l'inversion ».

**Aucune régression joueur sur ㉚** (question 6 du mandat) — vérifiée sur les gardes existantes :
`Enfants(parent, nom)` (`:458-464`) ne regarde que les enfants **DIRECTS** (`foreach (Transform t in parent)`),
et les maillons sont comptés sous `ContenuChaine` : un enfant « Cause » ajouté sous `N` ne les touche
pas. `Trouver` (`:311-316`) est **récursif** : `Trouver(m, "Refoule")` reste vrai/faux à l'identique.
G2 (`:515-537`) tourne sur `GrapheDuCadre()`, dont les 5 nœuds prendront `is_blocked_output = false`
par défaut (le helper `Noeud` gagne `bool cause = false`, paramètre optionnel **en dernier** ⇒ les
appels positionnels et nommés existants compilent). La ligne neuve est un `TextMeshProUGUI` créé par
`NouveauTexteFiche` ⇒ `CanvasRenderer` posé (`:1325`) et `MaskableGraphic` ⇒ G4 (structure,
`ScrollRect`/`RectMask2D`) reste satisfaite. Défilement : la liste grandit d'une ligne de 6.4 px par
maillon-cause, sous le `gr30-defile` déjà en place.

**Lots client1 empilés** — **aucun conflit** sur les 5 fichiers chauds :

```
$ for b in integration/client1-2026-11-12 lot/client1-extracteur-cles-2026-11-12 lot/client1-marche-ardoise-2026-11-11 lot/client1-td823-voix-2026-11-11 lot/client1-td1013-routes-2026-11-11; do git diff --stat a28cf6c1 $b -- <les 5 fichiers>; done
(aucune sortie pour aucune branche)
```

`integration/client1-2026-11-12` (`c54d3f5c`) **contient déjà** `a28cf6c1`. La base du design est donc
à jour, et les 4 fichiers client que le lot touche ne sont modifiés par **aucun** lot empilé.

**Plage de dettes** — TD-1184/1185 libres : le plus haut TD de
`docs_int/tech_debt_inventory.md` @44a645a2 est **1120**. (Je n'ai pas pu confronter les plages
réservées par les sessions SPECS sœurs non fusionnées : à vérifier par l'orchestrateur,
**non mesuré ici**.)

---

## 6. Ce que je n'ai PAS mesuré (et qui ne m'autorise rien)

1. Aucun test lancé (mandat) : `typecheck-hors-porte.py`, PlayMode, `_en-egal-fr.py` — j'ai
   **ré-implémenté** l'oracle de population plutôt que de lancer leur script.
2. Les plages de dettes réservées par les designs sœurs non fusionnés (TD-118x) : non énumérées.
3. Le rendu réel de la 2ᵉ ligne : aucune capture (aucune porte Unity prise) — comme le design le dit.
4. Le HEAD de l'atelier bouge à la minute : la mesure de M1 est datée du **12/11, lecture de ce
   rapport** (`73806af`) ; elle se re-mesure au moment de poser.

---

## 7. Ce qu'il faut pour APPROVED

1. **B1** : `DESIGN.md:49` — ajouter le `"↳ "` à l'attendu de G-C1.
2. **M1** : re-ancrer l'atelier (HEAD du jour re-mesuré, cadre neuf **172**, garde 172 → 173).
3. **M2** : durcir le motif M3 (multiligne), population **4**, et dire si le docblock neuf reprend
   l'énoncé daté-vrai (reco : oui ⇒ 4 avant / 4 après).
4. **M3** : soit ajouter le 5ᵉ nœud qui porte flèche **et** cause (et le montrer au cadre), soit
   retirer « et **gardé** » de D4 et laisser l'ordre en NON-mesuré assumé. Le premier coûte 2 lignes.

Les MINOR m1-m4 sont des notes : **pas de tour de revue** pour elles (ruling 07/10).
