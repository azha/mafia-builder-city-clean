using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.CityMap;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using TMPro;

namespace MafiaCleanCity.Operational.Selling
{
    // ㉟ LA VENTE — « les points de vente ».
    //
    // ⛔⛔ LE PLUS GROS TROU MESURÉ DU CORPUS : on cuit, on convoie, on se fait arrêter — et AUCUN
    // écran ne permettait de vendre. C'est le bout de la chaîne, là où l'argent rentre.
    //
    // MATIÈRE — les valeurs de sim sont des BANDES ; la caisse sert AUSSI son montant exact (`float_cents`, P6), écrit dans la fiche :
    // · la marchandise en pastille (`substance`) · la caisse en JAUGE À CRANS (`cash_band`) ·
    // · la marge en QUATRE TRAITS (`margin_band`) · l'activité en état (`activity_band`).
    // ⚠️ La jauge est à CRANS et pas continue, et ce n'est pas un choix graphique : les paliers du
    // back sont DISCRETS (NONE|LOW|MODERATE|HIGH|FULL). *Une barre continue mentirait sur la
    // précision de la donnée* — le palier reste le palier, le montant s'écrit à côté, en chiffres.
    //
    // ⛔⛔ ÉNONCÉ PÉRIMÉ, RETIRÉ LE 2026-09-07. Ce bloc affirmait que la table des planques
    // n'avait aucun écrivain de production. Re-mesuré dans le back : le don de bienvenue en crée
    // une pour tout joueur neuf. L'affirmation ne trompait pas un lecteur — elle ÉTEIGNAIT LE
    // SEUL GESTE DE L'ÉCRAN, sur trois fichiers à la fois.
    // CORRIGÉ : l'écran découvre maintenant une planque par le parcours joueur documenté par le
    // backend (`world/districts` puis `city/district/:id/stash`), transmet son `safehouse_id` au
    // POST de collecte, puis recharge les bandes. La caisse peut donc réellement redescendre.
    //
    // ⚠️ MAQUETTE NON RATIFIÉE au 2026-09-02 (juge-données ✗, ratification user ✗) — cet écran est
    // bâti sur la SURFACE MESURÉE, pas sur un dessin approuvé. À re-confronter à la maquette dès
    // qu'elle est ratifiée.
    // ⛔ NON REVU — jalon 2026-09-05.
    public class SellingScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        public DealerDto[] Dealers { get; private set; }
        public bool EtatVide { get; private set; }
        /// <summary>⛔ LE SEUL PRÉDICAT HONNÊTE POUR UNE CAPTURE. Attendre qu'un CHAMP arrive
        /// n'est pas attendre que l'écran soit DESSINÉ : ㉓ enchaîne trois requêtes, et guetter la
        /// première faisait capturer DEUX requêtes trop tôt — image vide, test vert. ⑰ battait
        /// entre 23 et 3 éléments d'un run à l'autre pour la même raison, une requête d'avance.
        /// ⇒ Ce compteur monte à la FIN de `Rendre()`. C'est une propriété structurelle : elle ne
        /// dépend d'aucun champ, d'aucun ordre de requêtes, et elle survivra à l'ajout d'un appel.</summary>
        public int RendusEffectues { get; private set; }
        public int CollectTentatives { get; private set; }
        public int CollectReussites { get; private set; }
        public string SafehouseId { get; private set; }
        public bool RecherchePlanqueTerminee { get; private set; }
        public string DerniereErreur { get; private set; }
        /// <summary>B3 — les bâtiments servis (`me/buildings`) ; null tant que non lus.</summary>
        public BatimentPossedeDto[] Possedes { get; private set; }
        public int PosteTentatives { get; private set; }
        public int AchatTentatives { get; private set; }
        public ActionOutcome DernierGeste { get; private set; }
        /// <summary>La carte choisie (cadres 108/109, `.dl.pris`), ou null : la fiche et le geste RAMASSER ne naissent que d'elle.</summary>
        public string DealerChoisi { get; private set; }

        private const float K = 1280f / 300f;
        private static float Px(float cssPx) => cssPx * K;

        private static Color Creme => DesignTokens.Current.hudCreme;
        private static Color Creme2 => DesignTokens.Current.hudCremeSecondary;
        private static Color Or => DesignTokens.Current.hudMoneyUnderlineGold;
        private static Color OrVif => DesignTokens.Current.hudMoneyGold;
        private static Color Danger => DesignTokens.Current.accentDanger;
        private static Color Panneau => DesignTokens.Current.lieutenantMedallionOuter;   // #111823 par le jeton à 3/255 (garde Palette, comme ㊵)
        private static Color Froid => DesignTokens.Current.onSurfaceSecondary;           // #8a979c : le registre des FAITS (lieu, coin, marge, compteurs)

        private static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString(h, out Color c);
            return c;
        }

        private SellingClient client;
        private WorldApiClient world;
        private CityProjectionsClient projections;
        private BuildingCardClient gestes;            // B3 — l'achat et le poste de dealer passent par son `Post` (erreur lisible, clé servie)
        private MesBatimentsClient mesBatiments;      // B3 — le lecteur unique de `me/buildings`
        private string token;
        private bool initialise;
        private Transform mountParent;
        private RectTransform rangees;
        private GameObject boite;
        private TextMeshProUGUI videTexte;
        private RectTransform compteurs;
        private UnityEngine.UI.Image videIllustration;
        private TextMeshProUGUI actionTexte;
        private RectTransform fiche;   // `.pann` de la carte choisie
        private RectTransform pied;    // `.pied` : le geste de la carte choisie

        private void Awake() => Init();

        private void Init()
        {
            if (initialise) return;
            initialise = true;
            client = new SellingClient { BaseUrl = baseUrl };
            world = new WorldApiClient { BaseUrl = baseUrl };
            projections = new CityProjectionsClient { BaseUrl = baseUrl };
            gestes = new BuildingCardClient { BaseUrl = baseUrl };
            mesBatiments = new MesBatimentsClient { BaseUrl = baseUrl };
            Construire();
        }

        /// <summary>Repointe ensemble les trois clients qui composent le parcours. Utile au build
        /// configuré comme aux tests qui visent la stack locale.</summary>
        public void SetBaseUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            baseUrl = url;
            Init();
            client.BaseUrl = url;
            world.BaseUrl = url;
            projections.BaseUrl = url;
            gestes.BaseUrl = url;
            mesBatiments.BaseUrl = url;
        }

        /// <summary>⛔ CE CONTRÔLEUR NE SE PLACE PLUS LUI-MÊME, ET C'EST UNE DÉCISION MESURÉE.
        /// Deux tentatives ont échoué avant celle-ci, chacune réfutée par le diagnostic imprimé
        /// dans la capture :
        ///   · placement dans `SetMountParent` → `frere=1/8`, `rect=1280x960` : le shell re-parente
        ///     APRÈS le setter, donc tout ce qu'on y pose est écrasé ;
        ///   · placement dans `Start()`        → `frere=3/8`, `rect=1280x960` : le rang bouge, la
        ///     taille NON — donc ce n'est pas l'ordre qui décide, c'est le CONTENEUR qui gouverne
        ///     la taille de ses enfants.
        /// ⇒ Forcer des ancres contre un conteneur qui contrôle ses enfants ne peut pas marcher :
        /// il les recalcule à chaque passe de mise en page. *Se battre contre le système de layout
        /// est toujours une erreur de couche.* L'écran ACCEPTE donc le rect que le shell lui donne
        /// et se dessine dedans — c'est au shell de décider de la place d'un locataire, pas au
        /// locataire de se l'arroger.
        /// ⚠️ CONSÉQUENCE ASSUMÉE, écrite plutôt que masquée : monté en surimpression, cet écran
        /// occupe la BANDE que le shell lui alloue (1280x960), pas le plein cadre. Tant qu'il n'a
        /// pas d'entrée de navigation propre — les quatre onglets sont pris — c'est le meilleur
        /// état vérifiable : il rend, il est lisible, et il ne prétend pas être ailleurs.</summary>
        public void SetMountParent(Transform parent)
        {
            mountParent = parent;
            Init();
            // ⛔ LES ANCRES SONT LE TRAVAIL DE L'ÉCRAN, ET LES RETIRER A ÉTÉ UNE SUR-CORRECTION.
            // Mesuré dans les deux sens : AVEC elles `rect=1280x960` (la taille réelle du
            // `ContentSlot`), SANS elles `rect=100x100` — la taille par défaut d'un RectTransform
            // neuf — et l'écran ne dessine plus rien du tout.
            // ⇒ Ce que la mesure précédente disait vraiment n'était pas « le placement appartient
            // au shell », c'était « le shell alloue 960 de haut, pas le plein cadre ». J'ai conclu
            // d'un rect qui ne changeait pas qu'il ne fallait rien poser, alors qu'il ne changeait
            // pas parce qu'il était DÉJÀ correct. *Un chiffre stable entre deux essais ne dit pas
            // que le geste est inutile : il peut dire qu'il a marché les deux fois.*
            RectTransform rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            // ⛔⛔ ET L'ORDRE DE FRATRIE DÉCIDE DE CE QU'ON VOIT. Mesuré le 2026-09-02 sur deux
            // captures : `rect=1280x960`, `frere=1/8` — l'écran était de la BONNE taille, au BON
            // endroit, sous le BON canvas, et SIX frères se dessinaient par-dessus. La capture
            // montrait la carte de la ville, l'autonomie et le dock ; l'écran, nulle part.
            // ⇒ Un locataire monté en surimpression doit être le DERNIER enfant, sinon il est
            // rendu dessous. C'est une propriété STRUCTURELLE — elle ne dépend d'aucun pixel,
            // d'aucune résolution, d'aucune couleur — et c'est la seule classe de garde qui ait
            // fermé ce genre de défaut ici.
            transform.SetAsLastSibling();
        }


        /// <summary>⛔⛔ CE HOOK-CI EST LE BON, ET LES DEUX PRÉCÉDENTS ÉTAIENT DÉCORATIFS.
        /// Lu dans le corps du shell (`AppShell.ConstruireLocataire`), pas déduit :
        ///   1. `host = new GameObject(...)`      — créé à la racine, SANS parent
        ///   2. `host.transform.SetParent(slot)`  — le parent change ICI
        ///   3. `host.AddComponent&lt;T&gt;()`         — le composant naît APRÈS
        ///   4. `tenant.SetMountParent(slot)`     — puis `SetToken`, même frame
        /// ⇒ `OnTransformParentChanged` ne pouvait JAMAIS tirer : au moment du re-parentage,
        /// ce composant n'existait pas. Un dispositif qui nomme un mécanisme réel et ne
        /// s'exécute jamais — et il a survécu deux runs en passant pour un correctif, parce que
        /// six écrans sur sept étaient déjà derniers SANS lui.
        /// ⇒ Et poser l'ordre en (4) ne suffit pas non plus : la mesure dit `frère 6 sur 11`,
        /// donc des frères s'ajoutent APRÈS la fenêtre synchrone du montage.
        /// ⇒ `Start()` s'exécute à la frame SUIVANTE — après tout ce que le shell fait en
        /// synchrone. C'est le premier instant où « être dernier » est stable.
        /// ★ La leçon vaut plus que la ligne : *avant d'écrire un hook, lire le CORPS de ce qui
        /// l'appelle, et se demander si l'événement qu'il observe peut seulement se produire.*</summary>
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

        /// <summary>Crochet de test (patron `RendrePourTest`) : pose les dealers, les bâtiments possédés et la planque FABRIQUÉS, puis appelle le
        /// MÊME `Rendre()` que `Charger()`, sans réseau ni jeton. Avec une planque et une caisse non vide, « RAMASSER » (:441) est pressable ;
        /// avec un point de vente possédé sans dealer, « Poster un dealer » (`BoutonDeGeste`, :503) naît. Ne prouve jamais que le back sert ces corps.</summary>
        public void RendrePourTest(DealerDto[] dealers, BatimentPossedeDto[] possedes, string planque, string prixDuPointDeVenteCents = null)
        {
            Init();
            PrixDuPointDeVenteCents = prixDuPointDeVenteCents;
            Dealers = dealers;
            Possedes = possedes;
            SafehouseId = planque;
            Rendre();
        }

        /// <summary>Le prix SERVI d'un coin de vente dans le quartier d'achat (centimes), ou null : le geste ne dit alors aucun montant.</summary>
        public string PrixDuPointDeVenteCents { get; private set; }

        /// <summary>Le prix se dit AVANT le geste : lu seulement quand l'achat va être offert (aucun coin de vente possédé).</summary>
        private IEnumerator LireLePrixDuPointDeVente()
        {
            PrixDuPointDeVenteCents = null;
            int quartier = PointsDeVente.AucunPointDeVente(Possedes) ? PointsDeVente.QuartierDAchat(Possedes) : -1;
            if (quartier <= 0) yield break;
            yield return projections.Interior(quartier, token,
                d => PrixDuPointDeVenteCents = AchatDuLocal.PrixServi(d, PointsDeVente.TypePointDeVente), _ => { });
        }

        private IEnumerator Charger(string bearer)
        {
            DerniereErreur = null;
            yield return client.ListDealers(bearer, d => Dealers = d,
                                            (c, m) => DerniereErreur = $"{c}: {m}");
            if (Dealers != null)
                yield return TrouverPlanque(bearer);
            yield return mesBatiments.Lire(bearer, b => Possedes = b, (c, m) => Debug.LogWarning($"[㉟] me/buildings indisponible : {c} {m}"));
            yield return LireLePrixDuPointDeVente();
            if (this == null) yield break;
            Rendre();
        }

        /// <summary>B3 — relit ce qu'un geste a changé (dealers, bâtiments), sans refaire la recherche de planque.</summary>
        private IEnumerator Recharger()
        {
            yield return client.ListDealers(token, d => Dealers = d, (c, m) => DerniereErreur = $"{c}: {m}");
            yield return mesBatiments.Lire(token, b => Possedes = b, (c, m) => Debug.LogWarning($"[㉟] me/buildings indisponible : {c} {m}"));
            Rendre();
        }

        /// <summary>B3 — poster un dealer sur un point de vente possédé qui n'en a pas ; la tuile couverte est son propre bloc
        /// (`PointsDeVente`). Le refus se dit par la clé servie (`LigneDAction`), jamais par le message de développeur.</summary>
        public IEnumerator PosterUnDealer(BatimentPossedeDto pointDeVente)
        {
            if (pointDeVente == null || string.IsNullOrEmpty(token)) yield break;
            PosteTentatives++;
            ActionOutcome resultat = null;
            yield return gestes.PosterUnDealer(pointDeVente.building, pointDeVente.block_id, token, o => resultat = o);
            if (this == null) yield break;
            DernierGeste = resultat;
            Dire(BuildingCardController.LigneDAction(resultat,
                MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.un_dealer_tient_ce_point_de_vente", "Un dealer tient ce coin de vente."),
                MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.le_dealer_n_a_pas_ete_poste", "Le poste n’a pas pu être pourvu")));
            if (resultat != null && resultat.Ok) yield return Recharger();
        }

        /// <summary>B3 — acheter un point de vente sur un bloc libre du quartier du joueur. Offert SEULEMENT quand il n'en possède
        /// aucun ; le geste dit AVANT ce qu'il coûte (argent, décision de structure, puis l'ouverture depuis la fiche).</summary>
        public IEnumerator AcheterUnPointDeVente()
        {
            if (string.IsNullOrEmpty(token)) yield break;
            int quartier = PointsDeVente.QuartierDAchat(Possedes);
            DistrictInteriorDto interieur = null;
            if (quartier > 0) yield return projections.Interior(quartier, token, d => interieur = d, _ => { });
            if (this == null) yield break;
            int bloc = PointsDeVente.BlocLibre(interieur, Possedes);
            if (bloc < 0)
            {
                Dire(MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.aucun_bloc_libre_dans_votre_quartier", "Aucun bloc libre dans votre quartier."));
                yield break;
            }
            AchatTentatives++;
            ActionOutcome resultat = null;
            yield return gestes.AcheterBatiment(bloc, PointsDeVente.TypePointDeVente, token, o => resultat = o);
            if (this == null) yield break;
            DernierGeste = resultat;
            if (resultat != null && resultat.Ok) RelectureDuPortefeuille.Demander();
            Dire(BuildingCardController.LigneDAction(resultat,
                MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.point_de_vente_achete_ouvrez_le_depuis_sa_fiche", "Coin de vente acheté. Reste à l’ouvrir, depuis sa fiche."),
                MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.l_achat_n_a_pas_abouti", "L’achat n’a pas abouti")));
            if (resultat != null && resultat.Ok) yield return Recharger();
        }

        /// <summary>Découvre la première planque possédée sans id de test ni district codé en dur.
        /// Le backend ne fournit aujourd'hui qu'une projection par district : on parcourt donc la
        /// liste publique du monde dans son ordre stable et on s'arrête au premier résultat.</summary>
        private IEnumerator TrouverPlanque(string bearer)
        {
            SafehouseId = null;
            RecherchePlanqueTerminee = false;
            List<DistrictDto> districts = null;
            string worldError = null;
            yield return world.GetDistricts(d => districts = d, e => worldError = e);

            if (districts != null)
            {
                foreach (DistrictDto district in districts)
                {
                    StashDto stash = null;
                    yield return projections.Stash(district.id, bearer, s => stash = s, _ => { });
                    if (stash?.safehouses == null || stash.safehouses.Length == 0) continue;
                    SafehouseDto candidate = stash.safehouses[0];
                    if (candidate == null || string.IsNullOrEmpty(candidate.safehouse_id)) continue;
                    SafehouseId = candidate.safehouse_id;
                    break;
                }
            }

            RecherchePlanqueTerminee = true;
            if (string.IsNullOrEmpty(SafehouseId) && !string.IsNullOrEmpty(worldError))
                DerniereErreur = worldError;
        }

        /// <summary>Le prénom servi d'un dealer de la liste lue, ou null (jamais une valeur par défaut : la forme SANS nom existe).</summary>
        private string PrenomDuDealer(string dealerId)
        {
            if (Dealers == null) return null;
            foreach (DealerDto d in Dealers)
                if (d != null && d.dealer == dealerId) return d.Prenom;
            return null;
        }

        /// <summary>Ramasse toute la caisse du dealer vers la planque découverte, puis relit les
        /// bandes afin que l'écran montre le résultat de la mutation plutôt qu'un succès optimiste.</summary>
        public IEnumerator Collecter(string dealerId)
        {
            if (string.IsNullOrEmpty(dealerId) || string.IsNullOrEmpty(SafehouseId) || string.IsNullOrEmpty(token))
            {
                string sansPlanque = MafiaCleanCity.I18n.Libelle.Gabarit("vente.refus.collecte_impossible_aucune_planque", "Collecte impossible\u00a0: vous n\u2019avez aucune planque.");
                DerniereErreur = sansPlanque;
                Dire(sansPlanque);
                yield break;
            }

            CollectTentatives++;
            CollectData resultat = null;
            long code = 0;
            yield return client.Collect(dealerId, SafehouseId, token,
                d => resultat = d, (c, _) => code = c);

            if (resultat == null)
            {
                // table 67 (26/09) : la phrase SERVIE du refus d'abord ; les phrases fixes par code ne sont plus qu'un repli
                // garde de classe des refus : la phrase montrée est écrite dans une LOCALE — `DerniereErreur` porte aussi le
                // message technique de `ListDealers`, et un texte joueur ne le lit jamais
                // COLLECTE (07/10) : sans phrase servie, la phrase PAR CODE (`SELLING_SAFEHOUSE_FULL`, `SELLING_CASH_EMPTY`, tables 75 n° 3-4) —
                // le statut ne suffit pas, trois codes partagent le 409 ; tout le reste (un 409 sans code spécifique compris) dit la table 85
                // n° 7. Le prénom est celui de la LISTE servie (`name_i18n.params.prenom`, TD-757 : il était déclaré `string` et n'arrivait jamais) :
                // « La caisse de Dov est vide. » ; sans prénom servi, la forme SANS nom.
                // m1 : la phrase AVEC prénom gagne quand le prénom est connu (la servie `error.selling.cash_empty` est sans nom), puis la servie.
                // n1 : un 409 générique (déjà réessayé) dit la n° 7, la servie est sautée.
                string phrase = MafiaCleanCity.I18n.CollecteMots.PhraseFinaleDeRefus(client.DernierCodeDeRefus, client.DernierePhraseDeRefus, PrenomDuDealer(dealerId));
                DerniereErreur = phrase;
                Dire(phrase);
                yield break;
            }

            CollectReussites++;
            DerniereErreur = null;
            // COLLECTE : « Ramassé : une grosse somme. Encore chez Dov : une petite somme. » (table 75 n° 1-2) ; un back antérieur au lot
            // ne sert pas les bandes ⇒ la phrase d'avant, SANS clé (table 85 : un libellé orphelin dès le câblage de la 75).
            string phraseDeSucces = MafiaCleanCity.I18n.CollecteMots.PhraseDeSucces(resultat.collected_band, resultat.remaining_band,
                                        resultat.Prenom ?? PrenomDuDealer(dealerId),
                                        Argent.Servi(resultat.collected_cents), Argent.Servi(resultat.remaining_cents))
                                    ?? MafiaCleanCity.I18n.CollecteMots.PhraseDeSuccesSansBandes();
            Dire(phraseDeSucces);

            yield return client.ListDealers(token, d => Dealers = d,
                (c, m) => DerniereErreur = $"{c}: {m}");
            Rendre();
        }

        /// <summary>La ligne de retour d'un geste ; vide, elle ne prend AUCUNE place (la maquette n'en dessine pas).</summary>
        private void Dire(string phrase)
        {
            if (actionTexte == null) return;
            actionTexte.text = phrase;
            actionTexte.gameObject.SetActive(!string.IsNullOrEmpty(phrase));
        }

        /// <summary>Détache AVANT de détruire : `Destroy` est différé, et un nœud mourant resté sous l'écran se relit comme un nœud vivant.</summary>
        private static void Vider(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform e = parent.GetChild(i);
                e.SetParent(null, false);
                UnityEngine.Object.Destroy(e.gameObject);
            }
        }

        /// <summary>Toucher une carte la choisit (`.dl.pris`) ; la toucher à nouveau la relâche.</summary>
        public void Choisir(string dealerId)
        {
            DealerChoisi = DealerChoisi == dealerId ? null : dealerId;
            Rendre();
        }

        private void Rendre()
        {
            Vider(rangees);

            // ── LES TROIS COMPTEURS (B1) ─────────────────────────────────────────────────
            // Maquette : `03/6 au travail` · `03 caisses pleines` · `01 grillés`.
            // ⚠️ CE SONT DES COMPTES, PAS DES SCALAIRES DE PROJECTION, et la distinction décide de
            //    R2.2 : ils sont DÉRIVÉS CÔTÉ CLIENT des rangées que le joueur a déjà sous les yeux,
            //    jamais lus d'une valeur cachée du back. Compter ce qui est affiché ne révèle rien
            //    que l'écran ne montre pas. *Si quelqu'un juge que R2.2 couvre aussi les comptes
            //    dérivés, c'est une ligne à retirer — je le déclare plutôt que de le supposer.*
            RemplirCompteurs();
            EtatVide = Dealers == null || Dealers.Length == 0;
            videTexte.gameObject.SetActive(EtatVide);
            if (videIllustration != null) videIllustration.gameObject.SetActive(EtatVide);
            List<BatimentPossedeDto> sansDealer = PointsDeVente.SansDealer(Possedes, Dealers);
            // B3 — les gestes qui font commencer la vente, AVANT les rangées et même dans l'état vide.
            foreach (BatimentPossedeDto p in sansDealer) RangeeSansDealer(p);
            if (PointsDeVente.AucunPointDeVente(Possedes)) RangeeAchat();
            // état vide SANS geste : pas de boîte creuse au-dessus du message
            boite.SetActive(!EtatVide || sansDealer.Count > 0 || PointsDeVente.AucunPointDeVente(Possedes));
            RendreLeChoix();
            if (EtatVide)
            {
                videTexte.text = DerniereErreur != null
                    ? MafiaCleanCity.I18n.Libelle.Gabarit("vente.vide.les_coins_de_vente_n_ont_pas_repondu", "Les coins de vente n’ont pas répondu.")
                    : sansDealer.Count > 0
                        ? MafiaCleanCity.I18n.Libelle.Gabarit("vente.vide.aucun_dealer_au_travail", "Aucun dealer au travail.")
                        : MafiaCleanCity.I18n.Libelle.Gabarit("vente.vide.aucun_coin_de_vente", "Aucun coin de vente.");
                RendusEffectues++;
                return;
            }
            foreach (DealerDto d in Dealers) Rangee(d);
            RendusEffectues++;
        }

        /// <summary>La carte, cadres 107-112 et 171 : `.dl{grid-template-columns:19px 1fr auto}` — pastille · nom / « lieu · coin · marge »
        /// + traits / écoulement · statut / caisse, calés à droite. Le détail et le geste ne sont PAS dans la carte (`RendreLeChoix`).</summary>
        private void Rangee(DealerDto d)
        {
            bool choisie = d.dealer == DealerChoisi;
            GameObject r = Bloc("Dealer_" + d.dealer, rangees, true, Px(8f));
            Image fond = r.AddComponent<Image>();
            fond.color = choisie ? DesignTokens.Current.surfaceCard : Panneau;   // `.dl` / `.dl.pris`
            Filets.Poser((RectTransform)r.transform, choisie ? DecorsDeScene.Filets.Selling.DlPris : DecorsDeScene.Filets.Selling.Dl);
            HorizontalLayoutGroup h = r.GetComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset((int)Px(9f), (int)Px(9f), (int)Px(5f), (int)Px(5f));   // bord 1 px + `padding:4px 8px`
            h.childForceExpandWidth = false;
            h.childAlignment = TextAnchor.MiddleLeft;
            Button choix = Retour.NouveauBouton(r);
            choix.targetGraphic = fond;
            string id = d.dealer;
            choix.onClick.AddListener(() => Choisir(id));

            // la marchandise en PICTOGRAMME : une forme par substance, pas la couleur seule (`SubstancePictogrammes`, `svg.pas` 19 px CSS)
            GameObject pastille = new GameObject("Substance", typeof(RectTransform));
            pastille.transform.SetParent(r.transform, false);
            Image picto = pastille.AddComponent<Image>();
            picto.sprite = SubstancePictogrammes.Dessin(d.substance, (int)Px(19f));
            picto.raycastTarget = false;
            Fixe(pastille, Px(19f), Px(19f));

            // « lieu · coin · marge », puis « écoulement · clientèle » : chaque terme absent (null servi, valeur inconnue) est OMIS avec son
            // séparateur ; une ligne sans terme n'est pas créée.
            GameObject qui = Bloc("Qui", r.transform, false, Px(1.5f));
            LayoutElement colonne = qui.AddComponent<LayoutElement>();
            colonne.minWidth = 0f; colonne.preferredWidth = 0f; colonne.flexibleWidth = 1f;
            // ㉟ (12/11, atelier cadre 171) : la tête est le PRÉNOM servi (`name_i18n.params.prenom`), SEUL — la substance se lit à la
            // pastille. Sans prénom servi (la forme SANS nom existe), la substance garde la tête, comme avant.
            Texte(qui.transform, "Nom", d.Prenom ?? NomDeSubstance(d.substance), Px(9f), Creme,
                  DesignTokens.Current.primaryFont).fontStyle = FontStyles.Bold;   // `.dl .qui b` : sans 700 9 px

            // la marge : quatre traits EN LIGNE après le texte (`.marge`, inline) ; son mot se dit dans la sous-ligne
            GameObject ligneLieu = Bloc("LigneLieu", qui.transform, true, Px(5f));
            ligneLieu.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
            ligneLieu.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
            string lieu = LigneDuLieu(d);
            if (lieu != null)
                Texte(ligneLieu.transform, "Lieu", lieu, Px(6.4f), Froid, DesignTokens.Current.primaryFont).enableWordWrapping = true;
            Crans(ligneLieu.transform, "Marge", 4, MargeRang(d.margin_band));

            string suite = LigneDeSuite(d);
            if (suite != null)
                Texte(qui.transform, "Suite", suite, Px(6.4f), Creme2, DesignTokens.Current.primaryFont).enableWordWrapping = true;

            // `.dr` : le statut en capitales et la caisse dessous, calés à DROITE
            GameObject dr = Bloc("Dr", r.transform, false, Px(3f));
            VerticalLayoutGroup vd = dr.GetComponent<VerticalLayoutGroup>();
            vd.childForceExpandWidth = false;
            vd.childAlignment = TextAnchor.UpperRight;
            TextMeshProUGUI statut = Texte(dr.transform, "Activite", Activite(d.activity_band), Px(6.2f),
                  TeinteActivite(d.activity_band), DesignTokens.Current.primaryFont, TextAlignmentOptions.Right);
            statut.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            statut.characterSpacing = 10f;
            // la caisse : QUATRE crans pour cinq valeurs (NONE n'en allume aucun), jamais une barre continue — maquette et f2 12/11
            Crans(dr.transform, "Caisse", CransDeCaisse, CaisseRang(d.cash_band));
        }

        /// <summary>Cadres 108/109 : la carte choisie ouvre sa fiche (`.pann`) sous la liste et son geste au pied (`.pied .cta6`).
        /// Rien que du SERVI : la prose de la maquette n'a pas de clé. Une caisse vide ou l'absence de planque éteignent le geste, et la
        /// raison se dit.</summary>
        private void RendreLeChoix()
        {
            Vider(fiche);
            Vider(pied);
            DealerDto d = null;
            if (Dealers != null)
                foreach (DealerDto x in Dealers)
                    if (x != null && x.dealer == DealerChoisi) d = x;
            fiche.gameObject.SetActive(d != null);
            pied.gameObject.SetActive(d != null);
            if (d == null) return;

            bool caisseVide = d.cash_band == "NONE";
            bool sansPlanque = string.IsNullOrEmpty(SafehouseId);
            bool actionPossible = !caisseVide && !sansPlanque;

            // cadre 109 (`.pann{border-color:#ff5a4d}`) sans planque, `.pann` sinon
            Filets.Poser(fiche, sansPlanque ? DecorsDeScene.Filets.Selling.Pann_2 : DecorsDeScene.Filets.Selling.Pann);
            TextMeshProUGUI entete = Texte(fiche, "Entete", Joindre(d.Prenom ?? NomDeSubstance(d.substance), d.district_name,
                  MafiaCleanCity.I18n.VenteMots.Coin(d.lek_band)), Px(5.6f), Froid, DesignTokens.Current.primaryFont);
            entete.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            entete.characterSpacing = 19f;
            TextMeshProUGUI val = Texte(fiche, "Val", Argent.Suivi(Caisse(d.cash_band), d.float_cents), Px(13f), Creme, DesignTokens.Current.hudSerifFont);
            val.fontStyle = FontStyles.Bold;
            val.enableWordWrapping = true;
            // table 75, B-plafond : au PLAFOND (FULL) le dealer cesse de vendre — la fiche le dit
            if (d.cash_band == "FULL")
                Texte(fiche, "Plafond", MafiaCleanCity.I18n.CollecteMots.DitLePlafond(),
                      Px(6.6f), Creme2, DesignTokens.Current.primaryFont).enableWordWrapping = true;
            if (!actionPossible)
            {
                string raison = caisseVide ? MafiaCleanCity.I18n.Libelle.Gabarit("vente.raison.caisse_vide", "caisse vide")
                                           : MafiaCleanCity.I18n.Libelle.Gabarit("vente.raison.aucune_planque_disponible", "aucune planque disponible");
                Texte(fiche, "Raison", raison, Px(6.6f), Creme2, DesignTokens.Current.primaryFont).enableWordWrapping = true;
            }

            // `.cta6` / `.cta6.eteint` : filet PLEIN, pleine largeur
            GameObject ramasser = Bloc("Ramasser", pied, false, 0f);
            ramasser.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            ramasser.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(9f), (int)Px(9f), (int)Px(9f), (int)Px(9f));
            Image rf = ramasser.AddComponent<Image>();
            rf.color = actionPossible ? DesignTokens.Current.surfaceCard : Panneau;
            Filets.Poser((RectTransform)ramasser.transform,
                         actionPossible ? DecorsDeScene.Filets.Selling.Cta6 : DecorsDeScene.Filets.Selling.Cta6Eteint);
            Button bouton = Retour.NouveauBouton(ramasser);
            bouton.targetGraphic = rf;
            bouton.interactable = actionPossible;
            if (actionPossible)
            {
                string dealerId = d.dealer;
                bouton.onClick.AddListener(() => StartCoroutine(Collecter(dealerId)));
            }
            // « Ramasser » : REUSE de la clé servie `accueil.suite.ramasser` (f2 12/11) ; les capitales sont du STYLE
            TextMeshProUGUI lib = Texte(ramasser.transform, "Lib", MafiaCleanCity.I18n.Libelle.Gabarit("accueil.suite.ramasser", "Ramasser"),
                  Px(8.5f), actionPossible ? OrVif : Hex("#7a838d"), DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            lib.characterSpacing = 11f;
            lib.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
        }

        /// <summary>Une taille imposée : ni le groupe parent ni la place manquante ne la changent.</summary>
        private static void Fixe(GameObject go, float largeur, float hauteur)
        {
            LayoutElement le = go.GetComponent<LayoutElement>();
            if (le == null) le = go.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = largeur;
            le.minHeight = le.preferredHeight = hauteur;
            le.flexibleWidth = 0f;
        }

        private const string Separateur = " · ";

        private static string Joindre(params string[] termes)
        {
            List<string> dits = new List<string>();
            foreach (string t in termes)
                if (!string.IsNullOrWhiteSpace(t)) dits.Add(t);
            return dits.Count == 0 ? null : string.Join(Separateur, dits);
        }

        /// <summary>« La Lisière · coin animé · au tarif » : `district_name` (nom de fiction servi), `lek_band`, `margin_band`. Le mot de marge
        /// est servi en capitales ; ici il se lit en bas de casse par une balise de STYLE (`<lowercase>` de TMP, atelier cadre 171) : le texte
        /// servi n'est jamais transformé. Une marge inconnue ne s'écrit pas (la jauge reste, éteinte).</summary>
        private static string LigneDuLieu(DealerDto d)
        {
            string marge = MargeRang(d.margin_band) > 0 ? "<lowercase>" + Marge(d.margin_band) + "</lowercase>" : null;
            return Joindre(d.district_name, MafiaCleanCity.I18n.VenteMots.Coin(d.lek_band), marge);
        }

        /// <summary>« ça s’écoule · des habitués » : `lane_band`, puis la clientèle d'un coin Hush (`addiction_loyalty_status`). `withdrawn`
        /// REMPLACE le mot de clientèle par « resté à sec : la clientèle a décroché », en gras et en rouge de danger (une forme, pas la couleur
        /// seule). `null` servi (aucune lane ; pas un coin Hush) ⇒ le terme est omis ; rien à dire ⇒ null, la ligne n'existe pas.</summary>
        private static string LigneDeSuite(DealerDto d)
        {
            string clientele = d.withdrawn
                ? "<b><color=#" + ColorUtility.ToHtmlStringRGB(Danger) + ">" + MafiaCleanCity.I18n.VenteMots.Perdue() + "</color></b>"
                : MafiaCleanCity.I18n.VenteMots.Clientele(d.addiction_loyalty_status);
            return Joindre(MafiaCleanCity.I18n.VenteMots.Ecoulement(d.lane_band), clientele);
        }

        /// <summary>B3 — un point de vente possédé, sans dealer : son nom de quartier et « POSTER UN DEALER ».</summary>
        private void RangeeSansDealer(BatimentPossedeDto p)
        {
            GameObject r = CadreDeGeste("SansDealer_" + p.building);
            Texte(r.transform, "Nom", MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.point_de_vente_sans_dealer", "Coin de vente sans dealer"), Px(11.5f), Creme,
                  DesignTokens.Current.hudSerifFont);
            if (!string.IsNullOrEmpty(p.district_name))
                Texte(r.transform, "Quartier", p.district_name, Px(7.5f), Creme2, DesignTokens.Current.primaryFont);
            BatimentPossedeDto capture = p;
            BoutonDeGeste(r.transform, "Poster", MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.poster_un_dealer", "Poster un dealer"),
                () => StartCoroutine(PosterUnDealer(capture)), null);
        }

        /// <summary>B3 — aucun point de vente possédé : l'achat, avec ce qu'il coûte écrit AVANT le geste.</summary>
        private void RangeeAchat()
        {
            GameObject r = CadreDeGeste("AcheterPointDeVente");
            Texte(r.transform, "Nom", MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.vous_n_avez_aucun_point_de_vente", "Vous n’avez aucun coin de vente"), Px(11.5f), Creme,
                  DesignTokens.Current.hudSerifFont);
            BoutonDeGeste(r.transform, "Acheter", Argent.Suivi(MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.acheter_un_point_de_vente", "Acheter un coin de vente"), PrixDuPointDeVenteCents),
                () => StartCoroutine(AcheterUnPointDeVente()),
                MafiaCleanCity.I18n.Libelle.Gabarit("vente.geste.coute_de_l_argent_et_la_decision_de_structure_de_cette_session_il_faudra_ensuite_l_ouvrir_depuis_sa_fiche", "Coûte de l’argent et votre décision de structure du jour\u202F; l’ouvrir ensuite, depuis sa fiche, en demandera une autre, demain."));
        }

        private GameObject CadreDeGeste(string nom)
        {
            GameObject r = Bloc(nom, rangees, false, Px(4f));
            r.AddComponent<Image>().color = Panneau;   // `.dl` : fond #111823, bord 1 px #2a3648 (le filet mesuré)
            Filets.Poser((RectTransform)r.transform, DecorsDeScene.Filets.Selling.Dl);
            r.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(10f), (int)Px(10f), (int)Px(8f), (int)Px(9f));
            return r;
        }

        /// <summary>Même bouton que RAMASSER (pointillé or, `Tiled` — voir sa note), toujours actif : le back tranche.</summary>
        private void BoutonDeGeste(Transform parent, string nom, string libelle, UnityEngine.Events.UnityAction action, string sousLigne)
        {
            GameObject g = Bloc(nom, parent, false, Px(1f));
            g.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            g.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(8f), (int)Px(8f), (int)Px(6f), (int)Px(6f));
            Image img = g.AddComponent<Image>();
            img.sprite = ProceduralUI.RoundedRectDashedOutline((int)Px(9f), Px(1f), (int)Px(4f), (int)Px(3f), Or);
            img.type = Image.Type.Tiled;
            Button b = Retour.NouveauBouton(g);
            b.targetGraphic = img;
            b.onClick.AddListener(action);
            TextMeshProUGUI lib = Texte(g.transform, "Lib", libelle, Px(9f), Or, DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            lib.characterSpacing = 14f;
            lib.fontStyle = FontStyles.UpperCase;   // les capitales sont du STYLE (atelier, table 62) : le mot servi est en casse de phrase
            if (!string.IsNullOrEmpty(sousLigne))
                Texte(g.transform, "Cout", sousLigne, Px(6.8f), Creme2, DesignTokens.Current.primaryFont, TextAlignmentOptions.Center)
                    .enableWordWrapping = true;
        }

        /// <summary>Une jauge à CRANS — un cran par palier servi, allumé ou non. Pas une barre :
        /// la donnée est discrète et une barre continue prétendrait une précision qui n'existe
        /// pas. Sans libellé ni mot : la maquette n'en écrit pas dans la carte.</summary>
        private void Crans(Transform parent, string nom, int total, int allumes)
        {
            GameObject l = Bloc(nom, parent, true, 0f);
            l.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
            GameObject g = Bloc("Crans", l.transform, true, Px(1.5f));
            g.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
            // barres PLEINES (`.jg i`, `.marge u`) : sprite blanc, la teinte vient de `color` SEULE (teinter un sprite déjà teinté la met au carré).
            bool caisse = nom == "Caisse";
            Color allume = caisse && allumes >= total ? OrVif : Or;
            // `.jg i` éteint : #2a3648 à 0,55 sur la rangée #111823, mélangé ici en sRGB (Unity composerait en linéaire) ; `.marge u.off` : #2a3648.
            Color eteint = caisse ? Color.Lerp(Panneau, Hex("#2a3648"), 0.55f) : Hex("#2a3648");
            for (int i = 0; i < total; i++)
            {
                GameObject c = new GameObject(i < allumes ? "CranAllume" : "CranEteint", typeof(RectTransform));
                c.transform.SetParent(g.transform, false);
                Image im = c.AddComponent<Image>();
                im.sprite = ProceduralUI.RoundedRectMask((int)Px(1f));
                im.type = Image.Type.Sliced;
                im.color = i < allumes ? allume : eteint;
                Fixe(c, Px(caisse ? 9.9f : 3f), Px(caisse ? 5f : 7f));
            }
        }

        /// <summary>Le barème de la jauge de caisse (f2 12/11, maquette) : UN cran par palier au-dessus de NONE — NONE 0, LOW 1, MODERATE 2,
        /// HIGH 3, FULL 4, sur QUATRE crans. L'ancien barème (0, 2, 3, 4, 5 sur cinq crans) sautait de 0 à 2 : le cran 1 ne s'allumait jamais.
        /// Épinglé par valeur de bande : `CollecteMotsPlayModeTests` V5.</summary>
        private const int CransDeCaisse = 4;
        private static int CaisseRang(string b) =>
            b == "FULL" ? 4 : b == "HIGH" ? 3 : b == "MODERATE" ? 2 : b == "LOW" ? 1 : 0;

        private static int MargeRang(string b) =>
            b == "HIGH_PREMIUM" ? 4 : b == "PREMIUM" ? 3 : b == "ELEVATED" ? 2 : b == "STANDARD" ? 1 : 0;

        /// <summary>COLLECTE (07/10, tables 75/85 de l'atelier) — la jauge se dit PAR LA VALEUR SERVIE : `vente.caisse.bande.<valeur>`
        /// (`CollecteMots.Bande`). Les mots d'avant (VIDE / PEU / MOYENNE / PLEINE / DÉBORDE, `vente.bloc.<mot>`) n'ont plus de lecteur :
        /// « PLEINE » était donné à HIGH, où la caisse n'est pas pleine, et « DÉBORDE » est faux pour FULL (le dealer S'ARRÊTE de vendre).
        /// Les clés `vente.bloc.*` restent servies (contrat additif), jamais lues pour la caisse — garde `CollecteMotsPlayModeTests` C4.
        /// L'ancien commentaire, gardé pour l'ANCRE du domaine :
        ///
        /// La caisse du dealer, en français. Domaine LU À L'ANCRE, jamais recopié d'un
        /// commentaire : `selling.projection.service.ts:45` — `DealerCashBand = 'NONE' | 'LOW' |
        /// 'MODERATE' | 'HIGH' | 'FULL'`.
        ///
        /// ⛔ POURQUOI CETTE FONCTION EXISTE. Ces bandes passaient par `Lisible()`, le pis-aller qui
        /// remplace les `_` par des espaces et capitalise. Un juge ⊥ a mesuré le résultat à l'écran :
        /// **« Moderate » et « Standard »** — de l'ANGLAIS servi au joueur, sur le seul contenu que
        /// cet écran affiche encore. *Un pis-aller de dé-slug ne traduit pas : il montre l'enum.*
        /// C'est la classe exacte de `decision.type.*` (TD-535), où l'Accueil affichait
        /// « AUTONOMY REPORTS PENDING » au centre d'une interface française.
        /// ⚠️ Et le repli reste NOMMÉ (`—`) plutôt que dé-sluggé : une valeur neuve doit se voir
        /// comme inconnue, pas se déguiser en mot anglais plausible.</summary>
        private static string Caisse(string b) => MafiaCleanCity.I18n.CollecteMots.Bande(b);

        /// <summary>La marge, en français. Domaine LU À L'ANCRE : `selling.projection.service.ts:70`
        /// — `DealerMarginBand = 'STANDARD' | 'ELEVATED' | 'PREMIUM' | 'HIGH_PREMIUM'`.
        ///
        /// ⚠️ TROIS DES QUATRE MOTS VIENNENT DE LA MAQUETTE, LE QUATRIÈME EST DÉRIVÉ ET JE LE DIS.
        /// La maquette écrit « au tarif », « au-dessus », « cher » — trois mots pour quatre valeurs.
        /// `HIGH_PREMIUM` n'a pas de mot ratifié ; « très cher » est dérivé de « cher » par la même
        /// gradation, et il est à faire ratifier. *Inventer un mot de fiction en silence serait un
        /// choix de DA déguisé en montage* — celui-ci est déclaré, donc réfutable.</summary>
        private static string Marge(string b) =>
            b == "STANDARD" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "AU TARIF") : b == "ELEVATED" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "AU-DESSUS")
            : b == "PREMIUM" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "CHER") : b == "HIGH_PREMIUM" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "TRÈS CHER") : "—";

        private static string Activite(string b) =>
            b == "WORKING" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "au travail") : b == "IDLE" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "au repos")
            : b == "ABSENT" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "pas là") : b == "COMPROMISED" ? MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "grillé") : "—";

        /// <summary>La teinte du statut, cadres 107-112 : au travail #7db36a, au repos #8a979c, pas là #7a838d, grillé #ff5a4d.</summary>
        private static Color TeinteActivite(string b) =>
            b == "WORKING" ? DesignTokens.Current.accentCalm : b == "COMPROMISED" ? Danger
            : b == "ABSENT" ? Hex("#7a838d") : DesignTokens.Current.onSurfaceSecondary;

        /// <summary>Le NOM PROPRE d'une substance (`DealerSubstanceLabel` = `BRINDLE | CRICK | HUSH | ASH`, `selling.projection.service.ts:90`) : une marque de la fiction, pas un mot à traduire —
        /// « Brindle », « Crick ». Ce n'est PAS un énuméré à mots (cause 4) : la garde de classe le nomme en exception.</summary>
        private static string NomDeSubstance(string v)
        {
            if (string.IsNullOrEmpty(v)) return "—";
            string d = v.Replace('_', ' ').ToLowerInvariant();
            return char.ToUpperInvariant(d[0]) + d.Substring(1);
        }

        private void Construire()
        {
            RectTransform selfRt = GetComponent<RectTransform>();
            if (selfRt == null) selfRt = gameObject.AddComponent<RectTransform>();

            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,24, le voile,
            // le support A de `.vnt6` (halos or et cyan sur le 178°) et le CERNE d'or A1 — DÉCLARÉS au catalogue. Il remplace l'aplat
            // `surfaceBase` d'ici ; son `Decor/Capteur` garde le bloqueur de raycast que portait cet aplat.
            DecorPose decor = DecorDeScene.Poser(transform, DecorsDeScene.Selling);

            VerticalLayoutGroup v = gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset((int)Px(13f), (int)Px(13f),   // `.enseigne/.compteurs/.elast{margin:… 13px 0}`
                                       0,   // le haut : sous la bande de scène (ReserverLaBande, juste dessous)
                                       (int)ShellChrome.BottomInsetPx + (int)Px(8f));
            v.spacing = Px(9f);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperCenter;
            // §5.6 du design : la pile commence SOUS max(barre, bande de scène 21 %), comme le panneau de la maquette.
            DecorDeScene.ReserverLaBande(v, decor, Px(8f));

            // ── LE CHÂSSIS (B1) — `.cerne`, `.enseigne`, `.compteurs` ────────────────────────
            // ⛔ MESURÉ ABSENT, PAS MAL RENDU. Un juge ⊥ a mesuré 2,12 % d'encre contre 14,54 % au
            //    canon, « un fond qui n'est PAS PEINT », et 0 trait laiton hors chrome. La cause
            //    n'était pas un mécanisme en panne : `Construire()` ne posait qu'un APLAT
            //    `surfaceBase` (mesuré (13,13,13) sur la planche) et trois nœuds. *La matière n'a
            //    jamais été écrite.* Le contrôle interne qui l'établit : `ProceduralUI` était déjà
            //    appelé 4 fois dans le rendu des RANGÉES — donc le mécanisme procédural marche.
            //
            // ⚠️ RIEN N'EST INVENTÉ ICI. Les valeurs viennent de `ecrans-brennar-6.html` :
            //    `.cerne{inset:5px;border:1px solid #b08d3e;border-radius:3px}`, et
            //    `#b08d3e` EST le jeton `hudHairlineGold` — mesuré à distance 0,000, donc on
            //    emploie le jeton NOMMÉ et jamais le littéral (un littéral qui recopie la valeur
            //    d'un jeton est invisible à toute garde qui balaie les accès au jeton).
            // ⇒ Le cerne est désormais celui du DÉCOR (`Decor/Cerne` : trait laiton 1 px à 5 px du bord du SUPPORT, rayon 3, liseré
            //   `#0b1016`, lueur), une seule implémentation pour les sept écrans A — et posé sur le rect du support (sous la bande de
            //   scène), comme `.vnt6 .cerne{inset:5px}` dans la racine du panneau. La garde `ChassisVenteRect` B1 le mesure là.

            // L'ENSEIGNE — le titre cesse d'être un texte nu posé sur le vide : il est PORTÉ.
            GameObject enseigne = Bloc("Enseigne", transform, false, Px(5f));
            // `padding:7px 11px 8px` plus les bords (1 px en haut, 2 px de filet en bas) : sans lui le sous-titre s'asseyait sur le filet
            enseigne.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(12f), (int)Px(12f), (int)Px(8f), (int)Px(10f));
            // `.enseigne` : plaque 178° translucide, bord 1 px #2a3648, filet bas 2 px laiton, liseré blanc — la recette MESURÉE de ㉟,
            // posée par le décor (l'ancien aplat de plaque attendait « quelqu'un qui mesure la conversion » : c'est fait).
            DecorDeScene.HabillerEnseigne((RectTransform)enseigne.transform, DecorsDeScene.Filets.Selling.Enseigne, DecorsDeScene.Selling);
            // le titre de la maquette, « La vente » : REUSE de la clé servie `plus.entree.la_vente` (f2 12/11)
            TextMeshProUGUI titre = Texte(enseigne.transform, "Titre", MafiaCleanCity.I18n.Libelle.Gabarit("plus.entree.la_vente", "La vente"), Px(17f), OrVif,
                                          DesignTokens.Current.hudSerifFont, TextAlignmentOptions.Center);
            titre.fontStyle = FontStyles.Bold;   // `.enseigne b` : 700 17 px, or #f2c96b
            titre.characterSpacing = 20f;   // .2em
            titre.GetComponent<LayoutElement>().preferredHeight = Px(17f);   // `font:700 17px/1`
            // ⚠️ Le sous-titre vient de la maquette VERBATIM (`.enseigne > i`). Le juge a mesuré
            //    « 0 sous-titre » en jeu — il manquait, il n'était pas mal rendu.
            TextMeshProUGUI sousTitre = Texte(enseigne.transform, "SousTitre", MafiaCleanCity.I18n.Libelle.Gabarit("vente.sous_titre.qui_vend_et_ce_qu_il_y_a_dans_la_caisse", "qui vend, et ce qu’il y a dans la caisse"),
                  Px(6.4f), Creme2, DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            sousTitre.fontStyle = FontStyles.Bold | FontStyles.UpperCase;   // `.enseigne i{text-transform:uppercase}` : les capitales sont du STYLE
            sousTitre.characterSpacing = 34f;                               // .34em
            sousTitre.GetComponent<LayoutElement>().preferredHeight = Px(6.4f);

            // LES COMPTEURS — trois fenêtres, comme la maquette (`.compteurs > .fen` ×3).
            compteurs = (RectTransform)Bloc("Compteurs", transform, true, Px(6f)).transform;

            actionTexte = Texte(transform, "RetourAction", "", Px(7.5f), Creme2,
                                 DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            actionTexte.enableWordWrapping = true;
            actionTexte.gameObject.SetActive(false);

            // `.elast` : la boîte de la liste (#0d0f10, 1 px #2a3648, 7/8), élastique. La plaque est un PARENT de `Rangees` : `Rendre`
            // détruit tous les enfants de `rangees`, le filet n'y survivrait pas.
            boite = Bloc("Elast", transform, false, 0f);
            boite.AddComponent<Image>().color = DesignTokens.Current.surfaceBase;
            Filets.Poser((RectTransform)boite.transform, DecorsDeScene.Filets.Selling.Elast);
            boite.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(8f), (int)Px(8f), (int)Px(7f), (int)Px(7f));
            boite.AddComponent<LayoutElement>().flexibleHeight = 1f;
            GameObject liste = Bloc("Rangees", boite.transform, false, Px(3f));   // `.liste{gap:3px}`
            rangees = (RectTransform)liste.transform;

            videTexte = Texte(transform, "Vide", "", Px(11f), Creme2,
                              DesignTokens.Current.hudSerifFont, TextAlignmentOptions.Center);
            videTexte.gameObject.SetActive(false);
            // ── L'ILLUSTRATION D'ÉTAT VIDE (㉟ La vente) ────────────────────────────────────────
            // ⛔ ELLE NE REMPLACE PAS LE MESSAGE, elle l'accompagne. Le message NOMME (« … »),
            //    l'illustration lève seulement le doute « vide ou CASSÉ ? ». Un écran sans image
            //    reste lisible ; un écran sans message ne l'est pas. C'est pourquoi le montage
            //    est ADDITIF et que `null` n'enlève rien.
            // ⚠️ Sujet « vente » ← `Tools/fal/TABLE-SUJET-ECRAN.md`, la table de l'auteur. Elle
            //    n'existait que dans une IMAGE ; mon appariement « évident » en couvrait la moitié.
            videIllustration = MafiaCleanCity.Shell.EtatsVidesIllustres.Monter(transform, "vente", Px(120f));
            if (videIllustration != null) videIllustration.gameObject.SetActive(false);

            // la fiche (`.pann`) et le geste (`.pied`) de la carte choisie, sous la liste élastique
            fiche = (RectTransform)Bloc("Fiche", transform, false, Px(4f)).transform;
            fiche.gameObject.AddComponent<Image>().color = Panneau;
            fiche.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(11f), (int)Px(11f), (int)Px(9f), (int)Px(10f));
            fiche.gameObject.SetActive(false);
            pied = (RectTransform)Bloc("Pied", transform, false, 0f).transform;
            pied.gameObject.SetActive(false);
        }

        /// <summary>Un nœud d'interface nu — `Bloc` impose un layout group, ce que le cerne ne veut
        /// pas : il se place en ancres étirées, pas dans un flux.</summary>
        /// <summary>Les trois fenêtres de l'enseigne. Domaines LUS À L'ANCRE
        /// (`selling.projection.service.ts:42,45`) : `WORKING` pour « au travail », `FULL` pour une
        /// caisse pleine, `COMPROMISED` pour « grillé ».
        /// ⛔ Repli HONNÊTE : sans données, les fenêtres affichent `—`, jamais `0` — *un zéro
        /// affirme « aucun », un tiret dit « on ne sait pas », et confondre les deux est ce qui
        /// fait passer une panne pour un état du jeu.*</summary>
        private void RemplirCompteurs()
        {
            if (compteurs == null) return;
            Vider(compteurs);
            bool su = Dealers != null;
            int total = su ? Dealers.Length : 0;
            int auTravail = 0, pleines = 0, grilles = 0;
            if (su)
                foreach (DealerDto d in Dealers)
                {
                    if (d.activity_band == "WORKING") auTravail++;
                    if (d.cash_band == "FULL") pleines++;
                    if (d.activity_band == "COMPROMISED") grilles++;
                }
            // le suffixe de fraction est DÉMIS (`.fen b span` : 9 px sur 14, #8a979c, sans chasse)
            string suffixe = $"<size=64%><color=#{ColorUtility.ToHtmlStringRGB(Froid)}><cspace=0em>/{total}</cspace></color></size>";
            Fenetre(su ? $"{auTravail:00}{suffixe}" : "—", MafiaCleanCity.I18n.Libelle.De("vente", "bloc", "au travail"));
            Fenetre(su ? $"{pleines:00}" : "—", MafiaCleanCity.I18n.Libelle.Gabarit("vente.compteur.caisses_pleines", "caisses pleines"));
            Fenetre(su ? $"{grilles:00}" : "—", MafiaCleanCity.I18n.Libelle.Gabarit("vente.compteur.grilles", "grillés"));
        }

        private void Fenetre(string valeur, string libelle)
        {
            GameObject f = Bloc("Fen", compteurs, false, Px(3f));
            f.AddComponent<Image>().color = DesignTokens.Current.hudGaugeFaceOuter;   // `.fen{background:#0a0e16}` : un aplat
            Filets.Poser((RectTransform)f.transform, DecorsDeScene.Filets.Selling.Fen);   // `.fen` : 1 px #2a3648 mesuré
            VerticalLayoutGroup g = f.GetComponent<VerticalLayoutGroup>();
            g.childAlignment = TextAnchor.MiddleCenter;
            g.padding = new RectOffset((int)Px(5f), (int)Px(5f), (int)Px(5f), (int)Px(4f));
            // `.fen{flex:1}` : trois tiers ÉGAUX, quel que soit le contenu
            LayoutElement tiers = f.AddComponent<LayoutElement>();
            tiers.minWidth = 0f; tiers.preferredWidth = 0f; tiers.flexibleWidth = 1f;
            TextMeshProUGUI val = Texte(f.transform, "Val", valeur, Px(14f), DesignTokens.Current.hudGaugeArcCold,
                  DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            val.fontStyle = FontStyles.Bold;
            val.characterSpacing = 6f;
            val.GetComponent<LayoutElement>().preferredHeight = Px(14f);
            TextMeshProUGUI lib = Texte(f.transform, "Lib", libelle, Px(5.4f), Froid,
                  DesignTokens.Current.primaryFont, TextAlignmentOptions.Center);
            lib.fontStyle = FontStyles.Bold | FontStyles.UpperCase;   // `.fen>span{text-transform:uppercase}`
            lib.characterSpacing = 16f;
            lib.GetComponent<LayoutElement>().preferredHeight = Px(6f);
        }

        private static GameObject NewUI(string nom, Transform parent)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
            return go;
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
            go.AddComponent<LayoutElement>();
            return t;
        }
    }
}
