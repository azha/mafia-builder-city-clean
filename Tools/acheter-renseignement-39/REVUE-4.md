# ㊴ acheter du renseignement — REVUE ⊥ 4 (BORNÉE) — **APPROVED**

**Verdict : APPROVED — 0 BLOCKING, 3 MAJOR, 4 MINOR** (dettes, aucun tour de revue dû).
Relecteur ⊥ NEUF (n'a écrit ni le design ni les r1/r2/r3). Cible : `Tools/acheter-renseignement-39/DESIGN.md`
@**bf331879**, worktree `mafia-unity-design-renseignement`, branche `design/acheter-renseignement-39`,
base pile client1 `a28cf6c1`. Diff jugé : `eef2b28f..bf331879` (1 fichier, +402/−53).
Périmètre respecté : (a) les 2 BLOCKING de la r3 ; (b) le delta v3→v4 (hunks `@@ +1 / +6 / +15 / +75 /
+129 / +153 / +206 / +228 / +249 / +261 / +283 / +311 / +331 / +346 / +358 / +374 @@`). Le reste du design
n'est pas rouvert. **GEL MACHINE respecté** : lecture seule (`grep`, `sed`, `od`, `git`, `wc`) — aucun
Unity, `tsc`, `node`, `docker`, ni `python3` sur l'arbre.

---

## A. B1 (fixture d'EventSystem) — **FERMÉ**

Les deux leviers lus **dans le corps du package**, pas sur la foi d'un commentaire —
`~/project/mafia-builder-city-clean/Library/PackageCache/com.unity.ugui@96898ecd6c63/Runtime/UGUI/EventSystem/EventSystem.cs`
(le hash du dossier est **exactement** celui que le design cite) :

```
$ sed -n '32,48p' .../EventSystem.cs
32:        public static EventSystem current
34:            get { return m_EventSystems.Count > 0 ? m_EventSystems[0] : null; }
35:            set
37:                int index = m_EventSystems.IndexOf(value);
39:                if (index > 0)
41:                    m_EventSystems.RemoveAt(index);
42:                    m_EventSystems.Insert(0, value);
44:                else if (index < 0)
46:                    Debug.LogError("Failed setting EventSystem.current to unknown EventSystem " + value);
$ grep -n "m_EventSystems\|m_CurrentInputModule" .../EventSystem.cs
25:        private BaseInputModule m_CurrentInputModule;
27:        private  static List<EventSystem> m_EventSystems = new List<EventSystem>();
84-87:     public BaseInputModule currentInputModule { get { return m_CurrentInputModule; } }   ← getter SANS setter
412:            m_EventSystems.Add(this);        (dans OnEnable, :409)
438:  …     543:  m_CurrentInputModule = module;  (ChangeEventModule)
$ sed -n '472,481p' .../EventSystem.cs
472:        protected virtual void Update()
478:            if (current != this)
479:                return;
481:            TickModules();
```
⇒ setter **public** (`:32-48`), déplacement déterministe à l'index 0 (`:42`), détecteur de prémisse
(`:46 Debug.LogError`), inscription par `OnEnable` (`:412`), champ module **privé** (`:25`) sans setter
(`:84-87`) : **les 11 ancres de §0.2/§0.3 sont justes à la ligne**.

`RaycastAll` ne lit **aucun** module — corps, pas commentaire :
```
$ sed -n '266,281p' .../EventSystem.cs
266: public void RaycastAll(PointerEventData eventData, List<RaycastResult> raycastResults)
269:     var modules = RaycasterManager.GetRaycasters();
277:         module.Raycast(eventData, raycastResults);
```
⇒ §0.1 est **vrai** (et ne dépend donc pas du commentaire qu'il cite, cf. MINOR 2).

Le reste de la fixture, vérifié ligne à ligne dans le worktree :
```
$ grep -n "activeInputHandler" ProjectSettings/ProjectSettings.asset
957:  activeInputHandler: 1
$ grep -rn "StandaloneInputModule" Assets/Scripts Assets/Tests | wc -l → 1
Assets/Tests/PlayMode/ForensicScreenPlayModeTests.cs:465: GameObject es = EventSystem.current == null ? new GameObject("fil_es", typeof(EventSystem), typeof(StandaloneInputModule)) : null;
$ grep -n "typeof(EventSystem)" Assets/Tests/PlayMode/ForensicScreenPlayModeTests.cs → :465 seul
$ sed -n '1186,1192p' Assets/Tests/PlayMode/CharpenteMontageLocatairesPlayModeTests.cs
1186: FieldInfo champCurrentInputModule = typeof(EventSystem).GetField(
1187:     "m_CurrentInputModule", BindingFlags.NonPublic | BindingFlags.Instance);
1188-1190: Assert.IsNotNull(champCurrentInputModule, …)        ← le détecteur de §7.9
1191: champCurrentInputModule.SetValue(es, module);
$ sed -n '132,141p' Assets/Tests/PlayMode/ProductionClickSupport.cs   → HasActiveInputModule : null / isActiveAndEnabled / currentInputModule / module.isActiveAndEnabled
$ sed -n '83,86p'   idem → Assert.IsNotNull(EventSystem.current, …)   ← la précondition que la fixture fournit
$ sed -n '55,60p'   ForensicScreenPlayModeTests.cs → MonterEcran() ne crée AUCUN EventSystem (la prémisse de B1 était réelle)
$ sed -n '41,50p'   Assets/Scripts/ShellContracts/CanvasRacine.cs
43: GameObject go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
```
⇒ le `GraphicRaycaster` que `RaycastAll` exige **existe** dans le monde du test isolé : G8 peut rougir
pour la bonne raison. **Faisabilité** : un seul asmdef couvre le fichier,
`Assets/Tests/PlayMode/CityMap.PlayMode.Tests.asmdef`, et il référence **`Unity.InputSystem`** ⇒
`InputSystemUIInputModule` est écrivable là où la fixture va. La classe « module legacy sous
`activeInputHandler: 1` » passe bien de **1 à 0**.

## B. B2 (assertions de TD-891b) — **FERMÉ sur le fond**, 1 MAJOR sur le compte

Les **3** traitements prescrits sont justes, chacun confronté au corps :

**1. `:1011-1012` est VERTE À VIDE — la trouvaille du design est CONFIRMÉE à l'octet**, et la r3 (« FAUSSE »)
comme la v3 (« ne peut être satisfaite qu'en cassant ce qu'elle protège ») avaient tort :
```
$ sed -n '1011p' …/ForensicScreenPlayModeTests.cs | grep -o 'Contains("[^"]*")' | od -c
0000000   C o n t a i n s ( " 8       0   0   0 " )  \n   C o n t a i n s ( " 8 0 0 0 " ) \n
                               ↑ un seul octet 040 = 0x20
$ sed -n '18p' Assets/Scripts/ShellContracts/Argent.cs | od -c
… E s p a c e F i n e   =   " 342 200 257 " ;     ⇒ e2 80 af = U+202F
$ sed -n '39,40p' idem → nfi.NumberGroupSeparator = EspaceFine ; return unites.ToString("#,0", nfi) + EspaceFine + "€"
```
⇒ le lot affiche `8`+U+202F+`000`+U+202F+`€` : `Contains("8 000")` (0x20) **faux**, `Contains("8000")`
**faux**, donc `Assert.IsFalse(Any(…))` reste **VERT** pendant que le montant s'affiche. Garde
vert-vacueuse (§5(1)), remplacement par G1 **dû** et bien posé (valeur d'une clé présente, formateur
**appelé**). ⚠️ Conséquence que le design capte : le « Détecteur » inscrit dans
`Tools/juge-donnees/dettes-client1.md:53` pour TD-988 (« rougit le jour où un montant s'affiche ») est
**faux** — la fermeture de TD-988 doit donc corriger cette ligne aussi.

**Compte de CLASSE, durci (§4.2)** — le motif du design n'est pas ancré trop court par chance :
```
$ grep -rn '"[0-9] [0-9][0-9][0-9]"' Assets/Tests | wc -l                → 1   (:1011)
$ grep -rnoE '"[^"]*[0-9] [0-9]{3}[^"]*"' Assets/Tests | wc -l           → 9   (motif NON ancré)
   dont 8 messages/fixtures : ChainesDeDeveloppeur…:66 ("t.text = \"24 850 €\";" = texte-source d'une
   fixture, les assertions :67-68 comptent des crochets), MouvementsGardes:244, SessionAuRetour:92,
   Vitrine:178/207, ArgentPlayModeTests:26/29 (messages), CompteDeLAppareil:116 → aucune comparaison de montant
$ grep -rnP '[0-9]\xc2\xa0[0-9]{3}' Assets/Tests | wc -l                 → 0   (U+00A0)
$ grep -rnP '[0-9]\xe2\x80\xaf[0-9]{3}' Assets/Tests | wc -l             → 0
$ sed -n '27,34p' Assets/Tests/PlayMode/ArgentPlayModeTests.cs → les littéraux comparés à Argent portent U+202F (sinon ils seraient rouges aujourd'hui) ; :34 asserte même l'absence d'U+00A0
```
⇒ **1 → 0** tient sous mon durcissement. TD-1217 consigne honnêtement ce qui **reste** non balayé (gel),
avec son détecteur : **gardé et salué** (§4.12).

**2. `:1016` est bien FAUSSE sous le lot**, et l'inversion est d'accord avec §3 :
```
$ sed -n '973p'  → private int PiedsVisibles() => RacineEcran().GetComponentsInChildren<Transform>(false).Count(t => t.name == "Pied");
$ sed -n '262,270p' Assets/Scripts/Operational/Forensic/ForensicScreenController.cs
262: bool noteVraie = !PrixDuRenseignementCents.HasValue;
265: pied.gameObject.SetActive(Vue != VueDossier.Vide && !(Vue == VueDossier.Acteurs && !noteVraie));
266: boutonAcheter.gameObject.SetActive(Vue == VueDossier.Pistes);
267: note6.gameObject.SetActive(noteVraie);
268-270: note6.text = !noteVraie ? "" : Vue == VueDossier.Acteurs ? Riche(…) : Riche(…)
```
⇒ `:265` récrit ⇒ pied actif en acteurs ⇒ `0 == PiedsVisibles()` rougit : **inversion correcte**, et le
si-et-seulement-si (`:999` prix absent / `:1016` prix servi) est porté par deux mondes **déjà présents**.

**3. La 3ᵉ assertion (prémisse `:268-270`) est RÉELLE** — la trouvaille tient :
```
$ sed -n '971p' | od -c → "le prix n 342 200 231 est pas servi"   ⇒ U+2019
$ sed -n '975,976p' → NotesDuPiedVisibles() filtre sur t.text.Contains(PrixNonServi)
```
⇒ toucher la branche `noteVraie` mettrait `:993` **et** `:998` à 0 ≠ 1. La garde « à l'octet » de §2.3 est
justifiée. (`Riche` conserve la phrase : `:716` ne remplace que `{` et `}`.)

### MAJOR 1 — « LES HUIT ASSERTIONS » : le corps en porte **14**, la table en inventorie **10**
```
$ sed -n '984,1018p' Assets/Tests/PlayMode/ForensicScreenPlayModeTests.cs | grep -c "Assert\."
14
```
Lignes réelles : `:992, :993, :994, :997, :998, :999, :1007, :1008, :1009, :1010, :1011, :1015, :1016, :1017`.
La table §5 G0 en liste **10** (elle omet `:992`, `:997`, `:1007`, `:1010`) et le titre **comme** la case
§6 disent **8** ⇒ l'arithmétique « **8 − 2 = 6** intouchées. **Somme = total** (§4.8) » **ne peut pas
clore** : avec 14 et 2 traitées, c'est **12** intouchées. C'est exactement la classe de B2 (un inventaire
dont le compte ne couvre pas sa population) et de m1 (deux comptes sur des clés différentes, §5(8)) —
dans un design qui se félicite d'avoir fermé les deux.
**Pourquoi ce n'est PAS un BLOCKING** : j'ai classé les **4 omises** une à une contre le lot, et toutes
restent **VRAIES** ⇒ aucun traitement ne manque, le code écrit d'après ce design ne serait pas faux.
- `:992` / `:997` / `:1007` `AreEqual(Vue…, ecran.Vue)` — `Vue` est posée par `Rendre()` `:160-161`
  (`veutLesActeurs`, `EtatVide`), **que le lot ne touche pas**.
- `:1010` `Any(t => t.name == "BoutonAcheter")`, vue pistes : `:266` **inchangée** et `:265` rend `true`
  en pistes ⇒ reste vraie.
**Correctif dû (dette, sans tour de revue)** : écrire **14** (ou « 10 inventoriées sur 14, 4 préconditions
de vue/invariants intouchées »), et refaire l'addition de la case §6.

## C. Delta v3→v4 — les autres objets annoncés

**M5, la 2ᵉ propriété de `.rg.vif` : trouvaille CONFIRMÉE, et la ligne prescrite compile.**
```
$ sed -n '371,379p' ForensicScreenController.cs
371: GameObject rg = NouveauUI("Renseignement", ligne.transform);
372: AjouterFond(rg, DesignTokens.Current.hudGaugeFaceOuter);          ← le retour est jeté (item 1 le garde)
373: Filets.Poser((RectTransform)rg.transform, DecorsDeScene.Filets.Forensic.Rg);
379: TextMeshProUGUI rgT = NouveauTexte(rg.transform, "Libelle", Lib("renseignement"), Px(5.4f), EncreEteinte, …);
$ sed -n '398p'  → EncreEteinte = new Color32(0x7A,0x83,0x8D,0xFF)   (#7a838d)
$ sed -n '253p' Assets/Scripts/Theme/DesignTokens.cs → public Color hudMoneyGold;      // #f2c96b
$ sed -n '840,841p' → NouveauTexte(…, float corpsPx, Color couleur, …)
```
⇒ sans l'item 8, un `.rg` allumé garderait l'**encre éteinte** : l'écart est réel et c'est bien un **B**.
Le ternaire `allume ? (Color)hudMoneyGold : EncreEteinte` **compile** (`Color32 → Color` implicite, type
commun `Color`, paramètre `Color`). Jetons, pas littéraux ✓.
```
$ grep -n "Cta6" Assets/Scripts/ShellContracts/DecorsDeSceneFilets.cs → :107 :141 :329 :371 :401 :471  (6, comme écrit)
$ sed -n '319,321p;352,353p' idem → public static class Forensic (:319) ; Cadres = {131…136,150,151} (:321) ; `.rg` doc :352 ; Rg :353
```
⇒ V15 honorée : `RgVif` va après `:353` **dans la classe de `:319`**, et `Cadres` n'est pas touchée.

**M1, `Rendre()` et ses 4 sites** : corps `:157-168` recopié **exactement** ; `:165 RendreElast()` →
`:228 if (Vue == VueDossier.Acteurs) RendreActeurs()` → destruction `:312-317` puis reconstruction `:319`
⇒ `allume` est bien recalculé par ligne ; `:161` préserve `Vue`. `:211`/`:212`
(`fenPorte.interactable` / `fenetreFond[2].raycastTarget`) sont les deux lignes citées ✓.
**M2** : `:262`, `:265`, `:266`, `:267`, `:268-270` justes ; `note6` est bien enfant direct de « Pied »
(`:680 NouveauUI("Pied", parent)` → `:702 note6 = NouveauTexte(go.transform, "Note", …)`) ⇒ `:265` suffit
à la cacher. **§3** : `RendrePourTest(dto, acteurs, noms, prixServiCents)` = `:133`, pose `:135`,
`Rendre()` `:144` ✓ ; `RectMask2D` à `:555` ✓ (et c'est un `ICanvasRaycastFilter` : le dimensionnement du
roster est une vraie question §5(2)).
**M3** : `Riche` `:714-716` ✓ ; `Lib` = `Libelle.De("forensic","bloc", …)` `:736-737` ✓ (le préfixe de clé
de l'ENSEMBLE est donc juste) ; `De` compte en `:77`/`:79` ✓ ; `Gabarit` `:117-130` → `Remplir` `:152-158`
✓ ; `CleDe` `:160-161` ✓ ; `Slug` `:165-176` ✓ (⇒ la clé parasite serait bien
`…_coute_8_000_par_acteur`, 2 clés sous le préfixe ⇒ la garde discrimine) ; scanner **une passe**
`IcuFormat.Formater` `:158-172` (`:168 Append(Resoudre(…))`, `:169 i = fin + 1`) et `Resoudre` `:187-196`
(`:196` rend `{nom}` tel quel) ✓ ⇒ « l'or dans la valeur substituée est sûr » est **mesuré**, pas déduit.
**M4 / G8** : `F0_2c_…` signature `:992`, `:1040` `WorldToScreenPoint`, `:1048` `RaycastAll`, `:1050`
`Count > 0` ✓ ; anti-vacuité déjà écrite `:481` + helpers `Toucher` `:504-511` / `AUnGestionnaireDeClic`
`:513-518` ✓ ; contrôle positif étayé (`:326` fond de ligne, `:372` fond du `.rg`, `:379` texte, tous via
`AjouterFond:836` / `NouveauTexte:850` qui posent `raycastTarget = false`) ✓.
**m1** : `grep -rn "ProductionClickSupport.Click(" Assets/Tests | wc -l` → **43**, `-l | wc -l` → **15** ✓.
**§7.7-7.9** : 7.7 (ne pas `Rendre()` pendant le vol) et 7.8 (`HashSet` plutôt que l'objet détruit par
`:312-317`) sont bien les options **conservatrices** ; 7.9 reprend un patron déjà sous revue ⊥ et **porte
son détecteur** (`:1188-1190`). Aucun conflit de canon ⇒ aucun STOP dû (§4.11).
**TD-1216** : `grep -c "EventSystem" ForensicScreenController.cs` → **0** ✓ ;
`grep -rn "private void EnsureEventSystem" Assets/Scripts | wc -l` → **12**, `-l | wc -l` → **12** ✓
(dont `AppShell.cs:2791`, vérifié). Dette juste, et son détecteur (le mot « instrument » dans la
postcondition 4) est réel.

### MAJOR 2 — §8 : le registre nommé ne porte aucun id de cette forme, et la sonde ne peut pas rougir
```
$ cd <worktree client> && ls docs_int
ls: cannot access 'docs_int': No such file or directory
$ grep -cE "TD-[0-9]{4}" ~/project/mafia-clean-city/docs_int/tech_debt_inventory.md
0
$ grep -oE "TD[^ |]{0,8}" idem | sort -u | head → TD-001, TD-001a, TD-002, TD-003 …   (ids à 3 chiffres)
$ cd <worktree client> && grep -coE "TD-[0-9]{4}" Tools/juge-donnees/dettes-client1.md
21
```
⇒ `docs_int/` **n'existe pas** dans l'arbre où la v4 déclare avoir tout mesuré, et le fichier visé (dans
le back) ne contient **aucun** id à 4 chiffres : la sonde
`grep -rn "TD-118[0-3]\|TD-121[6-9]" docs_int/tech_debt_inventory.md ⇒ 0 hit` rend **0 par construction**,
quel que soit l'état du monde (V7 ; §4.2 : résultat uniforme ⇒ l'instrument mesure autre chose). Elle ne
prouve donc **pas** « la plage TD-1216..1219 est libre ». La plage **l'est bien** — seule mention de
TD-1216/1217 dans tout le dépôt back : le handoff de l'orchestrateur **pour ce design même**
(`scratchpad/relance-fraiche/HANDOFF-SPECS-2.md:26`, qui ajoute « TD-1220..1229 libres ») — et le design
s'appuie d'ailleurs sur l'**arbitrage f2**, qui est la bonne source. Correctif dû : nommer le registre qui
porte réellement ces ids (`Tools/juge-donnees/dettes-client1.md`, 21 occurrences) et donner une sonde
**capable de rougir**.

### MAJOR 3 — §6 : le contrôle positif de la fixture est vert-vacueux dans un domaine propre
« retirer la ligne 2 (`EventSystem.current = es`) … ⇒ `ReferenceEquals` **doit** rougir » : dans un domaine
**sans** EventSystem résiduel, `OnEnable` (`:412`) a déjà inscrit la seule instance et le getter (`:34`)
rend `m_EventSystems[0]` ⇒ `EventSystem.current == es` **quand même** ⇒ le contrôle **passe sans rougir**.
Le design nomme le monde requis (« sur un domaine portant un EventSystem résiduel ») mais ne **prescrit
aucune ligne** qui le fabrique. Correctif dû : prescrire le leurre
(`new GameObject("es_residuel", typeof(EventSystem))` **avant** l'appel de la fixture, détruit après) —
sans quoi la case §6 est la même faute que `:1011` sur un autre objet.

## D. MINOR (dettes, aucun correctif exigé avant le code)

1. §4, l. 466-467 : « patron `DossierCalculs.CleDeLaPisteNommee` en `:748` » — à `:748` le symbole est
   `DossierCalculs.CleDuTitreNomme` ; `CleDeLaPisteNommee` est à `:745` (`sed -n '744,749p'`). Le patron
   visé existe, l'appariement symbole↔ligne est faux.
2. §0.1 présente un « contrôle négatif **EXÉCUTÉ** » dont les deux ancres sont des **commentaires**
   (`ProductionClickSupport.cs:126`, `CharpenteMontageLocatairesPlayModeTests.cs:962`) ; le corps qui le
   prouve est `EventSystem.cs:266-281` (vérifié ici). Fait **rapporté** présenté comme mesuré (§4.3) —
   conclusion juste, evidence à re-ancrer sur le corps.
3. §0.2 reprend « `m_CurrentInputModule` n'est écrit **que** par `TickModules()`, dans `Update()`, qui
   commence par `if (current != this) return;` » et le donne pour vérifié dans le package. Le corps en
   montre deux autres écrivains — `ChangeEventModule` (`:543`) et `OnDisable` (`:438`) — et `TickModules()`
   est aussi appelé par `OnApplicationFocus(false)` (`:465-469`), **hors** du garde. Sans effet sur la
   fixture (un tick reconvergerait vers le même module, `:535-543`), mais le « seulement » est faux.
4. l. 259 écrit `:312-318` pour « détruit déjà ses enfants » ; la boucle est `:312-317`, `:318` est le
   garde `if (DerniersActeurs == null) return;`. La l. 290 l'écrit juste.

## E. Auto-audit du verdict

J'affirme avoir **ouvert et lu** : le corps du package `EventSystem.cs` (`:25-27`, `:32-48`, `:84-87`,
`:266-281`, `:405-415`, `:465-485`, `:486-546`) ; `ProjectSettings.asset:950-965` ;
`ProductionClickSupport.cs:70-145` ; `ForensicScreenPlayModeTests.cs:50-62`, `:455-520`, `:960-1022` ;
`CharpenteMontageLocatairesPlayModeTests.cs:955-970`, `:988-996`, `:1036-1052`, `:1165-1200` ;
`ForensicScreenController.cs:128-146`, `:155-170`, `:205-232`, `:245-252`, `:255-275`, `:308-344`,
`:365-400`, `:550-558`, `:678-705`, `:710-718`, `:736-738`, `:744-752`, `:826-852` ;
`DecorsDeSceneFilets.cs:317-332`, `:350-356` ; `DesignTokens.cs:248-258` ; `Libelle.cs:43-52`, `:59-81`,
`:115-132`, `:150-176` ; `I18nCatalog.cs:155-175`, `:185-198` ; `Argent.cs:10-45` ; `CanvasRacine.cs:35-53` ;
`CityMap.PlayMode.Tests.asmdef` ; `dettes-client1.md:53`. Les deux épingles de texte sont comparées **à
l'octet** par `od -c` (`:1011`, `:971`, `Argent.cs:18`, `:39-40`). Tous les comptes de ce rapport sortent
d'un `grep … | wc -l` collé ci-dessus (V2) ; **aucun** n'est déduit.
**Non mesuré (gel gate)** : aucune garde, aucune fixture, aucun oracle `Slug`, aucun `tsc`, aucun rendu
Unity n'a tourné — le design le déclare lui-même en §9, et la case §6 reste due au moment du code.
**Hors périmètre, pour mémoire (n'entre pas dans le verdict)** : le compte de **172** cadres et les 4
indices de l'atelier restent une mesure v3 reportée (péremption en tête du design) ; les ancres back
(`string_table.ts`, `ia-intel-purchase.service.ts`, `error-codes.ts`) ne sont pas revérifiées ici.

**Verdict : APPROVED** (0 BLOCKING). Les 3 MAJOR et 4 MINOR sont des dettes : ils se corrigent **sans
tour de revue** (ruling 26/09 / 07/10), le compte de MAJOR 1 et la sonde de MAJOR 2 au prochain passage
sur le design, MAJOR 3 au moment d'écrire la case §6.
