using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using MafiaCleanCity.Theme;
using TMPro;

namespace MafiaCleanCity.Account.Profile
{
    // ㉒ LE PROFIL — (ex-« LE COFFRE » : ce nom est déjà celui de ⑪ Pipeline dans le canon,
    // collision tranchée le 2026-09-02 ; le menu Plus y entre sous « VOTRE PROFIL »)
    // ㉒ — qui vous êtes, et ce que le compte sait de vous.
    //
    // MATIÈRE — `GET /v1/me` sous `JwtAuthGuard`, CINQ champs projetés
    // (`auth.service.ts#projectPlayer`) : account_id · handle · email · lifecycle_state · locale.
    //
    // ⛔ SURFACE MAIGRE, ET L'ÉCRAN LE DIT — 5 endpoints servis sur 16 au canon. Ce que la
    // maquette promettait et que le back ne sert PAS, écrit à l'écran plutôt que découvert :
    // · **S10-c** — aucune mutation de profil : ni email, ni mot de passe, ni TOTP. Zéro route.
    // · **S10-b** — ⛔ LA LANGUE NE SE CHANGE PAS. `player.locale` existe en base, est LU, est
    //   projeté ici — et **aucune route ne l'écrit**. C'est la forme B des chaînes mortes : la
    //   donnée vit, la transition n'est jamais écrite. Montrer un sélecteur de langue serait un
    //   geste sans destination.
    // · **S10-e** — aucun domaine de sauvegarde : `save_slot` n'existe QUE comme SKU de boutique.
    //   Le joueur peut donc ACHETER un emplacement que rien ne lit ni n'écrit.
    // · Le **masquage d'email** que le canon demande n'existe pas côté serveur : la route rend
    //   l'adresse EN CLAIR. On peut la masquer À L'AFFICHAGE, et c'est fait — mais ça ne protège
    //   rien sur le fil, et le prétendre serait pire que de ne rien masquer. C'est écrit.
    //
    // FORME (juge du 22/12, `compte/r-pixel-2026-12-22`) : la porte `.cofr6` du cadre 95 — cadre riveté, plaque d'identité au cadran, quatre tuiles (argent, Marks, extras, palier),
    // tiroirs « Le compte » et « Le jeu ». La bascule « On vous explique encore » et « Fermer le coffre » du même cadre vivent dans ⑲ LES RÉGLAGES (23/09) : pas de second écrivain ici.
    // Les lignes « mot de passe » et « double authentification » (non dessinées, aucun geste) sont retirées ; « Vos dossiers » reste (seul endroit qui dit que l'achat n'ouvre rien).
    // Ci-dessus, S10-b est DATÉ : la langue se change dans les réglages.
    // ⚠️ MAQUETTE « LE COFFRE » v6 (cadres 45-47) non ratifiée au 2026-09-02.
    // ⛔ NON REVU — jalon 2026-09-05.
    public class ProfileScreenController : MonoBehaviour, IShellTenant
    {
        [Header("Backend")]
        private string baseUrlPose;   // posée par un appelant (tests, shell) ; sinon la source unique
        private string baseUrl { get => baseUrlPose ?? MafiaCleanCity.AdresseDuBack.Url; set => baseUrlPose = value; }
        public ProfilData Profil { get; private set; }
        public bool EtatVide { get; private set; }
        /// <summary>⛔ LE SEUL PRÉDICAT HONNÊTE POUR UNE CAPTURE. Attendre qu'un CHAMP arrive
        /// n'est pas attendre que l'écran soit DESSINÉ : ㉓ enchaîne trois requêtes, et guetter la
        /// première faisait capturer DEUX requêtes trop tôt — image vide, test vert. ⑰ battait
        /// entre 23 et 3 éléments d'un run à l'autre pour la même raison, une requête d'avance.
        /// ⇒ Ce compteur monte à la FIN de `Rendre()`. C'est une propriété structurelle : elle ne
        /// dépend d'aucun champ, d'aucun ordre de requêtes, et elle survivra à l'ajout d'un appel.</summary>
        public int RendusEffectues { get; private set; }
        public string DerniereErreur { get; private set; }
        /// <summary>Les lectures de la porte ; null tant que la route n'a pas répondu (« — » à l'écran, jamais un zéro inventé).</summary>
        public CoffreDonnees Portefeuille { get; private set; }
        public CoffreDonnees Marks { get; private set; }
        public CoffreDonnees Extras { get; private set; }
        public CoffreDonnees Palier { get; private set; }
        /// <summary>Le jour de jeu, prêté par le shell (seul lecteur de l'horloge) ; null tant qu'elle n'a pas été lue.</summary>
        public System.Func<int?> JourServi;

        private const float K = 1280f / 300f;
        private static float Px(float cssPx) => cssPx * K;

        private static Color Creme => DesignTokens.Current.hudCreme;
        private static Color Creme2 => DesignTokens.Current.hudCremeSecondary;
        private static Color Or => DesignTokens.Current.hudMoneyUnderlineGold;
        // `.cofr6`, aplats opaques lus sur la feuille (aucune opacité recopiée ; l'anneau du cadran, #6b4f14 à 60 %, est mélangé ici sur l'or).
        private static readonly Color32 BordDeLaPorte = new Color32(0x47, 0x53, 0x5f, 255), Rivet = new Color32(0x7c, 0x8b, 0x99, 255);
        // `#1a1f25` et `#12161b` sont à moins de 4 d'un jeton : ils passent par lui (garde Palette).
        private static Color PlaqueHaut => DesignTokens.Current.lieutenantMutedDeep;
        private static Color PlaqueBas => DesignTokens.Current.mapDialogBg;
        private static readonly Color32 PlaqueBord = new Color32(0x4b, 0x57, 0x63, 255);
        private static readonly Color32 NomEncre = new Color32(0xf0, 0xdf, 0xc4, 255), SousEncre = new Color32(0x8d, 0x99, 0xa6, 255);
        private static readonly Color32 CadranSombre = new Color32(0x8a, 0x6a, 0x22, 255), CadranBord = new Color32(0x5c, 0x46, 0x14, 255), CadranCerne = new Color32(0x3a, 0x2f, 0x14, 255), CadranAnneau = new Color32(0x97, 0x74, 0x2b, 255);
        private static readonly Color32 TuileHaut = new Color32(0x3a, 0x2f, 0x1c, 255), TuileBas = new Color32(0x24, 0x1c, 0x11, 255), TuileBord = new Color32(0x6b, 0x4f, 0x14, 255), TuileLegende = new Color32(0xa2, 0x90, 0x6c, 255);
        private static readonly Color32 TiroirHaut = new Color32(0x2b, 0x33, 0x3c, 255), TiroirBas = new Color32(0x20, 0x27, 0x2e, 255), TiroirBord = new Color32(0x41, 0x4d, 0x59, 255);
        private static readonly Color32 PoigneeHaut = new Color32(0x8f, 0x9d, 0xaa, 255), PoigneeBas = new Color32(0x5b, 0x68, 0x73, 255);
        private static readonly Color32 TiroirTitre = new Color32(0xdb, 0xe3, 0xec, 255), TiroirSous = new Color32(0x7e, 0x8b, 0x98, 255), TiroirValeur = new Color32(0xcf, 0xd6, 0xe2, 255), Verrou = new Color32(0x98, 0x79, 0x87, 255);

        private ProfileClient client;
        private string token;
        private bool initialise;
        private Transform mountParent;
        private RectTransform corps;
        private TextMeshProUGUI videTexte;

        private void Awake() => Init();

        private void Init()
        {
            if (initialise) return;
            initialise = true;
            client = new ProfileClient { BaseUrl = baseUrl };
            Construire();
        }

        public void SetMountParent(Transform parent)
        {
            mountParent = parent;
            Init();
            // ⛔ Sans ces quatre lignes le rect reste à 100x100 et l'écran ne dessine RIEN.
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

        private IEnumerator Charger(string bearer)
        {
            yield return client.LireProfil(bearer, p => Profil = p,
                                           (c, m) => DerniereErreur = $"{c}: {m}");
            // Les lectures de la porte : une qui échoue laisse « — » à sa place, sans faire taire l'écran (le journal la nomme).
            System.Action<long, string> Journal(string quoi) => (c, m) => Debug.LogWarning($"[profil] {quoi} {c}: {m}");
            yield return client.LireArgent(bearer, d => Portefeuille = d, Journal("argent"));
            yield return client.LireMarks(bearer, d => Marks = d, Journal("marks"));
            yield return client.LireExtras(bearer, d => Extras = d, Journal("extras"));
            yield return client.LirePalier(bearer, d => Palier = d, Journal("palier"));
            Rendre();
        }

        private const string Inconnu = "—";

        private void Rendre()
        {
            for (int i = corps.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(corps.GetChild(i).gameObject);

            EtatVide = Profil == null;
            videTexte.gameObject.SetActive(EtatVide);
            corps.gameObject.SetActive(!EtatVide);
            if (EtatVide)
            {
                // ⛔ DEUX littéraux sur une ligne, et mon propre outil n'en comptait qu'UN : sa
                // regex s'arrêtait au premier. Corrigé le 2026-09-03 — un instrument qui
                // sous-compte rassure sans se signaler.
                videTexte.text = DerniereErreur == null
                    ? Lib("Aucun profil.")
                    : Lib("Le profil n'a pas répondu.");
                RendusEffectues++;
                return;
            }

            CadreRivete(corps);
            Plaque();
            Tuiles();

            Espace(corps, Px(11f));
            Section(Lib("Le compte"), 0f);
            bool adresse = !string.IsNullOrEmpty(Profil.email);
            if (adresse)
                Tiroir("Adresse", Lib("Une adresse au dossier"), Lib("de quoi vous retrouver si vous perdez la clé"), Masquer(Profil.email), TiroirValeur, false);
            else
                Tiroir("Adresse", Lib("Aucune adresse au dossier"), Lib("personne ne peut vous rendre le coffre si vous perdez la clé"), Inconnu, TiroirSous, true);
            Espace(corps, Px(5f));
            // La bande servie : seuls les deux états DESSINÉS ont un mot ; tout autre (dont UNLOCKED) reste « — ».
            string bande = Palier == null ? null : Palier.progress_to_next;
            Tiroir("Ensuite", Lib("Ce qui s’ouvre ensuite"), Lib("les mots que la maison vous laissera employer"),
                   bande == "LOCKED" ? Lib("verrouillé") : bande == "IN_PROGRESS" ? Lib("en cours") : Inconnu, bande == "LOCKED" ? Verrou : TiroirValeur, false);

            Section(MafiaCleanCity.I18n.Libelle.Gabarit("reglages.bloc.le_jeu", "Le jeu"), Px(5f));
            // La sous-ligne « réglée le jour où vous avez ouvert le compte » est FAUSSE depuis `PATCH /v1/me/settings` (atelier 35, 23/09) : elle ne revient pas.
            Tiroir("Langue", MafiaCleanCity.I18n.Libelle.Gabarit("reglages.bloc.la_langue_de_la_maison", "La langue de la maison"), null, LangueDuCompte(Profil.locale), TiroirValeur, false);
            Espace(corps, Px(5f));
            Tiroir("Dossiers", Lib("Vos dossiers"), Lib("pas encore\u00A0: un second dossier s’achète à la vitrine, mais aucun ne s’ouvre encore ici"), null, TiroirValeur, false);
            RendusEffectues++;
        }

        /// <summary>`.cofr6 .rivets` : le cadre de la porte (retrait 6, filet de 2 px, rayon 5) et ses deux rangs de rivets (un point de 4 px tous les 19 px, à 7 px du cadre).</summary>
        private static void CadreRivete(Transform porte)
        {
            GameObject cadre = Enfant(porte, "Rivets");
            RectTransform rt = (RectTransform)cadre.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(Px(6f), Px(6f)); rt.offsetMax = new Vector2(-Px(6f), -Px(6f));
            Peindre(cadre, ProceduralUI.RoundedRectOutline((int)Px(5f), Px(2f), BordDeLaPorte), Color.white, Image.Type.Sliced);
            Sprite point = ProceduralUI.RadialDisc((int)Px(4f), Rivet, Rivet);
            int combien = Mathf.FloorToInt((300f - 2f * 6f - 2f * 7f) / 19f);
            for (int rang = 0; rang < 2; rang++)
                for (int i = 0; i < combien; i++)
                {
                    GameObject p = Enfant(cadre.transform, "Rivet");
                    RectTransform pr = (RectTransform)p.transform;
                    pr.anchorMin = pr.anchorMax = new Vector2(0f, rang == 0 ? 1f : 0f);
                    pr.sizeDelta = new Vector2(Px(4f), Px(4f));
                    pr.anchoredPosition = new Vector2(Px(2f + 7f + 9.5f + 19f * i), (rang == 0 ? -1f : 1f) * Px(2f + 7f + 2.5f));
                    Peindre(p, point, Color.white, Image.Type.Simple);
                }
        }

        /// <summary>`.plaque-id` : la plaque sombre, le cadran doré, le nom (serif) et « JOUR N · VOTRE COFFRE ».</summary>
        private void Plaque()
        {
            GameObject p = Bloc("Plaque", corps, true, Px(10f));
            var h = p.GetComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandWidth = false;
            h.padding = new RectOffset((int)Px(10f), (int)Px(10f), (int)Px(7f), (int)Px(7f));
            Plaquer(p, PlaqueHaut, PlaqueBas, PlaqueBord, 4f);

            GameObject cadran = Fixe(p.transform, "Cadran", 40f, 40f);
            Peindre(cadran, ProceduralUI.DisqueAFoyer((int)Px(40f), new Vector2(0.34f, 0.30f),
                        new (float, Color)[] { (0f, NomEncre), (0.42f, Or), (0.78f, CadranSombre), (1f, CadranBord) }, Px(2f), CadranCerne), Color.white, Image.Type.Simple);
            GameObject anneau = Enfant(cadran.transform, "Anneau");
            Centrer(anneau, 22f, 22f);
            Peindre(anneau, ProceduralUI.Ring((int)Px(22f), Px(1.6f), CadranAnneau), Color.white, Image.Type.Simple);
            GameObject aiguille = Enfant(cadran.transform, "Aiguille");
            RectTransform ar = (RectTransform)aiguille.transform;
            ar.anchorMin = ar.anchorMax = ar.pivot = new Vector2(0.5f, 1f);
            ar.sizeDelta = new Vector2(Px(2.4f), Px(11f));
            ar.anchoredPosition = new Vector2(0f, -Px(4f));
            Peindre(aiguille, ProceduralUI.RoundedRectMask((int)Px(1.2f)), CadranCerne, Image.Type.Sliced);

            GameObject qui = Bloc("Qui", p.transform, false, Px(2f));
            qui.AddComponent<LayoutElement>().flexibleWidth = 1f;
            TextMeshProUGUI nom = Texte(qui.transform, "Handle", string.IsNullOrEmpty(Profil.handle) ? Inconnu : Profil.handle, Px(14f), NomEncre, DesignTokens.Current.hudSerifFont);
            nom.fontStyle = FontStyles.Bold;
            nom.overflowMode = TextOverflowModes.Ellipsis;
            int? j = JourServi?.Invoke();
            string jour = j > 0 ? j.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : Inconnu;
            Texte(qui.transform, "Sous", MafiaCleanCity.I18n.Libelle.Gabarit("profil.bloc.jour_n_votre_coffre", "JOUR {n} · VOTRE COFFRE", new Dictionary<string, string> { { "n", jour } }),
                  Px(7f), SousEncre, DesignTokens.Current.primaryFont).characterSpacing = 0.5f / 7f * 100f;
        }

        /// <summary>`.plaques` : quatre tuiles dorées, la première 1,25 fois plus large.</summary>
        private void Tuiles()
        {
            Espace(corps, Px(9f));
            GameObject rang = Bloc("Tuiles", corps, true, Px(4f));
            rang.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            Tuile(rang.transform, "Argent", Portefeuille == null ? Inconnu : Argent.DepuisCentimes(Portefeuille.cash_cents, Profil.locale), Lib("ARGENT"), 1.25f);
            Tuile(rang.transform, "Marks", Marks == null ? Inconnu : Marks.marks_balance.ToString(inv), Lib("MARKS"), 1f);
            Tuile(rang.transform, "Extras", Extras == null || Extras.skus == null ? Inconnu : Extras.skus.Length.ToString(inv), Lib("EXTRAS"), 1f);
            Tuile(rang.transform, "Palier", Palier == null || Palier.vocabulary_tier <= 0 ? Inconnu : Palier.vocabulary_tier.ToString(inv), Lib("PALIER"), 1f);
        }

        private static void Tuile(Transform rang, string nom, string valeur, string legende, float poids)
        {
            GameObject t = Bloc("T_" + nom, rang, false, Px(3f));
            t.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(1f), (int)Px(1f), (int)Px(1f), (int)Px(1f));
            LayoutElement le = t.AddComponent<LayoutElement>();
            le.preferredWidth = 0f; le.flexibleWidth = poids;
            Plaquer(t, TuileHaut, TuileBas, TuileBord, 0f);
            Texte(t.transform, "V", valeur, Px(10.5f), NomEncre, DesignTokens.Current.primaryFont).fontStyle = FontStyles.Bold;
            TextMeshProUGUI l = Texte(t.transform, "L", legende, Px(6f), TuileLegende, DesignTokens.Current.primaryFont);
            l.fontStyle = FontStyles.Bold;
            l.characterSpacing = 0.8f / 6f * 100f;
        }

        /// <summary>`.sec` : l'intertitre lettré en capitales.</summary>
        private void Section(string titre, float airAvant)
        {
            Espace(corps, airAvant + Px(5f));
            TextMeshProUGUI t = Texte(corps, "S_" + titre, titre, Px(6.5f), TiroirSous, DesignTokens.Current.primaryFont);
            t.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            t.characterSpacing = 1.7f / 6.5f * 100f;
            Espace(corps, Px(6f));
        }

        /// <summary>`.tir` : un tiroir — sa poignée, le titre et sa sous-ligne, la valeur à DROITE.</summary>
        private void Tiroir(string nom, string titre, string sous, string valeur, Color couleurValeur, bool absente)
        {
            GameObject r = Bloc("C_" + nom, corps, true, Px(9f));
            var h = r.GetComponent<HorizontalLayoutGroup>();
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandWidth = false;
            h.padding = new RectOffset((int)Px(9f), (int)Px(9f), (int)Px(7f), (int)Px(7f));
            Plaquer(r, TiroirHaut, TiroirBas, TiroirBord, 3f);

            GameObject poignee = Fixe(r.transform, "Poignee", 15f, 5f);
            Peindre(poignee, ProceduralUI.RoundedRectMask((int)Px(2.5f)), Color.white, Image.Type.Sliced);
            poignee.AddComponent<Mask>().showMaskGraphic = false;
            GameObject acier = Enfant(poignee.transform, "Acier");
            Etirer(acier);
            Peindre(acier, ProceduralUI.VerticalGradient((int)Px(5f), PoigneeHaut, PoigneeBas), Color.white, Image.Type.Simple);

            GameObject lab = Bloc("Lab", r.transform, false, Px(1f));
            LayoutElement ll = lab.AddComponent<LayoutElement>();
            ll.preferredWidth = 0f; ll.flexibleWidth = 1f;
            TextMeshProUGUI t = Texte(lab.transform, "L", titre, Px(9f), TiroirTitre, DesignTokens.Current.primaryFont);
            t.fontStyle = FontStyles.Bold;
            t.enableWordWrapping = true;
            if (sous != null)
                Texte(lab.transform, "N", sous, Px(6.5f), TiroirSous, DesignTokens.Current.primaryFont).enableWordWrapping = true;

            if (valeur == null) return;
            TextMeshProUGUI v = Texte(r.transform, "V", valeur, Px(9f), couleurValeur, DesignTokens.Current.primaryFont, TextAlignmentOptions.Right);
            v.fontStyle = absente ? FontStyles.Italic : FontStyles.Bold;
            LayoutElement vl = v.GetComponent<LayoutElement>();
            vl.preferredWidth = -1f; vl.flexibleWidth = 0f;
        }

        // ── outillage de mise en page ──

        /// <summary>Une plaque en dégradé vertical au filet de 1 px, hors mise en page sous le contenu. `rayonCss` 0 : angles droits.</summary>
        private static void Plaquer(GameObject go, Color haut, Color bas, Color bord, float rayonCss)
        {
            Peindre(go, rayonCss > 0f ? ProceduralUI.RoundedRectMask((int)Px(rayonCss)) : null, Color.white, rayonCss > 0f ? Image.Type.Sliced : Image.Type.Simple);
            go.AddComponent<Mask>().showMaskGraphic = false;
            GameObject fond = Enfant(go.transform, "Fond");
            Etirer(fond);
            Peindre(fond, ProceduralUI.VerticalGradient((int)Px(40f), haut, bas), Color.white, Image.Type.Simple);
            fond.transform.SetAsFirstSibling();
            GameObject filet = Enfant(go.transform, "Bord");
            Etirer(filet);
            Peindre(filet, ProceduralUI.RoundedRectOutline(Mathf.Max(2, (int)Px(rayonCss)), Px(1f), bord), Color.white, Image.Type.Sliced);
        }

        private static GameObject Enfant(Transform parent, string nom)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.AddComponent<LayoutElement>().ignoreLayout = true;
            return go;
        }

        private static GameObject Fixe(Transform parent, string nom, float largeurCss, float hauteurCss)
        {
            GameObject go = new GameObject(nom, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = Px(largeurCss);
            le.minHeight = le.preferredHeight = Px(hauteurCss);
            le.flexibleWidth = 0f;
            return go;
        }

        private static void Espace(Transform parent, float hauteur)
        {
            GameObject go = new GameObject("Espace", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = le.preferredHeight = hauteur;
        }

        private static void Etirer(GameObject go)
        {
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private static void Centrer(GameObject go, float largeurCss, float hauteurCss)
        {
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(Px(largeurCss), Px(hauteurCss));
        }

        /// <summary>⛔ Le `CanvasRenderer` d'abord (sans lui rien ne dessine) ; aucune plaque ne prend les raycasts.</summary>
        private static void Peindre(GameObject go, Sprite sprite, Color teinte, Image.Type type)
        {
            if (go.GetComponent<CanvasRenderer>() == null) go.AddComponent<CanvasRenderer>();
            Image im = go.AddComponent<Image>();
            im.sprite = sprite; im.color = teinte; im.type = type; im.raycastTarget = false;
        }

        /// <summary>⚠️ Masquage d'AFFICHAGE. Le serveur rend l'adresse en clair : ceci ne protège
        /// rien sur le fil, et l'écran le dit sous le champ plutôt que de laisser croire.</summary>
        private static string Masquer(string email)
        {
            if (string.IsNullOrEmpty(email)) return "—";
            int a = email.IndexOf('@');
            if (a <= 1) return email;
            return email.Substring(0, 1) + new string('•', System.Math.Min(a - 1, 6)) + email.Substring(a);
        }

        // ㉒ (passe UX 2026-09-26, table 63 v2) : l'état et la langue en MOTS — `ParValeur` sur la valeur SERVIE (clés profil.etat.*,
        // profil.langue.*), replis à l'octet de la table. Seul ACTIVE est visible (la connexion refuse les autres, auth.service.ts:229).
        private static readonly Dictionary<string, string> ReplisDEtat = new Dictionary<string, string> { { "ACTIVE", "en règle" } };
        private static readonly Dictionary<string, string> ReplisDeLangue = new Dictionary<string, string>
            { { "fr", "Français" }, { "en", "Anglais" } };

        public static string EtatDuCompte(string v) =>
            string.IsNullOrEmpty(v) ? "—"
            : MafiaCleanCity.I18n.Libelle.ParValeur("profil", "etat", v, ReplisDEtat.TryGetValue(v, out string mot) ? mot : "—");

        public static string LangueDuCompte(string v) =>
            string.IsNullOrEmpty(v) ? "—"
            : MafiaCleanCity.I18n.Libelle.ParValeur("profil", "langue", v, ReplisDeLangue.TryGetValue(v, out string mot) ? mot : v);

        private void Construire()
        {
            RectTransform selfRt = GetComponent<RectTransform>();
            if (selfRt == null) selfRt = gameObject.AddComponent<RectTransform>();

            // LE DÉCOR DE SCÈNE (CLIENT-2, design `Tools/decor-de-scene-2026-10-07/DESIGN.md`) : la scène du district à 0,24, le voile,
            // et le support B de `.cofr6` (158° : #333c46 → #232a32 42 % → #1a2027) — DÉCLARÉS au catalogue. Il remplace l'aplat
            // `surfaceBase` ; son `Decor/Capteur` garde le bloqueur de raycast que portait cet aplat.
            DecorPose decor = DecorDeScene.Poser(transform, DecorsDeScene.Profile);

            VerticalLayoutGroup v = gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(0, 0,
                                       0,   // le haut : sous la bande de scène (ReserverLaBande, juste dessous)
                                       (int)ShellChrome.BottomInsetPx);
            v.spacing = 0f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperCenter;
            // §5.6 du design : la pile commence SOUS max(barre, bande de scène 21 %), comme le coffre de la maquette.
            DecorDeScene.ReserverLaBande(v, decor, 0f);

            // LA PORTE : elle prend toute la hauteur restante ; la plaque porte le nom (plus de titre « LE PROFIL », la maquette n'en dessine pas).
            GameObject c = Bloc("Corps", transform, false, 0f);
            c.GetComponent<VerticalLayoutGroup>().padding = new RectOffset((int)Px(16f), (int)Px(16f), (int)Px(11f), (int)Px(18f));
            c.AddComponent<LayoutElement>().flexibleHeight = 1f;
            corps = (RectTransform)c.transform;

            videTexte = Texte(transform, "Vide", "", Px(11f), Creme2,
                              DesignTokens.Current.hudSerifFont, TextAlignmentOptions.Center);
            videTexte.gameObject.SetActive(false);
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

        /// <summary>Item 0.6 — les littéraux STATIQUES de cet écran passent par
        /// `profil.bloc.<slug>`, avec repli sur le littéral lui-même : tant que le dictionnaire
        /// ne porte pas la clé, l'affichage est BYTE-IDENTIQUE à avant. C'est ce qui rend la
        /// conversion sûre à livrer sans run.
        /// ⚠️ N'Y PASSENT PAS les textes venus du serveur : les faire traduire par un catalogue
        /// qui ne les connaît pas rendrait la même chaîne en prétendant l'avoir traduite.</summary>
        private static string Lib(string litteral) =>
            MafiaCleanCity.I18n.Libelle.De("profil", "bloc", litteral);

    }
}
