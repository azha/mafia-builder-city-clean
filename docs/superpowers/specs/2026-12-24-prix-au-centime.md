# Les montants au centime (client Unity)

Base : cumul client `30609c30`. Ruling user du 22/12 (« prix exacts »), plus récent que le point 10 du 07/09 (« sans centimes »,
`Tools/juge-visuel/ARBITRAGES-user-2026-09-07.md:22`). Aujourd'hui 76260 centimes s'affiche « 762 € ». Rien ici n'est joué ni rendu.

## 1. Règle

| Nature | Exemple | Affichage | Formateur |
|---|---|---|---|
| **Prix** (devis, coût, tarif) | « Réparer · 762,60 € » | centimes s'ils ne sont pas nuls | `Argent.Servi` / `Suivi` |
| **Solde dit en phrase** | « Il vous reste 5 487,50 €. » | idem | `Argent.AvecLeReste` / `Servi` |
| **Montant détenu ou collecté** (caisse, planque, dépôt, étape, coupe) | « 0,40 € » | idem | `Argent.Servi` / `Suivi` |
| **Compteur de solde** (barre du haut, tuile ARGENT du Profil) | « 24 850 € » | tronqué, inchangé | `Argent.DepuisCentimes` |

- Montant rond : pas de centimes (« 25 € », « $25 »). « 0 » servi : « 0 € ». Absent, vide ou illisible : `null`, aucun montant.
- **Soldes, tranché** : la phrase suit un prix exact ; tronquée, la soustraction du joueur ne tomberait pas juste. Les compteurs gardent
  le point 10, faute de ruling contraire : c'est la question du §6. Un compteur tronqué reste toujours ≤ au solde réel (soldes positifs).

## 2. Changement dans `Assets/Scripts/ShellContracts/Argent.cs`

- `Servi(c)` (`:41`) rend `AuCentime(c, LocaleCourante)` (REUSE, `:51`). `Suivi` (`:72`) et `AvecLeReste` (`:79`) héritent, sans changement.
- `DepuisCentimes` (`:25`), `Montant` (`:90`) et `AuCentime` : code inchangé.
- Commentaires à remettre droits : `:7-17` (« sans centimes » ne vaut plus que pour les compteurs), `:39-40` (`Servi`), `:47` (« un prix AU GRAMME »).

## 3. Sites

**Modifiés par ce lot** (`Assets/Scripts/Operational/`). `LocaleDArgent()` (`I18nCatalog.cs:69`) et `LocaleCourante` rendent la même langue.

| Site (30609c30) | Sur d8b8753a | Nature | Après |
|---|---|---|---|
| `ChaineDAppro/ChaineDApproFeuille.cs:243` | `:243` | prix d'un mode | `Servi(centimes)` ; la variable `locale` (`:181`) part avec lui. Jamais null : `CentimesLisibles` a déjà filtré |
| `ChaineDAppro/ChaineDApproScreenController.cs:453` | `:471` | devis (`:671`) et solde (`:444`) | `Servi(centimes) ?? Argent.Absent` : garde le « — » actuel sur un solde illisible, tant que la garde de d8b8753a (`:460`) n'est pas là |
| idem `:524-526` | `:540-542` | prix d'une unité | `Suivi(TextePrix(…), dto.unit_price_cents)`, sans le `if` : une valeur illisible ne donne plus « · — » |
| `Exceptions/ExceptionDetailController.cs:643` | idem | prix | `Servi(…)` ; `cost_cents` est un `int`, jamais null |
| `Forensic/ForensicScreenController.cs:462` | idem | prix du renseignement | `Servi(…)` ; `long`, jamais null |
| idem `:476-477` | idem | montant détenu | code inchangé : seul « 0 » se tait, « 40 » dit « 0,40 € » ; commentaire `:477` à corriger |

**Laissé** : `ChaineDApproScreenController.cs:1122` (`:1169` sur d8b8753a) compare à `Absent` pour savoir si le devis est lisible ; il n'affiche rien.

**Laissé, unité différente** : `CitySim/Inspection/InspectionScreenController.cs:310` écrit `cost_resolved` brut (« PRIX 50 »), hors `Argent` et sans
devise. L'unité est le **dollar**, pas le centime (« 50 $ », back `docs/superpowers/specs/2026-09-02-back-ecran-15-mis.md:22`) : `Servi` dirait 0,50 €.
Aucun code dans ce lot ; demande au propriétaire CLIENT-2 (§6).

**Hors sujet** : `Operational/Marche/MarcheScreenController.cs:227, 241-242` appellent déjà `AuCentime`. Les conditions du lieutenant en centimes bruts
(`Operational/Lieutenant/RuleModel.cs:140, 153-154`) sont traitées par C4-3c (9e451a72).

**Héritent sans être touchés** (autres propriétaires) :
- `CityMap/` : `AchatDuLocal.cs:97` ; `DistrictInteriorScreenController.cs:3179, 3274`.
- `BuildingCard/BuildingCardController.cs:460, 807, 1228-1229, 1256, 1282, 1308, 1421, 2068, 2071, 2254, 2735`.
- `Demolition/DemolitionScreenController.cs:641, 699, 770, 908, 924, 930, 998` ; `Distribution/DistributionScreenController.cs:945`.
- `Loi/LoiScreenController.cs:432, 552, 624, 688` ; `Selling/SellingScreenController.cs:371, 529, 625`.
- `Filiere/FiliereScreenController.cs:543-544` (quelques centimes s'affichent désormais) ; `Shell/LaSuite.cs:207`.

**Compteurs, inchangés** : `Shell/TopBarController.cs:988`, `Account/Profile/ProfileScreenController.cs:337`.

## 4. Tests

**Changent dans le même commit que `Argent.cs`, sinon le lot est rouge** (`Assets/Tests/PlayMode/PrixExactsPlayModeTests.cs`) :
- P9 `:357` (Forensic, `"40"`) : la note finit par « Vos comptables ont touché 0,40 € depuis le début. »
- P23 `:617` (Filière, `"40"`) : 1 phrase seule au lieu de 2, plus une ligne « … · 0,40 € » ; nom du test et commentaire `:604` à suivre.
- ⚠️ Fichier réservé par CLIENT-1 (entretien-fiche C1a/C1b, blanchir-avant A/B) et par 054b7d8e. **Extension accordée pour ces deux seules
  assertions** par la commande du lot. Ce sont les deux seules attentes tronquées que la recherche trouve sur les quatre commits.
- P9 est aussi réservé par audit-comptable C1 (`APPROUVES.md:196`), non codé, qui réécrit la note des pistes : un lot après l'autre.

**`ArgentPlayModeTests.cs`** : A1 et A2 gardent leurs valeurs, message « le compteur ». Un test neuf A5 :
- `Servi("76260")` : « 762,60 € » en fr, « $762.60 » en en (`I18nCatalog.ChargerPourTest`, `Oublier` en `finally`) ;
- `Servi("76200")` « 762 € » ; `Servi("0")` « 0 € » ; `Servi` de null, vide et « douze » : null ;
- `Suivi("Réparer","76260")` ; `AvecLeReste(null,"548750")` : « Il vous reste 5 487,50 €. » ;
- `DepuisCentimes("76260","fr")` reste « 762 € » : le contrat des compteurs.

**Écrans** : leurs tests n'emploient que des montants ronds, donc un site oublié resterait vert. Une attente **littérale** non ronde par site :
- `ChaineDApproGestesPlayModeTests` : un mode à `35050` affiche « 350,50 € » dans `Cout`.
- `ChaineDApproScreenPlayModeTests` : devis `12050`, « 120,50 € partent du compte. » ; unité `6025`, « le prix monte · 60,25 € » ; unité illisible, la tendance
  seule. L'aide `Montant` (`:291`, `:304` sur d8b8753a) passe à `AuCentime` : sans cela, le solde réel de `:403` rougit dès qu'il n'est pas rond.
- Solde de l'appro à `548750` : là où un test pose déjà la réponse de la commande (`ChaineDApproSoldePlayModeTests`, d8b8753a), donc après sa fusion.
  Porteur : la ligne de file du §6. Le devis `12050` couvre déjà la même aide (`:453`).
- `ExceptionsMainAtteignablePlayModeTests` : `PhraseDuCout(30050)` donne « Coût : 300,50 € ».
- `ForensicScreenPlayModeTests` : prix `800050`, la note porte « 8 000,50 € » ; commentaire `:1318` à suivre.

Preuve de chacune : remettre `DepuisCentimes` au site doit la faire rougir.

## 5. Conflits avec les lots non fusionnés

- Aucun conflit textuel : les retouches du §3 (Exceptions à part) et des tests ont été simulées par `git merge-file` contre d8b8753a, 6e897cc2 et 054b7d8e :
  5 fichiers × 3 commits, 0 conflit. Aucun des trois ne modifie `Argent.cs` ni `ExceptionDetailController.cs`.
- d8b8753a contient 66a51482, 23ef1157 et d1864123. Ne pas toucher à `RendreSolde` : il l'a déjà réécrit. 6e897cc2 ne change que `ForensicScreenController.cs:213`.
- 63d34d72, hors cumul, modifie `ExceptionDetailController.cs` deux lignes sous `:643` : simulé, 0 conflit.
- Limite : fusion simulée branche par branche. Le cumul reste à typechecker, et chaque ligne citée à relire à sa tête.
- Les designs entretien-masse, blanchir-avant et trois-lieux-retour demandent `AuCentime` parce que `Servi` tronque : leur code reste juste, rien à y changer.

## 6. Demandes à inscrire (texte prêt, non inscrit)

- `- [ ] <heure> | JUGE | prix-au-centime | Assets/Tests/PlayMode/PrixExactsPlayModeTests.cs | accorder à ce lot P9 (:357) et P23 (:604-617) : « 40 » centimes dit « 0,40 € », dans le commit d'Argent.cs | CLIENT-1`
- `- [ ] <heure> | JUGE | prix-au-centime | Operational/Filiere/FiliereScreenController.cs | commentaire :541-542 devenu faux (« jamais « 0 € » pour quelques centimes ») : « 0 » servi se tait, « 40 » dit « 0,40 € » ; code inchangé | CLIENT-1`
- `- [ ] <heure> | JUGE | prix-au-centime | CitySim/Inspection/InspectionScreenController.cs | :310 écrit « PRIX 50 » hors Argent, sans devise ; cost_resolved est en DOLLARS (pas en centimes) : passer par Argent.Montant ou un formateur en unités, jamais Servi | CLIENT-2`
- `- [ ] <heure> | JUGE | prix-au-centime | Assets/Tests/PlayMode/ChaineDApproSoldePlayModeTests.cs | après fusion de d8b8753a et de ce lot : solde à 548750, attente littérale « Il vous reste 5 487,50 €. » | CLIENT-1`
- **Question user** : `La barre du haut et la tuile ARGENT du Profil disent « 24 850 € » quand la phrase d'après-geste dit « Il vous reste 24 850,75 €. ». On garde les compteurs sans les centimes (reco : lisibles d'un coup d'œil, place comptée), ou on les montre partout ?`
  Si « partout » : `TopBarController.cs:988`, `ProfileScreenController.cs:337`, et les attentes de `TopBarController`, `LangueDuJeu` et `Argent` A2.

## 7. À regarder au rendu (DÉDUIT du code, rien de rendu)

1. **Boutons de la fiche de bâtiment** (`BuildingCardController.cs:2619`) : corps 15, sans retour à la ligne, `Truncate` (`:3074-3075`). Trop long, le
   libellé perd **la fin du prix sans signe**. À voir : « Agrandir le relais · … », « Agrandir la banque · … ». Même risque pour « … partent du compte. » (`:2864`, « Bloc »).
2. « Acheter un relais · … » (Distribution, capitales interlettrées) ; « Acheter un coin de vente · … » (Vente, `:651`, une seule ligne).
3. Légende « … partent du compte. » à côté de « EN COMMANDER » : elle passe à la ligne, le bouton peut grandir. Or d8b8753a a réglé la hauteur en 16:9.
4. Colonne `Cout` de la feuille ㉚ (`:246`, une seule ligne) : elle prend sa largeur sur le nom du mode. « raser : … » (Démolition, `:649`) : même effet.

## 8. Non prouvé, dettes

- Ni joué ni rendu ; aucune largeur mesurée. La liste des tests à changer vient d'une recherche de texte : un test sur la pile réelle peut encore surprendre.
- **TD-2340** : après ce lot, `Servi(c)` et `AuCentime(c)` sont synonymes ; garder un seul nom quand les écrans qui appellent `AuCentime` seront libres.
- **TD-2341** : compteurs tronqués à côté de phrases exactes, en attente de la réponse user (§6).
