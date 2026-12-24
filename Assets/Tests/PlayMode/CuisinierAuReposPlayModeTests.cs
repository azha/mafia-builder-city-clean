using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using MafiaCleanCity.I18n;
using MafiaCleanCity.Operational;
using MafiaCleanCity.Operational.Lieutenant;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.CityMap.Tests
{
    // ⑦ — ÉTAT VIDE FAUX (passe UX 2026-09-26, table 63 v2) : « Aucune équipe rattachée » s'écrivait sans donnée. Un cuisinier AU REPOS
    // (servi : COOK + IDLE — les deux cuisiniers du kit mesuré, corps/007) dit « au repos : rien à cuire » et renvoie à ㉚. Hors réseau.
    //   C2  ⑥ (§G, planche F1) GARDE GÉOMÉTRIQUE : le panneau du cuisinier au repos CONTIENT son texte (hauteur ET largeur) et le
    //       métier « Cuisinier » n'est pas tronqué (« …depuis la chaî », « Cuisinie » sur la planche de 1fba6954)
    //   R1-1 deux cuisiniers au repos à la même phrase ⇒ UNE case ; deux phrases (LOW, HIGH) ⇒ deux cases
    //   R1-2 la case dit « La chaîne d'appro › » (clé servie) et l'appui mène à ㉚
    //   R1-3 un lieutenant qui n'est pas un cuisinier au repos n'a ni case ni rail : « Aucune équipe rattachée » n'est plus rendue
    //   C-4  la case au repos porte un bouton et la ligne d'or ; seule case inerte : « il manque un ingrédient » à labo inconnu (R1-4)
    //   R1-4 ingrédient secondaire manquant, labo inconnu ⇒ la phrase, sans ligne d'or, contour d'or ni bouton ; la case PRIMARY les garde
    //   P1-P4 palier C3 : labo connu ⇒ « Labo › » et la fiche de CE labo ; deux labos ⇒ deux cases ; PRIMARY ⇒ ㉚ ; lu à `RefreshRoster`
    [Category("CuisinierAuRepos")]
    public class CuisinierAuReposPlayModeTests
    {
        private GameObject hote;
        private OuvreurTemoin ouvreur;

        [TearDown]
        public void TearDown()
        {
            var c = Object.FindFirstObjectByType<Canvas>();
            if (c != null) Object.Destroy(c.gameObject);
            if (hote != null) Object.Destroy(hote);
            if (ouvreur != null) Object.DestroyImmediate(ouvreur.gameObject);
            I18nCatalog.Oublier();
        }

        /// <summary>La Famille montée SANS `Start` (aucun réseau) : un composant désactivé avant sa première frame ne l'appelle jamais
        /// (patron `RetourGpLotC.MonterLieutenant`).</summary>
        private LieutenantScreenController Monter()
        {
            hote = new GameObject("LieutenantScreenController_Cases");
            var ecran = hote.AddComponent<LieutenantScreenController>();
            ecran.enabled = false;
            ecran.ClearRules();
            return ecran;
        }

        private static RosterRow Lieutenant(string id, string archetype, string bande) => new RosterRow
        {
            lieutenant_id = id, name = id, archetype = archetype, op_state_band = "IDLE", rule_count_band = "NONE",
            tenure_bucket = "FRESH", precursor_stock_band = bande,
        };

        private static Transform[] Arbre() => Object.FindFirstObjectByType<Canvas>().GetComponentsInChildren<Transform>(true);
        private static Transform[] Cases() => Arbre().Where(t => t.name.StartsWith("EquipeSlot_")).ToArray();

        [UnityTest]
        public IEnumerator R1_1_UneCaseParPhraseDistincte()
        {
            LieutenantScreenController ecran = Monter();
            ecran.RendreRosterDepuis(new[] { Lieutenant("lt-a", "COOK", "LOW"), Lieutenant("lt-b", "COOK", "LOW") });
            yield return null;   // `Destroy` est différé
            Assert.AreEqual(1, Cases().Length, "même phrase : dite une fois");
            Assert.AreEqual(1, Arbre().Count(t => t.name.StartsWith("EquipeIndent_")), "pas de rail orphelin");

            ecran.RendreRosterDepuis(new[] { Lieutenant("lt-a", "COOK", "LOW"), Lieutenant("lt-b", "COOK", "LOW") });
            yield return null;
            Assert.AreEqual(1, Cases().Length, "un rafraîchissement redit la phrase : rien ne survit à la passe de rendu");

            ecran.RendreRosterDepuis(new[] { Lieutenant("lt-a", "COOK", "LOW"), Lieutenant("lt-b", "COOK", "HIGH") });
            yield return null;
            Assert.AreEqual(2, Cases().Length, "contrôle : deux stocks différents, deux phrases, deux cases");
        }

        [UnityTest]
        public IEnumerator R1_2_C4_LaCaseDitOuElleMene_EtLAppuiYMene()
        {
            I18nCatalog.ChargerPourTest("fr", new System.Collections.Generic.Dictionary<string, string>
            {
                { "plus.entree.la_chaine_d_appro", "§Appro" },
            });
            LieutenantScreenController ecran = Monter();
            ecran.RendreRosterDepuis(new[] { Lieutenant("lt-a", "COOK", "LOW") });
            yield return null;
            Transform caseAuRepos = Cases().Single();
            TextMeshProUGUI ligne = caseAuRepos.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "VersLAppro");
            Assert.AreEqual("§Appro ›", ligne.text, "le texte SERVI, suivi du chevron");
            Assert.AreEqual(MafiaCleanCity.Theme.DesignTokens.Current.hudMoneyUnderlineGold, ligne.color, "en or");
            Button bouton = caseAuRepos.GetComponent<Button>();
            Assert.IsNotNull(bouton, "toute la case est le bouton");
            int avant = ecran.RenvoisALaChaineDAppro;
            bouton.onClick.Invoke();
            Assert.AreEqual(avant + 1, ecran.RenvoisALaChaineDAppro);
        }

        [UnityTest]
        public IEnumerator R1_4_IngredientManquant_NiLienNiOrNiBouton_LaCaseSuivanteLesGarde()
        {
            foreach (string secondaire in new[] { "THALMITE", "GARNET_SALT" })
            {
                LieutenantScreenController ecran = Monter();
                RosterRow sans = Lieutenant("lt-a", "COOK", "LOW"); sans.cook_blocker = secondaire;
                RosterRow avec = Lieutenant("lt-b", "COOK", "LOW"); avec.cook_blocker = "PRIMARY";
                ecran.RendreRosterDepuis(new[] { sans, avec });   // la secondaire EN PREMIER : elle ne prive pas la suivante de l'or
                yield return null;
                Assert.AreEqual(2, Cases().Length, secondaire);
                Transform inerte = Cases().Single(t => t.name == "EquipeSlot_0"), active = Cases().Single(t => t.name == "EquipeSlot_1");

                Assert.AreEqual(LieutenantScreenController.TexteDuCuisinierAuRepos(sans),
                    inerte.GetComponentsInChildren<TextMeshProUGUI>(true).Single().text, "la phrase reste, seule : aucune ligne d'or");
                Assert.IsNull(inerte.GetComponent<Button>(), "aucun bouton");
                Assert.IsFalse(inerte.GetComponent<Image>().raycastTarget, "le doigt n'y accroche rien");
                Assert.IsFalse(ContourDor(inerte), "aucun contour d'or");

                Assert.IsNotNull(active.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "VersLAppro"));
                Assert.IsNotNull(active.GetComponent<Button>(), "PRIMARY : la case mène à ㉚");
                Assert.IsTrue(active.GetComponent<Image>().raycastTarget);
                Assert.IsTrue(ContourDor(active), "contrôle positif : la lecture du contour voit l'or");

                Object.Destroy(Object.FindFirstObjectByType<Canvas>().gameObject);
                Object.Destroy(hote);
                yield return null;
            }
        }

        // ── Palier C3 — « il manque un ingrédient » mène à la fiche du labo ─────────────────────────────────────────────────────────
        // Contrôle positif (spec C3) : ouvrir ㉚ depuis la case secondaire doit rougir P1 (compteur de ㉚ inchangé ET fiche ouverte).

        private sealed class OuvreurTemoin : MonoBehaviour, MafiaCleanCity.Shell.IOuvreurDeFicheOperationnelle
        {
            public readonly System.Collections.Generic.List<string> Ouvertes = new System.Collections.Generic.List<string>();
            public bool OuvrirFicheOperationnelle(string buildingId) { Ouvertes.Add(buildingId); return true; }
        }

        private OuvreurTemoin PoserLOuvreur()
        {
            var go = new GameObject("OuvreurTemoin");
            ouvreur = go.AddComponent<OuvreurTemoin>();
            Assert.AreSame(ouvreur, MafiaCleanCity.Shell.OuvreurDeFicheOperationnelleLocator.Find(), "anti-vacuité : la case trouvera le témoin");
            return ouvreur;
        }

        private static RosterRow SansIngredient(string id, string secondaire = "THALMITE")
        {
            RosterRow r = Lieutenant(id, "COOK", "LOW"); r.cook_blocker = secondaire;
            return r;
        }

        private static MafiaCleanCity.Shell.BatimentPossedeDto Batiment(string id, params string[] lieutenants) =>
            new MafiaCleanCity.Shell.BatimentPossedeDto { building = id, operational_type = "lab", lieutenant_ids = lieutenants };

        [UnityTest]
        public IEnumerator P1_LaboConnu_UnToucherOuvreLaFicheDeCeLabo_JamaisLAppro()
        {
            OuvreurTemoin temoin = PoserLOuvreur();
            foreach (string secondaire in new[] { "THALMITE", "GARNET_SALT" })
            {
                LieutenantScreenController ecran = Monter();
                temoin.Ouvertes.Clear();
                ecran.RendreRosterDepuis(new[] { SansIngredient("lt-a", secondaire) },
                    new[] { Batiment("labo-autre", "lt-z"), Batiment("labo-7", "lt-a") });
                yield return null;
                Transform c = Cases().Single();
                Assert.AreEqual("Labo ›", c.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "VersLeLabo").text);
                Assert.IsTrue(ContourDor(c), "contour d'or");
                Assert.IsTrue(c.GetComponent<Image>().raycastTarget);
                int avant = ecran.RenvoisALaChaineDAppro;
                c.GetComponent<Button>().onClick.Invoke();
                CollectionAssert.AreEqual(new[] { "labo-7" }, temoin.Ouvertes, secondaire);
                Assert.AreEqual(avant, ecran.RenvoisALaChaineDAppro, "jamais ㉚");

                Object.Destroy(Object.FindFirstObjectByType<Canvas>().gameObject);
                Object.Destroy(hote);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator P2_DeuxCuisiniersDeuxLabos_DeuxCasesDeuxFiches_MemeLaboUneCase()
        {
            OuvreurTemoin temoin = PoserLOuvreur();
            LieutenantScreenController ecran = Monter();
            var deux = new[] { SansIngredient("lt-a"), SansIngredient("lt-b") };
            ecran.RendreRosterDepuis(deux, new[] { Batiment("labo-1", "lt-a"), Batiment("labo-2", "lt-b") });
            yield return null;
            Assert.AreEqual(2, Cases().Length, "même phrase, deux labos : deux cases");
            foreach (string nom in new[] { "EquipeSlot_0", "EquipeSlot_1" })
                Cases().Single(t => t.name == nom).GetComponent<Button>().onClick.Invoke();
            CollectionAssert.AreEqual(new[] { "labo-1", "labo-2" }, temoin.Ouvertes);

            ecran.RendreRosterDepuis(deux, new[] { Batiment("labo-1", "lt-a", "lt-b") });
            yield return null;
            Assert.AreEqual(1, Cases().Length, "même phrase, même labo : dite une fois");
        }

        [UnityTest]
        public IEnumerator P3_PrimaireToujoursLAppro_LaboInconnuInerte()
        {
            OuvreurTemoin temoin = PoserLOuvreur();
            LieutenantScreenController ecran = Monter();
            RosterRow primaire = Lieutenant("lt-a", "COOK", "LOW"); primaire.cook_blocker = "PRIMARY";
            ecran.RendreRosterDepuis(new[] { primaire }, new[] { Batiment("labo-7", "lt-a") });
            yield return null;
            int avant = ecran.RenvoisALaChaineDAppro;
            Cases().Single().GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(avant + 1, ecran.RenvoisALaChaineDAppro, "PRIMARY : ㉚, même avec un labo connu");
            Assert.IsEmpty(temoin.Ouvertes);

            foreach (var batiments in new[]
                     {
                         null, new MafiaCleanCity.Shell.BatimentPossedeDto[0], new[] { Batiment("labo-7", "lt-z") },
                         new[] { Batiment("labo-7", null) },
                     })
            {
                ecran.RendreRosterDepuis(new[] { SansIngredient("lt-a") }, batiments);
                yield return null;
                Assert.IsNull(Cases().Single().GetComponent<Button>(), "labo inconnu ou non lu : inerte");
            }
        }

        [UnityTest]
        public IEnumerator P4_RefreshRosterLitLeLabo_PuisRedessine()
        {
            var sonde = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
            sonde.Start();
            int port = ((System.Net.IPEndPoint)sonde.LocalEndpoint).Port;
            sonde.Stop();
            var ecouteur = new System.Net.HttpListener();
            ecouteur.Prefixes.Add($"http://127.0.0.1:{port}/");
            ecouteur.Start();
            try
            {
                const string roster = "{\"payload\":{\"data\":{\"lieutenants\":[{\"lieutenant_id\":\"lt-a\",\"name\":\"Lt. Tull\",\"archetype\":\"COOK\"," +
                                      "\"op_state_band\":\"IDLE\",\"rule_count_band\":\"NONE\",\"precursor_stock_band\":\"LOW\",\"cook_blocker\":\"THALMITE\"," +
                                      "\"tenure_bucket\":\"FRESH\"}]}}}";
                Repondre(ecouteur, roster);
                OuvreurTemoin temoin = PoserLOuvreur();
                LieutenantScreenController ecran = Monter();
                ecran.ClientDesDecisions.BaseUrl = $"http://127.0.0.1:{port}";
                ecran.SetToken("jeton");

                int lectures = 0;
                ecran.LectureMesBatiments = (ok, err) => { lectures++; return Servis(ok, new[] { Batiment("labo-7", "lt-a") }); };
                yield return ecran.RefreshRoster();
                yield return null;
                Assert.AreEqual(1, lectures);
                Cases().Single().GetComponent<Button>().onClick.Invoke();
                CollectionAssert.AreEqual(new[] { "labo-7" }, temoin.Ouvertes);

                ecran.LectureMesBatiments = (ok, err) => Echoue(err);
                yield return ecran.RefreshRoster();
                yield return null;
                Assert.IsNull(Cases().Single().GetComponent<Button>(), "lecture manquée : inerte, jamais le labo d'avant");
            }
            finally { ecouteur.Close(); }
        }

        private static IEnumerator Servis(System.Action<MafiaCleanCity.Shell.BatimentPossedeDto[]> ok, MafiaCleanCity.Shell.BatimentPossedeDto[] b)
        {
            yield return null;
            ok(b);
        }

        private static IEnumerator Echoue(System.Action<long, string> err)
        {
            yield return null;
            err(503, "indisponible");
        }

        private static void Repondre(System.Net.HttpListener ecouteur, string corps)
        {
            ecouteur.BeginGetContext(ar =>
            {
                try
                {
                    System.Net.HttpListenerContext ctx = ecouteur.EndGetContext(ar);
                    byte[] octets = System.Text.Encoding.UTF8.GetBytes(corps);
                    ctx.Response.ContentType = "application/json";
                    ctx.Response.OutputStream.Write(octets, 0, octets.Length);
                    ctx.Response.Close();
                    Repondre(ecouteur, corps);
                }
                catch (System.Exception) { }   // écouteur fermé : fin du test
            }, null);
        }

        /// <summary>La teinte du contour est CUITE dans le sprite : on lit son texel le plus opaque.</summary>
        private static bool ContourDor(Transform caseAuRepos)
        {
            Color32 encre = default;
            foreach (Color32 px in caseAuRepos.GetComponent<Image>().sprite.texture.GetPixels32()) if (px.a > encre.a) encre = px;
            Color32 or = MafiaCleanCity.Theme.DesignTokens.Current.hudMoneyUnderlineGold;
            return Mathf.Abs(encre.r - or.r) <= 2 && Mathf.Abs(encre.g - or.g) <= 2 && Mathf.Abs(encre.b - or.b) <= 2;
        }

        [UnityTest]
        public IEnumerator R1_3_SansCuisinierAuRepos_NiCaseNiRail()
        {
            LieutenantScreenController ecran = Monter();
            ecran.RendreRosterDepuis(new[] { Lieutenant("lt-s", "SECURITY", null) });
            yield return null;
            Assert.IsTrue(Arbre().Any(t => t.name.StartsWith("RosterRow_")), "anti-vacuité : le rang est rendu");
            Assert.IsEmpty(Cases(), "aucune case inerte");
            Assert.IsFalse(Arbre().Any(t => t.name.StartsWith("EquipeIndent_")), "ni rail");
            Assert.IsFalse(Object.FindFirstObjectByType<Canvas>().GetComponentsInChildren<TextMeshProUGUI>(true)
                .Any(t => t.text.Contains("Aucune équipe rattachée")));
        }

        [UnityTest]
        public IEnumerator C2_LePanneauContientSonTexte_EtLeMetierNEstPasCoupe()
        {
            hote = new GameObject("LieutenantScreenController_Repos");
            var ecran = hote.AddComponent<LieutenantScreenController>();
            yield return null;
            yield return null;   // l'écran bâtit son arbre avant qu'on lui donne des données
            ecran.RendreRosterDepuis(new[]
            {
                new RosterRow { lieutenant_id = "lt-tull", name = "Lt. Tull", archetype = "COOK",
                    op_state_band = "IDLE", rule_count_band = "NONE", tenure_bucket = "FRESH" },
            });
            // mesurer dans la MÊME frame (patron IconesArchetype : une frame cédée laisse le roster réel effacer celui-ci)
            var canvas = Object.FindFirstObjectByType<Canvas>();
            Assert.IsNotNull(canvas, "aucun Canvas : l'écran n'a pas bâti son interface");
            Canvas.ForceUpdateCanvases();
            foreach (var g in canvas.GetComponentsInChildren<LayoutGroup>(true).Reverse())
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)g.transform);
            Canvas.ForceUpdateCanvases();

            TextMeshProUGUI texte = canvas.GetComponentsInChildren<TextMeshProUGUI>(true)
                .FirstOrDefault(t => t.name == "Texte" && t.transform.parent.name.StartsWith("EquipeSlot_"));
            Assert.IsNotNull(texte, "le panneau du cuisinier au repos n'est pas rendu");
            StringAssert.Contains("d’appro", texte.text, "la seconde phrase est bien là");
            texte.ForceMeshUpdate();
            RectTransform cadre = (RectTransform)texte.transform.parent;
            Assert.LessOrEqual(texte.preferredHeight, texte.rectTransform.rect.height + 0.5f,
                $"le texte ({texte.preferredHeight:0.#}) déborde la hauteur de son rect ({texte.rectTransform.rect.height:0.#})");
            Assert.LessOrEqual(texte.textBounds.size.x, cadre.rect.width + 0.5f, "le texte déborde la largeur du cadre");
            Assert.LessOrEqual(texte.rectTransform.rect.height, cadre.rect.height + 0.5f, "le rect du texte sort du cadre");
            Assert.IsFalse(texte.isTextTruncated, "jamais tronqué");

            TextMeshProUGUI versLAppro = cadre.GetComponentsInChildren<TextMeshProUGUI>(true).Single(t => t.name == "VersLAppro");
            versLAppro.ForceMeshUpdate();
            Assert.IsFalse(versLAppro.isTextTruncated, "la ligne d'or n'est pas tronquée");
            Assert.LessOrEqual(versLAppro.preferredHeight, versLAppro.rectTransform.rect.height + 0.5f, "la ligne d'or tient dans son rect");

            TextMeshProUGUI metier = canvas.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t.name == "Metier");
            Assert.IsNotNull(metier);
            metier.ForceMeshUpdate();
            Assert.IsFalse(metier.isTextTruncated, $"« {metier.text} » tronqué");
            Assert.LessOrEqual(metier.preferredWidth, metier.rectTransform.rect.width + 0.5f,
                $"« {metier.text} » : {metier.preferredWidth:0.#} pour un rect de {metier.rectTransform.rect.width:0.#}");
        }

        [Test]
        public void C1_CuisinierAuRepos_SeulementCookEtIdle()
        {
            Assert.IsTrue(LieutenantScreenController.EstCuisinierAuRepos(new RosterRow { archetype = "COOK", op_state_band = "IDLE" }), "le kit mesuré");
            Assert.IsFalse(LieutenantScreenController.EstCuisinierAuRepos(new RosterRow { archetype = "COOK", op_state_band = "ACTIVE" }));
            Assert.IsFalse(LieutenantScreenController.EstCuisinierAuRepos(new RosterRow { archetype = "MUSCLE", op_state_band = "IDLE" }));
            Assert.IsFalse(LieutenantScreenController.EstCuisinierAuRepos(null));
        }

        // ── ⑥ (L2 client, 07/10) — la phrase SUIT le stock du labo servi au roster : `precursor_stock_band` ───────────────────────────
        //   S1  LOW / MEDIUM / HIGH disent la phrase ratifiée par l'atelier (08/10) ; NONE, vide et inconnue celle d'avant (jamais « pleine » pour HIGH)
        //   S2  GARDE épinglée sur la valeur SERVIE : MEDIUM, pas MODERATE (≠ `DealerCashBand`) — un MODERATE servi n'est pas un stock moyen
        //   S3  la clé se lit dans le corps du roster (type fermé, jamais null) ; le DTO la déclare AVANT qu'elle soit servie (forme G)

        private static string Texte(string bande) =>
            LieutenantScreenController.TexteDuCuisinierAuRepos(new RosterRow { archetype = "COOK", op_state_band = "IDLE", precursor_stock_band = bande });

        [Test]
        public void S1_LesTroisBandesRatifiees_DisentLeurPhrase_LesAutresCellesDAvant()
        {
            Libelle.RemettreLesCompteurs();
            string avant = Texte(null);
            StringAssert.Contains("rien \u00e0 cuire", avant);
            StringAssert.Contains("d\u2019appro", avant, "« rien à cuire » et le renvoi à ㉚");
            foreach (string bande in new[] { "NONE", "", "INCONNUE" })
                Assert.AreEqual(avant, Texte(bande), $"bande « {bande} » : aucune phrase ratifiée, donc celle d'avant — jamais une phrase inventée");
            // MOTS-GENERES 08/10 ligne 2 : une phrase par bande, recopiée à l'octet (U+00A0 devant « : » de LOW, U+2019 partout)
            Assert.AreEqual("Au repos\u00A0: il ne reste presque rien \u00e0 cuire. Commandez de la mati\u00e8re depuis la cha\u00eene d\u2019appro.", Texte("LOW"));
            Assert.AreEqual("Au repos, alors qu\u2019il y a de la mati\u00e8re au labo. La cha\u00eene d\u2019appro dit ce qui arrive.", Texte("MEDIUM"));
            Assert.AreEqual("Au repos, et la mati\u00e8re s\u2019entasse au labo. La cha\u00eene d\u2019appro dit ce qui arrive.", Texte("HIGH"));
            foreach (string bande in new[] { "LOW", "MEDIUM", "HIGH" })
            {
                Assert.AreNotEqual(avant, Texte(bande), $"{bande} : sa propre phrase");
                StringAssert.Contains("cha\u00eene d\u2019appro", Texte(bande), $"{bande} : le renvoi à ㉚ reste (le geste est câblé pour tout cuisinier au repos)");
            }
            StringAssert.DoesNotContain("pleine", string.Join("|", new[] { "LOW", "MEDIUM", "HIGH" }.Select(Texte)),
                "HIGH = plus de 50 unités en ABSOLU, pas une réserve pleine (la faute de ㉟)");
            CollectionAssert.AreEquivalent(new[] { "famille.vide.au_repos_stock.low", "famille.vide.au_repos_stock.medium", "famille.vide.au_repos_stock.high" },
                Libelle.ClesEnRepli.Where(k => k.StartsWith("famille.vide.au_repos_stock.")).ToArray(), "sans bundle, chacune des trois clés dérivées de la VALEUR est demandée, une fois");
            Assert.IsNull(LieutenantScreenController.PhraseDeLAtelier("NONE"), "NONE n'en a pas besoin : c'est la phrase d'avant");
            Assert.IsNull(LieutenantScreenController.PhraseDeLAtelier(null));
        }

        [Test]
        public void S2_Garde_LaValeurServieEstMedium_PasModerate()
        {
            CollectionAssert.AreEqual(new[] { "NONE", "LOW", "MEDIUM", "HIGH" }, LieutenantScreenController.BandesDeStock,
                "`StockBand` du back (precursor-stock-band.ts:16), recopié : MEDIUM, pas MODERATE");
            string avant = Texte(null);
            Assert.AreEqual(avant, Texte("MODERATE"), "MODERATE est une valeur de `DealerCashBand` : pour un stock, une valeur INCONNUE ⇒ la phrase d'avant");
            Assert.AreEqual(avant, Texte("FULL"));
            Assert.AreEqual(avant, LieutenantScreenController.TexteDuCuisinierAuRepos(null));
        }

        [Test]
        public void S3_LaCleSeLitDansLeRoster_CleDeRosterSeulement()
        {
            const string corps = "{\"payload\":{\"data\":{\"lieutenants\":[{\"lieutenant_id\":\"lt\",\"name\":\"Lt. Tull\",\"archetype\":\"COOK\"," +
                                 "\"op_state_band\":\"IDLE\",\"rule_count_band\":\"NONE\",\"precursor_stock_band\":\"MEDIUM\",\"tenure_bucket\":\"FRESH\"}]}}}";
            RosterRow r = JsonUtility.FromJson<RosterListEnvelope>(corps).payload.data.lieutenants[0];
            Assert.AreEqual("MEDIUM", r.precursor_stock_band);
            Assert.AreEqual("FRESH", r.tenure_bucket, "les autres clés passent toujours");
            Assert.IsNull(JsonUtility.FromJson<RosterListEnvelope>(corps.Replace("\"precursor_stock_band\":\"MEDIUM\",", ""))
                .payload.data.lieutenants[0].precursor_stock_band, "un back antérieur au lot ne la sert pas : null ⇒ la phrase d'avant");
        }

        // ── L2-b — `cook_blocker` au roster : la table Famille, 4 bandes × 4 colonnes ───────────────────────────────────────────────
        //   B1  secondaire + LOW/MEDIUM/HIGH ⇒ « il manque un ingrédient » ; toutes les autres cases gardent la phrase d'avant le lot
        //   B2  la clé se lit dans le corps du roster ; absente ⇒ null

        private static string Texte(string bande, string bloque) =>
            LieutenantScreenController.TexteDuCuisinierAuRepos(new RosterRow
            {
                archetype = "COOK", op_state_band = "IDLE", precursor_stock_band = bande, cook_blocker = bloque,
            });

        [Test]
        public void B1_LaTableBandeFoisBlocage_CaseParCase()
        {
            Libelle.RemettreLesCompteurs();
            const string manque = "Au repos\u00A0: il manque un ingr\u00e9dient, pas de la mati\u00e8re premi\u00e8re.";
            foreach (string bande in new[] { "NONE", "LOW", "MEDIUM", "HIGH", null, "INCONNUE" })
            {
                string avant = Texte(bande);
                bool connue = bande == "LOW" || bande == "MEDIUM" || bande == "HIGH";
                foreach (string bloque in new[] { "NONE", "PRIMARY", "", null, "INCONNU" })
                    Assert.AreEqual(avant, Texte(bande, bloque), $"bande {bande}, blocage « {bloque} » : la phrase d'avant");
                foreach (string bloque in new[] { "THALMITE", "GARNET_SALT" })
                    Assert.AreEqual(connue ? manque : avant, Texte(bande, bloque), $"bande {bande}, blocage {bloque}");
            }
            CollectionAssert.Contains(Libelle.ClesEnRepli.ToArray(), "famille.vide.manque_un_ingredient");
        }

        [Test]
        public void B2_LeBlocageSeLitDansLeRoster()
        {
            const string corps = "{\"payload\":{\"data\":{\"lieutenants\":[{\"lieutenant_id\":\"lt\",\"cook_blocker\":\"GARNET_SALT\"}]}}}";
            Assert.AreEqual("GARNET_SALT", JsonUtility.FromJson<RosterListEnvelope>(corps).payload.data.lieutenants[0].cook_blocker);
            Assert.IsNull(JsonUtility.FromJson<RosterListEnvelope>(corps.Replace(",\"cook_blocker\":\"GARNET_SALT\"", ""))
                .payload.data.lieutenants[0].cook_blocker, "non servi : non lu");
        }
    }
}
