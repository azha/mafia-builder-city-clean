using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;

namespace MafiaCleanCity.Operational
{
    /// <summary>screen_c2 « Filiere » — squelette généré par Tools/nouvel-ecran.py.
    ///
    /// Patron : `ReputationScreenController` (㊲, `pilote-B` — le seul écran construit ET jugé
    /// par juge-visuel ET juge-données). Ce squelette pose le contrat `IShellTenant`, un fond
    /// CanvasRenderer-safe et un résolveur exhaustif d'exemple ; il NE POSE PAS la géométrie de
    /// la maquette — ça, c'est `// MÉTIER ICI`, une fois la maquette lue.
    ///
    /// GÉOMÉTRIE — deux règles héritées, non négociables (mesurées ailleurs dans ce dépôt) :
    ///  · aucune valeur dérivée de `Screen.*` ni d'un `rect` lu au montage — passer par
    ///    `EchelleMaquette.Px(...)` avec la largeur DÉCLARÉE de LA maquette de cet écran
    ///    (`EchelleMaquette.LargeurEcransBrennar` = 300 par défaut pour les écrans de la famille
    ///    `ecrans-brennar.html` — // MÉTIER ICI : vérifier laquelle des 3 maquettes est la
    ///    source, ou ajouter une constante `Largeur<Nom>` si c'en est une quatrième).
    ///  · `Canvas.scaleFactor` lu la frame de la création rend 1,0 — plausible et faux. Toute
    ///    lecture de géométrie attend `yield return null` après la construction.</summary>
    public class FiliereScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        // ---- points d'injection du shell (IShellTenant) -----------------------------------
        private Transform mountParent;
        /// <summary>⛔ CE POINT D'INJECTION CONSTRUIT — ET C'EST LE CORRECTIF (mesuré 2026-09-02).
        /// Le gabarit appelait <c>EnsureInitialized()</c> depuis <c>Awake()</c>. Or <c>Awake</c>
        /// s'exécute SYNCHRONEMENT DANS <c>AddComponent&lt;T&gt;()</c>, donc AVANT que l'appelant
        /// ait pu poser le parent : la racine n'a pas encore de largeur, et <c>BuildLayout()</c>
        /// mesure zéro. Symptôme observé sur un écran réel : textes empilés au centre, ce qui
        /// ressemble à un défaut de mise en page alors que c'est un défaut d'ORDRE.
        /// ⇒ *Le shell, lui, fait déjà le bon ordre à ses trois sites de montage (parent, puis
        /// géométrie, puis <c>AddComponent</c> en DERNIER) — le défaut n'était pas chez lui, il
        /// était dans ce gabarit, donc dans les 46 écrans qu'il reste à générer.*
        /// La construction se déclenche donc quand le parent est CONNU, pas quand l'objet naît.</summary>
        public void SetMountParent(Transform parent)
        {
            mountParent = parent;

            // ⛔⛔ LES DEUX GESTES CI-DESSOUS SONT UN CORRECTIF MESURÉ (2026-09-03, écran ㉜),
            // et ce gabarit produit les écrans qui restent : sans eux, CHACUN naîtrait avec le
            // même défaut. Le gabarit faisait bâtir la racine sous `mountParent` (= `ContentSlot`) :
            // elle devenait un FRÈRE de l'hôte du locataire au lieu de son enfant. La garde d'ordre
            // de fratrie de la planche l'a dit au premier montage réel — « frère 18 sur 20 — ce qui
            // se dessine PAR DESSUS : [19] <Nom>Root graphics=52 ». L'écran était complet et se
            // recouvrait LUI-MÊME : la garde mesurait l'hôte, le dessin vivait sur la racine.
            // ⇒ Les écrans qui passent déjà sous le shell (`Shop`, `Settings`, …) font tous
            //   l'inverse : hôte étiré au conteneur, hôte DERNIER, racine sous l'hôte.

            // (1) L'hôte remplit son conteneur. Sans ça son rect reste à 100×100 — la taille par
            // défaut d'un RectTransform neuf — et tout ce qu'on bâtit dessous tient dans 100 px,
            // sans la moindre erreur console.
            // ⛔⛔ L'HÔTE N'EST PAS UN `RectTransform` — ET LA RÈGLE EXACTE A ÉTÉ MESURÉE.
            // `AppShell.ConstruireLocataire` crée l'hôte par `new GameObject($"Tenant_...")`,
            // donc avec un `Transform` NU. Les écrans qui en ont quand même un ne l'ont pas
            // reçu : ils l'ont PROVOQUÉ, en posant un `Graphic` directement sur l'hôte — Unity
            // convertit alors le Transform toute seule.
            // ⇒ **L'hôte est un `RectTransform` si et seulement si l'écran dessine dessus.**
            //   Cet écran-ci dessine dans un ENFANT de l'hôte, donc la conversion n'arriverait
            //   jamais : le harnais de capture rendrait « n'est pas un RectTransform », et un
            //   cast dur rendrait une `InvalidCastException` nue (mesuré, run r2 et run 3).
            // ⇒ On la demande donc EXPLICITEMENT, plutôt que de compter sur un effet de bord de
            //   quelqu'un d'autre. Un `RectTransform` ajouté ici remplace le `Transform` — c'est
            //   l'opération prévue par Unity pour exactement ce cas.
            RectTransform rtHote = transform as RectTransform;
            if (rtHote == null) rtHote = gameObject.AddComponent<RectTransform>();
            if (rtHote != null)
            {
                rtHote.anchorMin = Vector2.zero;
                rtHote.anchorMax = Vector2.one;
                rtHote.offsetMin = Vector2.zero;
                rtHote.offsetMax = Vector2.zero;
            }

            // (2) Un locataire monté en surimpression doit être le DERNIER enfant, sinon il est
            // rendu SOUS ses frères. Propriété STRUCTURELLE : aucun pixel, aucune résolution.
            transform.SetAsLastSibling();

            EnsureInitialized();
        }

        private string token;
        public void SetToken(string t) => token = t;

        /// <summary>Le nœud dont on montre la filière — surchargeable, sinon découvert.
        ///
        /// ⛔⛔ CE COMMENTAIRE A PORTÉ UN ÉNONCÉ FAUX 88 LIGNES AU-DESSUS DU CODE QUI LE RÉFUTE.
        /// Il affirmait qu'aucune route amont ne rend cet identifiant — au PRÉSENT, sans réserve.
        /// Or `Charger()` appelle `GetLaunderingNodes(token, …)` et prend `nodes[0].node` : la
        /// route amont était déjà écrite, dans ce fichier, avant que je lise cette ligne.
        /// ★ *Deux énoncés du même faux vivaient dans un seul fichier : l'un s'est fait corriger
        ///   en 2026-09-03 par la mesure, l'autre est resté parce que personne ne l'a rouvert.*
        ///   Le correctif était scopé à la ligne qu'on regardait, pas à la PROPRIÉTÉ qu'elle
        ///   affirmait — c'est la façon dont un défaut survit à sa propre réparation.
        ///
        /// CE QUI EST VRAI AUJOURD'HUI : le champ reste vide par DÉFAUT, et c'est voulu — l'écran
        /// découvre alors la tête de la filière tout seul. `SetNodeId` existe pour l'ouvrir sur un
        /// nœud choisi (une future navigation depuis ⑪/⑫), pas pour compenser un manque.</summary>
        private string nodeId;
        public void SetNodeId(string id) => nodeId = id;

        /// <summary>Vrai dès que l'écran a FINI de se rendre — succès, cassure ou repli.
        /// Même raison que sur ㊳ : un appelant qui attend N frames photographie un écran qui
        /// n'a pas encore rendu, et l'image ne le dit pas.</summary>
        public bool RenduTermine { get; private set; }

        // ---- crochets de test ---------------------------------------------------------------
        public LaunderingPipelineDto DernierChargement { get; private set; }
        /// <summary>La liste des nœuds (`GET …/laundering`) — c'est ELLE qui porte `stage_index`, l'ORDRE servi des étapes.</summary>
        public LaunderingNodesDto DerniereListe { get; private set; }
        /// <summary>`deviation_active` lu sur la TÊTE seule (`GET …/laundering/{node}` ne sert que le nœud de tête, mesuré le 23/09) ;
        /// absent = non lu (échec).</summary>
        public IReadOnlyDictionary<string, bool> EcartsParNoeud => ecartsParNoeud;
        private readonly Dictionary<string, bool> ecartsParNoeud = new Dictionary<string, bool>();
        /// <summary>Les nœuds des étapes, DANS L'ORDRE AFFICHÉ — pour la garde de valeur (ordre affiché == ordre de `stage_index`).</summary>
        public IReadOnlyList<string> OrdreAffiche => ordreAffiche;
        private readonly List<string> ordreAffiche = new List<string>();
        /// <summary>Vrai quand l'ordre affiché vient de `stage_index` ; faux quand une étape n'y figure pas et que l'ordre du
        /// serveur est gardé tel quel (le trou est journalisé, jamais comblé).</summary>
        public bool OrdreParStageIndex { get; private set; }
        /// <summary>La valeur posée dans le compteur « ÉCARTS » au dernier rendu.</summary>
        public int EcartsAffiches { get; private set; }
        public string DerniereErreur { get; private set; }
        public long DernierCodeErreur { get; private set; }

        private RectTransform racinePleinEcran;
        // ⛔ `LaunderingClient` — LE PRODUCTEUR QUI EXISTAIT DÉJÀ, pas un client neuf.
        // Le générateur m'en avait fabriqué un second (`FiliereClient`), supprimé : ⑪ appelle ces
        // quatre routes depuis toujours, et sous un préfixe que je n'avais pas cherché.
        private MafiaCleanCity.Operational.LaunderingClient client;
        private bool initialise;

        private float Px(float css) =>
            EchelleMaquette.Px(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);
        private int PxTrait(float css) =>
            EchelleMaquette.PxTrait(css, racinePleinEcran, EchelleMaquette.LargeurEcransBrennar);

        // ⚠️ PAS d'appel depuis `Awake()` : il court dans `AddComponent`, avant tout parentage.
        // `Start()` est le filet — il s'exécute après que l'appelant a eu sa frame pour injecter le
        // parent, et `EnsureInitialized` est idempotent, donc le premier des deux qui arrive gagne
        // sans que le second ne reconstruise. Sans ce filet, un écran monté sans `SetMountParent`
        // ni `Charger()` ne se construirait JAMAIS — un vert par absence, pas une économie.
        private void Start()
        {
            // ⛔ RÉPÉTÉ ICI, ET CE N'EST PAS UNE REDONDANCE. Le shell ajoute des enfants à
            // `ContentSlot` APRÈS la fenêtre synchrone du montage — mesuré ailleurs dans ce dépôt :
            // « frère 6 sur 11 » restait inchangé quand l'ordre n'était posé qu'au montage.
            // `Start()` court à la frame SUIVANTE : c'est le premier instant où « être dernier »
            // est stable.
            if (transform.parent != null) transform.SetAsLastSibling();
            EnsureInitialized();
            amorce = StartCoroutine(Amorcer());
        }

        /// <summary>Charger dès le montage — ㊴ a montré ce que coûte un `Charger()` que personne
        /// n'appelle : l'écran reste un squelette et l'image ne peut pas le dire.</summary>
        private IEnumerator Amorcer()
        {
            if (string.IsNullOrEmpty(token)) yield break;   // hors session : état initial NOMMÉ
            if (corpsImposeParUnTest) yield break;          // un test tient l'écran
            yield return Charger();
        }

        /// <summary>État vide (passe UX 2026-09-26), et nominal depuis ㊵ Q2 (f2 08/10) : la planque SERVIE du joueur — `district/:id/stash` sur ses quartiers — et son
        /// enseigne, servie par `me/buildings` pour le bâtiment de la planque. Null tant que non trouvée.</summary>
        public bool PlanqueTrouvee { get; private set; }
        public string EnseigneDeLaPlanque { get; private set; }
        /// <summary>㊵ (f2 26/09, relevé f1 §K.5) : la CHARGE servie de la planque retenue (`load_bucket`), son id, et la façade du joueur —
        /// ce qu'`inject` attend (front_shop_id, safehouse_id). Null tant que non lus. La façade : la première possédée dont le DEVIS rend un
        /// montant, à défaut la première (TD-2596) ; elle ne sert qu'à BLANCHIR.</summary>
        public string ChargeDeLaPlanque { get; private set; }
        public string SafehouseIdDeLaPlanque { get; private set; }
        public string FacadeId { get; private set; }
        /// <summary>Les façades candidates, dans l'ordre servi. Une liste NEUVE à chaque lecture de la planque : sa référence date le chargement.</summary>
        private List<string> facades = new List<string>();

        /// <summary>La planque la plus chargée parmi celles servies (ChargeDePlanque.Rang, la règle de l'Accueil) ; à rang égal, la première
        /// servie. Null si aucune. Pure.</summary>
        public static MafiaCleanCity.CityMap.SafehouseDto PlusChargee(IEnumerable<MafiaCleanCity.CityMap.SafehouseDto> planques)
        {
            MafiaCleanCity.CityMap.SafehouseDto retenue = null;
            foreach (var p in planques ?? Enumerable.Empty<MafiaCleanCity.CityMap.SafehouseDto>())
                if (p != null && !string.IsNullOrEmpty(p.safehouse_id)
                    && (retenue == null || ChargeDePlanque.Rang(p.load_bucket) > ChargeDePlanque.Rang(retenue.load_bucket)))
                    retenue = p;
            return retenue;
        }

        /// <summary>Le geste BLANCHIR est offert si la planque servie tient de quoi blanchir (load_bucket ≠ EMPTY, dans le domaine) ET
        /// qu'une façade et la planque sont connues — sinon il est ABSENT, jamais éteint. Pure (garde épinglée sur la valeur servie).</summary>
        public static bool GesteBlanchirOffert(string charge, string facadeId, string safehouseId) =>
            ChargeDePlanque.TientDeQuoiBlanchir(charge) && !string.IsNullOrEmpty(facadeId) && !string.IsNullOrEmpty(safehouseId);

        private IEnumerator TrouverLaPlanque()
        {
            PlanqueTrouvee = false; EnseigneDeLaPlanque = null;
            ChargeDeLaPlanque = null; SafehouseIdDeLaPlanque = null; FacadeId = null;
            devisDeBlanchiment = default;
            facades = new List<string>();
            MafiaCleanCity.Shell.BatimentPossedeDto[] possedes = null;
            PossedesLus = null;
            yield return new MafiaCleanCity.Shell.MesBatimentsClient { BaseUrl = baseUrl }.Lire(token, b => possedes = b, (c, m) => { });
            if (possedes == null) yield break;
            PossedesLus = possedes;   // ㊵ « accrocher une étape » : de quoi NOMMER les candidats (enseigne + district servis) — aucune clé back de plus
            facades = possedes.Where(b => b != null && b.operational_type == "front_shop" && !string.IsNullOrEmpty(b.building))
                .Select(b => b.building).ToList();
            FacadeId = facades.FirstOrDefault();
            var projections = new MafiaCleanCity.CityMap.CityProjectionsClient { BaseUrl = baseUrl };
            // ㊵ (f2 26/09) : TOUTES les planques servies de ses quartiers, puis la plus chargée — la règle de l'Accueil (« La suite »)
            var toutes = new List<MafiaCleanCity.CityMap.SafehouseDto>();
            foreach (int quartier in possedes.Where(b => b != null && b.district_id > 0).Select(b => b.district_id).Distinct())
            {
                MafiaCleanCity.CityMap.StashDto stash = null;
                yield return projections.Stash(quartier, token, x => stash = x, _ => { });
                if (stash?.safehouses != null) toutes.AddRange(stash.safehouses);
            }
            var planque = PlusChargee(toutes);
            if (planque == null) yield break;
            PlanqueTrouvee = true;
            EnseigneDeLaPlanque = EnseigneDe(possedes, planque.building_id);
            ChargeDeLaPlanque = planque.load_bucket;
            SafehouseIdDeLaPlanque = planque.safehouse_id;
            if (GesteBlanchirOffert(ChargeDeLaPlanque, FacadeId, SafehouseIdDeLaPlanque)) yield return LireLeDevisDeBlanchiment();
        }

        /// <summary>Choisit la façade que BLANCHIR visera et lit son devis, pour le libellé. Les façades sont demandées une à une, dans l'ordre
        /// servi, jusqu'au premier montant ; aucun montant (route absente, réseau, toutes en panne) ⇒ la première, le geste reste offert.
        /// `FacadeId` ne change qu'à la décision. Un chargement plus récent (liste ou planque changée) abandonne sans rien écrire.</summary>
        private IEnumerator LireLeDevisDeBlanchiment()
        {
            List<string> candidates = facades;
            string planque = SafehouseIdDeLaPlanque;
            foreach (string facade in candidates)
            {
                string cents = null;
                yield return new MafiaCleanCity.CityMap.CityProjectionsClient { BaseUrl = baseUrl }.DevisBlanchiment(facade, planque, token,
                    x => cents = x);
                if (this == null || candidates != facades || planque != SafehouseIdDeLaPlanque) yield break;
                if (cents == null) continue;
                FacadeId = facade;
                devisDeBlanchiment = (facade, planque, cents);
                yield break;
            }
            FacadeId = candidates.FirstOrDefault();
            devisDeBlanchiment = default;
        }

        /// <summary>L'enseigne SERVIE du bâtiment (`name_i18n.params.enseigne`) ; null si le bâtiment ou l'enseigne manquent. Pure.</summary>
        public static string EnseigneDe(MafiaCleanCity.Shell.BatimentPossedeDto[] possedes, string buildingId)
        {
            if (possedes == null || string.IsNullOrEmpty(buildingId)) return null;
            var b = possedes.FirstOrDefault(x => x != null && x.building == buildingId);
            string e = b?.name_i18n?.@params?.enseigne;
            return string.IsNullOrWhiteSpace(e) ? null : e;
        }

        private void EnsureInitialized()
        {
            if (initialise) return;
            initialise = true;
            client = new MafiaCleanCity.Operational.LaunderingClient { BaseUrl = baseUrl };
            BuildLayout();
        }

        // ═══ Chargement ══════════════════════════════════════════════════════════════════════

        /// <summary>Charge la surface. // MÉTIER ICI si `GetLaundering` a des paramètres
        /// de chemin (id, etc.) — ajouter les arguments correspondants ici et les faire
        /// remonter depuis l'appelant (le shell, ou un `RendrePourTest`).</summary>
        public IEnumerator Charger()
        {
            EnsureInitialized();
            DerniereErreur = null;
            DernierCodeErreur = 0;
            ligneAccrocher = null;   // la ligne de résultat de l'ajout vaut pour CE rendu ; l'appelant la repose après la relecture
            ligneBlanchir = null;    // même patron pour la ligne d'après BLANCHIR

            // ⛔ SANS CETTE LIGNE, LA CONVERSION i18n EST INERTE. `Libelle.De` rend son LITTÉRAL
            // tant que `I18nCatalog` est vide, donc un écran « converti » qui n'amorce jamais le
            // dictionnaire affiche exactement ce qu'il affichait avant — et ses captures sont
            // belles, françaises, et ne prouvent rien.
            // ★ *Convertir et amorcer sont deux gestes.* Le premier est visible dans le diff, le
            //   second ne l'est nulle part : rien ne rougit quand il manque, puisque le repli est
            //   byte-identique au texte d'origine. C'est la même famille que « deux populations
            //   disjointes » — la garantie qui rendait la conversion sûre est ce qui a caché
            //   qu'elle ne servait à rien. Mesuré le 2026-09-04 : AUCUN de mes 7 écrans convertis
            //   n'amorçait, sur les 6 du dépôt qui le font.
            yield return MafiaCleanCity.I18n.I18nCatalog.Amorcer(
                new MafiaCleanCity.I18n.I18nClient { BaseUrl = baseUrl }, token);
            RenduTermine = false;

            // ⛔ ON DEMANDE LA LISTE — corrigé le 2026-09-03 après mesure, complété le 2026-09-06.
            // Ma première version tenait cet identifiant pour introuvable, sur la foi d'une entrée
            // de dette dont le NUMÉRO désignait en fait un tout autre sujet (le bundle i18n du
            // VPS), et affichait la chaîne rompue sans rien demander.
            // MESURÉ le 2026-09-03 : `GET /v1/operational/laundering` rend 200, tableau vide sur
            // un compte FRAIS. La route EXISTE ; c'est le joueur neuf qui n'a aucun nœud.
            // MESURÉ le 2026-09-04, et c'est la moitié qui manquait : sur `operational_demo` la
            // même route rend **QUATRE** nœuds — corps commité dans le dossier de juge de cet
            // écran, `Tools/juge-visuel/screen_c2/corps-reels/GET_operational_laundering.json`,
            // back `6ff684db`. La première mesure avait laissé sa propre question ouverte en
            // toutes lettres (« ce que rend cette route pour un joueur qui possède une boutique »)
            // et personne n'était revenu la fermer.
            // ★ *Une mesure qui borne honnêtement sa portée désigne la mesure suivante ; encore
            //   faut-il que quelqu'un la fasse.* Deux jours et un écran inachevé, ici.
            // ★ « On ne peut pas savoir » et « il n'y a rien encore » se dessinent différemment,
            //   et seule la seconde est vraie. J'allais peindre la première sur l'autorité d'une
            //   maquette — qui, elle, a été dessinée quand la route n'existait peut-être pas.
            // ⛔ LA LISTE EST DEMANDÉE MÊME QUAND LE NŒUD EST CONNU (2026-09-23) : c'est elle qui porte `stage_index`, l'ordre
            //    SERVI des étapes — `stages` ne le porte pas. Personne ne le lisait (inventaire de l'atelier, `25-donnees-servies`).
            LaunderingNodesDto liste = null;
            yield return client.GetLaunderingNodes(token,
                dto => liste = dto,
                (code, msg) => { DernierCodeErreur = code; DerniereErreur = msg; });
            yield return null;
            DerniereListe = liste;

            if (string.IsNullOrEmpty(nodeId))
            {
                if (liste == null) { RendreEtatIndisponible(); RenduTermine = true; yield break; }
                if (liste.nodes == null || liste.nodes.Length == 0)
                {
                    yield return TrouverLaPlanque();   // état vide (table 63) : la planque du kit existe-t-elle ?
                    RendreAucunNoeud();
                    RenduTermine = true;
                    yield break;
                }
                // ⛔ `.node` — l'UUID DANS l'objet, pas l'objet. Voir `LaunderingNodeRefDto` :
                // ce champ était `string[]` parce que je l'avais mesuré sur un compte VIDE.
                // ⛔ La TÊTE est le plus petit `stage_index`, pas `nodes[0]` : l'ordre du tableau n'est promis par personne.
                nodeId = liste.nodes.Where(n => n != null).OrderBy(n => n.stage_index).First().node;
            }

            yield return client.GetLaunderingPipeline(nodeId, token,
                dto => DernierChargement = dto,
                (code, msg) => { DernierCodeErreur = code; DerniereErreur = msg; });

            // La frame de création rend des rects non résolus : on attend le layout AVANT de
            // rendre quoi que ce soit qui lise une géométrie.
            yield return null;

            if (DernierChargement == null) { RendreEtatIndisponible(); RenduTermine = true; yield break; }

            // ⛔ `deviation_active` VIT SUR LA ROUTE DU NŒUD (`GET …/laundering/{node}`), pas dans `stages`. Seul ⑪ le lisait ; ㊵ a
            //    un cadre pour lui (maquette série 6, cadre 138). ⚠️ MESURÉ au créneau du 2026-09-23 : cette route ne sert QUE le nœud
            //    de TÊTE — 404 « is not a player-owned Stage-1 laundering node » sur les trois autres. Le drapeau est donc celui de la
            //    FILIÈRE, porté par sa tête (l'épingle d'audit de la façade hôte) : UNE lecture, sur la tête. Un échec laisse la tête
            //    NON LUE — elle ne compte pas comme « sans écart ».
            ecartsParNoeud.Clear();
            {
                LaunderingNodeDto n = null;
                string tete = nodeId;
                yield return client.GetLaunderingNode(tete, token, dto => n = dto,
                    (code, msg) => Debug.LogWarning($"[FILIERE] écart de la tête {tete} NON LU ({code} — {msg})"));
                if (n != null) ecartsParNoeud[tete] = n.deviation_active;
            }

            // ㊵ Q2 (f2 08/10) : la planque est lue AUSSI en nominal — le cadre 142 montre le geste au pied AVEC une filière montée.
            yield return TrouverLaPlanque();

            AppliquerEtat(DernierChargement, liste, ecartsParNoeud);
            RenduTermine = true;
        }

        /// <summary>Rend un corps FABRIQUÉ, sans réseau — réservé aux tests (patron ㊲,
        /// `RendrePourTest`). Ne prouve jamais que le back émet ce corps, seulement ce que
        /// l'écran EN FAIT.</summary>
        /// <summary>⛔ FERME LA COURSE ENTRE `Start()` ET LE RENDU DE TEST. Une suite qui pose un
        /// VRAI jeton puis appelle `RendrePourTest` laisse `Amorcer()` partir en parallèle :
        /// l'auto-chargement va chercher les données réelles et ÉCRASE le corps fabriqué, à une
        /// frame près. *Un test qui perd cette course lit une vérité — celle d'un autre monde que
        /// le sien*, et son rouge accuse alors le résolveur au lieu de l'ordonnancement.
        /// ⚠️ Le garde-fou `IsNullOrEmpty(token)` NE COUVRE PAS ce cas : il protège l'écran monté
        /// hors session, pas celui à qui un test donne une identité PUIS impose un corps.
        /// ⚠️ Relu APRÈS CHAQUE `yield`, jamais seulement à l'entrée : la coroutine peut être déjà
        /// partie quand le test pose le drapeau. Mesuré sur ⑨ (patron `2efdf2e`).</summary>
        private bool corpsImposeParUnTest;
        private Coroutine amorce;

        public void RendrePourTest(LaunderingPipelineDto dto)
        {
            corpsImposeParUnTest = true;
            // ⛔ ON ARRÊTE L'AUTO-CHARGEMENT, on ne se contente pas de le décourager. Le drapeau
            // seul ne ferme que le cas facile (le test rend AVANT que la coroutine ne parte) :
            // si elle est déjà dans son appel réseau, elle rendra son résultat PAR-DESSUS le corps
            // du test quelques frames plus tard, et `Charger()` applique son état dans plusieurs
            // branches — y semer des gardes serait fragile et incomplet.
            // ★ *Fermer une course en demandant poliment à l'autre de renoncer suppose qu'il
            //   repasse par un point où on peut le lui dire.* `StopCoroutine` ne le suppose pas.
            if (amorce != null) { StopCoroutine(amorce); amorce = null; }
            EnsureInitialized();
            AppliquerEtat(dto);
        }

        /// <summary>Même contrat que `RendrePourTest(dto)`, avec la liste (`stage_index`) et les écarts par nœud — pour les tests
        /// d'état de l'ordre et du cadre 138, sans réseau.</summary>
        /// <summary>La planque que `TrouverLaPlanque` aurait lue — réservé aux tests (patron ㊲) : rien n'est demandé au réseau, le rendu
        /// suivant (`RendrePourTest`) en tient compte. Ne prouve jamais que le back sert cette planque.</summary>
        public void PoserLaPlanquePourTest(string charge, string facadeId, string safehouseId, string enseigne = null)
        {
            PlanqueTrouvee = true; ChargeDeLaPlanque = charge; FacadeId = facadeId; SafehouseIdDeLaPlanque = safehouseId;
            facades = string.IsNullOrEmpty(facadeId) ? new List<string>() : new List<string> { facadeId };
            EnseigneDeLaPlanque = enseigne;
        }

        public void RendrePourTest(LaunderingPipelineDto dto, LaunderingNodesDto liste, IDictionary<string, bool> ecarts)
        {
            corpsImposeParUnTest = true;
            if (amorce != null) { StopCoroutine(amorce); amorce = null; }
            EnsureInitialized();
            AppliquerEtat(dto, liste, ecarts);
        }

        /// <summary>// MÉTIER ICI — TOUT le rendu métier de cet écran part d'ici. Vide à
        /// dessein : remplir depuis la maquette RATIFIÉE et le corps RÉEL mesuré, jamais depuis
        /// une supposition sur ce que l'interface TypeScript back "devrait" rendre.</summary>
        /// <summary>⛔⛔ CETTE MÉTHODE ÉTAIT VIDE — `// MÉTIER ICI` — ET L'ÉCRAN PASSAIT POUR BÂTI.
        /// Le 2026-09-03 j'ai mesuré `GET /v1/operational/laundering` sur un compte FRAIS, lu
        /// `{"nodes":[]}`, et j'en ai tiré DEUX conclusions : que la chaîne était rompue au premier
        /// maillon — en le consignant sous un numéro de dette qui désigne un autre sujet — et que
        /// ses éléments étaient des chaînes. Les deux étaient fausses.
        /// L'écran a donc été écrit comme un CONSTAT DE RUPTURE, son rendu nominal jamais posé, et
        /// sa planche de juge montrait l'état initial sans que rien ne le signale — le test était
        /// vert, `RenduTermine` valait vrai.
        /// ★ *`RenduTermine` dit que le code a fini, jamais que l'écran a changé.*
        /// ★ *Une seule mesure prise dans le mauvais monde a produit un DTO faux, un TD faux et un
        ///   écran inachevé* — et chacun de ces trois se citait pour justifier les autres.
        ///
        /// CE QUE LE SERVEUR ENVOIE VRAIMENT, mesuré le 2026-09-04 sur `operational_demo` :
        ///   GET /v1/operational/laundering/{node}/pipeline
        ///   → {"stages":[{node, cleanliness_band, terminal, has_cash}, …]}  — ordonné tête→queue
        ///   quatre étapes, bandes PARTIAL → MOSTLY_CLEAN → CLEAN → CLEAN(terminal).
        ///
        /// ⚠️ LA BANDE D'UNE ÉTAPE N'EST PAS CELLE DU NŒUD. `GET …/laundering/{node}` rend
        /// `CLEAN` pour le nœud qui vaut `PARTIAL` dans son propre pipeline : deux projections
        /// voisines de la même entité. On lit donc la bande DANS `stages`, jamais ailleurs.</summary>
        private void AppliquerEtat(LaunderingPipelineDto dto) => AppliquerEtat(dto, null, null);

        /// <summary>⛔ 2026-09-23 (ruling de f2, reco (a) de l'atelier `25-donnees-servies` §1 : l'onglet Filière monte ㊵) — deux
        /// conditions : l'ORDRE des étapes vient de `stage_index` (la liste des nœuds), et `deviation_active` est LU (cadre 138).
        /// · ordre : tri STABLE par `stage_index` quand CHAQUE étape a le sien ; sinon l'ordre du serveur est gardé et le trou
        ///   journalisé — on n'invente pas de rang ;
        /// · « ÉCARTS » compte les étapes dont le nœud s'écarte de son profil (`deviation_active`), comme les cadres 137 (« 00
        ///   écarts » avec des étapes sales) et 138 (« 01 écarts ») de la maquette. Les étapes pas encore propres n'y comptent
        ///   plus : la bande de chaque étape le dit déjà (jusqu'ici ㊵ les comptait, faute de lire `deviation_active`) ;
        /// · une étape en écart porte « écart » ; le panneau du cadre 138 remplace celui du cadre nominal.</summary>
        private void AppliquerEtat(LaunderingPipelineDto dto, LaunderingNodesDto liste, IDictionary<string, bool> ecartsLus)
        {
            ViderListe();
            FermerLaFeuille();   // un corps neuf périme la liste des candidats que la feuille tenait
            rendu = dto;
            ordreAffiche.Clear();
            LaunderingStageDto[] etapes = dto != null && dto.stages != null
                ? dto.stages : new LaunderingStageDto[0];

            if (etapes.Length == 0) { RendreAucunNoeud(); return; }

            var rangs = new Dictionary<string, int>();
            if (liste != null && liste.nodes != null)
                foreach (LaunderingNodeRefDto n in liste.nodes)
                    if (n != null && !string.IsNullOrEmpty(n.node)) rangs[n.node] = n.stage_index;
            string[] sansRang = etapes.Where(e => e == null || string.IsNullOrEmpty(e.node) || !rangs.ContainsKey(e.node))
                                      .Select(e => e?.node ?? "<null>").ToArray();
            OrdreParStageIndex = sansRang.Length == 0;
            if (OrdreParStageIndex)
                etapes = etapes.OrderBy(e => rangs[e.node]).ToArray();   // OrderBy est STABLE
            else if (liste != null)
                Debug.LogWarning($"[FILIERE] ordre du SERVEUR gardé : {sansRang.Length} étape(s) sans stage_index dans la liste " +
                                 $"des nœuds [{string.Join(", ", sansRang)}]");

            System.Func<LaunderingStageDto, bool> enEcart = e => e != null && !string.IsNullOrEmpty(e.node)
                && ecartsLus != null && ecartsLus.TryGetValue(e.node, out bool v) && v;

            int propres = 0, ecarts = 0;
            foreach (LaunderingStageDto e in etapes)
            {
                if (e == null) continue;
                if (e.cleanliness_band == "CLEAN") propres++;
                if (enEcart(e)) ecarts++;
            }

            // ⚠️ Rôle PROPRE (`sous_titre`) : sous `bloc`, ce sous-titre et le titre du panneau (« La filière s’écarte… ») auraient la
            //    MÊME clé — le slug ignore la casse — et le back ne pourrait servir qu'une casse pour les deux.
            sousTitre.text = ecarts > 0
                ? MafiaCleanCity.I18n.Libelle.De("filiere", "sous_titre", "la filière s’écarte de son profil")
                : Lib("LA CHAÎNE, DE LA TÊTE À LA SORTIE");

            MajCompteur(0, etapes.Length);
            // ㊵ B1 (f2 08/10) : le libellé suit l'état que dessine le cadre, selon que le back SERT ou non le compte des étapes
            // propres. MESURÉ (back a0a7672b, `laundering.projection.service.ts`) : `…/pipeline` ne sert que `stages[]` (bande,
            // `terminal`, `has_cash`) — aucun compte. ⇒ la forme des cadres 142/143/145 : « 01 PROPRES », les étapes dont la bande
            // servie est CLEAN, sans dénominateur (plus « 01/4 PROPRE AU BOUT », la forme du seul cadre 146).
            MajCompteur(1, propres);
            MajCompteur(2, ecarts);
            EcartsAffiches = ecarts;

            for (int i = 0; i < etapes.Length; i++)
            {
                Etape(i + 1, etapes[i], enEcart(etapes[i]));
                if (i < etapes.Length - 1) Connecteur(i + 1);
                ordreAffiche.Add(etapes[i]?.node);
            }

            if (ecarts > 0)
                MajPanneau(Lib("un seul voyant"),
                    Lib("La filière s’écarte de son profil"),
                    // Mots de l'atelier (4b, 02374169) : la note de maquette (« le serveur dit… du domaine ») parlait au juge ; le
                    // panneau parle au joueur.
                    Lib("on vous dit oui ou non\u00A0: jamais de combien, ni pourquoi. C’est le seul signal d’alerte de la filière — "
                        + "et il ne se mesure pas."));
            else
                MajPanneau(Lib("CE QUE LA CHAÎNE FAIT DE VOTRE ARGENT"),
                    Lib("Elle le lave par paliers, pas d'un coup"),
                    Lib("chaque étape rend l'argent un peu plus propre que la précédente. Seule la "
                        + "DERNIÈRE crédite le portefeuille — tant qu'il n'y a pas de sortie, il n'y a "
                        + "pas d'argent, seulement une file d'attente."));

            // ㊵ Q2 (f2 08/10) : le geste au pied, comme le cadre 142 — mêmes conditions que la chaîne vide (absent, jamais éteint).
            if (PlanqueTrouvee && GesteBlanchirOffert(ChargeDeLaPlanque, FacadeId, SafehouseIdDeLaPlanque))
                RendreGesteBlanchir();
            // ㊵ « accrocher une étape » (lot filière-étage) : le frère de BLANCHIR, sous lui, dans le même pied — ABSENT quand sa condition (§4.b) n'est pas servie.
            RendreGesteAccrocher(dto);
        }

        /// <summary>Une étape RÉELLE de la chaîne — la rangée `.et6` des cadres 137-138 (A2 du juge groupé du 07/10) : la CUVE à gauche, la
        /// colonne (le rang en gras crème, ce que l'étape tient en gris éteint), la PROPRETÉ à droite dans la couleur de sa bande ; plaque
        /// `#111823` cernée de `#2a3648` (de `#ff9e3d` quand le nœud s'écarte, `.et6.alerte`, avec « écart » en bas à droite, `.dv`).
        /// ⚠️ La maquette écrit le NOM du nœud en tête (« Le comptoir ») : aucun nom de nœud n'est servi (cadre 142 : « zéro libellé
        /// servi ») ⇒ le rang, jamais un nom inventé. Sa seconde ligne (« node · dirty ») est de l'anglais de maquette : on dit ce
        /// que l'étape tient (`has_cash`, un drapeau de présence).</summary>
        private void Etape(int rang, LaunderingStageDto e, bool enEcart = false)
        {
            GameObject go = NouveauUI("Etape" + rang, listeRoot);
            AjouterFond(go, DesignTokens.Current.lieutenantMedallionOuter);   // `.et6` #111823 — par le jeton à 3/255 (garde Palette)
            var le = go.AddComponent<LayoutElement>();
            le.flexibleHeight = 0f;
            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset((int)Px(9f), (int)Px(9f), (int)Px(6f), (int)Px(6f));
            h.spacing = Px(8f);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            // ⛔ Le libellé de propreté vient du PRODUCTEUR UNIQUE (`PureteResolvers`, table 48 : `filiere.proprete.*`), jamais
            // d'un `switch` local.
            string bandeServie = e != null ? e.cleanliness_band : null;
            string bande = PureteResolvers.Libelle(bandeServie);
            string rangTexte = Lib("ÉTAPE") + "   " + rang.ToString("00");
            if (e != null && e.terminal) rangTexte += "   ·   " + Lib("LA SORTIE");

            // Le remplissage de la cuve représente exclusivement la BANDE qualitative (1/4…4/4), jamais un montant ; le montant servi
            // (`occupancy_cents`) s'écrit dans le texte de l'étape.
            Cuve(go.transform, bandeServie);

            GameObject corps = NouveauUI("Corps", go.transform);
            corps.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var v = corps.AddComponent<VerticalLayoutGroup>();
            v.spacing = Px(2f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            TextMeshProUGUI tete = NouveauTexte(corps.transform, "Rang", rangTexte, Px(8.2f),
                DesignTokens.Current.hudCreme, DesignTokens.Current.primaryFont);
            tete.fontStyle = FontStyles.Bold;
            // PRIX EXACTS : `has_cash` dit la présence, `occupancy_cents` le montant (toujours servi, « 0 » compris : on ne l'écrit qu'à côté
            // de l'argent qui attend ; un « 0 » servi se tait, des centimes se disent : « 40 » ⇒ « 0,40 € »).
            string tenu = e != null ? MafiaCleanCity.Shell.Argent.Servi(e.occupancy_cents) : null;
            if (tenu == MafiaCleanCity.Shell.Argent.Servi("0")) tenu = null;
            NouveauTexte(corps.transform, "Texte",
                e != null && e.has_cash ? Lib("de l'argent attend à cette étape") + (tenu == null ? "" : " · " + tenu)
                                        : Lib("rien n'attend à cette étape"),
                Px(5.8f), EncreEteinte, DesignTokens.Current.primaryFont);

            // `.pr` : la propreté, en capitales grasses interlettrées, dans la couleur de sa bande
            TextMeshProUGUI proprete = NouveauTexte(go.transform, "Titre", bande, Px(6.4f),
                EncreDeBande(bandeServie), DesignTokens.Current.primaryFont);
            proprete.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            proprete.characterSpacing = 9f;   // `.09em`
            proprete.alignment = TextAlignmentOptions.MidlineRight;
            proprete.enableWordWrapping = false;

            // Cadre 138 : l'étape dont le nœud s'écarte de son profil porte « écart » — un voyant, jamais une mesure (`.dv`, hors flux).
            if (enEcart)
            {
                TextMeshProUGUI dv = NouveauTexte(go.transform, "Ecart", Lib("écart"), Px(5.2f),
                    DesignTokens.Current.accentWarning, DesignTokens.Current.primaryFont);
                dv.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
                dv.characterSpacing = 10f;
                dv.alignment = TextAlignmentOptions.BottomRight;
                dv.enableWordWrapping = false;
                dv.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                RectTransform rdv = (RectTransform)dv.transform;
                rdv.anchorMin = rdv.anchorMax = rdv.pivot = new Vector2(1f, 0f);
                rdv.sizeDelta = new Vector2(Px(60f), Px(7f));
                rdv.anchoredPosition = new Vector2(-Px(9f), Px(5f));
            }
            PiedDEcran.Cerner(go.transform, enEcart ? DesignTokens.Current.accentWarning : (Color)BordDeChaine, Mathf.Max(1f, PxTrait(1f)));
        }

        /// <summary>`.cuve` : la jauge qualitative d'une étape, VERTICALE (22×26, cerne 1,4 `#2a3648`, fond `#0a0e16`, remplie par le
        /// bas). Les quarts codent uniquement le membre de bande servi ; ils ne prétendent jamais représenter les centimes présents, une
        /// durée ou un pourcentage brut (R2.2). Le remplissage est la couleur de la bande à `opacity:.85` sur le fond de la cuve, composée
        /// en sRGB comme la maquette et posée OPAQUE (pas d'alpha recopié : Unity compose en linéaire).</summary>
        private void Cuve(Transform parent, string bande)
        {
            int niveau;
            Color couleur;
            switch (bande)
            {
                case "DIRTY":        niveau = 1; couleur = new Color32(0xDA, 0x4F, 0x45, 0xFF); break;
                case "PARTIAL":      niveau = 2; couleur = new Color32(0xDA, 0x88, 0x37, 0xFF); break;
                case "MOSTLY_CLEAN": niveau = 3; couleur = new Color32(0xCF, 0xAD, 0x5E, 0xFF); break;
                case "CLEAN":        niveau = 4; couleur = new Color32(0x6B, 0x9A, 0x5D, 0xFF); break;
                default:              niveau = 0; couleur = DesignTokens.Current.onSurfaceMuted; break;
            }

            GameObject cuve = NouveauUI("Cuve", parent);
            AjouterFond(cuve, DesignTokens.Current.hudGaugeFaceOuter);   // #0a0e16
            LayoutElement le = cuve.AddComponent<LayoutElement>();
            le.minWidth = Px(22f); le.preferredWidth = Px(22f); le.flexibleWidth = 0f;
            le.minHeight = Px(26f); le.preferredHeight = Px(26f); le.flexibleHeight = 0f;
            VerticalLayoutGroup v = cuve.AddComponent<VerticalLayoutGroup>();
            int bord = Mathf.Max(1, PxTrait(1.4f));
            v.padding = new RectOffset(bord, bord, bord, bord);
            v.spacing = 0f;
            v.childControlWidth = true; v.childControlHeight = true;
            // ⚠️ PAS de `childForceExpandHeight` : il hisse tout flexible à 1, et une bande inconnue (niveau 0) se remplirait d'un cinquième.
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            GameObject vide = NouveauUI("Reste", cuve.transform);   // le haut, vide : le fond de la cuve
            vide.AddComponent<LayoutElement>().flexibleHeight = 4 - niveau;
            if (niveau == 4) vide.SetActive(false);

            GameObject plein = NouveauUI("Niveau", cuve.transform);
            AjouterFond(plein, couleur);
            plein.AddComponent<LayoutElement>().flexibleHeight = niveau;

            PiedDEcran.Cerner(cuve.transform, BordDeChaine, bord);
        }

        /// <summary>L'encre de la propreté (`.pr`) : la couleur pleine de sa bande — les mêmes quatre que la cuve, sans opacité.</summary>
        private static Color EncreDeBande(string bande)
        {
            switch (bande)
            {
                case "DIRTY":        return DesignTokens.Current.accentDanger;    // #ff5a4d
                case "PARTIAL":      return DesignTokens.Current.accentWarning;   // #ff9e3d
                case "MOSTLY_CLEAN": return DesignTokens.Current.hudMoneyGold;    // #f2c96b
                case "CLEAN":        return DesignTokens.Current.accentCalm;      // #7db36a
                default:              return DesignTokens.Current.onSurfaceMuted;
            }
        }

        /// <summary>`.lien` : le trait qui relie deux cuves — 2 px de large, 11 de haut, à 26 px du bord de la boîte, `#2a3648`. Pur
        /// dessin de chaîne, sans donnée ni action implicite.</summary>
        private void Connecteur(int apresRang)
        {
            GameObject lien = NouveauUI("Connecteur" + apresRang, listeRoot);
            LayoutElement le = lien.AddComponent<LayoutElement>();
            le.minHeight = Px(11f); le.preferredHeight = Px(11f); le.flexibleHeight = 0f;
            GameObject tuyau = NouveauUI("Tuyau", lien.transform);
            AjouterFond(tuyau, BordDeChaine);
            RectTransform rt = (RectTransform)tuyau.transform;
            rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(0f, 1f); rt.pivot = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(Mathf.Max(1, PxTrait(2f)), 0f);
            rt.anchoredPosition = new Vector2(Px(26f), 0f);
        }

        /// <summary>Repli NOMMÉ sur échec réseau — jamais une exception, jamais un écran noir
        /// (patron ㊲ : `Render(null)` a fait planter un autre écran de ce dépôt à la première
        /// ligne qui lisait le payload).</summary>
        private void RendreEtatIndisponible()
        {
            ViderListe();
            sousTitre.text = Lib("LA FILIÈRE N'A PAS RÉPONDU");
            MajCompteurInconnu(0);
            MajCompteurInconnu(1);
            MajCompteurInconnu(2);
            MajPanneau(Lib("CE QU'ON SAIT VRAIMENT"), Lib("Pas de réponse"),
                Lib("on n'a pas eu de réponse. Ce n'est pas « la filière est vide »\u00A0: c'est « on "
                    + "ne sait pas où elle en est »."));
        }

        /// <summary>Le repli « ce joueur n'a aucun nœud » — cadre 142 de la maquette.
        ///
        /// ⛔⛔ CE BLOC PORTAIT UN DIAGNOSTIC QUI EST FAUX DEPUIS LE 2026-08-31, ET IL LE PORTAIT
        /// AVEC UN NUMÉRO DE DETTE. Il déclarait la chaîne rompue au premier maillon, faute d'une
        /// route amont qui donne un identifiant de nœud, et renvoyait à une entrée d'inventaire
        /// pour l'attester. Les trois moitiés de cet énoncé sont tombées à la mesure :
        ///
        ///  (1) LA ROUTE AMONT EXISTE, et elle est appelée dix lignes plus haut dans ce fichier :
        ///      `GetLaunderingNodes(bearer, …)` — signature à jeton SEUL, aucun identifiant requis
        ///      (`LaunderingClient.cs:45`). Le contrôleur en tire `nodes[0].node`. L'obstacle
        ///      décrit n'a jamais existé dans le code qui le décrivait.
        ///  (2) LE COMPTE DE DÉMO EST SERVI. Corps capturé dans le dossier de juge de cet écran —
        ///      `Tools/juge-visuel/screen_c2/corps-reels/GET_operational_laundering.json`, back
        ///      `6ff684db`, 2026-09-04 : **statut 200, QUATRE nœuds**, `PARTIAL` → `MOSTLY_CLEAN`
        ///      → `CLEAN` → `CLEAN` terminal. Ce repli n'est donc PAS l'état nominal de l'écran ;
        ///      c'est le cas d'un joueur sans planque, et il le reste, légitimement.
        ///  (3) LE NUMÉRO DE DETTE CITÉ DÉSIGNE UN AUTRE SUJET — l'entrée existe, elle est
        ///      ouverte, et elle parle du bundle i18n servi par le VPS. *Une dette citée ressemble
        ///      à une dette inscrite, et une dette inscrite SOUS UN AUTRE SUJET ressemble encore
        ///      mieux à une preuve* : le lecteur qui vérifie trouve une entrée réelle et s'arrête.
        ///      Le maillon manquant, lui, a été refermé par le lot planque le 2026-08-31 —
        ///      `safehouses` a un écrivain de production via le welcome grant.
        ///
        /// ★ Ce que ce bloc illustre pour la suite : *une seule mesure prise dans le mauvais monde*
        ///   — ici un compte FRAIS, interrogé le 2026-09-03 — *a produit un DTO faux, un diagnostic
        ///   faux et un écran inachevé*, et chacun des trois se citait pour justifier les deux
        ///   autres. Le correctif du 2026-09-04 a rempli le rendu nominal et n'a pas rouvert ce
        ///   commentaire-ci : *le texte qu'un correctif aurait dû rouvrir et n'a pas rouvert est
        ///   exactement là où le défaut survit.*
        ///
        /// ⚠️ CE QUI RESTE VRAI, et ne doit pas être perdu dans la rectification : on ne fabrique
        /// pas d'identifiant pour « voir quelque chose ». Un joueur sans nœud voit ce repli, qui
        /// nomme le maillon qui lui manque — pas une filière qui n'est pas la sienne.
        /// ⚠️ NON VÉRIFIÉ ICI : la maquette porte un décompte de maillons cassés et un tampon
        /// d'action désactivé, tous deux écrits quand la chaîne l'était. Savoir s'ils sont encore
        /// justes est une question de DESSIN, pas de code — elle est remontée à l'atelier, et cet
        /// écran ne se corrige pas vers une maquette dont la prémisse a bougé.</summary>
        private void RendreAucunNoeud()
        {
            ViderListe();
            // ㊵ (rulings f2 22/12) : planque trouvée ⇒ les textes du cadre 140 ; sans planque ⇒ ceux du cadre 141. Tous servis.
            sousTitre.text = PlanqueTrouvee
                ? MafiaCleanCity.I18n.Libelle.Gabarit("filiere.sous_titre.vous_n_en_avez_pas_encore", "vous n’en avez pas encore")
                : MafiaCleanCity.I18n.Libelle.Gabarit("filiere.sous_titre.aucune_filiere", "aucune filière");
            // O13 — une chaîne qui n'existe pas n'a pas de comptes : trois zéros au-dessus de « Aucune filière montée » ne disaient rien.
            if (bandeDesCompteurs != null) bandeDesCompteurs.SetActive(false);

            // ⛔ ÉTAT VIDE FAUX (passe UX 2026-09-26) : « Obtenir une planque » et « il faut une planque » étaient dits à TOUT joueur
            // sans nœud — or le kit de départ DONNE une planque (welcome grant). Quand elle est servie : ce qui est VRAI (table 63,
            // client 8979d626, à l'octet) — elle est vide, et comment l'argent y entre ; la phrase « il faut une planque » se tait.
            string entree = MafiaCleanCity.I18n.Libelle.Gabarit("filiere.vide.l_argent_y_entre_quand_vous_ramassez_la_caisse_d_un_dealer",
                "L’argent y entre quand vous ramassez la caisse d’un dealer.");
            // ⛔ La tête selon la charge (f1 §K.5) est retirée (ruling f2 22/12) : la phrase du cadre 140 ne dit rien de la charge.
            // ㊵ A2 du juge groupé du 07/10 : la chaîne vide garde SA BOÎTE et y centre une phrase en italique (cadres 140, 141) — ce n'est
            // plus une plaque de 72 px, ni deux « maillons » (le patron du cadre 142, une planche d'état de l'atelier, pas un écran joueur).
            if (PlanqueTrouvee)
            {
                // cadre 140 : la phrase ne dit rien de la charge, elle reste vraie vide comme pleine. Sans de quoi blanchir (pas de geste au pied),
                // on garde en plus comment l'argent entre : la maquette ne dessine pas ce cas.
                string prete = Lib("Votre planque est prête.") + "\n" + Lib("La filière, elle, reste à monter.");
                DireLaChaineVide(ChargeDePlanque.TientDeQuoiBlanchir(ChargeDeLaPlanque) ? prete : prete + "\n" + entree);
            }
            else
                DireLaChaineVide(Lib("Aucune filière montée.") + "\n" + Lib("Une filière se construit étape par étape."));
            // ㊵ A3 : le geste vit au PIED, sous le panneau — le dernier bloc lu (cadres 137, 138, 140).
            if (PlanqueTrouvee && GesteBlanchirOffert(ChargeDeLaPlanque, FacadeId, SafehouseIdDeLaPlanque))
                RendreGesteBlanchir();

            if (PlanqueTrouvee)
                MajPanneau(Lib("par où ça commence"),
                    Lib("Injecter, puis accrocher une étape"),
                    Lib("la planque vous est donnée\u00A0; le reste se construit. Une première injection ouvre la filière, "
                        + "chaque étape suivante s’accroche à la précédente."));
            else
                MajPanneau(Lib("comment ça se monte"),
                    Lib("Une étape s’accroche à la précédente"),
                    Lib("chaque étape se pose à partir d’un nœud existant et d’un bâtiment à vous. "
                        + "La première a besoin d’une injection — donc d’une planque."));
        }

        /// <summary>`.rien` : la chaîne vide, dite dans SA boîte — italique sérif, gris éteint, centrée (cadres 140, 141).</summary>
        private void DireLaChaineVide(string phrase)
        {
            if (rien == null) return;
            rien.text = phrase;
            rien.gameObject.SetActive(!string.IsNullOrEmpty(phrase));
        }

        // ═══ ㊵ le geste BLANCHIR (f2 26/09 ; mots table 77 @6ed61816) — le même appel que ① (CityProjectionsClient.InjectLaundering) ═══

        public int BlanchimentsTentes { get; private set; }
        public MafiaCleanCity.CityMap.DistrictLaunderOutcome DernierBlanchiment { get; private set; }
        private TextMeshProUGUI resultatBlanchir;
        private string ligneBlanchir;   // « où est l'argent », posée après la relecture : le pied reconstruit (ou sans bouton) ne la perd pas
        // Le devis est gardé avec SON couple : il ne s'affiche que si ce couple est celui que le POST enverra.
        private (string facade, string planque, string cents) devisDeBlanchiment;
        private TextMeshProUGUI libelleDuGesteBlanchir;   // null tant que le bouton n'est pas rendu (`ViderListe`)

        private string TexteDuGesteBlanchir() => MafiaCleanCity.CityMap.CityProjectionsClient.LibelleBlanchir(Lib("Blanchir").ToUpperInvariant(),
            devisDeBlanchiment.facade == FacadeId && devisDeBlanchiment.planque == SafehouseIdDeLaPlanque ? devisDeBlanchiment.cents : null);

        /// <summary>La phrase d'après un BLANCHIR réussi (lot « geste visible », §2 B2), dans l'ordre du tableau : relecture ratée (`rendu` est le même objet qu'`avant`),
        /// nœud reçu absent de `rendu.stages` (le joueur a plusieurs filières) ou pas de queue ⇒ l'argent est dans la filière ; la queue libère ⇒ il arrivera au bout ;
        /// sinon ⇒ il n'en sortira qu'une fois la filière complète. Aucun nombre d'étapes : le seuil est un réglage du back. Pure.</summary>
        public static string PhraseApresBlanchir(LaunderingPipelineDto avant, LaunderingPipelineDto rendu, string nodeId)
        {
            LaunderingStageDto queue = QueueDe(rendu);
            if (queue == null || ReferenceEquals(rendu, avant) || string.IsNullOrEmpty(nodeId) || !rendu.stages.Any(s => s != null && s.node == nodeId))
                return MafiaCleanCity.I18n.Libelle.Gabarit("blanchiment.etat.dans_la_filiere",
                    "L\u2019argent est dans la fili\u00E8re, pas sur votre compte.");
            if (queue.clean_enough_to_release)
                return MafiaCleanCity.I18n.Libelle.Gabarit("blanchiment.etat.dans_la_filiere_complete",
                    "L\u2019argent est dans la fili\u00E8re. Il arrivera sur votre compte au bout.");
            return MafiaCleanCity.I18n.Libelle.Gabarit("blanchiment.etat.dans_la_filiere_incomplete",
                "L\u2019argent est dans la fili\u00E8re. Il n\u2019en sortira que lorsqu\u2019elle sera compl\u00E8te.");
        }

        private void RendreGesteBlanchir()
        {
            pied.gameObject.SetActive(true);
            GameObject bouton = NouveauUI("BoutonBlanchir", pied);
            AjouterFond(bouton, DesignTokens.Current.surfaceRaised).raycastTarget = true;
            Button b = Retour.NouveauBouton(bouton);
            b.targetGraphic = bouton.GetComponent<Image>();
            b.onClick.AddListener(() => StartCoroutine(Blanchir()));
            var h = bouton.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset((int)Px(10f), (int)Px(10f), (int)Px(8f), (int)Px(8f));
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true; h.childControlHeight = true;
            var le = bouton.AddComponent<LayoutElement>();
            le.minHeight = Px(26.5f); le.flexibleHeight = 0f;   // `.cta6` : 1 + 8 + 8,5 + 8 + 1
            var libelleBlanchir = NouveauTexte(bouton.transform, "Libelle", TexteDuGesteBlanchir(), Px(8.5f),
                DesignTokens.Current.onSurfacePrimary, DesignTokens.Current.primaryFont);
            libelleDuGesteBlanchir = libelleBlanchir;
            // cause 3 (CLIENT-3 ㊵ F3, 07/10) : le geste du pied est la forme `.cta6` de la maquette — fond sombre, cerne de laiton, libellé or vif, capitales grasses interlettrées
            // (la maquette l'appelle INJECTER ; les mots ratifiés de la table 77 disent BLANCHIR : on garde le mot ratifié). Sa PLACE : le pied, sous le panneau (A3 du juge groupé du 07/10).
            libelleBlanchir.fontStyle = FontStyles.Bold;
            libelleBlanchir.characterSpacing = 11f;
            // ㊵ F9 (juge d'ensemble r3, 08/10) : `.cta6{display:block;text-align:center}` — le libellé se CENTRE. Le groupe horizontal étire l'enfant sur toute la largeur (`childForceExpandWidth`) : sans alignement du TEXTE, il
            // restait calé à gauche (encre x=84..288, centre 186 px pour un cadre centré sur 540 — mesuré, `m12c`) ; la maquette (« INJECTER ») : centre 538.
            libelleBlanchir.alignment = TextAlignmentOptions.Center;
            PiedDEcran.StylerLeBouton(bouton, libelleBlanchir);
            // sous BLANCHIR (table 77, ligne 5) : ce que le geste fait — `.note6`, centrée, gris
            TextMeshProUGUI note = NouveauTexte(pied, "SousBlanchir", MafiaCleanCity.I18n.Libelle.Gabarit("filiere.etat.l_argent_passe_de_la_planque_a_la_filiere",
                "l\u2019argent passe de la planque \u00E0 la fili\u00E8re"), Px(6.4f),
                DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
            note.alignment = TextAlignmentOptions.Center;
            CreerLeResultatBlanchir();
        }

        private void CreerLeResultatBlanchir()
        {
            resultatBlanchir = NouveauTexte(pied, "ResultatBlanchir", "", Px(8f),
                DesignTokens.Current.hudCreme, DesignTokens.Current.primaryFont);
            resultatBlanchir.alignment = TextAlignmentOptions.Center;
            resultatBlanchir.gameObject.SetActive(false);   // vide, elle ajouterait 5 px CSS d'écart sous le dernier bloc (cadre 140)
        }

        /// <summary>Pose la ligne d'après BLANCHIR, une fois la relecture rendue. Sans bouton BLANCHIR (planque vidée, relecture ratée) le nœud naît ici, en TÊTE
        /// du pied : la phrase se lit au-dessus d'« Accrocher une étape », jamais sous lui.</summary>
        private void PoserLeResultatBlanchir()
        {
            if (pied == null || string.IsNullOrEmpty(ligneBlanchir)) return;
            pied.gameObject.SetActive(true);
            if (resultatBlanchir == null)
            {
                CreerLeResultatBlanchir();
                resultatBlanchir.transform.SetAsFirstSibling();
            }
            resultatBlanchir.text = ligneBlanchir;
            resultatBlanchir.gameObject.SetActive(true);
        }

        /// <summary>BLANCHIR depuis ㊵ : `inject` de la planque retenue vers la façade, SANS montant (TD-765 : le back décide ce qui part de la planque).
        /// Réussi ⇒ un nœud existe : la filière se RELIT (Charger), montre ses étapes et dit où est l'argent (`PhraseApresBlanchir`). Échoué ⇒ la phrase
        /// du refus (servie spécifique par RefusServi, sinon celle du client) sous le geste.
        /// TD-1297 : `envoiEnCours`, PARTAGÉ avec `Accrocher` (les deux relisent l'écran par `Charger()`, qui efface leurs lignes et ferme la feuille),
        /// posé AVANT le `yield` et relâché en `finally`.</summary>
        public IEnumerator Blanchir()
        {
            if (envoiEnCours || !GesteBlanchirOffert(ChargeDeLaPlanque, FacadeId, SafehouseIdDeLaPlanque) || string.IsNullOrEmpty(token)) yield break;
            envoiEnCours = true;
            try
            {
                BlanchimentsTentes++;
                devisDeBlanchiment = default;   // le montant tombe au départ du geste
                if (libelleDuGesteBlanchir != null) libelleDuGesteBlanchir.text = TexteDuGesteBlanchir();
                MafiaCleanCity.CityMap.DistrictLaunderOutcome o = null;
                yield return new MafiaCleanCity.CityMap.CityProjectionsClient { BaseUrl = baseUrl }.InjectLaundering(FacadeId, SafehouseIdDeLaPlanque,
                    token, x => o = x);
                if (this == null) yield break;
                DernierBlanchiment = o;
                if (o != null && o.Ok)
                {
                    LaunderingPipelineDto avant = rendu;
                    yield return Charger();
                    if (this == null) yield break;
                    ligneBlanchir = MafiaCleanCity.CityMap.CityProjectionsClient.PhraseApresLeMontantParti(o.InjectedCents, PhraseApresBlanchir(avant, rendu, o.NodeId));
                    PoserLeResultatBlanchir();
                    yield break;
                }
                if (resultatBlanchir != null) resultatBlanchir.text = o?.Message ?? "";
                if (resultatBlanchir != null) resultatBlanchir.gameObject.SetActive(resultatBlanchir.text.Length > 0);
                // Refus : la façade se rechoisit (une panne survenue depuis le chargement) et son devis se relit, encore sous `envoiEnCours`
                // (aucun second geste ne croise la réponse), sans `Charger()`.
                TextMeshProUGUI retenu = libelleDuGesteBlanchir;
                string planque = SafehouseIdDeLaPlanque;
                yield return LireLeDevisDeBlanchiment();
                if (this == null) yield break;
                if (retenu != null && retenu == libelleDuGesteBlanchir && planque == SafehouseIdDeLaPlanque)
                    retenu.text = TexteDuGesteBlanchir();
            }
            finally { envoiEnCours = false; }
        }

        // ═══ ㊵ le geste ACCROCHER UNE ÉTAPE (lot « filière-étage », spec §4 b-f, C3) — le frère de BLANCHIR, sous lui, dans le même pied ═══════════════
        // IRRÉVERSIBLE (aucune route ne retire une étape) ⇒ trois temps : le bouton du pied, la FEUILLE (une rangée par bâtiment candidat, l'effet et le prix en tête),
        // la CONFIRMATION « Accrocher ici » sur la rangée choisie. Refus : `BuildingCardController.LigneDAction` — JAMAIS `ActionOutcome.Message` (prose de développeur) —
        // puis `Charger()` : les cinq refus atteignables disent tous « l'écran est périmé ». Succès : `Charger()`, et le rang vient de la queue RELUE (`stage_index`).

        public const string NomFeuilleVoile = "FeuilleVoile";
        public const string NomFeuillePanneau = "FeuillePanneau";
        /// <summary>Combien de rangées la feuille montre avant de défiler (R2.3 : un réglage nommé, pas un nombre au site de pose).</summary>
        private const int FeuilleRangeesVisibles = 5;
        /// <summary>Les hauteurs (CSS px) d'une rangée de la feuille et du bouton de confirmation — de quoi dimensionner la fenêtre ; le contenu qui déborde défile.</summary>
        private const float FeuilleRangeeCss = 26f, FeuilleConfirmationCss = 24f;


        /// <summary>La queue de la chaîne : l'étape `terminal` (la dernière, si le corps en sert plusieurs). Null si aucune. Pure.</summary>
        public static LaunderingStageDto QueueDe(LaunderingPipelineDto dto)
        {
            if (dto == null || dto.stages == null) return null;
            LaunderingStageDto queue = null;
            foreach (LaunderingStageDto s in dto.stages) if (s != null && s.terminal) queue = s;
            return queue;
        }

        /// <summary>Un candidat est un id non vide. Pure.</summary>
        private static bool EstUnCandidat(string id) => !string.IsNullOrEmpty(id);

        /// <summary>§4.b — le geste est offert si la chaîne existe (une queue), que la queue NE libère PAS encore (`clean_enough_to_release == false`, clé SERVIE : jamais un seuil
        /// écrit en dur ici, donc il suit les tunables du back) ET qu'au moins un bâtiment peut porter l'étape suivante. Sinon il est ABSENT, jamais éteint (la règle de ce pied).
        /// ⚠️ C'est CETTE ligne qui rend le refus `CHAIN_AT_MAX_LENGTH` inatteignable depuis le geste (spec §4.e) : si l'arbitrage user l'ouvre aux rangs 3-4, TD-1299 devient due
        /// — à relire ICI, au même endroit que le changement. Pure.</summary>
        public static bool GesteAccrocherOffert(LaunderingPipelineDto dto)
        {
            LaunderingStageDto queue = QueueDe(dto);
            return queue != null && !string.IsNullOrEmpty(queue.node) && !queue.clean_enough_to_release
                && dto.next_stage_candidates != null && dto.next_stage_candidates.Any(EstUnCandidat);
        }

        /// <summary>La phrase qui prend la place du geste quand il est absent (§5 n° 9 ou n° 7), null sinon. `next_stage_candidates` ABSENT (null : écran fabriqué, corps non lu) ne dit rien —
        /// seul un `[]` SERVI dit « aucun bâtiment ». Pure.</summary>
        public static string PhraseDEtatDeLAjout(LaunderingPipelineDto dto)
        {
            LaunderingStageDto queue = QueueDe(dto);
            if (queue == null) return null;
            if (queue.clean_enough_to_release)
                return MafiaCleanCity.I18n.Libelle.Gabarit("filiere.etat.la_filiere_est_complete_l_argent_sort_au_bout",
                    "La fili\u00E8re est compl\u00E8te\u00A0: l\u2019argent sort au bout.");
            if (dto.next_stage_candidates != null && !dto.next_stage_candidates.Any(EstUnCandidat))
                return MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.aucun_batiment_a_vous_ne_peut_porter_d_etape",
                    "Aucun b\u00E2timent \u00E0 vous ne peut porter d\u2019\u00E9tape.");
            return null;
        }

        /// <summary>La rangée d'un candidat : `enseigne · district_name` (les deux SERVIS par `me/buildings`). `district_name` peut être vide « sur un monde ancien » ⇒ l'enseigne SEULE, sans séparateur orphelin ;
        /// pas d'enseigne ⇒ le rang de la rangée (jamais un nom inventé), suivi du district s'il est servi ; ni l'un ni l'autre ⇒ le rang seul. Pure.</summary>
        public static string LibelleDeRangee(BatimentPossedeDto b, int rang)
        {
            string enseigne = b?.name_i18n?.@params?.enseigne;
            string district = b?.district_name;
            string nom = string.IsNullOrWhiteSpace(enseigne) ? rang.ToString("00") : enseigne;
            return string.IsNullOrWhiteSpace(district) ? nom : nom + " \u00B7 " + district;
        }

        /// <summary>« mes bâtiments » tels que `TrouverLaPlanque` les a lus (`GET /v1/me/buildings`) — c'est tout ce qu'il faut pour NOMMER les candidats ; null tant que non lus.</summary>
        public BatimentPossedeDto[] PossedesLus { get; private set; }
        /// <summary>Réservé aux tests (patron `PoserLaPlanquePourTest`) : les bâtiments que `TrouverLaPlanque` aurait lus.</summary>
        public void PoserLesPossedesPourTest(BatimentPossedeDto[] possedes) => PossedesLus = possedes;

        private LaunderingPipelineDto rendu;                       // le corps que l'écran RENDAIT au dernier `AppliquerEtat` (queue, candidats)
        private bool envoiEnCours;                                 // §4.f — posé AVANT le POST, relâché dans TOUS les chemins de sortie
        private string ligneAccrocher;                             // la ligne de résultat du geste (n° 8 ou n° 12), survit au redessin du pied
        private TextMeshProUGUI resultatAccrocher;
        private GameObject feuilleVoile, feuillePanneau;
        private string choixAccrocher;
        private readonly Dictionary<string, GameObject> confirmations = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, Image> fondsDeRangee = new Dictionary<string, Image>();
        private readonly List<Button> boutonsDeFeuille = new List<Button>();

        /// <summary>Un POST d'ajout ou de blanchiment est en vol (ou la relecture qui le suit) : toute ouverture, toute confirmation et tout BLANCHIR sont refusés.</summary>
        public bool EnvoiEnCours => envoiEnCours;
        /// <summary>Combien de POST d'ajout ont réellement PARTI — crochet de test (l'anti-double-envoi se mesure ici, pas sur un drapeau).</summary>
        public int AjoutsEnvoyes { get; private set; }
        /// <summary>La ligne de résultat posée sous le geste (n° 8 sur succès, n° 12 + « . » sur refus) ; null = aucune.</summary>
        public string LigneDeLAjout => ligneAccrocher;
        public bool FeuilleOuverte => feuillePanneau != null;
        public string ChoixDeLaFeuille => choixAccrocher;

        /// <summary>Le seul point de naissance d'un bouton du geste (pied, rangées, confirmation, annulation) : UN site `Retour.NouveauBouton` (inventaire GS1).</summary>
        private static Button NouveauBoutonDeFiliere(GameObject hote, Image surface)
        {
            surface.raycastTarget = true;
            Button b = Retour.NouveauBouton(hote, surface);
            b.targetGraphic = surface;
            return b;
        }

        /// <summary>Le pied, à la suite de BLANCHIR : bouton + sous-note quand le geste est offert, sinon la phrase d'état qui le remplace ; puis la ligne de résultat. Rien du tout si rien n'est à dire.</summary>
        private void RendreGesteAccrocher(LaunderingPipelineDto dto)
        {
            if (pied == null) return;
            bool offert = GesteAccrocherOffert(dto);
            string etat = offert ? null : PhraseDEtatDeLAjout(dto);
            if (!offert && etat == null && string.IsNullOrEmpty(ligneAccrocher)) return;
            pied.gameObject.SetActive(true);
            if (offert)
            {
                GameObject bouton = NouveauUI("BoutonAccrocher", pied);
                Image fond = AjouterImage(bouton);
                fond.color = DesignTokens.Current.surfaceRaised;
                Button b = NouveauBoutonDeFiliere(bouton, fond);
                b.onClick.AddListener(OuvrirLaFeuille);
                var h = bouton.AddComponent<HorizontalLayoutGroup>();
                h.padding = new RectOffset((int)Px(10f), (int)Px(10f), (int)Px(8f), (int)Px(8f));
                h.childAlignment = TextAnchor.MiddleCenter;
                h.childControlWidth = true; h.childControlHeight = true;
                var le = bouton.AddComponent<LayoutElement>();
                le.minHeight = Px(26.5f); le.flexibleHeight = 0f;
                TextMeshProUGUI libelle = NouveauTexte(bouton.transform, "Libelle",
                    MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.accrocher_une_etape", "Accrocher une \u00E9tape").ToUpperInvariant(), Px(8.5f),
                    DesignTokens.Current.onSurfacePrimary, DesignTokens.Current.primaryFont);
                libelle.fontStyle = FontStyles.Bold;
                libelle.characterSpacing = 11f;
                libelle.alignment = TextAlignmentOptions.Center;
                PiedDEcran.StylerLeBouton(bouton, libelle);
                TextMeshProUGUI note = NouveauTexte(pied, "SousAccrocher",
                    MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.au_bout_de_la_chaine_sur_un_batiment_a_vous",
                        "au bout de la cha\u00EEne, sur un b\u00E2timent \u00E0 vous"), Px(6.4f),
                    DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
                note.alignment = TextAlignmentOptions.Center;
            }
            else if (etat != null)
            {
                TextMeshProUGUI phrase = NouveauTexte(pied, "EtatAccrocher", etat, Px(6.4f),
                    DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
                phrase.alignment = TextAlignmentOptions.Center;
            }
            CreerLeResultat();
        }

        /// <summary>La ligne de résultat du geste, au pied : un nœud vide à la suite du geste (comme `ResultatBlanchir`), que la ligne vient remplir.</summary>
        private void CreerLeResultat()
        {
            pied.gameObject.SetActive(true);
            resultatAccrocher = NouveauTexte(pied, "ResultatAccrocher", ligneAccrocher ?? "", Px(8f),
                DesignTokens.Current.hudCreme, DesignTokens.Current.primaryFont);
            resultatAccrocher.alignment = TextAlignmentOptions.Center;
            resultatAccrocher.gameObject.SetActive(resultatAccrocher.text.Length > 0);
        }

        /// <summary>Pose la ligne après une relecture : le pied est reconstruit à chaque `Charger()`, la ligne vit dans `ligneAccrocher`. Rien à dire ⇒ on ne réveille pas un pied vide.</summary>
        private void PoserLeResultat()
        {
            if (pied == null) return;
            if (resultatAccrocher == null)
            {
                if (string.IsNullOrEmpty(ligneAccrocher)) return;
                CreerLeResultat();
            }
            resultatAccrocher.text = ligneAccrocher ?? "";
            resultatAccrocher.gameObject.SetActive(resultatAccrocher.text.Length > 0);
        }

        /// <summary>Temps 2 — la FEUILLE. Ne s'ouvre que si le geste est offert pour le corps RENDU, et jamais pendant un envoi.</summary>
        public void OuvrirLaFeuille()
        {
            if (envoiEnCours || racinePleinEcran == null || !GesteAccrocherOffert(rendu)) return;
            choixAccrocher = null;
            ConstruireLaFeuille();
        }

        /// <summary>Annule : rien n'est envoyé, rien ne change.</summary>
        public void FermerLaFeuille()
        {
            DetruireUnObjet(ref feuilleVoile);
            DetruireUnObjet(ref feuillePanneau);
            confirmations.Clear(); fondsDeRangee.Clear(); boutonsDeFeuille.Clear();
            choixAccrocher = null;
        }

        private static void DetruireUnObjet(ref GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            go.transform.SetParent(null, false);   // plus un enfant de la racine tout de suite (la destruction n'a lieu qu'en fin d'image)
            UnityEngine.Object.Destroy(go);
            go = null;
        }

        /// <summary>Temps 3 — choisir une rangée la marque et fait apparaître SA confirmation « Accrocher ici » ; aucune requête ne part.</summary>
        public void ChoisirLaRangee(string buildingId)
        {
            if (envoiEnCours || !confirmations.ContainsKey(buildingId)) return;
            choixAccrocher = buildingId;
            foreach (KeyValuePair<string, GameObject> c in confirmations) c.Value.SetActive(c.Key == buildingId);
            foreach (KeyValuePair<string, Image> f in fondsDeRangee)
            {
                bool choisie = f.Key == buildingId;
                f.Value.color = choisie ? DesignTokens.Current.surfaceRaised : DesignTokens.Current.surfaceCard;
                // Passe UI/UX v3, O5 (B-Ha) : 1,33:1 entre les deux fonds. Le choix se lit aussi à une BARRE et à un cerne d'or.
                PiedDEcran.Cerner(f.Value.transform, choisie ? DesignTokens.Current.hudMoneyGold : BordDeChaine, Mathf.Max(1f, PxTrait(1f)));
                Transform marque = f.Value.transform.Find(NomMarqueDeChoix);
                if (marque != null) marque.gameObject.SetActive(choisie);
            }
            AmenerEnVue((RectTransform)confirmations[buildingId].transform.parent);
        }

        public const string NomMarqueDeChoix = "MarqueDeChoix";

        /// <summary>O6 (B-Hb) : la confirmation s'ouvre SOUS la rangée ; sur une rangée basse elle tombait sous le masque. La liste remonte de ce qui manque.</summary>
        private static void AmenerEnVue(RectTransform rangee)
        {
            var contenu = (RectTransform)rangee.parent;
            var fenetre = (RectTransform)contenu.parent;
            LayoutRebuilder.ForceRebuildLayoutImmediate(contenu);
            var coins = new Vector3[4];
            rangee.GetWorldCorners(coins);
            float manque = fenetre.rect.yMin - fenetre.InverseTransformPoint(coins[0]).y;
            if (manque > 0f) contenu.anchoredPosition += new Vector2(0f, manque);
        }

        /// <summary>O6 (B-Hc) : la feuille est modale — son voile et elle passent AU-DESSUS du chrome du shell, dock compris.</summary>
        private void PoserAuDessusDuChrome(GameObject go, int rang)
        {
            Canvas racine = racinePleinEcran.GetComponentInParent<Canvas>();
            Canvas c = go.AddComponent<Canvas>();
            c.overrideSorting = true;
            c.sortingOrder = (racine != null ? racine.rootCanvas.sortingOrder : 0) + rang;
            if (racine != null) c.additionalShaderChannels = racine.rootCanvas.additionalShaderChannels;
            go.AddComponent<GraphicRaycaster>();
        }

        private void ConstruireLaFeuille()
        {
            FermerLaFeuille();
            string[] candidats = rendu.next_stage_candidates.Where(EstUnCandidat).ToArray();

            // le VOILE : la teinte est le jeton `hudGaugeFaceOuter`, l'alpha est l'opacité CSS CONVERTIE pour le mélange LINÉAIRE d'Unity (comme le voile de ㉚) ; il BARRE le clic.
            feuilleVoile = NouveauUI(NomFeuilleVoile, racinePleinEcran);
            feuilleVoile.AddComponent<LayoutElement>().ignoreLayout = true;
            Etirer((RectTransform)feuilleVoile.transform);
            Image fondVoile = AjouterImage(feuilleVoile);
            Color teinteVoile = DesignTokens.Current.hudGaugeFaceOuter;
            teinteVoile.a = DashboardController.AlphaLineaireDuVoile(ChaineDApproGestes.AlphaCssDuVoile);
            fondVoile.color = teinteVoile;
            fondVoile.raycastTarget = true;

            // le PANNEAU, en bas, AU-DESSUS du chrome du shell (sinon « Annuler » passe derrière la barre d'onglets et le joueur est enfermé dans la feuille).
            feuillePanneau = NouveauUI(NomFeuillePanneau, racinePleinEcran);
            feuillePanneau.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform rt = (RectTransform)feuillePanneau.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = new Vector2(1f, 0f); rt.pivot = new Vector2(0.5f, 0f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            rt.anchoredPosition = new Vector2(0f, MafiaCleanCity.Shell.ShellChrome.BottomInsetPx);
            Image fond = AjouterImage(feuillePanneau);
            fond.color = DesignTokens.Current.surfaceCard;
            fond.raycastTarget = true;
            PiedDEcran.Cerner(feuillePanneau.transform, BordDeChaine, Mathf.Max(1f, PxTrait(1f)));
            VerticalLayoutGroup v = feuillePanneau.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset((int)Px(13f), (int)Px(13f), (int)Px(11f), (int)Px(13f));
            v.spacing = Px(5f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            feuillePanneau.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TextMeshProUGUI titre = NouveauTexte(feuillePanneau.transform, "Titre",
                MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.ou_accrocher_cette_etape", "O\u00D9 ACCROCHER CETTE \u00C9TAPE"), Px(12f),
                DesignTokens.Current.hudMoneyGold, DesignTokens.Current.hudSerifFont);
            titre.fontStyle = FontStyles.Bold;
            // le PRIX, puis l'EFFET — avant de confirmer. Le prix ne dit AUCUN chiffre (R2.2) ; l'effet ne parle que de l'acquis (aucune promesse que le back n'ait pas déjà servie).
            TextMeshProUGUI prix = NouveauTexte(feuillePanneau.transform, "Prix",
                MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.rien_a_payer_chaque_etape_prend_sa_part_sur_l_argent_qui_la_traverse",
                    "Rien \u00E0 payer\u00A0: chaque \u00E9tape prend sa part sur l\u2019argent qui la traverse."), Px(7f),
                DesignTokens.Current.hudCreme, DesignTokens.Current.primaryFont);
            prix.enableWordWrapping = true;
            TextMeshProUGUI effet = NouveauTexte(feuillePanneau.transform, "Effet",
                MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.l_argent_ne_sort_pas_encore_une_etape_de_plus_la_rapproche_de_sa_sortie",
                    "L\u2019argent ne sort pas encore de cette cha\u00EEne. Une \u00E9tape de plus la rapproche de sa sortie."), Px(7f),
                DesignTokens.Current.hudCremeSecondary, DesignTokens.Current.primaryFont);
            effet.enableWordWrapping = true;

            // la LISTE : une fenêtre de `FeuilleRangeesVisibles` rangées, qui défile (`ListeDefilante`) au-delà — jamais une liste tronquée en silence.
            GameObject cadre = NouveauUI("Liste", feuillePanneau.transform);
            var lcadre = cadre.AddComponent<LayoutElement>();
            lcadre.flexibleHeight = 0f; lcadre.flexibleWidth = 1f;
            int visibles = Mathf.Min(candidats.Length, FeuilleRangeesVisibles);
            // O6 (B-Hb) : les espacements (3 entre rangées, 2 sous la rangée choisie) manquaient à la hauteur — la confirmation était rognée d'autant.
            lcadre.minHeight = lcadre.preferredHeight = Px(FeuilleRangeeCss) * visibles + Px(3f) * Mathf.Max(0, visibles - 1) + Px(2f) + Px(FeuilleConfirmationCss);
            cadre.AddComponent<RectMask2D>();
            GameObject contenu = NouveauUI("Contenu", cadre.transform);
            var rtc = (RectTransform)contenu.transform;
            rtc.anchorMin = new Vector2(0f, 1f); rtc.anchorMax = new Vector2(1f, 1f); rtc.pivot = new Vector2(0.5f, 1f);
            rtc.offsetMin = Vector2.zero; rtc.offsetMax = Vector2.zero;
            var vco = contenu.AddComponent<VerticalLayoutGroup>();
            vco.spacing = Px(3f);
            vco.childControlWidth = true; vco.childControlHeight = true;
            vco.childForceExpandWidth = true; vco.childForceExpandHeight = false;
            contenu.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ListeDefilante.Equiper((RectTransform)cadre.transform, rtc, DesignTokens.Current.surfaceCard);

            for (int i = 0; i < candidats.Length; i++) ConstruireUneRangee(contenu.transform, candidats[i], i + 1);

            GameObject annuler = NouveauUI("Annuler", feuillePanneau.transform);
            Image fondAnnuler = AjouterImage(annuler);
            fondAnnuler.color = Color.clear;   // transparent, mais une CIBLE de clic
            Button ba = NouveauBoutonDeFiliere(annuler, fondAnnuler);
            ba.onClick.AddListener(FermerLaFeuille);
            boutonsDeFeuille.Add(ba);
            var ha = annuler.AddComponent<HorizontalLayoutGroup>();
            ha.padding = new RectOffset((int)Px(6f), (int)Px(6f), (int)Px(6f), (int)Px(6f));
            ha.childAlignment = TextAnchor.MiddleCenter;
            ha.childControlWidth = true; ha.childControlHeight = true;
            TextMeshProUGUI ta = NouveauTexte(annuler.transform, "Libelle",
                MafiaCleanCity.I18n.Libelle.Gabarit("game.ui_common.cancel_button", "Annuler"), Px(8f),
                EncreEteinte, DesignTokens.Current.primaryFont);
            ta.fontStyle = FontStyles.Bold;
            ta.alignment = TextAlignmentOptions.Center;

            // EN DERNIERS enfants de la racine : au-dessus du pied et de tout (la racine est une pile, la feuille la survole — `ignoreLayout`)
            feuilleVoile.transform.SetAsLastSibling();
            feuillePanneau.transform.SetAsLastSibling();
            PoserAuDessusDuChrome(feuilleVoile, 10);
            PoserAuDessusDuChrome(feuillePanneau, 11);
        }

        /// <summary>Une rangée : le bouton de choix (« enseigne · district ») et, dessous, SA confirmation « Accrocher ici » — cachée tant que la rangée n'est pas choisie.</summary>
        private void ConstruireUneRangee(Transform parent, string buildingId, int rang)
        {
            BatimentPossedeDto b = PossedesLus?.FirstOrDefault(x => x != null && x.building == buildingId);
            GameObject rangee = NouveauUI("Rangee_" + rang, parent);
            var v = rangee.AddComponent<VerticalLayoutGroup>();
            v.spacing = Px(2f);
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            rangee.AddComponent<LayoutElement>().flexibleHeight = 0f;

            GameObject choix = NouveauUI("Choix", rangee.transform);
            Image fond = AjouterImage(choix);
            fond.color = DesignTokens.Current.surfaceCard;
            Button bc = NouveauBoutonDeFiliere(choix, fond);
            bc.onClick.AddListener(() => ChoisirLaRangee(buildingId));
            boutonsDeFeuille.Add(bc);
            fondsDeRangee[buildingId] = fond;
            var h = choix.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset((int)Px(9f), (int)Px(9f), (int)Px(6f), (int)Px(6f));
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true; h.childControlHeight = true;
            choix.AddComponent<LayoutElement>().minHeight = Px(FeuilleRangeeCss);
            TextMeshProUGUI nom = NouveauTexte(choix.transform, "Libelle", LibelleDeRangee(b, rang), Px(8f),
                DesignTokens.Current.hudCreme, DesignTokens.Current.primaryFont);
            nom.enableWordWrapping = true;
            PiedDEcran.Cerner(choix.transform, BordDeChaine, Mathf.Max(1f, PxTrait(1f)));
            GameObject marque = NouveauUI(NomMarqueDeChoix, choix.transform);
            marque.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform mrt = (RectTransform)marque.transform;
            mrt.anchorMin = Vector2.zero; mrt.anchorMax = new Vector2(0f, 1f);
            mrt.offsetMin = Vector2.zero; mrt.offsetMax = new Vector2(Px(3f), 0f);
            Image barre = AjouterImage(marque);
            barre.color = DesignTokens.Current.hudMoneyGold;
            barre.raycastTarget = false;
            marque.SetActive(false);

            GameObject confirmer = NouveauUI("Confirmer", rangee.transform);
            Image fondConfirmer = AjouterImage(confirmer);
            Button bf = NouveauBoutonDeFiliere(confirmer, fondConfirmer);
            bf.onClick.AddListener(() => Confirmer(buildingId));
            boutonsDeFeuille.Add(bf);
            var hf = confirmer.AddComponent<HorizontalLayoutGroup>();
            hf.padding = new RectOffset((int)Px(8f), (int)Px(8f), (int)Px(7f), (int)Px(7f));
            hf.childAlignment = TextAnchor.MiddleCenter;
            hf.childControlWidth = true; hf.childControlHeight = true;
            confirmer.AddComponent<LayoutElement>().minHeight = Px(FeuilleConfirmationCss);
            TextMeshProUGUI lc = NouveauTexte(confirmer.transform, "Libelle",
                MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.accrocher_ici", "Accrocher ici"), Px(8.5f),
                DesignTokens.Current.onSurfacePrimary, DesignTokens.Current.primaryFont);
            lc.fontStyle = FontStyles.Bold;
            lc.characterSpacing = 11f;
            lc.alignment = TextAlignmentOptions.Center;
            PiedDEcran.StylerLeBouton(confirmer, lc);
            confirmer.SetActive(false);
            confirmations[buildingId] = confirmer;
        }

        /// <summary>La confirmation d'une rangée : le POST. Un seul envoi à la fois (`envoiEnCours`).</summary>
        private void Confirmer(string buildingId)
        {
            LaunderingStageDto queue = QueueDe(rendu);
            if (envoiEnCours || queue == null || string.IsNullOrEmpty(queue.node)) return;
            StartCoroutine(Accrocher(queue.node, buildingId));
        }

        /// <summary>Le geste, de bout en bout : POST, la feuille se ferme, la ligne de résultat (`LigneDAction` sur refus — jamais `Message`), puis `Charger()` — sur succès COMME sur refus.
        /// §4.f : `envoiEnCours` est posé AVANT le `yield`, les boutons de la feuille sont éteints tant qu'il l'est, et il est relâché dans TOUS les chemins de sortie (succès, refus,
        /// réponse nulle, `this == null`) — `finally`. Le `Blanchir` voisin partage ce verrou. Crochet de test : awaitable.</summary>
        public IEnumerator Accrocher(string fromNodeId, string buildingId)
        {
            if (envoiEnCours || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(fromNodeId) || string.IsNullOrEmpty(buildingId)) yield break;
            envoiEnCours = true;
            try
            {
                foreach (Button b in boutonsDeFeuille) if (b != null) b.interactable = false;
                // `Retour.NouveauBouton` pose Transition.None : `interactable` seul n'éteint RIEN à l'écran (leçon du lot ㊱) — la confirmation est aussi PEINTE éteinte
                foreach (GameObject c in confirmations.Values)
                    if (c != null) PiedDEcran.StylerLeBouton(c, c.GetComponentInChildren<TextMeshProUGUI>(), PiedDEcran.Forme.Cta6, PiedDEcran.Etat.Eteint);
                AjoutsEnvoyes++;
                ActionOutcome o = null;
                yield return client.AddStage(fromNodeId, buildingId, token, x => o = x);
                if (this == null) yield break;
                FermerLaFeuille();
                bool ok = o != null && o.Ok;
                string refus = ok ? null : BuildingCardController.LigneDAction(o, null,
                    MafiaCleanCity.I18n.Libelle.Gabarit("filiere.etat.impossible_d_accrocher_cette_etape", "Impossible d\u2019accrocher cette \u00E9tape"));
                // §5 n° 11 — sur TOUT refus (les cinq disent « l'écran est périmé »), sous le geste, le temps de la relecture ; `Charger()` redessine le pied et l'efface.
                if (!ok && pied != null)
                {
                    TextMeshProUGUI relit = NouveauTexte(pied, "RelectureAccrocher",
                        MafiaCleanCity.I18n.Libelle.Gabarit("filiere.bloc.la_chaine_a_bouge_on_la_relit", "La cha\u00EEne a boug\u00E9\u00A0: on la relit."), Px(6.4f),
                        DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
                    relit.alignment = TextAlignmentOptions.Center;
                }
                LaunderingPipelineDto avant = rendu;
                yield return Charger();
                if (this == null) yield break;
                if (!ok) ligneAccrocher = refus;
                else if (!ReferenceEquals(rendu, avant))
                {
                    // §5 n° 8 : `{rang}` = le `stage_index` de la queue RELUE (clé servie), jamais l'id renvoyé par le POST. Relecture ratée ⇒ aucun rang à dire : la ligne se tait plutôt que d'inventer.
                    LaunderingStageDto queue = QueueDe(rendu);
                    if (queue != null && queue.stage_index > 0)
                        ligneAccrocher = MafiaCleanCity.I18n.Libelle.Gabarit("filiere.etat.une_etape_de_plus_la_chaine_en_compte_rang",
                            "Une \u00E9tape de plus\u00A0: la cha\u00EEne en compte {rang}.",
                            new Dictionary<string, string> { { "rang", queue.stage_index.ToString() } });
                }
                PoserLeResultat();
            }
            finally { envoiEnCours = false; }
        }

        /// <summary>L'état AVANT tout chargement — le troisième, celui qu'on oublie (leçon ㊳).</summary>
        private void RendreEtatInitial()
        {
            sousTitre.text = Lib("EN ATTENTE");
            MajCompteurInconnu(0);
            MajCompteurInconnu(1);
            MajCompteurInconnu(2);
            MajPanneau(Lib("CE QU'ON SAIT POUR L'INSTANT"),
                Lib("La filière n'a pas encore été interrogée"),
                Lib("ce n'est ni « elle est vide » ni « elle ne répond pas », c'est « pas encore »."));
        }

        private void ViderListe()
        {
            if (listeRoot == null) return;
            for (int i = listeRoot.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(listeRoot.GetChild(i).gameObject);
            DireLaChaineVide(null);
            if (bandeDesCompteurs != null) bandeDesCompteurs.SetActive(true);
            if (pied == null) return;
            for (int i = pied.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(pied.GetChild(i).gameObject);
            pied.gameObject.SetActive(false);
            resultatBlanchir = null;
            libelleDuGesteBlanchir = null;
            resultatAccrocher = null;
        }

        /// <summary>O13 — les trois compteurs nomment des ÉTAPES, accordés au nombre affiché. `=0` : le français dit « étape » à zéro aussi.</summary>
        private static string LibelleDeCompteur(int i, int n)
        {
            var p = new Dictionary<string, string> { { "n", n.ToString(System.Globalization.CultureInfo.InvariantCulture) } };
            if (i == 0) return MafiaCleanCity.I18n.Libelle.Gabarit("filiere.compteur.etapes", "{n, plural, =0 {étape} one {étape} other {étapes}}", p);
            if (i == 1) return MafiaCleanCity.I18n.Libelle.Gabarit("filiere.compteur.propres", "{n, plural, =0 {étape propre} one {étape propre} other {étapes propres}}", p);
            return MafiaCleanCity.I18n.Libelle.Gabarit("filiere.compteur.ecarts", "{n, plural, =0 {étape en écart} one {étape en écart} other {étapes en écart}}", p);
        }

        private void MajCompteur(int i, int valeur)
        {
            if (compteurNombre[i] == null) return;
            halosDeChiffre[i].SetActive(true);
            compteurNombre[i].text = valeur < 100 ? valeur.ToString("00") : valeur.ToString();
            compteurLibelle[i].text = LibelleDeCompteur(i, valeur);
        }

        /// <summary>Aucune réponse (ou pas encore) : un tiret, pas « 00 » — un zéro affirme « aucun ».</summary>
        private void MajCompteurInconnu(int i)
        {
            if (compteurNombre[i] == null) return;
            halosDeChiffre[i].SetActive(false);   // la lueur a la forme d'un chiffre, pas d'un tiret
            compteurNombre[i].text = "—";
            compteurLibelle[i].text = LibelleDeCompteur(i, 2);   // inconnu : le pluriel
        }

        private void MajPanneau(string sur, string titre, string texte)
        {
            if (pannSur == null) return;
            pannSur.text = sur; pannTitre.text = titre; pannTexte.text = texte;
        }

        private RectTransform listeRoot;
        private TextMeshProUGUI rien;   // `.rien` : la phrase de la chaîne vide, dans la boîte
        private RectTransform pied;     // `.pied` : le geste et sa note, sous le panneau
        private TextMeshProUGUI sousTitre;

        /// <summary>Le bord de la boîte, des étapes, des cuves et le trait qui les relie (`#2a3648`) : aucun jeton à moins de 4/255
        /// (`hudGaugeFaceInner` à 7,5) — un littéral nommé, pas une recopie.</summary>
        private static readonly Color32 BordDeChaine = new Color32(0x2A, 0x36, 0x48, 0xFF);
        /// <summary>L'encre éteinte de la chaîne (`.rien`, `.et6 span`, `#7a838d`) : `mapConditionalGrey` est à 6,8 — un littéral nommé.</summary>
        private static readonly Color32 EncreEteinte = new Color32(0x7A, 0x83, 0x8D, 0xFF);
        private readonly TextMeshProUGUI[] compteurNombre = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] compteurLibelle = new TextMeshProUGUI[3];
        private readonly GameObject[] halosDeChiffre = new GameObject[3];
        private GameObject bandeDesCompteurs;   // éteinte sur la chaîne vide, rallumée par tout autre rendu (`ViderListe`)
        private TextMeshProUGUI pannSur, pannTitre, pannTexte;

        /// <summary>Item 0.6 — les littéraux statiques de ㊵ passent par `filiere.bloc.<slug>`.</summary>
        private static string Lib(string litteral) =>
            MafiaCleanCity.I18n.Libelle.De("filiere", "bloc", litteral);

        // ═══ Construction de la mise en page ═════════════════════════════════════════════════

        private void BuildLayout()
        {
            Canvas canvas = MafiaCleanCity.Shell.CanvasRacine.Resoudre(transform, mountParent);
            // ⛔ SOUS L'HÔTE, PAS SOUS `mountParent` — voir `SetMountParent`. Monté dans le shell,
            // `transform` EST déjà l'enfant de `ContentSlot` que le shell gouverne. Hors shell
            // (test isolé), l'hôte n'est sous aucun canvas : on retombe sur le canvas découvert.
            Transform root = mountParent != null ? transform : canvas.transform;

            // La racine PLEIN ÉCRAN — jamais un panneau intermédiaire : c'est elle qui sert de
            // référence d'échelle à `Px()`/`PxTrait()` (un conteneur plus étroit fausserait
            // TOUTE la mise à l'échelle par un facteur muet).
            GameObject racine = NouveauUI("FiliereRoot", root);
            racinePleinEcran = (RectTransform)racine.transform;
            Etirer(racinePleinEcran);
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,24, le voile,
            // le support A (halos or et cyan sur le 178°) et le cerne d'or A1 — DÉCLARÉS au catalogue, plus de fond plat ici.
            DecorPose decor = DecorDeScene.Poser(racine.transform, DecorsDeScene.Filiere);

            VerticalLayoutGroup pile = racine.AddComponent<VerticalLayoutGroup>();
            pile.padding = new RectOffset(
                (int)Px(13f), (int)Px(13f),
                0,   // le haut : sous la bande de scène, posé (et recalculé à chaque rect) par ReserverLaBande juste dessous
                (int)(Px(14f) + MafiaCleanCity.Shell.ShellChrome.BottomInsetPx));   // `.pied{padding-bottom:14px}` : le cerne (inset 5) ferme 9 px CSS sous le dernier bloc
            pile.spacing = Px(9f);
            pile.childControlWidth = true; pile.childControlHeight = true;
            pile.childForceExpandWidth = true; pile.childForceExpandHeight = false;
            // §5.6 du design : la pile commence SOUS max(barre, bande de scène 21 %), comme le panneau de la maquette.
            DecorDeScene.ReserverLaBande(pile, decor, Px(13f));   // `.enseigne{margin:13px 13px 0}`
            // B2 (juge r-22/12) : le cerne FERME l'écran au-dessus de la barre d'onglets du shell (patron ㊳) ; sinon son bord bas passe sous le dock et s'y éteint.
            if (decor.Cerne != null) decor.Cerne.offsetMin = new Vector2(0f, MafiaCleanCity.Shell.ShellChrome.BottomInsetPx);

            // L'enseigne
            GameObject ens = NouveauUI("Enseigne", racine.transform);
            var ve = ens.AddComponent<VerticalLayoutGroup>();
            // `.enseigne{padding:7px 11px 8px}` + ses bords (1 px, bas 2 px) ; 5 px entre les deux lignes, chacune à `line-height:1`
            ve.padding = new RectOffset((int)Px(11f) + PxTrait(1f), (int)Px(11f) + PxTrait(1f), (int)Px(7f) + PxTrait(1f), (int)Px(8f) + PxTrait(2f));
            ve.spacing = Px(5f);
            ve.childControlWidth = true; ve.childControlHeight = true;
            ve.childForceExpandWidth = true; ve.childForceExpandHeight = false;
            TextMeshProUGUI titre = NouveauTexte(ens.transform, "Titre", Lib("La filière"),
                Px(17f), DesignTokens.Current.hudMoneyGold, DesignTokens.Current.hudSerifFont);
            titre.fontStyle = FontStyles.Bold;
            titre.alignment = TextAlignmentOptions.Center;
            titre.characterSpacing = 20f;   // `letter-spacing:.2em`
            Ligne1(titre, Px(17f));
            sousTitre = NouveauTexte(ens.transform, "SousTitre", "", Px(6.4f),
                DesignTokens.Current.hudCremeSecondary, DesignTokens.Current.primaryFont);
            sousTitre.fontStyle = FontStyles.Bold | FontStyles.UpperCase;   // `.bln6 .enseigne i` : 700, capitales de STYLE
            sousTitre.alignment = TextAlignmentOptions.Center;
            sousTitre.characterSpacing = 34f;   // `.enseigne i{letter-spacing:.34em}`
            Ligne1(sousTitre, Px(6.4f));
            // `.enseigne` : plaque 178° translucide, bord 1 px #2a3648, filet BAS 2 px laiton (l'ancien `FiletOr`), liseré blanc —
            // la recette MESURÉE de ㊵, posée par le décor ; le texte reste ici.
            DecorDeScene.HabillerEnseigne((RectTransform)ens.transform, DecorsDeScene.Filets.Filiere.Enseigne, DecorsDeScene.Filiere);

            // Les trois compteurs
            GameObject bande = NouveauUI("Compteurs", racine.transform);
            bandeDesCompteurs = bande;
            // ⛔ HAUTEUR DONNÉE À LA BANDE — omise à la première écriture, et la capture l'a
            // montrée tout de suite : les trois compteurs s'étiraient sur 600 px. Leur
            // `HorizontalLayoutGroup` a `childForceExpandHeight`, donc sans hauteur propre la
            // bande prend tout ce que la pile lui laisse.
            // ★ ㊳ portait déjà cette ligne ; je ne l'ai pas recopiée. Un patron qu'on suit de
            //   mémoire perd une ligne à chaque copie — c'est l'argument pour un producteur, et
            //   ici je n'en ai pas fait un : les deux écrans dupliquent leurs primitives par
            //   convention du dépôt.
            var leBande = bande.AddComponent<LayoutElement>();
            leBande.minHeight = Px(32f); leBande.preferredHeight = Px(32f); leBande.flexibleHeight = 0f;
            var hb = bande.AddComponent<HorizontalLayoutGroup>();
            hb.spacing = Px(6f);
            hb.childControlWidth = true; hb.childControlHeight = true;
            hb.childForceExpandWidth = true; hb.childForceExpandHeight = true;
            for (int i = 0; i < 3; i++)
            {
                GameObject c = NouveauUI("Compteur" + i, bande.transform);
                AjouterFond(c, DesignTokens.Current.hudGaugeFaceOuter);   // `.fen` #0a0e16
                Filets.Poser((RectTransform)c.transform, DecorsDeScene.Filets.Filiere.Fen);   // `.fen` : 1 px #2a3648 mesuré
                LayoutElement largeurEgale = c.AddComponent<LayoutElement>();
                largeurEgale.minWidth = 0f;
                largeurEgale.preferredWidth = 0f;
                largeurEgale.flexibleWidth = 1f;
                var vc = c.AddComponent<VerticalLayoutGroup>();
                vc.padding = new RectOffset((int)Px(4f), (int)Px(4f), (int)Px(4f) + PxTrait(1f), (int)Px(3f) + PxTrait(1f));
                vc.spacing = Px(3f);   // `.fen>span{margin-top:3px}`
                vc.childControlWidth = true; vc.childControlHeight = true;
                vc.childForceExpandWidth = true; vc.childForceExpandHeight = false;
                halosDeChiffre[i] = LueursDeCompteur((RectTransform)c.transform);   // AVANT le texte : la fratrie fait l'ordre de dessin
                // `.fen b{font:700 14px/1 'DejaVu Sans';letter-spacing:.06em}` (B3 : la serif posait un autre dessin)
                compteurNombre[i] = NouveauTexte(c.transform, "Nombre", "00", Px(14f),
                    DesignTokens.Current.hudGaugeArcCold, DesignTokens.Current.primaryFont);
                compteurNombre[i].fontStyle = FontStyles.Bold;
                compteurNombre[i].alignment = TextAlignmentOptions.Center;
                compteurNombre[i].characterSpacing = 6f;
                Ligne1(compteurNombre[i], Px(14f));
                compteurLibelle[i] = NouveauTexte(c.transform, "Libelle", "", Px(5.4f),
                    DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
                compteurLibelle[i].alignment = TextAlignmentOptions.Center;
                compteurLibelle[i].characterSpacing = 16f;
                compteurLibelle[i].fontStyle |= FontStyles.Bold | FontStyles.UpperCase;   // `.bln6 .fen>span{text-transform:uppercase}` : la valeur servie « propres » est en minuscules
                Ligne1(compteurLibelle[i], Px(5.4f * 1.1f));
            }

            // ㊵ A2 du juge groupé du 07/10 — LA BOÎTE DE LA CHAÎNE (`.elast` des cadres 137-141) : tout l'espace que la pile laisse
            // (`flex:1`), fond `#0d0f10`, cerne 1 px `#2a3648`, intérieur `7 8`. Mesuré par le juge : 36,6 % de la hauteur de la maquette,
            // 3,0 % en jeu — le message vide était une plaque ordinaire, et rien ne montrait OÙ la filière se construit.
            // L'ombre intérieure (`inset 0 0 22px #00000099`) n'est pas posée : noir sur `#0d0f10`, une nuance (C).
            GameObject chaine = NouveauUI("Chaine", racine.transform);
            var lch = chaine.AddComponent<LayoutElement>();
            lch.minHeight = 0f; lch.preferredHeight = 0f; lch.flexibleHeight = 1f;
            AjouterFond(chaine, DesignTokens.Current.surfaceBase);

            // Le cadre de la liste — CADRE borné (masqué) / CONTENU libre, DANS la boîte, à son retrait intérieur.
            // ⚠️ Structure reprise de ㊳ où elle a été mesurée : mettre la pile sur le CADRE fait
            // de sa hauteur minimale la somme de ses lignes, tout retombe aux minimums et déborde.
            GameObject cadre = NouveauUI("Liste", chaine.transform);
            RectTransform rcadre = (RectTransform)cadre.transform;
            rcadre.anchorMin = Vector2.zero; rcadre.anchorMax = Vector2.one;
            rcadre.offsetMin = new Vector2(Px(8f), Px(7f)); rcadre.offsetMax = new Vector2(-Px(8f), -Px(7f));
            cadre.AddComponent<RectMask2D>();
            GameObject contenu = NouveauUI("Contenu", cadre.transform);
            var rtc = (RectTransform)contenu.transform;
            rtc.anchorMin = new Vector2(0f, 1f); rtc.anchorMax = new Vector2(1f, 1f);
            rtc.pivot = new Vector2(0.5f, 1f);
            rtc.offsetMin = Vector2.zero; rtc.offsetMax = Vector2.zero;
            var vco = contenu.AddComponent<VerticalLayoutGroup>();
            vco.spacing = 0f;   // `.flt { gap:0 }` : les étapes se touchent par leurs liens
            vco.childControlWidth = true; vco.childControlHeight = true;
            vco.childForceExpandWidth = true; vco.childForceExpandHeight = false;
            vco.childAlignment = TextAnchor.UpperCenter;
            var fit = contenu.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            listeRoot = rtc;
            ListeDefilante.Equiper(rcadre, rtc, DesignTokens.Current.surfaceBase);   // cause 7 : même cadre-masque que ㊳, même défaut (rien d'atteignable sous la coupe)

            // `.rien` : la chaîne vide — italique sérif 8 px, `#7a838d`, centrée dans la boîte, retrait latéral 22 px
            rien = NouveauTexte(chaine.transform, "Rien", "", Px(8f), EncreEteinte, DesignTokens.Current.hudSerifFont);
            rien.fontStyle = FontStyles.Italic;
            rien.alignment = TextAlignmentOptions.Center;
            rien.enableWordWrapping = true;
            Interligne(rien, 1.5f);   // `.rien{font:italic 8px/1.5}`
            RectTransform rr = (RectTransform)rien.transform;
            rr.anchorMin = Vector2.zero; rr.anchorMax = Vector2.one;
            rr.offsetMin = new Vector2(Px(8f + 22f), Px(7f)); rr.offsetMax = new Vector2(-Px(8f + 22f), -Px(7f));
            rien.gameObject.SetActive(false);
            PiedDEcran.Cerner(chaine.transform, BordDeChaine, Mathf.Max(1f, PxTrait(1f)));   // dernier enfant : par-dessus le contenu

            // Le panneau
            GameObject pan = NouveauUI("Panneau", racine.transform);
            AjouterFond(pan, DesignTokens.Current.lieutenantMedallionOuter);   // `.pann` #111823, par le jeton à 3/255 (comme `.et6`)
            Filets.Poser((RectTransform)pan.transform, DecorsDeScene.Filets.Filiere.Pann);   // `.pann` : 1 px #2a3648 mesuré
            var lep = pan.AddComponent<LayoutElement>();
            lep.minHeight = Px(67f); lep.preferredHeight = -1f; lep.flexibleHeight = 0f;
            var vp = pan.AddComponent<VerticalLayoutGroup>();
            // `.pann{padding:8px 10px 9px}` + bord 1 px ; les marges sont propres à chaque ligne (`b` 5, `small` 4), pas un écart uniforme
            vp.padding = new RectOffset((int)Px(10f) + PxTrait(1f), (int)Px(10f) + PxTrait(1f), (int)Px(8f) + PxTrait(1f), (int)Px(9f) + PxTrait(1f));
            vp.spacing = 0f;
            vp.childControlWidth = true; vp.childControlHeight = true;
            vp.childForceExpandWidth = true; vp.childForceExpandHeight = false;
            pannSur = NouveauTexte(pan.transform, "SurTitre", "", Px(5.6f),
                DesignTokens.Current.onSurfaceSecondary, DesignTokens.Current.primaryFont);
            pannSur.fontStyle = FontStyles.Bold | FontStyles.UpperCase;   // `.bln6 .pann i`
            pannSur.alignment = TextAlignmentOptions.MidlineLeft;
            pannSur.characterSpacing = 19f;   // `.pann i{letter-spacing:.19em}`
            Ligne1(pannSur, Px(5.6f));
            Marge(pan.transform, Px(5f));
            pannTitre = NouveauTexte(pan.transform, "Titre", "", Px(13f),
                DesignTokens.Current.hudCreme, DesignTokens.Current.hudSerifFont);
            pannTitre.fontStyle = FontStyles.Bold;
            Interligne(pannTitre, 1.15f);
            Marge(pan.transform, Px(4f));
            pannTexte = NouveauTexte(pan.transform, "Texte", "", Px(6.6f),
                DesignTokens.Current.hudCremeSecondary, DesignTokens.Current.primaryFont);
            Interligne(pannTexte, 1.4f);

            // ㊵ A3 — LE PIED (`.pied`) : le geste et sa note, DERNIER bloc de la pile, sous le panneau (cadres 137, 138, 140), en nominal
            // comme à vide (Q2 de f2, 08/10). Vide et éteint tant que le geste n'est pas offert (il est ABSENT, jamais éteint : `GesteBlanchirOffert`).
            GameObject piedGo = NouveauUI("Pied", racine.transform);
            piedGo.AddComponent<LayoutElement>().flexibleHeight = 0f;
            var vpied = piedGo.AddComponent<VerticalLayoutGroup>();
            vpied.spacing = Px(5f);
            vpied.childControlWidth = true; vpied.childControlHeight = true;
            vpied.childForceExpandWidth = true; vpied.childForceExpandHeight = false;
            pied = (RectTransform)piedGo.transform;
            piedGo.SetActive(false);

            RendreEtatInitial();
            // MÉTIER ICI — le reste de la mise en page (enseigne, blocs, listes…) se construit
            // ici, depuis la maquette. `ConstruireCerne`/`ConstruireEnseigne`/… de ㊲ montrent le
            // patron : un bloc = une méthode `Construire<Nom>(Transform parent)`.
        }

        public const string NomLueurDeBoite = "LueurBoite";
        public const string NomHaloDeChiffre = "HaloChiffre";

        // La lueur du chiffre (`.fen b{text-shadow:0 0 8px #7fd4d999}`) : le rectangle d'encre d'un « 00 » flouté (σ = 8/2 px CSS). Un underlay TMP
        // ne porte pas assez loin (marge SDF de l'atlas : ≈ 1,4 px CSS à ce corps). L'amplitude est calée sur le profil mesuré au cadre 140
        // (L 35/30/22 à 1,1 / 2,2 / 4,4 px CSS du glyphe, sur un fond de 15-16).
        private const float HaloEncreLargeurCss = 19f, HaloEncreHauteurCss = 10.5f, HaloSigmaCss = 4f, HaloAmplitude = 0.38f;
        /// <summary>Le centre de l'encre des chiffres depuis le haut de la boîte : bord 1 + marge 4 + 6,7 dans la ligne de 14.</summary>
        private const float HaloCentreCss = 11.7f;
        private const int TexelsParPxCss = 2;

        /// <summary>Les deux lueurs d'une boîte de compteur, sous ses textes : `box-shadow:inset 0 0 10px #7fd4d91f` (la boîte) et la lueur du
        /// chiffre. Rend cette dernière.</summary>
        private GameObject LueursDeCompteur(RectTransform boite)
        {
            Color cyan = DesignTokens.Current.hudGaugeArcCold;
            Color fond = DesignTokens.Current.hudGaugeFaceOuter;

            GameObject interne = NouveauUI(NomLueurDeBoite, boite);
            interne.AddComponent<LayoutElement>().ignoreLayout = true;
            Etirer((RectTransform)interne.transform, PxTrait(1f));
            Color teinte = cyan;
            teinte.a = 0x1f / 255f;
            Image vignette = AjouterFond(interne, Color.white);
            vignette.sprite = ProceduralUI.LueurInterneAlpha(10 * TexelsParPxCss, teinte, fond);
            vignette.type = Image.Type.Sliced;
            vignette.pixelsPerUnitMultiplier = TexelsParPxCss / Mathf.Max(1e-3f, Px(1f));   // 1 px CSS du sprite = 1 px CSS à l'écran

            GameObject halo = NouveauUI(NomHaloDeChiffre, boite);
            halo.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform rt = (RectTransform)halo.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -Px(HaloCentreCss));
            rt.sizeDelta = new Vector2(Px(HaloEncreLargeurCss + 6f * HaloSigmaCss), Px(HaloEncreHauteurCss + 6f * HaloSigmaCss));
            AjouterFond(halo, Color.white).sprite = ProceduralUI.RectangleFloute(
                Mathf.RoundToInt(HaloEncreLargeurCss * TexelsParPxCss), Mathf.RoundToInt(HaloEncreHauteurCss * TexelsParPxCss),
                HaloSigmaCss * TexelsParPxCss, cyan, fond, HaloAmplitude);
            return halo;
        }

        /// <summary>`line-height` de la maquette pour un texte d'UNE ligne (≤ l'interligne de la fonte) : la boîte mesure la hauteur CSS, le texte
        /// centré verticalement déborde des deux côtés comme le demi-interligne du navigateur.</summary>
        private static void Ligne1(TextMeshProUGUI t, float hauteur)
        {
            t.enableWordWrapping = false;
            var le = t.gameObject.AddComponent<LayoutElement>();
            le.minHeight = hauteur; le.preferredHeight = hauteur;
        }

        /// <summary>`line-height` de la maquette pour un texte multi-lignes : TMP compte `lineSpacing` en centièmes de cadratin AJOUTÉS à
        /// l'interligne de la fonte (DejaVu : 1,164) ; la marge rend le demi-interligne du haut et du bas (TMP n'ajoute que les positives).</summary>
        private static void Interligne(TextMeshProUGUI t, float ratio)
        {
            t.lineSpacing = (ratio - t.font.faceInfo.lineHeight / t.font.faceInfo.pointSize) * 100f;
            float demi = Mathf.Max(0f, t.lineSpacing * t.fontSize / 200f);
            t.margin = new Vector4(0f, demi, 0f, demi);
        }

        private static void Marge(Transform parent, float hauteur)
        {
            var le = NouveauUI("Marge", parent).AddComponent<LayoutElement>();
            le.minHeight = hauteur; le.preferredHeight = hauteur;
        }

        // ═══ Primitives — dupliquées par convention (aucun fichier du dépôt ne les partage,
        // mesuré sur `main` le 2026-09-02) ═════════════════════════════════════════════════════

        private static GameObject NouveauUI(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>⛔ TOUTE Image passe par ici. `AddComponent&lt;T&gt;()` à l'exécution
        /// n'honore PAS le `[RequireComponent(CanvasRenderer)]` d'une classe de base — sans
        /// `CanvasRenderer`, un `Graphic` ne dessine RIEN, sans la moindre erreur console
        /// (mesuré sur ce dépôt : `VerticalGradientImage`, deux panneaux jamais visibles).
        /// Et un `Image` standard `UnityEngine.UI.Image` (utilisée ici) EST déjà `MaskableGraphic`
        /// — elle passe donc sous un `Mask` parent sans rien de plus à faire ; seul un `Graphic`
        /// personnalisé dérivé directement de `Graphic` (pas `MaskableGraphic`) aurait besoin
        /// d'un correctif de base en plus de ce `CanvasRenderer` explicite.</summary>
        private static Image AjouterImage(GameObject go)
        {
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
            return go.AddComponent<Image>();
        }

        private static Image AjouterFond(GameObject go, Color couleur)
        {
            Image img = AjouterImage(go);
            img.color = couleur;
            img.raycastTarget = false;
            return img;
        }

        private static TextMeshProUGUI NouveauTexte(Transform parent, string nom, string texte,
                                                     float corpsPx, Color couleur, TMP_FontAsset police)
        {
            GameObject go = NouveauUI(nom, parent);
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = police;
            t.text = texte;
            t.fontSize = corpsPx;   // un corps de texte à 0 est un défaut de rendu
            t.color = couleur;
            t.raycastTarget = false;
            return t;
        }

        private static void Etirer(RectTransform rt, float marge = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(marge, marge);
            rt.offsetMax = new Vector2(-marge, -marge);
        }
    }

    /// <summary>screen_c2 — les correspondances « valeur du domaine → apparence », chacune en
    /// FONCTION NOMMÉE prenant la valeur du domaine (patron `HeatBucketResolver.SeverityColor` —
    /// jamais un tableau positionnel ni une chaîne de ternaires : mesuré sur ce dépôt, un
    /// balayage anti-régression écrit pour traquer ces correspondances rend ZÉRO sur un fichier
    /// qui les porte par l'ordre d'un tableau — la garde ne peut voir sa cible qu'APRÈS ce
    /// passage en fonction nommée).
    ///
    /// // MÉTIER ICI — `EtatDomaine` est un PLACEHOLDER : remplacer par l'enum réel du domaine
    /// (ex. `Severity`, `Posture`…) une fois le corps back mesuré, PUIS écrire le switch
    /// EXHAUSTIF sans `default` silencieux (un `default: throw` rend une 5ᵉ valeur BRUYANTE
    /// plutôt que collisionner avec un repli connu — patron `HeatBucketResolver`, note M2 :
    /// un `switch` STATEMENT C# sans `default` est une erreur de compilation CS0161, donc
    /// "exhaustif sans default" n'existe PAS ici — le détecteur d'un membre neuf est un TEST sur
    /// `Enum.GetValues(typeof(EtatDomaine))`, jamais le compilateur).</summary>
    public static class FiliereResolvers
    {
        public enum EtatDomaine
        {
            // MÉTIER ICI — remplacer par les valeurs RÉELLES du domaine.
            Inconnu = 0,
        }

        public static Color CouleurPour(EtatDomaine etat)
        {
            switch (etat)
            {
                case EtatDomaine.Inconnu: return DesignTokens.Current.onSurfaceMuted;
                default: throw new System.ArgumentOutOfRangeException(nameof(etat), etat,
                    "FiliereResolvers.CouleurPour : membre de EtatDomaine non résolu.");
            }
        }
    }
}
