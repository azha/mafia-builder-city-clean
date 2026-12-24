using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using MafiaCleanCity.I18n;
using TMPro;

namespace MafiaCleanCity.CitySim.Inspection
{
    // ⑮ LE REGISTRE DE DISPATCH — les 18 files de la police, le régime de chaque répartiteur,
    // l'origine de ce qui les remplit, et le dépôt d'un signalement avec son retour de bâton.
    //
    // MATIÈRE — les 2 routes joueur d'`inspection.controller.ts` (sous `JwtAuthGuard`), la route
    // publique `world/districts` pour les noms, et `me/buildings` pour la cible du dépôt.
    //
    // ⛔ CE QUI DÉCIDE DE L'ÉCRAN : LE BACK NE SERT QUE DES BANDES, JAMAIS DES COMPTES, ET C'EST
    // ÉCRIT DANS SES PROPRES COMMENTAIRES — « the qualitative queue-load band (the only load
    // signal — never the exact length / cap ratio) », « the distribution SHAPE, never raw counts
    // (Inv 4) ». La colonne « N » de la maquette #32 (un compte brut 0..4 par district) n'a donc
    // de source QUE pour la file vide : `queue_load == "EMPTY"` est rendu si et seulement si la file a zéro entrée
    // (`loadBucket`, `count <= 0`), d'où « 0 ». Les autres rangs restent vides dans cette colonne. On
    // dessine des FORMES — un mot pour la charge, un mot pour le régime, des barres de présence
    // pour les origines — jamais un nombre.
    //
    // ★ D2 (fermé le 2026-09-22) — « 18 DISTRICTS · TOUT OU RIEN : LA POLICE OUVRE SES FILES
    // PARTOUT À LA FOIS » (maquette #32, ratifiée). Le back est scopé district et aucune route ne
    // rend les 18 en une réponse (lot L2 côté back) : cet écran fait donc 18 appels, un par
    // district, puis rend le registre entier. Avant : un `districtId = 1` en dur choisissait la
    // donnée montrée et 17 districts sur 18 étaient inatteignables. Les noms viennent de
    // `world/districts` (D1 : servis deux fois, jamais lus), pas du slug `district-1` (D5).
    //
    // ★ « TOUT OU RIEN » EST UN FAIT DU BACK, PAS UNE POLITIQUE D'ÉCRAN : les 18 lignes de
    // `inspection_queues` naissent d'un même tick de dispatch (`listQueues` : « All 18 districts'
    // queue state »). 0 file ouverte ⇒ l'état vide (S12-d, la police n'a pas encore ouvert) ;
    // ≥ 1 ⇒ le registre, où une ligne sans file (404 isolé) se montre éteinte plutôt qu'absente.
    //
    // ★ R4 (user, 24/12 — amende le « registre de 18 lignes » du 11/11, TD-879) : un district à file vide, en régime nominal et sans
    // origine n'a plus sa ligne ; tous ceux-là tiennent en UNE phrase sous les autres. Détaillés + repliés = 18.
    //
    // ★ D3 (fermé le 2026-09-22) — le dépôt (#33 « LE COUP FOURRÉ — on leur donne un os à
    // ronger ») : un FAUX signalement (`FALSE_REPORT`) sur un bâtiment POSSÉDÉ (l'uuid que la route
    // accepte, `inspection.controller.ts:154-160`), pris dans `me/buildings`. Le prix n'est pas une
    // donnée d'avant : il est LU dans la réponse (`cost_resolved`, 50 mesuré) et affiché après.
    // ★★ S12-b — LE RETOUR DE BÂTON N'EST PAS UNE ROUTE, c'est `backlash_triggered` dans la
    // réponse au dépôt. Visible QU'À CET INSTANT : aucune route ne permet de le relire. Le rater,
    // c'est le perdre — l'écran le fige donc jusqu'au prochain geste.
    //
    // ⚠️ La gravité (`severity_distribution`, 4 bandes) est servie et n'est PAS dans le cadre #32 :
    // le juge l'a laissée en « arbitrage produit ». Elle n'est pas rendue ici — quand le produit
    // tranche, elle entre comme une colonne de plus, pas comme un écran de plus.
    //
    // Les mots sont ceux des cadres #32/#33/#34, repris tels quels ; les trois textes d'état hors
    // cadre (le registre pas encore ouvert, « aucun bâtiment à vous », le signalement non pris) sont
    // RATIFIÉS par l'atelier le 22/09 — ratification corrigée par le pied du cadre 32 lui-même :
    // « 18 DISTRICTS · TOUT OU RIEN : LA POLICE OUVRE SES FILES PARTOUT À LA FOIS » — « files » et
    // « 18 districts » sont les mots de la maquette.
    public class InspectionScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        /// <summary>Le domaine de la route (`isValidDistrict` : 1..18) — et le cardinal du pied.</summary>
        public const int NombreDeDistricts = 18;

        public DistrictNomDto[] Districts { get; private set; }     // `world/districts`, tels que servis
        public FileData[] Files { get; private set; }              // index = id − 1 ; null = pas de file (404)
        public int FilesOuvertes { get; private set; }             // combien de districts ont répondu 200
        public int FilesVides { get; private set; }                // dont `queue_load == "EMPTY"` (TD-879 : le 200 vide d'un compte frais)
        public int Files404 { get; private set; }                  // combien ont répondu 404 (jamais traduit en file vide : TD-1010)
        /// <summary>Le texte de la fiche d'état vide, montré ; "" si la fiche est cachée.</summary>
        public string TexteDuVide => videTexte != null && videTexte.gameObject.activeSelf ? videTexte.text : "";
        /// <summary>⛔ Réservé aux tests hors réseau : le client des files, pour lui poser `InspectionClient.ReponsePourTest`.</summary>
        public InspectionClient ClientPourTest { get { Init(); return client; } }
        public int LignesRendues { get; private set; }             // les lignes DÉTAILLÉES du registre effectivement dessinées
        public int DistrictsReplies { get; private set; }          // les districts dits par la seule ligne repliée (R4)
        public BatimentPossedeDto Cible { get; private set; }      // le bâtiment que le dépôt vise (#33 « SUR »)
        public RapportData DernierRapport { get; private set; }
        public bool EtatVide { get; private set; }
        public int RendusEffectues { get; private set; }
        public string DerniereErreur { get; private set; }
        public string DerniereErreurDepot { get; private set; }
        public bool PeutDeposer => Cible != null && !string.IsNullOrEmpty(token) && !depotEnCours;
        public string TexteDuPrix => prixRangee != null && prixRangee.activeSelf ? $"{prixTexte.text} {prixNote.text}".Trim() : "";
        public string TexteDuBaton => batonTexte != null && batonTexte.gameObject.activeSelf ? batonTexte.text : "";

        private const float K = 1280f / 300f;
        private static float Px(float cssPx) => cssPx * K;

        private static Color Creme => DesignTokens.Current.hudCreme;
        private static Color Creme2 => DesignTokens.Current.hudCremeSecondary;
        private static Color Or => DesignTokens.Current.hudMoneyUnderlineGold;
        private static Color Braise => DesignTokens.Current.hudGaugeArcHot;
        private static readonly Color Eteint = new Color(1f, 1f, 1f, 0.18f);

        // A1 (juge groupé du 07/10, f2) : le REGISTRE DE DISPATCH de la maquette (cadre 32) — un PAPIER de listing (233,230,216 en médiane), l'encre sombre, le zébrage vert pâle (207,224,205), deux filets épais,
        // deux rails de perforations. Aucune encre claire sur ce papier : les couleurs du registre sont ICI, une fois.
        private static Color Papier => new Color32(0xe9, 0xe6, 0xd8, 255);
        private static Color EncreDuRegistre => new Color32(0x1f, 0x2a, 0x24, 255);
        private static Color EncreFaibleDuRegistre => EncreDesOrigines;   // LIS-REGISTRE : #5a6b60 ne faisait que 4,10:1 sur le zébrage
        /// <summary>`.avert-dep{color:#5a4629}` (cadre 33) : l'encre de l'avertissement de la fiche, 5,5:1 sur la plaque crème.</summary>
        private static Color EncreDeLAvertissement => new Color32(0x5a, 0x46, 0x29, 255);
        private static Color ZebrageDuRegistre => new Color32(0xcf, 0xe0, 0xcd, 255);
        private static Color RougeDuRegistre => new Color32(0x93, 0x40, 0x2c, 255);
        private static Color EncreDesOrigines => new Color32(0x3a, 0x4a, 0x40, 255);
        // La fiche du dépôt (`.depot`, cadre 33) : papier (milieu de #e8dcc0 → #d6c8a4), encre, rouge du tampon.
        private static Color PapierDeLaFiche => new Color32(0xe0, 0xd4, 0xb4, 255);
        private static Color EncreDeLaFiche => new Color32(0x2b, 0x26, 0x22, 255);
        private static Color RougeDuTampon => new Color32(0x8a, 0x2a, 0x18, 255);
        // La hauteur d'un rang (cadre 32 : 57 px à 3,6 px par px CSS) et le retrait de son texte (encre à ~16 px du haut de la bande). La page défile quand elle ne tient pas.
        private const float RangCibleCss = 15.8f;
        private const float RetraitHautDuRangCss = 3.2f;
        private const float InterligneDuPied = 42f;   // centièmes d'em : 37 px de ligne à ligne (cadre 32)
        // LIS-REGISTRE (design 2026-12-24 §3) : 9 CSS = 11,76 dp, le plancher de lecture. Les colonnes portent leur texte le plus long à ce corps (PLACE DES COMPTES,
        // SATURATED, BUDGET COUPÉ) ; avec leurs trois écarts de 4 elles font 249 des 258 CSS d'un rang, et les origines passent sur une seconde ligne.
        private const float CorpsDuRegistreCss = 9f;
        private const float ColonneNomCss = 95f, ColonneCompteCss = 16f, ColonneChargeCss = 54f, ColonneRegimeCss = 72f;

        private static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString(h, out Color c);
            return c;
        }

        private InspectionClient client;
        private MesBatimentsClient batiments;
        private string token;
        private bool initialise;
        private bool depotEnCours;
        private Transform mountParent;
        private RectTransform corps;
        private DecorPose decorPose;
        private TextMeshProUGUI sousTitre;
        private TextMeshProUGUI piedTexte;
        private TextMeshProUGUI cibleTexte;
        private TextMeshProUGUI prixTexte;
        private TextMeshProUGUI prixNote;
        private GameObject prixRangee;
        private RectTransform fenetre, contenu;
        private TextMeshProUGUI jourDuRegistre;
        private GameObject enteteOrigines;   // la seconde ligne de l'en-tête, montrée seulement quand un rang a des origines
        private GameObject enteteColonnes, filetDesColonnes;   // éteints quand les 18 districts sont repliés : aucune colonne à nommer
        /// <summary>Le jour de jeu, PRÊTÉ par le shell (seul lecteur de l'horloge, garde H4) comme à ㉒ ; null ⇒ pas de date (jamais un jour inventé).
        /// L'heure « 12H » de la maquette n'est servie nulle part : elle n'est pas posée.</summary>
        public System.Func<int?> JourServi;
        private TextMeshProUGUI batonTexte;
        private TextMeshProUGUI videTexte;
        private Button deposerBouton;
        // les textes posés une fois à la construction : reposés à chaque `Rendre()`, le catalogue pouvant arriver (ou changer de langue) après le montage
        private readonly List<System.Action> motsPoses = new List<System.Action>();

        private void Dire(TextMeshProUGUI cible, System.Func<string> mot)
        {
            System.Action poser = () => cible.text = mot();
            poser();
            motsPoses.Add(poser);
        }

        private static Dictionary<string, string> Params(string nom, int valeur) =>
            new Dictionary<string, string> { { nom, valeur.ToString(CultureInfo.InvariantCulture) } };

        private static string Quartier(int id) => Libelle.Gabarit("inspection.bloc.quartier_id", "quartier {quartier}", Params("quartier", id));

        private void Awake() => Init();

        private void Init()
        {
            if (initialise) return;
            initialise = true;
            client = new InspectionClient { BaseUrl = baseUrl };
            batiments = new MesBatimentsClient { BaseUrl = baseUrl };
            Construire();
        }

        public void SetMountParent(Transform parent)
        {
            mountParent = parent;
            Init();
            RectTransform rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            transform.SetAsLastSibling();
        }

        private void Start()
        {
            if (transform.parent != null) transform.SetAsLastSibling();
        }

        public void SetToken(string bearer)
        {
            Init();
            token = bearer;
            if (!string.IsNullOrEmpty(bearer)) StartCoroutine(Charger(bearer));
        }

        // ═══ CHARGEMENT — 1 + 18 + 1 appels, puis UN rendu ═══════════════════════════════════════

        private IEnumerator Charger(string bearer)
        {
            DerniereErreur = null;
            yield return client.LireDistricts(bearer, d => Districts = d,
                                              (c, m) => DerniereErreur = $"{c}: {m}");
            yield return LireLesFiles(bearer);
            yield return batiments.Lire(bearer, bs => Cible = ChoisirCible(bs),
                                        (c, m) => DerniereErreurDepot = $"{c}: {m}");
            Rendre();
        }

        /// <summary>Les 18 files, dans l'ordre des districts. Un 200 `EMPTY` est une file VIDE, dite « vide » et jamais tue (TD-879, ligne ou repli : `Repliable`). Un 404
        /// reste « pas de file » (un ÉTAT, S12-d) et n'est JAMAIS traduit en file vide : il peut aussi vouloir dire « pas de profil », par un
        /// corps indiscernable (TD-1010, ruling f2 11/11). Tout autre code = une panne, et l'écran le dira.</summary>
        private IEnumerator LireLesFiles(string bearer)
        {
            Files = new FileData[NombreDeDistricts];
            FilesOuvertes = 0;
            FilesVides = 0;
            Files404 = 0;
            for (int id = 1; id <= NombreDeDistricts; id++)
            {
                int k = id - 1;
                yield return client.LireFile(id, bearer,
                    f => { Files[k] = f; FilesOuvertes++; if (f.queue_load == "EMPTY") FilesVides++; },
                    (c, m) => { if (c != 404) DerniereErreur = $"{c}: {m}"; else Files404++; });
            }
        }

        /// <summary>Le premier bâtiment servi. La maquette #33 en prend un « de La Lisière » : sans
        /// choix du joueur dessiné, le premier de la liste est le seul choix qui ne suppose rien.</summary>
        private static BatimentPossedeDto ChoisirCible(BatimentPossedeDto[] bs) =>
            bs != null && bs.Length > 0 ? bs[0] : null;

        // ═══ LE DÉPÔT (#33) — le bouton fait un FAUX signalement ; le test choisit son type ═════════

        public void Deposer()
        {
            if (PeutDeposer) StartCoroutine(DeposerCoroutine("FALSE_REPORT"));
        }

        /// <summary>Même chemin que le bouton, le type d'entrée en plus. ⚠️ Un test qui rejouerait le
        /// FAUX signalement du bouton sur le compte de démo partagé finirait par faire basculer la
        /// police (8 faux pour 1 fondé sur 30 jours) et injecterait des audits dans la file du
        /// district 1 — le registre des signalements n'est PAS purgé par le seeder. Le test dépose
        /// donc un signalement FONDÉ : même route, même réponse à 4 clés, jamais de représailles.</summary>
        public IEnumerator DeposerPourTest(string typeEntree) => DeposerCoroutine(typeEntree);

        /// <summary>Crochet de test (patron `RendrePourTest`) : pose les 18 files (index = id − 1, comme `LireLesFiles`), le bâtiment visé et le jeton FABRIQUÉS, puis appelle le MÊME
        /// `Rendre()` que `Charger()`, sans réseau — le bouton « DÉPOSER » (:474) devient PRESSABLE (`PeutDeposer` : cible ET jeton).
        /// Ne lance aucune lecture : `SetToken` n'est pas appelé. Ne prouve jamais que le back sert ces corps.</summary>
        public void RendrePourTest(FileData[] files, BatimentPossedeDto cible, string bearer)
        {
            Init();
            token = bearer;
            Files = files;
            FilesOuvertes = 0;
            if (files != null) foreach (FileData f in files) if (f != null) FilesOuvertes++;
            Cible = cible;
            Rendre();
        }

        private IEnumerator DeposerCoroutine(string typeEntree)
        {
            if (Cible == null || string.IsNullOrEmpty(token))
            {
                DerniereErreurDepot = "aucun bâtiment à signaler";
                RendreDepot();
                yield break;
            }
            depotEnCours = true;
            DerniereErreurDepot = null;
            DernierRapport = null;          // le geste précédent s'efface : le retour de bâton était figé JUSQU'ICI
            RendreDepot();
            yield return client.Deposer(Cible.building, typeEntree, token,
                                        r => DernierRapport = r,
                                        (c, m) => DerniereErreurDepot = $"{c}: {m}");
            depotEnCours = false;
            // la file vient de recevoir une entrée : relire les 18, le registre doit le montrer
            yield return LireLesFiles(token);
            Rendre();
        }

        // ═══ RENDU ══════════════════════════════════════════════════════════════════════════════════

        private void Rendre()
        {
            for (int i = corps.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(corps.GetChild(i).gameObject);
            LignesRendues = 0;
            DistrictsReplies = 0;
            EtatVide = FilesOuvertes == 0;
            // la partition AVANT le support : sa hauteur dépend de ce qu'il reste de lignes détaillées
            if (!EtatVide)
                for (int i = 0; i < NombreDeDistricts; i++)
                    if (Repliable(Files[i])) DistrictsReplies++;
            bool toutReplie = DistrictsReplies == NombreDeDistricts;
            enteteColonnes.SetActive(!toutReplie);
            filetDesColonnes.SetActive(!toutReplie);
            enteteOrigines.SetActive(false);   // éteinte avant tout retour : jamais « ORIGINES » au-dessus d'un registre qui n'en a plus
            // F1 (juge d'ensemble r2) : l'état vide est une fiche sous un registre court (cadres 33-35) — le liège y est borné en px CSS, la scène reste au-dessus ;
            // le registre à lignes détaillées (cadre 32) commence à une hauteur fixe en px CSS (`PoserLeSupport`).
            PoserLeSupport();
            foreach (System.Action poser in motsPoses) poser();
            DaterLeRegistre(true);
            int n = Districts != null && Districts.Length > 0 ? Districts.Length : NombreDeDistricts;
            sousTitre.text = Libelle.Gabarit("inspection.bloc.n_districts", "{n} districts", Params("n", n));
            videTexte.gameObject.SetActive(EtatVide);
            piedTexte.gameObject.SetActive(true);
            string pied = Libelle.Gabarit("inspection.bloc.n_districts_tout_ou_rien_la_police_ouvre_ses_files_partout_a_la_fois",
                "{n} DISTRICTS · TOUT OU RIEN : LA POLICE OUVRE SES FILES PARTOUT À LA FOIS", Params("n", n));
            piedTexte.text = pied;
            if (EtatVide)
            {
                // table 63 v2 : la phrase de la police, PUIS l'état. Addendum 63 (client 33b422c5, 26/09) : « Rien à faire ici tant
                // qu'aucune file n'est ouverte » était FAUX au-dessus d'un DÉPOSER actif (D3) — REMPLACÉE par une phrase vraie avec le
                // dépôt offert. (Le dépôt reste tel que D3 le prévoit — décision de registre du 22/09, rappelée par f2 le 26/09.)
                // TD-879, énoncé daté LEVÉ le 12/11 (créneau, pile de dev 8d0184a4) : un compte frais reçoit désormais 18 × 200 EMPTY (mesuré : `FilesVides == 18`), la
                // ville vide est le registre, ses 18 districts repliés en une phrase (R4). La phrase « La police n'a pas encore ouvert ses files… » est RETIRÉE (ruling f2 11/11) : cette branche
                // n'est plus atteinte que par des 404 dont la cause n'est pas dite (TD-1010), et l'écran n'en affirme plus rien.
                videTexte.text = DerniereErreur == null
                    ? Libelle.Gabarit("inspection.vide.aucune_inspection_en_cours", "Aucune inspection en cours.")
                    : Libelle.De("inspection", "bloc", "La file n'a pas répondu.");
                RendreDepot();
                RendusEffectues++;
                return;
            }
            bool desOrigines = false;
            for (int id = 1; id <= NombreDeDistricts; id++)
            {
                if (Repliable(Files[id - 1])) continue;
                LignesRendues++;
                desOrigines |= Ligne(corps, id, LignesRendues, NomDuDistrict(id), Files[id - 1]);
            }
            if (DistrictsReplies > 0) LigneRepliee(corps, DistrictsReplies);
            enteteOrigines.SetActive(desOrigines);
            piedTexte.text = pied;
            RendreDepot();
            RendusEffectues++;
        }

        private void RendreDepot()
        {
            cibleTexte.text = Cible != null ? NomDeBatiment(Cible) : Libelle.De("inspection", "bloc", "aucun bâtiment à vous");
            deposerBouton.interactable = PeutDeposer;
            // ⛔ la ligne PRIX du cadre 33 n'a pas de valeur AVANT le dépôt : aucune route de lecture ne sert le prix, il n'est que dans la réponse du POST (D3).
            if (DernierRapport != null)
            {
                prixRangee.SetActive(true);
                prixTexte.text = Argent.Montant(DernierRapport.cost_resolved, Argent.LocaleCourante);   // des dollars entiers, jamais des centimes
                prixNote.text = Libelle.De("inspection", "bloc", "annoncé par le serveur — rien n’est débité aujourd’hui");
            }
            else if (DerniereErreurDepot != null)
            {
                prixRangee.SetActive(true);
                prixTexte.text = "";
                prixNote.text = Libelle.De("inspection", "bloc", "Le signalement n'a pas été pris.");
            }
            else prixRangee.SetActive(false);
            // ★ le retour de bâton (#34) : figé jusqu'au prochain geste, parce qu'aucune route ne le relit
            bool baton = DernierRapport != null && DernierRapport.backlash_triggered;
            batonTexte.gameObject.SetActive(baton);
            if (baton) batonTexte.text = Libelle.De("inspection", "bloc", "LE RETOUR DE BÂTON — ils ont compris que les signalements venaient de vous");
        }

        private string NomDuDistrict(int id)
        {
            if (Districts != null)
                foreach (DistrictNomDto d in Districts)
                    if (d != null && d.id == id)
                        return !string.IsNullOrEmpty(d.name) ? d.name
                             : !string.IsNullOrEmpty(d.name_canonical) ? d.name_canonical
                             : Quartier(id);
            return Quartier(id);
        }

        private static string NomDeBatiment(BatimentPossedeDto b)
        {
            string enseigne = b.name_i18n != null && b.name_i18n.@params != null ? b.name_i18n.@params.enseigne : null;
            string district = !string.IsNullOrEmpty(b.district_name) ? b.district_name : Quartier(b.district_id);
            return string.IsNullOrEmpty(enseigne)
                ? Libelle.Gabarit("inspection.bloc.un_batiment_de_district", "un bâtiment de {district}", new Dictionary<string, string> { { "district", district } })
                : $"{enseigne} — {district}";
        }

        private void EnTete(Transform parent)
        {
            GameObject l = enteteColonnes = RangDEnTete("EnTete", parent, 2f);
            TextMeshProUGUI Titre(Transform rang, string nom, string mot, float flexible, float fixe)
            {
                TextMeshProUGUI col = Colonne(rang, nom, "", Px(CorpsDuRegistreCss), EncreFaibleDuRegistre, flexible, fixe);
                Dire(col, () => Libelle.De("inspection", "bloc", mot));
                col.fontStyle |= FontStyles.UpperCase;   // la valeur servie est en minuscules
                TitreDeColonne(col);
                return col;
            }
            Titre(l.transform, "Nom", "DISTRICT", 0f, Px(ColonneNomCss));
            Titre(l.transform, "Compte", "N", 0f, Px(ColonneCompteCss));
            Titre(l.transform, "Charge", "CHARGE", 0f, Px(ColonneChargeCss));
            Titre(l.transform, "Regime", "REGIME", 0f, Px(ColonneRegimeCss));
            enteteOrigines = RangDEnTete("EnTeteOrigines", parent, 0f);
            Titre(enteteOrigines.transform, "Origines", "ORIGINES", 1f, 0f);
            enteteOrigines.SetActive(false);
        }

        private static GameObject RangDEnTete(string nom, Transform parent, float hautCss)
        {
            GameObject l = Bloc(nom, parent, true, Px(4f));
            var g = l.GetComponent<HorizontalOrVerticalLayoutGroup>();
            g.childForceExpandWidth = false;
            g.padding = new RectOffset((int)Px(3f), (int)Px(3f), (int)Px(hautCss), (int)Px(3f));
            return l;
        }

        private static void TitreDeColonne(TextMeshProUGUI col)
        {
            col.font = PapiersDePolice.Mono(true);
            col.characterSpacing = 10f;
        }

        /// <summary>R4 : le district qui n'a rien à montrer — une file SERVIE, vide, nominale, sans origine (la règle de `Ligne` : `Origines`).
        /// Sans file (404, panne) ce n'est pas « vide » (TD-1010) : la ligne reste.</summary>
        private static bool Repliable(FileData f) =>
            f != null && f.queue_load == "EMPTY" && f.dispatcher_regime == "NOMINAL" && Origines(f.type_distribution).Length == 0;

        /// <summary>La phrase des districts repliés, après les lignes détaillées. Non touchable : un district absent est vide, rien à déplier.</summary>
        private static void LigneRepliee(Transform parent, int n)
        {
            string phrase = n == NombreDeDistricts
                ? Libelle.Gabarit("inspection.bloc.n_districts_file_vide",
                    "{n, plural, one {# district\u00a0: file vide, régime nominal} other {# districts\u00a0: file vide, régime nominal}}", Params("n", n))
                : Libelle.Gabarit("inspection.bloc.n_autres_districts_file_vide",
                    "{n, plural, one {# autre district\u00a0: file vide, régime nominal} other {# autres districts\u00a0: file vide, régime nominal}}", Params("n", n));
            GameObject r = Bloc("Repli", parent, true, 0f);
            var g = r.GetComponent<HorizontalOrVerticalLayoutGroup>();
            g.childForceExpandWidth = false;
            g.padding = new RectOffset((int)Px(3f), (int)Px(3f), (int)Px(RetraitHautDuRangCss), (int)Px(1f));
            TextMeshProUGUI t = Colonne(r.transform, "Phrase", phrase, Px(CorpsDuRegistreCss), EncreDuRegistre, 1f, 0f);
            t.font = PapiersDePolice.Mono(false);
            t.fontStyle = FontStyles.UpperCase;
            t.alignment = TextAlignmentOptions.TopLeft;
            t.enableWordWrapping = true;
            t.raycastTarget = false;
        }

        /// <summary>Une ligne du registre : le nom, la charge, le régime ; ses origines, s'il y en a, dans un rang FRÈRE `O_{id}` juste après (`L_{id}` garde ses
        /// colonnes en enfants directs). Une ligne SANS file (404 isolé) reste à sa place, éteinte, dans l'ordre des districts.
        /// `rang` : la position RENDUE (à partir de 1), qui seule porte le zébrage. Rend vrai si le rang a des origines.</summary>
        private bool Ligne(Transform parent, int id, int rang, string nom, FileData f)
        {
            GameObject l = Bloc($"L_{id}", parent, true, Px(4f));
            var g = l.GetComponent<HorizontalOrVerticalLayoutGroup>();
            g.childForceExpandWidth = false;
            g.childForceExpandHeight = true;
            g.padding = new RectOffset((int)Px(3f), (int)Px(3f), (int)Px(RetraitHautDuRangCss), (int)Px(1f));
            l.AddComponent<LayoutElement>().minHeight = Px(RangCibleCss);
            bool tendu = f != null && (f.dispatcher_regime == "SURGE" || f.dispatcher_regime == "BACKLOGGED");
            Zebrer(l, rang);

            TMP_FontAsset mono = PapiersDePolice.Mono(false);
            Color encre = f == null ? EncreFaibleDuRegistre : EncreDuRegistre;
            TextMeshProUGUI cNom = Colonne(l.transform, "Nom", nom.ToUpperInvariant(), Px(CorpsDuRegistreCss), encre, 0f, Px(ColonneNomCss));
            TextMeshProUGUI cCompte = Colonne(l.transform, "Compte", f != null && f.queue_load == "EMPTY" ? "0" : "", Px(CorpsDuRegistreCss), encre, 0f, Px(ColonneCompteCss));
            cCompte.font = mono;
            cCompte.alignment = TextAlignmentOptions.TopRight;
            TextMeshProUGUI cCharge = Colonne(l.transform, "Charge", f == null ? "—" : MafiaCleanCity.I18n.MotsDesEnumeres.Dire(MafiaCleanCity.I18n.MotsDesEnumeres.ChargeDeLaFile, f.queue_load), Px(CorpsDuRegistreCss),
                    encre, 0f, Px(ColonneChargeCss));
            TextMeshProUGUI cRegime = Colonne(l.transform, "Regime", f == null ? "—" : MafiaCleanCity.I18n.MotsDesEnumeres.Dire(MafiaCleanCity.I18n.MotsDesEnumeres.Regime, f.dispatcher_regime), Px(CorpsDuRegistreCss),
                    tendu ? RougeDuRegistre : encre, 0f, Px(ColonneRegimeCss));
            // un mot plus long que prévu passe à la ligne dans sa colonne plutôt que de mordre sur la voisine
            cCharge.enableWordWrapping = true;
            cRegime.enableWordWrapping = true;
            foreach (TextMeshProUGUI t in new[] { cNom, cCharge, cRegime })
            {
                t.font = mono;
                t.fontStyle = FontStyles.UpperCase;
                t.alignment = TextAlignmentOptions.TopLeft;
            }
            cNom.characterSpacing = 2f;
            cCharge.characterSpacing = 6f;
            cRegime.characterSpacing = 6f;

            string origines = f == null ? "" : Origines(f.type_distribution);
            if (origines.Length == 0) return false;
            LigneDesOrigines(parent, id, rang, origines);
            return true;
        }

        /// <summary>La seconde ligne d'un rang : les origines sur toute la largeur, même zébrage que leur `L_{id}`, sans retrait vertical.</summary>
        private static void LigneDesOrigines(Transform parent, int id, int rang, string origines)
        {
            GameObject o = Bloc($"O_{id}", parent, true, 0f);
            var g = o.GetComponent<HorizontalOrVerticalLayoutGroup>();
            g.childForceExpandWidth = false;
            g.padding = new RectOffset((int)Px(3f), (int)Px(3f), 0, 0);
            Zebrer(o, rang);
            TextMeshProUGUI t = Colonne(o.transform, "Origines", origines, Px(CorpsDuRegistreCss), EncreDesOrigines, 1f, 0f);
            t.font = PapiersDePolice.Mono(false);
            t.fontStyle = FontStyles.UpperCase;
            t.alignment = TextAlignmentOptions.TopLeft;
            t.enableWordWrapping = true;
        }

        /// <summary>Le zébrage : les bandes du papier listing, une ligne détaillée sur deux (`.lg:nth-child(odd)`) — la position RENDUE, pas l'identifiant du
        /// district (R4 en replie) ni l'index de fratrie (les `O_*` s'intercalent).</summary>
        private static void Zebrer(GameObject bande, int rang)
        {
            if (rang % 2 == 0) return;
            bande.AddComponent<CanvasRenderer>();
            Image zebre = bande.AddComponent<Image>(); zebre.color = ZebrageDuRegistre; zebre.raycastTarget = false;
        }

        /// <summary>Les six origines qui remplissent la file, celles qui sont PRÉSENTES seulement,
        /// chacune avec sa barre de présence (une, deux ou trois cases — jamais un compte). "" quand il n'y en a aucune.</summary>
        private static string Origines(BandesSource b)
        {
            if (b == null) return "";
            var parts = new List<string>(6);
            // les mots du cadre 32 (« PROGRAMMEE », « INDIC », « CASCADE », « FORENSIQUE ») ; les deux autres origines (faux rapport, rapport fondé) n'y sont pas dessinées : leurs mots restent
            Ajouter(parts, "Programmée", b.SCHEDULED);
            Ajouter(parts, "Indic", b.INFORMANT);
            Ajouter(parts, "Faux rapport", b.FALSE_REPORT);
            Ajouter(parts, "Rapport fondé", b.GENUINE_REPORT);
            Ajouter(parts, "Cascade", b.CASCADE);
            Ajouter(parts, "Forensique", b.FORENSIC);
            return string.Join(" · ", parts);
        }

        private static void Ajouter(List<string> parts, string libelle, string bande)
        {
            int r = BandeRang(bande);
            if (r > 0) parts.Add(libelle + " " + new string('▓', r));
        }

        private static int BandeRang(string b) =>
            b == "PREDOMINANT" ? 3 : b == "MANY" ? 2 : b == "SOME" ? 1 : 0;

        // ═══ CONSTRUCTION ═══════════════════════════════════════════════════════════════════════════

        private void Construire()
        {
            RectTransform selfRt = GetComponent<RectTransform>();
            if (selfRt == null) selfRt = gameObject.AddComponent<RectTransform>();
            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,45, le voile,
            // et le LIÈGE du panneau (`circle farthest-corner at 30% 20%`, rayon recalculé à chaque rect) — DÉCLARÉS au catalogue. Il
            // remplace l'aplat `surfaceBase` ; son `Decor/Capteur` garde le bloqueur de raycast que portait cet aplat.
            DecorPose decor = decorPose = DecorDeScene.Poser(transform, DecorsDeScene.Inspection);
            PapiersDePolice.Bords(decor);
            VerticalLayoutGroup v = gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(0, 0,
                                       0,   // le haut : sous la bande de scène (ReserverLaBande, juste dessous)
                                       (int)ShellChrome.BottomInsetPx);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = true;
            // §5.6 du design : la pile commence SOUS max(barre, bande de scène 10 %) ; le papier commence au bord, sans marge (cadre 32).
            DecorDeScene.ReserverLaBande(v, decor, 0f);

            // La page DÉFILE quand elle ne tient pas (registre aux origines sur plusieurs lignes, petit écran) : « DÉPOSER » reste atteignable.
            GameObject defile = new GameObject("Defile", typeof(RectTransform));
            defile.transform.SetParent(transform, false);
            fenetre = (RectTransform)defile.transform;
            defile.AddComponent<RectMask2D>();
            GameObject page = Bloc("Contenu", defile.transform, false, Px(7f));
            contenu = (RectTransform)page.transform;
            contenu.anchorMin = new Vector2(0f, 1f); contenu.anchorMax = new Vector2(1f, 1f); contenu.pivot = new Vector2(0.5f, 1f);
            contenu.offsetMin = Vector2.zero; contenu.offsetMax = Vector2.zero;
            page.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(10f), (int)Px(10f), 0, (int)Px(8f));
            page.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ListeDefilante.Equiper(fenetre, contenu, Hex("#5f4623"));

            // A1 : le registre est le PREMIER objet de l'écran (la maquette n'a ni « LES INSPECTIONS » ni sous-titre : le papier porte « BPD · REGISTRE DE DISPATCH »). Titre et sous-titre restent construits (le texte
            // est écrit par `Rendre`) mais ne se montrent pas.
            TextMeshProUGUI titre = Texte(contenu, "Titre", "", Px(13f), Or,
                                          DesignTokens.Current.hudSerifFont, TextAlignmentOptions.Center);
            Dire(titre, () => Libelle.De("plus", "entree", "LES INSPECTIONS"));
            titre.fontStyle |= FontStyles.UpperCase;
            titre.characterSpacing = 18f;
            titre.gameObject.SetActive(false);
            sousTitre = Texte(contenu, "Sous", Libelle.Gabarit("inspection.bloc.nombrededistricts_districts", "{n} districts", Params("n", NombreDeDistricts)),
                              Px(8.5f), Creme2, DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            sousTitre.gameObject.SetActive(false);

            // le PAPIER : la feuille pleine largeur (déborde des marges de la page), ses rails de perforations, puis en-tête, filet, colonnes, lignes, filet, pied
            GameObject papier = Bloc("Papier", contenu, false, 0f);
            papier.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(8f), (int)Px(8f), (int)Px(9.5f), (int)Px(10f));
            GameObject feuille = new GameObject("Feuille", typeof(RectTransform));
            feuille.transform.SetParent(papier.transform, false);
            feuille.AddComponent<LayoutElement>().ignoreLayout = true;
            RectTransform fr = (RectTransform)feuille.transform;
            fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = new Vector2(-Px(10f), 0f); fr.offsetMax = new Vector2(Px(10f), 0f);
            Image fi = feuille.AddComponent<Image>(); fi.color = Papier; fi.raycastTarget = false;
            Perforations(feuille.transform, true); Perforations(feuille.transform, false);
            // `.tete-l` : le titre du registre à gauche, la date à droite (`justify-content:space-between`).
            GameObject tete = Bloc("Tete", papier.transform, true, 0f);
            TextMeshProUGUI enteteRegistre = Texte(tete.transform, "EnteteRegistre", "", Px(CorpsDuRegistreCss), EncreDuRegistre,
                                                   PapiersDePolice.Mono(true), TextAlignmentOptions.Left);
            Dire(enteteRegistre, () => Libelle.De("inspection", "bloc", "BPD · REGISTRE DE DISPATCH"));
            enteteRegistre.characterSpacing = 14f;
            enteteRegistre.margin = new Vector4(Px(2f), 0f, 0f, Px(5f));
            enteteRegistre.GetComponent<LayoutElement>().preferredWidth = -1f;
            jourDuRegistre = Texte(tete.transform, "Jour", "", Px(CorpsDuRegistreCss), EncreDuRegistre, PapiersDePolice.Mono(true), TextAlignmentOptions.Right);
            jourDuRegistre.characterSpacing = 14f;
            jourDuRegistre.margin = new Vector4(0f, 0f, Px(2f), Px(5f));
            Regle(papier.transform, Px(2f), EncreDuRegistre);
            EnTete(papier.transform);
            filetDesColonnes = Regle(papier.transform, Px(1f), Color.Lerp(Papier, EncreDuRegistre, 0.2f));   // `.cols` : filet fin #1f2a2433
            GameObject c = Bloc("Corps", papier.transform, false, 0f);
            corps = (RectTransform)c.transform;
            Regle(papier.transform, Px(2f), EncreDuRegistre);

            piedTexte = Texte(papier.transform, "Pied", "", Px(CorpsDuRegistreCss), EncreFaibleDuRegistre,
                              PapiersDePolice.Mono(false), TextAlignmentOptions.Center);
            piedTexte.enableWordWrapping = true;
            piedTexte.characterSpacing = 12f;
            piedTexte.lineSpacing = InterligneDuPied;
            piedTexte.margin = new Vector4(0f, Px(6f), 0f, 0f);

            // ── le dépôt (#33) : l'en-tête de scène, puis la fiche punaisée ──
            PapiersDePolice.EnTeteDeLiege(contenu, "CoupFourre", "LE COUP FOURRÉ", "on leur donne un os à ronger", 0f, Px);
            // F7 (juge d'ensemble r1, 08/10) : le dépôt est UNE FICHE de papier (`.depot`, cadre 33 : fond #e8dcc0 → #d6c8a4, encre #2b2622) punaisée sur le liège — et non du texte clair posé
            // sur le liège (2,6 à 3,1:1, sous le seuil de 4,5). Tout le bloc (titre, SUR / PRIX / EFFET, le tampon DÉPOSER, l'avertissement) vit DANS la fiche.
            GameObject fiche = Bloc("Fiche", contenu, false, Px(6f));
            fiche.AddComponent<Image>().color = PapierDeLaFiche;
            fiche.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(12f), (int)Px(12f), (int)Px(16f), (int)Px(12f));
            PapiersDePolice.Epingler(fiche, 0.5f, Px);
            TextMeshProUGUI depotTitre = Texte(fiche.transform, "DepotTitre", "", Px(10f), EncreDeLaFiche,
                                               PapiersDePolice.Mono(true), TextAlignmentOptions.Center);
            Dire(depotTitre, () => Libelle.De("inspection", "bloc", "DÉPOSER UN SIGNALEMENT"));
            depotTitre.fontStyle |= FontStyles.UpperCase;
            depotTitre.characterSpacing = 20f;
            Regle(fiche.transform, Px(1f), Color.Lerp(PapierDeLaFiche, EncreDeLaFiche, 0.2f));
            cibleTexte = LigneDeLaFiche(fiche.transform, "Cible", "");
            Dire(cibleTexte.transform.parent.Find("Libelle").GetComponent<TextMeshProUGUI>(), () => Libelle.De("inspection", "bloc", "SUR"));
            prixTexte = LigneDeLaFiche(fiche.transform, "Prix", "");
            TextMeshProUGUI libPrix = prixTexte.transform.parent.Find("Libelle").GetComponent<TextMeshProUGUI>();
            Dire(libPrix, () => Libelle.De("inspection", "bloc", "PRIX"));
            libPrix.fontStyle |= FontStyles.UpperCase;
            prixRangee = prixTexte.transform.parent.gameObject;
            prixTexte.GetComponent<LayoutElement>().flexibleWidth = 0f;
            prixTexte.GetComponent<LayoutElement>().preferredWidth = -1f;
            prixNote = Texte(prixRangee.transform, "Note", "", Px(7.5f), RougeDuTampon, PapiersDePolice.Italique(), TextAlignmentOptions.Right);
            prixNote.enableWordWrapping = true;
            prixRangee.SetActive(false);
            TextMeshProUGUI effet = LigneDeLaFiche(fiche.transform, "Effet", "");
            Dire(effet, () => Libelle.De("inspection", "bloc", "une entrée de plus dans leur file"));
            TextMeshProUGUI libEffet = effet.transform.parent.Find("Libelle").GetComponent<TextMeshProUGUI>();
            Dire(libEffet, () => Libelle.De("inspection", "bloc", "EFFET"));
            libEffet.fontStyle |= FontStyles.UpperCase;

            var bGo = new GameObject("Deposer", typeof(RectTransform));
            bGo.transform.SetParent(fiche.transform, false);
            // A3 (juge groupé du 07/10, f2) : DÉPOSER est une PLAQUE crème à double filet rouge (cadre 33), angles VIFS
            Image fondBouton = bGo.AddComponent<Image>();
            fondBouton.color = PiedDEcran.PlaqueCreme;
            foreach ((string nom, float retrait) in new[] { ("Filet1", 0f), ("Filet2", 2f) })
            {
                var fgo = new GameObject(nom, typeof(RectTransform));
                fgo.transform.SetParent(bGo.transform, false);
                fgo.AddComponent<LayoutElement>().ignoreLayout = true;
                RectTransform frt = (RectTransform)fgo.transform;
                frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = new Vector2(Px(retrait), Px(retrait)); frt.offsetMax = new Vector2(-Px(retrait), -Px(retrait));
                Image fim = fgo.AddComponent<Image>();
                fim.sprite = ProceduralUI.RoundedRectOutline(1, Px(1f), RougeDuTampon);
                fim.type = Image.Type.Sliced; fim.raycastTarget = false;
                fim.fillCenter = false;   // sans cela le centre étiré du 9-slice bave le filet sur les côtés de la plaque
            }
            deposerBouton = Retour.NouveauBouton(bGo);
            deposerBouton.targetGraphic = fondBouton;
            deposerBouton.interactable = false;
            deposerBouton.onClick.AddListener(Deposer);
            LayoutElement hauteurDuBouton = bGo.AddComponent<LayoutElement>();
            hauteurDuBouton.preferredHeight = Px(34f); hauteurDuBouton.minHeight = Px(34f);
            TextMeshProUGUI libBouton = Texte(bGo.transform, "Lib", "", Px(12f), RougeDuTampon,
                                              PapiersDePolice.Mono(true), TextAlignmentOptions.Center);
            Dire(libBouton, () => Libelle.De("inspection", "bloc", "DÉPOSER"));
            libBouton.fontStyle |= FontStyles.UpperCase;
            libBouton.characterSpacing = 24f;
            RectTransform libRt = (RectTransform)libBouton.transform;
            libRt.anchorMin = Vector2.zero; libRt.anchorMax = Vector2.one;
            libRt.offsetMin = Vector2.zero; libRt.offsetMax = Vector2.zero;

            TextMeshProUGUI avert = Texte(fiche.transform, "Avert", "", Px(8.5f), EncreDeLAvertissement,
                                          PapiersDePolice.Italique(), TextAlignmentOptions.Center);
            Dire(avert, () => "⚠ " + Libelle.De("inspection", "bloc", "au bout de plusieurs, la police se retourne"));
            avert.enableWordWrapping = true;

            // ★ le retour de bâton (#34) : figé jusqu'au prochain geste
            batonTexte = Texte(contenu, "Baton", "", Px(9f), Braise,
                               DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            batonTexte.enableWordWrapping = true;
            batonTexte.gameObject.SetActive(false);

            // l'état vide se dit SUR LE PAPIER (le registre est là, ses lignes n'y sont pas : « tout ou rien »), à l'encre ; A2 : plus d'illustration photographique (aucune dans les cadres 31-35)
            videTexte = Texte(papier.transform, "Vide", "", Px(10f), EncreDuRegistre,
                              DesignTokens.Current.hudSerifFont, TextAlignmentOptions.Center);
            videTexte.enableWordWrapping = true;
            videTexte.gameObject.SetActive(false);
            videTexte.transform.SetSiblingIndex(corps.transform.GetSiblingIndex() + 1);
        }

        /// <summary>`.dep-l` : le libellé en capitales machine dans sa colonne de 44 px, la valeur en serif gras à côté. Rend la VALEUR.</summary>
        private static TextMeshProUGUI LigneDeLaFiche(Transform parent, string nom, string libelle)
        {
            GameObject l = Bloc(nom, parent, true, Px(8f));
            var g = l.GetComponent<HorizontalLayoutGroup>();
            g.childForceExpandWidth = false;
            g.childAlignment = TextAnchor.MiddleLeft;
            TextMeshProUGUI lib = Colonne(l.transform, "Libelle", libelle, Px(7f), EncreDeLAvertissement, 0f, Px(44f));
            lib.font = PapiersDePolice.Mono(false);
            lib.characterSpacing = 16f;
            TextMeshProUGUI valeur = Texte(l.transform, "Valeur", "", Px(10.5f), EncreDeLaFiche, DesignTokens.Current.hudSerifFont);
            valeur.fontStyle = FontStyles.Bold;
            valeur.enableWordWrapping = true;
            return valeur;
        }

        /// <summary>Le liège suit l'état : borné à 400 px CSS quand aucune ligne détaillée n'est rendue (état vide, ou 18 districts repliés) ; sinon il commence avec le papier du registre, à `HautDuRegistreCss` du haut.
        /// La pile suit (`ReserveDeBande`).</summary>
        private void PoserLeSupport()
        {
            if (EtatVide || DistrictsReplies == NombreDeDistricts) { decorPose.FixerLaHauteurDuSupport(DecorsDeScene.HauteurSupportInspectionVideCss); return; }
            float h = ((RectTransform)decorPose.transform).rect.height, e = decorPose.Echelle;
            if (h < 1f || e <= 1e-4f) return;
            decorPose.FixerLaHauteurDuSupport(h / e - DecorsDeScene.HautDuRegistreCss);
        }

        private int? jourEcrit;

        /// <summary>Appelé à chaque `LateUpdate` : le texte ne se relit que si le jour change, ou depuis `Rendre()` (`relire`).</summary>
        private void DaterLeRegistre(bool relire = false)
        {
            int? j = JourServi?.Invoke();
            if (!relire && j == jourEcrit) return;
            jourEcrit = j;
            jourDuRegistre.text = j.HasValue ? Libelle.Gabarit("inspection.bloc.jour_j_value", "JOUR {jour}", Params("jour", j.Value)) : "";
        }

        // le rect n'est résolu qu'après le montage, et l'horloge du shell peut répondre après le rendu
        private void LateUpdate()
        {
            if (RendusEffectues == 0) return;
            PoserLeSupport();
            DaterLeRegistre();
        }

        /// <summary>Un filet du registre : une barre d'encre pleine largeur de la colonne.</summary>
        private static GameObject Regle(Transform parent, float epaisseur, Color encre)
        {
            GameObject go = new GameObject("Regle", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Image im = go.AddComponent<Image>(); im.color = encre; im.raycastTarget = false;
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = le.preferredHeight = epaisseur; le.flexibleHeight = 0f;
            return go;
        }

        private static Sprite spritePerforation;
        /// <summary>`.perf` : un trou (rayon 2,4 → 2,8 px au point 7,8) par tuile de 14 × 16 px CSS, texture à 4 px par px CSS.</summary>
        private static Sprite Perforation()
        {
            if (spritePerforation != null) return spritePerforation;
            const int w = 56, haut = 64;
            var tex = new Texture2D(w, haut, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            var px = new Color[w * haut];
            Color trou = new Color32(0xc9, 0xc6, 0xb8, 255);
            for (int y = 0; y < haut; y++)
                for (int x = 0; x < w; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(28f, haut - 32f));
                    Color c = trou; c.a = Mathf.Clamp01((11.2f - d) / 1.6f);
                    px[y * w + x] = c;
                }
            tex.SetPixels(px); tex.Apply(false, true);
            spritePerforation = Sprite.Create(tex, new Rect(0, 0, w, haut), new Vector2(0.5f, 0.5f), w * 100f / Px(14f), 0, SpriteMeshType.FullRect);
            spritePerforation.hideFlags = HideFlags.HideAndDontSave;
            return spritePerforation;
        }

        private const string NomPerfGauche = "PerfGauche", NomPerfDroite = "PerfDroite";

        private static void Perforations(Transform feuille, bool gauche)
        {
            GameObject go = new GameObject(gauche ? NomPerfGauche : NomPerfDroite, typeof(RectTransform));
            go.transform.SetParent(feuille, false);
            RectTransform rt = (RectTransform)go.transform;
            float bord = gauche ? 0f : 1f;
            rt.anchorMin = new Vector2(bord, 0f); rt.anchorMax = new Vector2(bord, 1f);
            rt.pivot = new Vector2(bord, 0.5f);
            rt.sizeDelta = new Vector2(Px(14f), 0f); rt.anchoredPosition = Vector2.zero;
            Image im = go.AddComponent<Image>(); im.sprite = Perforation(); im.type = Image.Type.Tiled; im.raycastTarget = false;
            // le pointillé de marge (`border-right: 1px dashed #b9b6a8`), côté intérieur du rail
            GameObject t = new GameObject("Pointille", typeof(RectTransform));
            t.transform.SetParent(go.transform, false);
            RectTransform tr = (RectTransform)t.transform;
            tr.anchorMin = new Vector2(1f - bord, 0f); tr.anchorMax = new Vector2(1f - bord, 1f);
            tr.pivot = new Vector2(1f - bord, 0.5f);
            tr.sizeDelta = new Vector2((int)Px(1f), 0f); tr.anchoredPosition = Vector2.zero;
            Image ti = t.AddComponent<Image>();
            ti.sprite = ProceduralUI.TuileTirets((int)Px(3f), (int)Px(3f), (int)Px(1f), new Color32(0xb9, 0xb6, 0xa8, 255), true);
            ti.type = Image.Type.Tiled; ti.raycastTarget = false;
        }

        private static void Espace(Transform parent, float largeur)
        {
            var go = new GameObject("Espace", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredWidth = largeur; le.minWidth = largeur; le.flexibleWidth = 0f;
        }

        private static TextMeshProUGUI Colonne(Transform parent, string nom, string valeur, float taille,
            Color couleur, float flexible, float fixe)
        {
            TextMeshProUGUI t = Texte(parent, nom, valeur, taille, couleur, DesignTokens.Current.primaryFont);
            LayoutElement le = t.GetComponent<LayoutElement>();
            le.flexibleWidth = flexible;
            le.preferredWidth = fixe;
            le.minWidth = fixe;
            t.overflowMode = TextOverflowModes.Overflow;   // un nom entier, jamais « HAUTES-MA… » (`white-space:nowrap`, sans ellipse)
            return t;
        }

        private static GameObject Bloc(string nom, Transform parent, bool horizontal, float espace)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            HorizontalOrVerticalLayoutGroup g = horizontal
                ? (HorizontalOrVerticalLayoutGroup)go.AddComponent<HorizontalLayoutGroup>()
                : go.AddComponent<VerticalLayoutGroup>();
            g.spacing = espace;
            g.childControlWidth = true;
            g.childControlHeight = true;
            g.childForceExpandWidth = true;
            g.childForceExpandHeight = false;
            return go;
        }

        private static TextMeshProUGUI Texte(Transform parent, string nom, string valeur, float taille,
            Color couleur, TMP_FontAsset police, TextAlignmentOptions alignement = TextAlignmentOptions.Left)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = police;
            t.fontSize = taille;
            t.color = couleur;
            t.text = valeur;
            t.alignment = alignement;
            t.enableWordWrapping = false;
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            return t;
        }
    }

    /// <summary>La matière commune aux deux écrans de la police (⑮, ⑰ ; cadres 31-33) : polices machine et italique, punaise et ombre
    /// d'une fiche, en-tête du tableau de liège, ombre intérieure du liège. Ici et non dans `ShellContracts` : rien d'autre ne s'en sert.</summary>
    internal static class PapiersDePolice
    {
        private static TMP_FontAsset mono, monoGras, italique;

        /// <summary>Liberation Mono : la police que la maquette rend réellement pour `"Courier New"` (fontconfig).</summary>
        public static TMP_FontAsset Mono(bool gras)
        {
            if (gras) return monoGras != null ? monoGras : (monoGras = Charger("Fonts/LiberationMono-Bold", DesignTokens.Current.primaryFont));
            if (mono != null) return mono;
            mono = Charger("Fonts/LiberationMono-Regular", DesignTokens.Current.primaryFont);
            // le listing de la maquette est « plein » : le SDF rend le Courier plus maigre et grisé que le navigateur
            if (mono != DesignTokens.Current.primaryFont) mono.material.SetFloat(ShaderUtilities.ID_FaceDilate, GrasseurDuListing);
            return mono;
        }

        private const float GrasseurDuListing = 0.1f;
        /// <summary>`box-shadow: 0 4px 10px #0009` de `.fiche-p` / `.depot`.</summary>
        private const float ChuteDeLOmbreCss = 4f, FlouDeLOmbreCss = 10f, AlphaDeLOmbre = 0.6f;
        /// <summary>L'interligne du titre et du sous-titre du liège (centièmes d'em) : 62 px de ligne à ligne pour le titre de ⑰.</summary>
        private const float InterligneDuTitre = 40f;

        public static TMP_FontAsset Italique()
        {
            if (italique != null) return italique;
            return italique = Charger("Fonts/DejaVuSerif-Italic", DesignTokens.Current.hudSerifFont);
        }

        private static TMP_FontAsset Charger(string chemin, TMP_FontAsset repli)
        {
            Font source = Resources.Load<Font>(chemin);
            TMP_FontAsset police = source != null ? TMP_FontAsset.CreateFontAsset(source) : null;
            if (police == null) { Debug.LogWarning($"[police] « {chemin} » introuvable : repli sur la police du thème."); return repli; }
            police.name = chemin;
            // un signe absent (« ⚠ », un nom en écriture non latine) se rend par la police du thème et ses replis
            police.fallbackFontAssetTable = new List<TMP_FontAsset> { DesignTokens.Current.primaryFont };
            return police;
        }

        private static Sprite spriteOmbre;

        /// <summary>L'ombre CSS d'un rectangle : la boîte descendue de `chute`, floutée en gaussienne (σ = flou / 2), et DÉCOUPÉE hors de la boîte d'origine
        /// (une `box-shadow` ne transparaît pas sous son élément). Découpe en 9 : `flou` à gauche et à droite, `flou − chute` en haut, `flou + chute` en bas.</summary>
        private static Sprite OmbrePortee(int flou, int chute)
        {
            if (spriteOmbre != null) return spriteOmbre;
            int coin = flou, boite = 2 * coin + 2, d = boite + 2 * flou;
            float sigma = flou * 0.5f;
            // l'opacité CSS est composée en sRGB, Unity compose en linéaire : traduite une fois par palier
            const int paliers = 32;
            var lin = new float[paliers + 1];
            for (int i = 0; i <= paliers; i++) lin[i] = ProceduralUI.AlphaVoileSurFondQuelconque(Color.black, AlphaDeLOmbre * i / paliers, out _);
            var px = new Color[d * d];
            float x0 = flou, x1 = flou + boite, y0 = flou + chute, y1 = y0 + boite;   // la boîte, y compté depuis le bas de la texture
            for (int y = 0; y < d; y++)
                for (int x = 0; x < d; x++)
                {
                    float cx = x + 0.5f, cy = y + 0.5f;
                    if (cx > x0 && cx < x1 && cy > y0 && cy < y1) continue;
                    float couvert = (Repartition((cx - x0) / sigma) - Repartition((cx - x1) / sigma))
                                  * (Repartition((cy - (y0 - chute)) / sigma) - Repartition((cy - (y1 - chute)) / sigma));
                    float p = Mathf.Clamp01(couvert) * paliers;
                    int i = Mathf.Min((int)p, paliers - 1);
                    px[y * d + x] = new Color(0f, 0f, 0f, Mathf.Lerp(lin[i], lin[i + 1], p - i));
                }
            var tex = new Texture2D(d, d, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            tex.SetPixels(px); tex.Apply(false, true);
            spriteOmbre = Sprite.Create(tex, new Rect(0, 0, d, d), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                                        new Vector4(flou + coin, flou + chute + coin, flou + coin, flou - chute + coin));
            spriteOmbre.hideFlags = HideFlags.HideAndDontSave;
            return spriteOmbre;
        }

        /// <summary>La fonction de répartition de la loi normale (approximation logistique, erreur &lt; 0,01).</summary>
        private static float Repartition(float z) => 1f / (1f + Mathf.Exp(-1.702f * z));

        private static Image Calque(Transform parent, string nom)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.AddComponent<LayoutElement>().ignoreLayout = true;
            Image im = go.AddComponent<Image>();
            im.raycastTarget = false;
            return im;
        }

        /// <summary>Une fiche PUNAISÉE : `transform: rotate(-.5deg)`, `box-shadow: 0 4px 10px #0009` (ombre PORTÉE vers le bas), la punaise rouge au centre du haut.
        /// À appeler AVANT d'ajouter le contenu (l'ombre, vide sous la fiche, est le premier enfant).</summary>
        public static void Epingler(GameObject fiche, float degres, System.Func<float, float> px)
        {
            fiche.transform.localRotation = Quaternion.Euler(0f, 0f, degres);
            Image ombre = Calque(fiche.transform, "Ombre");
            int flou = (int)px(FlouDeLOmbreCss), chute = (int)px(ChuteDeLOmbreCss);
            ombre.sprite = OmbrePortee(flou, chute);
            ombre.type = Image.Type.Sliced;
            ombre.fillCenter = false;
            RectTransform o = (RectTransform)ombre.transform;
            o.anchorMin = Vector2.zero; o.anchorMax = Vector2.one;
            o.offsetMin = new Vector2(-flou, -flou - chute); o.offsetMax = new Vector2(flou, flou - chute);

            Image punaise = Calque(fiche.transform, "Punaise");
            int d = (int)px(10f);
            punaise.sprite = ProceduralUI.DisqueAFoyer(d, new Vector2(0.35f, 0.30f),
                new[] { (0f, (Color)new Color32(0xff, 0x8a, 0x70, 255)), (1f, (Color)new Color32(0x8a, 0x2a, 0x18, 255)) }, 0f, Color.clear);
            RectTransform p = (RectTransform)punaise.transform;
            p.anchorMin = new Vector2(0.5f, 1f); p.anchorMax = new Vector2(0.5f, 1f); p.pivot = new Vector2(0.5f, 1f);
            p.sizeDelta = new Vector2(d, d); p.anchoredPosition = new Vector2(0f, -px(4f));
        }

        /// <summary>`.entete-cork` : le titre crème en serif gras espacé, le sous-titre en italique à droite, un filet dessous.
        /// `largeurDuTitreCss` &gt; 0 : le titre passe à la ligne dans cette largeur (cadre 31) ; 0 : sa largeur propre.
        /// Rend le SOUS-TITRE.</summary>
        public static TextMeshProUGUI EnTeteDeLiege(Transform parent, string nom, string titre, string sousTitre, float largeurDuTitreCss, System.Func<float, float> px)
        {
            GameObject bloc = new GameObject(nom, typeof(RectTransform));
            bloc.transform.SetParent(parent, false);
            VerticalLayoutGroup v = bloc.AddComponent<VerticalLayoutGroup>();
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.padding = new RectOffset((int)px(2f), (int)px(2f), (int)px(5f), 0);
            v.spacing = px(4f);

            GameObject rang = new GameObject("Rang", typeof(RectTransform));
            rang.transform.SetParent(bloc.transform, false);
            HorizontalLayoutGroup h = rang.AddComponent<HorizontalLayoutGroup>();
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.spacing = px(8f);

            TextMeshProUGUI t = Ecrit(rang.transform, "Titre", titre, px(11f), new Color32(0xf3, 0xea, 0xd6, 255), DesignTokens.Current.hudSerifFont);
            t.fontStyle = FontStyles.Bold;
            t.characterSpacing = 22f;
            t.lineSpacing = InterligneDuTitre;
            if (largeurDuTitreCss > 0f) t.gameObject.AddComponent<LayoutElement>().preferredWidth = px(largeurDuTitreCss);
            else t.enableWordWrapping = false;
            TextMeshProUGUI s = Ecrit(rang.transform, "Sous", sousTitre, px(8f), new Color32(0xe8, 0xd9, 0xbb, 255), Italique());
            s.lineSpacing = InterligneDuTitre;
            LayoutElement ls = s.gameObject.AddComponent<LayoutElement>();
            ls.preferredWidth = 0f; ls.flexibleWidth = 1f;
            s.alignment = largeurDuTitreCss > 0f ? TextAlignmentOptions.Left : TextAlignmentOptions.Right;

            GameObject f = new GameObject("Filet", typeof(RectTransform));
            f.transform.SetParent(bloc.transform, false);
            Image filet = f.AddComponent<Image>();
            filet.color = new Color32(0x5a, 0x44, 0x22, 255);   // #3a2a1244 sur le liège, rendu opaque
            filet.raycastTarget = false;
            LayoutElement lf = f.AddComponent<LayoutElement>();
            lf.minHeight = px(1f); lf.preferredHeight = px(1f);
            return s;
        }

        private static TextMeshProUGUI Ecrit(Transform parent, string nom, string valeur, float taille, Color couleur, TMP_FontAsset police)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.font = police; t.fontSize = taille; t.color = couleur; t.text = valeur;
            t.enableWordWrapping = true;
            return t;
        }

        /// <summary>`.corkboard{border-top:6px solid #3a2a12; box-shadow: inset 0 0 60px #00000055}` : le liseré et l'ombre intérieure du liège,
        /// posés sur `Decor/Support` (le décor commun n'est pas modifié).</summary>
        public static void Bords(DecorPose decor)
        {
            if (decor == null || decor.Support == null) return;
            Image v = Calque(decor.Support, "Vignette");
            v.sprite = ProceduralUI.LueurInterne(Mathf.RoundToInt(60f * 1280f / 300f), new Color(0f, 0f, 0f, 0x55 / 255f), new Color32(0x6b, 0x4f, 0x28, 255));
            v.type = Image.Type.Sliced;
            RectTransform r = (RectTransform)v.transform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            Image bois = Calque(decor.Support, "Lisere");
            bois.color = new Color32(0x3a, 0x2a, 0x12, 255);
            RectTransform b = (RectTransform)bois.transform;
            b.anchorMin = new Vector2(0f, 1f); b.anchorMax = Vector2.one; b.pivot = new Vector2(0.5f, 1f);
            b.sizeDelta = new Vector2(0f, 6f * 1280f / 300f); b.anchoredPosition = Vector2.zero;
        }
    }
}
