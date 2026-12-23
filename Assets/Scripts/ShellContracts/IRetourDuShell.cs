namespace MafiaCleanCity.Shell
{
    /// <summary>« Revenir » PAR LE SHELL : le retour dessiné dans la coque et le retour du système font le MÊME geste,
    /// `AppShell.Depiler`. La flèche du bandeau reste retirée (ARBITRAGES-user-2026-09-07 §C.14).</summary>
    public interface IRetourDuShell
    {
        /// <summary>Dépile UN niveau ; rend `lecon`, `surimpression`, `achat`, `fiche`, `district`, `entree`, `onglet`, `quartier`, ou
        /// `racine` quand il n'y a rien à quitter (rien n'est fait).</summary>
        string Depiler();
    }
}
