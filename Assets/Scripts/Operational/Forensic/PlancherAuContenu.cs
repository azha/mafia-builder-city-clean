using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MafiaCleanCity.Operational
{
    /// <summary>㊴ F3 (juge visuel r1 12/11) — un bloc d'une pile qui doit valoir EXACTEMENT son contenu, jamais moins. Sans plancher, un `VerticalLayoutGroup` parent à court
    /// de place interpole chaque enfant entre son min et sa préférée : un min de 0 laisse écraser le bloc jusqu'à 0 u (mesuré au banc par ScreenB7RG9). Actif, son
    /// `minHeight` vaut la hauteur préférée du `VerticalLayoutGroup` du même objet (calculée avant lui : ajouté après le groupe) ; inactif (−1), il ne pèse rien et le
    /// `LayoutElement` du bloc décide. Priorité 2 &gt; celle du `LayoutElement` (1).</summary>
    [DisallowMultipleComponent]
    public sealed class PlancherAuContenu : UIBehaviour, ILayoutElement
    {
        private VerticalLayoutGroup groupe;
        private bool actif;

        /// <summary>Allume ou éteint le plancher, et redemande la mise en page.</summary>
        public bool Actif
        {
            get => actif;
            set
            {
                if (actif == value) return;
                actif = value;
                LayoutRebuilder.MarkLayoutForRebuild((RectTransform)transform);
            }
        }

        public float minHeight
        {
            get
            {
                if (!actif) return -1f;
                if (groupe == null) groupe = GetComponent<VerticalLayoutGroup>();
                return groupe != null ? groupe.preferredHeight : -1f;
            }
        }

        public void CalculateLayoutInputHorizontal() { }
        public void CalculateLayoutInputVertical() { }
        public float minWidth => -1f;
        public float preferredWidth => -1f;
        public float flexibleWidth => -1f;
        public float preferredHeight => -1f;
        public float flexibleHeight => -1f;
        public int layoutPriority => 2;
    }
}
