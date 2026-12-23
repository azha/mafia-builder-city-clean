using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MafiaCleanCity.Shell;
using Object = UnityEngine.Object;

namespace MafiaCleanCity.Tests
{
    /// <summary>UN TÉLÉPHONE ENTIER, debout, réduit à la taille de la fenêtre de jeu (spec « fenêtres sourdes » §4, 23/12).
    ///
    /// Il fait tenir ensemble un FORMAT nommé (1080×1920 ou 1080×2400) et le VRAI toucher : le canvas reste en Overlay (les aides
    /// de `ProductionClickSupport` et `RaycastAll` le supposent), et le format vient d'un `CanvasScaler` en `Expand` dont la
    /// référence tient toujours entière dans la fenêtre de jeu. `Cadre` fait 1280 unités de large, comme au téléphone.
    /// ⛔ Il ne prouve aucun pixel : ce n'est pas une planche.
    ///
    /// `Dispose` détruit tout et REND l'EventSystem courant et les marges du chrome trouvés à l'entrée.</summary>
    public sealed class TelephoneDebout : IDisposable
    {
        public const float Largeur = 1280f;
        /// <summary>Les marges du chrome à 1080×1920 (84,2 et 90 px CSS, relevées sur les planches), en unités du canvas.</summary>
        public const float HautDuChrome = 275f, BasDuChrome = 294f;

        public readonly Canvas Toile;
        public readonly RectTransform Cadre;

        private readonly GameObject toileGo, esGo;
        private readonly EventSystem ancien;
        private readonly float hautAvant, basAvant;

        public TelephoneDebout(int hauteurPx)
        {
            hautAvant = ShellChrome.TopInsetPx;
            basAvant = ShellChrome.BottomInsetPx;
            ancien = EventSystem.current;
            Vector2 taille = new Vector2(Largeur, Largeur * hauteurPx / 1080f);

            toileGo = new GameObject("TelephoneDebout", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Toile = toileGo.GetComponent<Canvas>();
            Toile.renderMode = RenderMode.ScreenSpaceOverlay;
            Toile.sortingOrder = 30000;   // un canvas résiduel d'un voisin ne passe pas devant le doigt
            CanvasScaler echelle = toileGo.GetComponent<CanvasScaler>();
            echelle.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            echelle.referenceResolution = taille;
            echelle.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            var cadreGo = new GameObject("Cadre", typeof(RectTransform));
            cadreGo.transform.SetParent(toileGo.transform, false);
            Cadre = (RectTransform)cadreGo.transform;
            Cadre.anchorMin = Cadre.anchorMax = Cadre.pivot = new Vector2(0.5f, 0.5f);
            Cadre.sizeDelta = taille;

            esGo = new GameObject("EsTelephone", typeof(EventSystem));
            EventSystem.current = esGo.GetComponent<EventSystem>();

            ShellChrome.PublierInsets(HautDuChrome, BasDuChrome);
        }

        /// <summary>Monte un locataire comme le shell : hôte étiré sous `Cadre`, et `SetMountParent(Cadre)` DANS LE MÊME bloc
        /// synchrone que l'`AddComponent` — une image d'écart suffit pour que `Start` bâtisse l'écran sur tout le canvas.</summary>
        public T Monter<T>() where T : MonoBehaviour, IShellTenant
        {
            var hote = new GameObject("Hote_" + typeof(T).Name, typeof(RectTransform));
            hote.transform.SetParent(Cadre, false);
            var rt = (RectTransform)hote.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            T ecran = hote.AddComponent<T>();
            ecran.SetMountParent(Cadre);
            return ecran;
        }

        /// <summary>N°0 — l'INSTRUMENT est posé : `Cadre` fait 1280 de large, tient entier dans la fenêtre de jeu, et la racine
        /// de l'écran (son nom) a sa largeur. Un rouge ici accuse l'instrument ou le monde, jamais l'écran.</summary>
        public RectTransform AssertPose(string nomDeLaRacine)
        {
            Assert.AreEqual(Largeur, Cadre.rect.width, 1f, "N°0 (instrument) : le Cadre ne fait pas 1280 de large");
            var coins = new Vector3[4];
            Cadre.GetWorldCorners(coins);
            foreach (Vector3 c in coins)
            {
                Assert.That(c.x, Is.InRange(-1f, Screen.width + 1f), "N°0 (instrument) : un coin du Cadre sort de la fenêtre de jeu (x)");
                Assert.That(c.y, Is.InRange(-1f, Screen.height + 1f), "N°0 (instrument) : un coin du Cadre sort de la fenêtre de jeu (y)");
            }
            RectTransform racine = null;
            foreach (RectTransform t in Cadre.GetComponentsInChildren<RectTransform>(true))
                if (t.name == nomDeLaRacine) { racine = t; break; }
            Assert.IsNotNull(racine, "N°0 (instrument) : racine « " + nomDeLaRacine + " » introuvable sous le Cadre");
            Assert.AreEqual(Cadre.rect.width, racine.rect.width, 1f,
                "N°0 (instrument) : « " + nomDeLaRacine + " » s'est bâti sur un autre rect que le Cadre — tout le reste mesurerait un autre téléphone");
            return racine;
        }

        /// <summary>Le point d'écran du centre de `rt` (canvas Overlay : caméra nulle).</summary>
        public static Vector2 Centre(RectTransform rt) => RectTransformUtility.WorldToScreenPoint(null, rt.TransformPoint(rt.rect.center));

        /// <summary>Le premier graphique touché au point d'écran, par le VRAI raycast de l'EventSystem courant (null : rien).</summary>
        public static GameObject PremierTouche(Vector2 point)
        {
            var es = EventSystem.current;
            Assert.IsNotNull(es, "précondition : un EventSystem courant");
            var r = new List<RaycastResult>();
            es.RaycastAll(new PointerEventData(es) { position = point }, r);
            return r.Count == 0 ? null : r[0].gameObject;
        }

        /// <summary>Qui prendrait un GLISSÉ parti de ce point (null : personne).</summary>
        public static GameObject QuiGlisse(Vector2 point)
        {
            GameObject touche = PremierTouche(point);
            return touche == null ? null : ExecuteEvents.GetEventHandler<IDragHandler>(touche);
        }

        /// <summary>`element` est-il ENTIER dans `fenetre`, à 1 unité près ?</summary>
        public static bool DansLaFenetre(RectTransform fenetre, RectTransform element)
        {
            var coins = new Vector3[4];
            element.GetWorldCorners(coins);
            float bas = fenetre.InverseTransformPoint(coins[0]).y, haut = fenetre.InverseTransformPoint(coins[1]).y;
            return bas >= fenetre.rect.yMin - 1f && haut <= fenetre.rect.yMax + 1f;
        }

        public void Dispose()
        {
            Object.DestroyImmediate(toileGo);
            Object.DestroyImmediate(esGo);
            if (ancien != null) EventSystem.current = ancien;
            ShellChrome.PublierInsets(hautAvant, basAvant);
        }
    }
}
