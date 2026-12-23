namespace MafiaCleanCity.Shell
{
    /// <summary>« Relisez le portefeuille » — un locataire qui vient de faire payer le dit, la barre du haut écoute.
    /// ICI pour la même raison que <see cref="JetonDeStructure"/> : `Operational` ne voit pas l'assembly `Shell`.
    /// Non abonné ≠ cassé : hors shell, <see cref="Demander"/> ne fait rien, et aucun écran ne suppose que le HUD a relu.</summary>
    public static class RelectureDuPortefeuille
    {
        /// <summary>Posé par la barre du haut (`=`, jamais `+=` : le dernier gagne).</summary>
        public static System.Action Abonne { get; set; }

        public static void Demander() { Abonne?.Invoke(); }
    }
}
