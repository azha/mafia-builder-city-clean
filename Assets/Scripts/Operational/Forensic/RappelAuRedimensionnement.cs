using UnityEngine;

namespace MafiaCleanCity.Operational
{
    /// <summary>Rappelle quand le RectTransform de son objet change de taille.</summary>
    public sealed class RappelAuRedimensionnement : MonoBehaviour
    {
        public System.Action Quand;
        private void OnRectTransformDimensionsChange() => Quand?.Invoke();
    }
}
