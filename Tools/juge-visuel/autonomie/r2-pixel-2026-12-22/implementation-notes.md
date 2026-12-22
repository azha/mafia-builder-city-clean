# ㉔ — correctifs du rapport r2-pixel

## Deviations
- B4 (bandeau « sans réponse ») : texte INCHANGÉ. Le back applique bien l'option A à l'échéance (`autonomy-reports.service.ts`,
  `autoDefault`) pour les archétypes du tunable `auto_default_acting_archetypes`, mais retient les autres (MUSCLE, FACILITY_MANAGER :
  `AUTO_HELD`, rapport fermé sans effet), et le corps servi (`autonomy-reports.projection.ts`) ne porte que `backlog_band` : rien ne
  dit au client que « 1 s'appliquera seule ». Il faudrait un champ servi. Le texte actuel (« ce message expire ») reste incomplet.
- C11 (tirets du pied) : non corrigé, le tracé `StyleFilet.Tirete` est partagé par tous les écrans (`Filets`).
- C6/B3 : « 1 » et « 2 » par balises TMP `<size=133%>` sur la phrase traduite (tout « 1 » / « 2 » de la phrase est agrandi).
- C8 : coupe obtenue par la marge (53 px CSS), le texte servi n'a pas de saut de ligne.
