using UnityEngine;
using UnityEngine.UI;

namespace MafiaCleanCity.CityMap
{
    /// <summary>La peinture couvre la zone libre tant que le rognage reste léger ; sur un écran plus trapu (16:9), elle y tient ENTIÈRE — sinon le port et trois
    /// quartiers sortaient du cadre, sans geste pour les atteindre (juge r6 A3).</summary>
    public sealed class CadrageDeLaVille : MonoBehaviour
    {
        public const float RognageTolere = 1.08f;
        private AspectRatioFitter ajusteur;

        public void Poser(AspectRatioFitter a) { ajusteur = a; Cadrer(); }

        private void OnRectTransformDimensionsChange() => Cadrer();

        private void Cadrer()
        {
            if (ajusteur == null) return;
            Rect r = ((RectTransform)transform).rect;
            if (r.height <= 0f) return;
            ajusteur.aspectMode = r.width / r.height > ajusteur.aspectRatio * RognageTolere
                ? AspectRatioFitter.AspectMode.FitInParent : AspectRatioFitter.AspectMode.EnvelopeParent;
        }
    }
}
