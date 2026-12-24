using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace MafiaCleanCity.Operational
{
    // Reads the JWT-gated Phase-2 operational Building Card projection and drives
    // the per-building-type action endpoints. Mirrors CityMap.CityProjectionsClient:
    // a UnityWebRequest coroutine + concrete-envelope JsonUtility parsing. No mock —
    // every call hits the live dockerized stack (Traefik at https://cleancity.erutheone.eu).
    //
    // Auth: every operational endpoint needs a PLAYER Bearer (AuthClient.SignIn).
    // Mutations additionally need an Idempotency-Key header that MUST be a UUID v4
    // (the backend rejects any other shape with 400 IDEMPOTENCY_KEY_FORMAT_INVALID).
    public class BuildingCardClient
    {
        public string BaseUrl = MafiaCleanCity.AdresseDuBack.Url;
        public int TimeoutSeconds = MafiaCleanCity.ClientHttp.DelaiParDefautS;

        private string Url(string leaf) => $"{BaseUrl.TrimEnd('/')}/v1/operational/{leaf}";

        /// <summary>La dernière URL de `GET …/building/:id` émise — posée AVANT l'envoi.</summary>
        public string DerniereUrlDemandee { get; private set; }

        // ------------------------------------------------------------- projection

        /// <summary>
        /// GET /v1/operational/building/:id — the Building Card projection.
        /// onOk(dto) on 2xx; onErr(code, message) on anything else.
        /// </summary>
        public IEnumerator GetBuildingCard(string buildingId, string bearer,
            Action<BuildingCardDto> onOk, Action<long, string> onErr)
        {
            string url = Url($"building/{buildingId}");
            DerniereUrlDemandee = url;   // ①-0 : la garde lit la requête ÉMISE (quel bâtiment l'écran a demandé)
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    BuildingCardDto dto = null;
                    try { dto = LireFiche(req.downloadHandler.text); }
                    catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }

                    if (dto == null) { onErr?.Invoke(req.responseCode, "empty building-card payload"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    onErr?.Invoke(req.responseCode, ReadableError(req));
                }
            }
        }

        /// <summary>
        /// GET /v1/operational/storage/:id — the cook-building storage + cold-chain projection (Phase-2b vector #2).
        /// COOK buildings only (a lab → BRINDLE, a refinery → CRICK); a non-cook building → 404 (onErr). onOk(dto) on
        /// 2xx with { substance_type, product_band, temperature_status, degrading } (Tools/OPERATIONAL_CONTRACTS.md §14).
        /// </summary>
        public IEnumerator GetStorage(string buildingId, string bearer,
            Action<StorageDto> onOk, Action<long, string> onErr)
        {
            string url = Url($"storage/{buildingId}");
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    StorageDto dto = null;
                    try { dto = JsonUtility.FromJson<StorageEnvelope>(req.downloadHandler.text)?.payload?.data; }
                    catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }

                    if (dto == null) { onErr?.Invoke(req.responseCode, "empty storage payload"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    onErr?.Invoke(req.responseCode, ReadableError(req));
                }
            }
        }

        /// <summary>GET /v1/operational/lab/:id — la cuisson du bâtiment, en bande (② lot 1). COOK buildings only ; un autre → 404
        /// (onErr). onOk(dto) sur 2xx avec { building, substance_type, cook_stage_band }.</summary>
        public IEnumerator GetLab(string buildingId, string bearer,
            Action<LabCookDto> onOk, Action<long, string> onErr)
        {
            string url = Url($"lab/{buildingId}");
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    LabCookDto dto = null;
                    try { dto = JsonUtility.FromJson<LabCookEnvelope>(req.downloadHandler.text)?.payload?.data; }
                    catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }

                    if (dto == null) { onErr?.Invoke(req.responseCode, "empty lab payload"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    onErr?.Invoke(req.responseCode, ReadableError(req));
                }
            }
        }

        // --------------------------------------------------------------- actions

        // POST helper. Body is JSON; an idempotency UUID-v4 is attached for mutations.
        // The outcome is uniform: Ok on 2xx (with the parsed id when present), else a
        // well-formed error (status + a readable message — never a raw code to the UI).
        private IEnumerator Post(string url, string body, string bearer,
            Func<string, string> parseId, Action<ActionOutcome> done)
        {
            var outcome = new ActionOutcome { Endpoint = url };
            using (var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body ?? "{}"));
                req.downloadHandler = new DownloadHandlerBuffer();
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Json(req);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                MafiaCleanCity.ClientHttp.Idempotent(req); // UUID v4 — backend mandate

                yield return req.SendWebRequest();
                outcome.HttpStatus = req.responseCode;

                if (req.result == UnityWebRequest.Result.Success)
                {
                    outcome.Ok = true;
                    try { outcome.ResultId = parseId != null ? parseId(req.downloadHandler.text) : null; }
                    catch { /* a 2xx with an unexpected body still counts as wired-ok */ }
                    LireLesMontants(req.downloadHandler.text, outcome);
                    outcome.Message = "ok";
                }
                else
                {
                    outcome.Ok = false;
                    outcome.Message = ReadableError(req);
                    outcome.CleI18n = CleUtilisateur(req);
                    outcome.Variables = MafiaCleanCity.I18n.VariablesDeRefus.Resoudre(
                        MafiaCleanCity.I18n.VariablesDeRefus.Lire(req.downloadHandler != null ? req.downloadHandler.text : null));
                }
            }
            done?.Invoke(outcome);
        }

        /// <summary>POST /v1/operational/building/:id/convert — convert a building to an M1 operational type.</summary>
        public IEnumerator Convert(string buildingId, string operationalType, string coverQuality,
            string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new ConvertRequestDto
            {
                operational_type = operationalType,
                cover_quality = coverQuality,
            });
            return Post(Url($"building/{buildingId}/convert"), body, bearer,
                json => JsonUtility.FromJson<ConvertEnvelope>(json)?.payload?.data?.converted == true ? "converted" : null,
                done);
        }

        /// <summary>B3 — POST /v1/operational/building/purchase : un bâtiment sur un bloc LIBRE, du type visé. Il naît NON converti
        /// (« Ouvrir » sur ② le convertit) ; le back DÉBITE et prend la décision de structure de la session (gouverneur).</summary>
        public IEnumerator AcheterBatiment(int blockId, string typeVise, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new AchatBatimentRequestDto { block_id = blockId, building_type_target = typeVise });
            return Post(Url("building/purchase"), body, bearer,
                json => JsonUtility.FromJson<AchatBatimentEnvelope>(json)?.payload?.data?.building_id, done);
        }

        /// <summary>B3 — POST /v1/operational/dealer/assign : un dealer au travail sur un point de vente OPÉRATIONNEL du joueur,
        /// couvrant la tuile `lekTileId` (un bloc réel, TD-660 du back).</summary>
        public IEnumerator PosterUnDealer(string dealerSpotId, int lekTileId, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new PosteDeDealerRequestDto { dealer_spot_id = dealerSpotId, lek_tile_id = lekTileId });
            return Post(Url("dealer/assign"), body, bearer,
                json => JsonUtility.FromJson<PosteDeDealerEnvelope>(json)?.payload?.data?.dealer_id, done);
        }

        /// <summary>POST /v1/operational/precursors/order — order Pyralin into a lab (the lab's first action).</summary>
        /// ② lot 2 : `precursorType` est la valeur SERVIE par `GET precursors?building_id` (`precursor_type`), jamais écrite ici —
        /// le client écrivait « PYRALIN » en dur, faux pour un `specialized_lab` (GLASS_LILY).
        public IEnumerator OrderPrecursors(string labBuildingId, string precursorType, int quantityUnits,
            string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new OrderPrecursorRequestDto
            {
                building_id = labBuildingId,
                precursor_type = precursorType,
                quantity_units = quantityUnits,
            });
            return Post(Url("precursors/order"), body, bearer,
                json => JsonUtility.FromJson<OrderEnvelope>(json)?.payload?.data?.order_id,
                done);
        }

        /// <summary>POST /v1/operational/lab/:id/cook { substance } — start a cook; `substance` is the value served by `lab/:id`
        /// (the back lowercases it; lab id is the path param).</summary>
        public IEnumerator StartCook(string labBuildingId, string substance, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new CookRequestDto { substance = substance });
            return Post(Url($"lab/{labBuildingId}/cook"), body, bearer,
                json => JsonUtility.FromJson<CookEnvelope>(json)?.payload?.data?.cook_session_id,
                done);
        }

        /// <summary>POST /v1/operational/laundering/inject — inject dirty cash through a front-shop into a Stage-1 node.</summary>
        public IEnumerator Inject(string frontShopId, string safehouseId,
            string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new InjectRequestDto
            {
                front_shop_id = frontShopId,
                safehouse_id = safehouseId,
            });
            return Post(Url("laundering/inject"), body, bearer,
                json => JsonUtility.FromJson<InjectEnvelope>(json)?.payload?.data?.node_id,
                done);
        }

        /// <summary>
        /// POST /v1/operational/building/:id/repair (Phase-2b) — repair a DAMAGED building (empty body; the building id
        /// is the path param). Debits the wallet by the grounded repair cost → structural_state='repairing'. 200
        /// { repairing: true }. Not DAMAGED / insufficient cash → 409 (a well-formed error, mapped to a readable msg).
        /// </summary>
        public IEnumerator Repair(string buildingId, string bearer, Action<ActionOutcome> done)
        {
            return Post(Url($"building/{buildingId}/repair"), "{}", bearer,
                json => JsonUtility.FromJson<RepairEnvelope>(json)?.payload?.data?.repairing == true ? "repairing" : null,
                done);
        }

        /// <summary>POST /v1/operational/building/:id/schedule-maintenance — corps vide, sans `emergency` ; le back débite et arme le travail.
        /// 200 { scheduled: true, cash_cents_after } ; 409 fonds ou état, 404 bâtiment d'un autre.</summary>
        public IEnumerator ScheduleMaintenance(string buildingId, string bearer, Action<ActionOutcome> done)
        {
            return Post(Url($"building/{buildingId}/schedule-maintenance"), "{}", bearer,
                json => JsonUtility.FromJson<MaintenanceEnvelope>(json)?.payload?.data?.scheduled == true ? "scheduled" : null,
                done);
        }

        // ----------------------------------------------------------- Ash luxury channel (Phase-2c vector #2c)

        /// <summary>
        /// POST /v1/operational/building/:id/upgrade-tier (Phase-2c) — raise a specialized_lab's lab_tier by one (empty
        /// body; the id is the path param). Debits the wallet by the grounded upgrade cost → the next card load reflects
        /// the new lab_tier_band (REFINED / MASTER). 200 { upgraded: true }. At cap / insufficient cash / non-specialized_lab
        /// → 409 (a well-formed error, mapped to a readable msg). The raw cents NEVER cross the wire (R2.2).
        /// </summary>
        public IEnumerator UpgradeTier(string buildingId, string bearer, Action<ActionOutcome> done)
        {
            return Post(Url($"building/{buildingId}/upgrade-tier"), "{}", bearer,
                json => JsonUtility.FromJson<UpgradeTierEnvelope>(json)?.payload?.data?.upgraded == true ? "upgraded" : null,
                done);
        }

        /// <summary>POST /v1/operational/building/:id/upgrade-equipment-tier (corps vide) — monte l'équipement d'un labo, qui s'arrête.
        /// 200 { upgrading: true, upgrade_cost_cents, cash_cents_after } — `upgrading`, PAS `upgraded` ; 409 mauvais type / maximum /
        /// déjà en cours / fonds, 404 bâtiment d'un autre.</summary>
        public IEnumerator UpgradeEquipmentTier(string buildingId, string bearer, Action<ActionOutcome> done)
        {
            return Post(Url($"building/{buildingId}/upgrade-equipment-tier"), "{}", bearer,
                json => JsonUtility.FromJson<UpgradeEquipmentTierEnvelope>(json)?.payload?.data?.upgrading == true ? "upgrading" : null,
                done);
        }

        // ----------------------------------------------------------- distribution_hub logistics (Phase-4 vector #4)

        /// <summary>
        /// POST /v1/operational/building/:id/upgrade-hub-tier (Phase-4 vector #4) — raise a distribution_hub's hub_tier by
        /// one (empty body; the id is the path param). The byte-mirror of UpgradeTier (the specialized_lab action). Debits
        /// the wallet by the grounded hub-upgrade cost → the next card load reflects the new hub_tier_band (SMALL → MEDIUM →
        /// … → MAX). 200 { upgraded: true }. At cap (MAX) / insufficient cash / non-distribution_hub → 409 (a well-formed
        /// error, mapped to a readable msg). The raw cents NEVER cross the wire (R2.2).
        /// </summary>
        public IEnumerator UpgradeHubTier(string buildingId, string bearer, Action<ActionOutcome> done)
        {
            return Post(Url($"building/{buildingId}/upgrade-hub-tier"), "{}", bearer,
                json => JsonUtility.FromJson<UpgradeHubTierEnvelope>(json)?.payload?.data?.upgraded == true ? "upgraded" : null,
                done);
        }

        /// <summary>POST /v1/operational/distribution/dispatch SANS quantité ni véhicule : du labo au coin de vente, à pied, le back
        /// choisit la charge (« faire sortir », 23/12).</summary>
        public IEnumerator FaireSortir(string fromBuildingId, string toBuildingId, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new FaireSortirRequestDto { from_building_id = fromBuildingId, to_building_id = toBuildingId });
            return Post(Url("distribution/dispatch"), body, bearer,
                json => JsonUtility.FromJson<DispatchEnvelope>(json)?.payload?.data?.courier_id,
                done);
        }

        // ----------------------------------------------------------- money_holding clean-cash vault (Phase-5 vector #5a)

        /// <summary>
        /// POST /v1/operational/building/:id/upgrade-money-holding-tier (Phase-5 vector #5a) — raise a money_holding's
        /// money_holding_tier by one (empty body; the id is the path param). The byte-mirror of UpgradeHubTier / UpgradeTier.
        /// Debits the wallet by the grounded upgrade cost → the next card load reflects the new money_holding_tier_band
        /// (SMALL → MEDIUM → … → MAX). 200 { upgraded: true }. At cap (MAX) / insufficient cash / non-money_holding /
        /// not-owned → 409 / 404 (a well-formed error, mapped to a readable msg). The raw cents NEVER cross the wire (R2.2).
        /// </summary>
        public IEnumerator UpgradeMoneyHoldingTier(string buildingId, string bearer, Action<ActionOutcome> done)
        {
            return Post(Url($"building/{buildingId}/upgrade-money-holding-tier"), "{}", bearer,
                json => JsonUtility.FromJson<UpgradeMoneyHoldingTierEnvelope>(json)?.payload?.data?.upgraded == true ? "upgraded" : null,
                done);
        }

        /// <summary>
        /// POST /v1/operational/building/:id/deposit-cash { amount_cents } — move clean cash wallet → the money_holding
        /// pool. SERVER-AUTHORITATIVE: the server enforces the tier capacity (held + amount &gt; capacity → 409
        /// OVER_CAPACITY, nothing moved) + sufficient funds (409 INSUFFICIENT_FUNDS); a non-positive amount → 422. 200
        /// { deposited: true }. The UI passes the player-entered amount and reflects the server verdict (it does NOT
        /// pre-decide). Both new balances are served (prix exacts, `LireLesMontants`).
        /// </summary>
        public IEnumerator DepositCash(string buildingId, int amountCents, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new TransferCashRequestDto { amount_cents = amountCents });
            return Post(Url($"building/{buildingId}/deposit-cash"), body, bearer,
                json => JsonUtility.FromJson<DepositCashEnvelope>(json)?.payload?.data?.deposited == true ? "deposited" : null,
                done);
        }

        /// <summary>
        /// POST /v1/operational/building/:id/withdraw-cash { amount_cents } — move clean cash from the money_holding pool
        /// back to the wallet. SERVER-AUTHORITATIVE: held &lt; amount → 409 INSUFFICIENT_HELD (nothing moved); a non-positive
        /// amount → 422. 200 { withdrawn: true }. The UI passes the player-entered amount and reflects the server verdict.
        /// Both new balances are served (prix exacts, `LireLesMontants`).
        /// </summary>
        public IEnumerator WithdrawCash(string buildingId, int amountCents, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new TransferCashRequestDto { amount_cents = amountCents });
            return Post(Url($"building/{buildingId}/withdraw-cash"), body, bearer,
                json => JsonUtility.FromJson<WithdrawCashEnvelope>(json)?.payload?.data?.withdrawn == true ? "withdrawn" : null,
                done);
        }

        /// <summary>
        /// POST /v1/operational/lab/:id/cook { substance:"ash", refining_passes } — start an Ash cook with the chosen
        /// refining passes (the time↔purity lever; more passes = longer cook = higher purity). 201 { cook_session_id }.
        /// A non-specialized_lab / wrong type / passes &gt; max → a well-formed 4xx (the wiring + readable error are asserted).
        /// </summary>
        public IEnumerator StartCookAsh(string labBuildingId, int refiningPasses, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new AshCookRequestDto { substance = "ash", refining_passes = refiningPasses });
            return Post(Url($"lab/{labBuildingId}/cook"), body, bearer,
                json => JsonUtility.FromJson<CookEnvelope>(json)?.payload?.data?.cook_session_id,
                done);
        }

        /// <summary>
        /// POST /v1/operational/appointment { glass_venue_building_id } — book an Ash appointment at a player-owned Glass
        /// venue (→ SCHEDULED; the ONLY Ash sale path). 201 { appointment_id }. Not-owned → 404; not-a-Glass-venue → 422
        /// (well-formed errors mapped to a readable msg). The booked/expires ticks NEVER cross the wire (R2.2).
        /// </summary>
        public IEnumerator BookAppointment(string glassVenueBuildingId, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new BookAppointmentRequestDto { glass_venue_building_id = glassVenueBuildingId });
            return Post(Url("appointment"), body, bearer,
                json => JsonUtility.FromJson<BookAppointmentEnvelope>(json)?.payload?.data?.appointment_id,
                done);
        }

        /// <summary>
        /// POST /v1/operational/appointment/:id/honor (empty body) — honor a SCHEDULED appointment: sell the Ash present at
        /// its venue at the luxury margin × purity multiplier → HONORED. 200 { honored: true }. EXPIRED / already HONORED /
        /// no Ash at the venue → 409 (well-formed errors mapped to a readable msg). Le montant crédité → `ActionOutcome.RecuCents`.
        /// </summary>
        public IEnumerator HonorAppointment(string appointmentId, string bearer, Action<ActionOutcome> done)
        {
            long recu = 0;
            return Post(Url($"appointment/{appointmentId}/honor"), "{}", bearer,
                json =>
                {
                    HonorAppointmentResultDto d = JsonUtility.FromJson<HonorAppointmentEnvelope>(json)?.payload?.data;
                    recu = d?.payout_cents ?? 0;
                    return d?.honored == true ? "honored" : null;
                },
                issue =>
                {
                    issue.RecuCents = recu > 0 ? recu.ToString(System.Globalization.CultureInfo.InvariantCulture) : null;
                    done?.Invoke(issue);
                });
        }

        /// <summary>GET /v1/operational/appointments — les lieux de vente, leur rendez-vous en cours et le prix. onErr sur tout le
        /// reste, corps incomplet compris : une liste non lue n'est pas une liste vide.</summary>
        public IEnumerator GetAppointments(string bearer, Action<AshAppointmentsDto> onOk, Action<long, string> onErr)
        {
            using (UnityWebRequest req = UnityWebRequest.Get(Url("appointments")))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    AshAppointmentsDto dto = null;
                    try { dto = LireVentesAsh(req.downloadHandler.text); }
                    catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }

                    if (dto == null) { onErr?.Invoke(req.responseCode, "empty appointments payload"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    onErr?.Invoke(req.responseCode, ReadableError(req));
                }
            }
        }

        /// <summary>Le corps brut de la liste → le DTO ; null si une des deux clés manque (« labo hors glass » s'en déduirait). Pur.</summary>
        public static AshAppointmentsDto LireVentesAsh(string corps)
        {
            if (corps == null || !corps.Contains("\"venues\"") || !corps.Contains("\"glass_district_names\"")) return null;
            return JsonUtility.FromJson<AshAppointmentsEnvelope>(corps)?.payload?.data;
        }

        /// <summary>
        /// GET /v1/operational/appointment/:id — the qualitative appointment projection (status band + payout_band; never
        /// raw ticks/cents — R2.2). onOk(dto) on 2xx; onErr(code, message) otherwise (401 no-token, 404 not-the-player's).
        /// </summary>
        public IEnumerator GetAppointment(string appointmentId, string bearer,
            Action<AppointmentDto> onOk, Action<long, string> onErr)
        {
            string url = Url($"appointment/{appointmentId}");
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    AppointmentDto dto = null;
                    try { dto = JsonUtility.FromJson<AppointmentEnvelope>(req.downloadHandler.text)?.payload?.data; }
                    catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }

                    if (dto == null) { onErr?.Invoke(req.responseCode, "empty appointment payload"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    onErr?.Invoke(req.responseCode, ReadableError(req));
                }
            }
        }

        // ----------------------------------------------------------- grow_house cultivation (Phase-3 vector #3)

        /// <summary>
        /// POST /v1/operational/grow-house/:id/plant { precursor_type } — plant a GROWABLE plant-derived precursor
        /// (verdant_root_extract | lull_resin | glass_lily) in a player-owned grow_house. 201 { grow_session_id }. Debits
        /// a cheap seed cost server-side (the make-vs-buy saving; raw cents NEVER cross the wire — R2.2). 404 not-owned /
        /// 409 WRONG_TYPE / 409 ALREADY_GROWING / 422 non-growable precursor (well-formed errors mapped to a readable msg).
        /// </summary>
        public IEnumerator Plant(string growHouseId, string precursorType, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new PlantRequestDto { precursor_type = precursorType });
            return Post(Url($"grow-house/{growHouseId}/plant"), body, bearer,
                json => JsonUtility.FromJson<PlantEnvelope>(json)?.payload?.data?.grow_session_id,
                done);
        }

        /// <summary>
        /// POST /v1/operational/grow-session/:id/tend (empty body) — tend a player-owned in-progress grow_session
        /// (husbandry lever B — one tend bankable per stage, server-authoritative). 200 { tended: true }. A completed
        /// grow / a stage already tended this cycle / a foreign grow → a well-formed 4xx (the raw tend_count NEVER crosses
        /// the wire — R2.2; the player surface is the husbandry_band on the next projection load).
        /// </summary>
        public IEnumerator Tend(string growSessionId, string bearer, Action<ActionOutcome> done)
        {
            return Post(Url($"grow-session/{growSessionId}/tend"), "{}", bearer,
                json => JsonUtility.FromJson<TendEnvelope>(json)?.payload?.data?.tended == true ? "tended" : null,
                done);
        }

        /// <summary>
        /// GET /v1/operational/grow-session/:id — the qualitative grow projection (grow_stage_band + husbandry_band +
        /// tend_due; never raw tend_count/stage clock/grams/heat — R2.2). onOk(dto) on 2xx; onErr(code, message) otherwise
        /// (401 no-token, 404 not-the-player's / no such grow). The building's raid-risk band is read off the building card.
        /// </summary>
        public IEnumerator GetGrowSession(string growSessionId, string bearer,
            Action<GrowSessionDto> onOk, Action<long, string> onErr)
        {
            string url = Url($"grow-session/{growSessionId}");
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    GrowSessionDto dto = null;
                    try { dto = JsonUtility.FromJson<GrowSessionEnvelope>(req.downloadHandler.text)?.payload?.data; }
                    catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }

                    if (dto == null) { onErr?.Invoke(req.responseCode, "empty grow-session payload"); yield break; }
                    onOk?.Invoke(dto);
                }
                else
                {
                    onErr?.Invoke(req.responseCode, ReadableError(req));
                }
            }
        }

        /// <summary>POST /v1/operational/grow-house/:id/send-harvest { to_building_id } — toute la récolte du type que consomme la
        /// destination part, sur-le-champ et sans frais.</summary>
        public IEnumerator SendHarvest(string growHouseId, string toBuildingId, string bearer, Action<ActionOutcome> done)
        {
            string body = JsonUtility.ToJson(new SendHarvestRequestDto { to_building_id = toBuildingId });
            return Post(Url($"grow-house/{growHouseId}/send-harvest"), body, bearer,
                json => JsonUtility.FromJson<SendHarvestEnvelope>(json)?.payload?.data?.to_building_id,
                done);
        }

        // ----------------------------------------------------------- wallet (affordability gate)

        /// <summary>
        /// GET /v1/economy/wallet — the player's wallet (REUSE the economy projection; §11): `wallet_band` gates the Repair /
        /// upgrade buttons (band vs band), `cash_cents` (exact) is compared to a served price. onOk with the DTO on 2xx; onErr
        /// otherwise.
        /// </summary>
        public IEnumerator GetWallet(string bearer, Action<WalletDto> onOk, Action<long, string> onErr)
        {
            string url = $"{BaseUrl.TrimEnd('/')}/v1/economy/wallet";
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                MafiaCleanCity.ClientHttp.Delai(req, TimeoutSeconds);
                MafiaCleanCity.ClientHttp.Authentifier(req, bearer);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    WalletDto wallet = null;
                    try { wallet = JsonUtility.FromJson<WalletEnvelope>(req.downloadHandler.text)?.payload?.data; }
                    catch (Exception ex) { onErr?.Invoke(req.responseCode, "parse error: " + ex.Message); yield break; }
                    if (wallet == null) { onErr?.Invoke(req.responseCode, "empty wallet payload"); yield break; }
                    onOk?.Invoke(wallet);
                }
                else
                {
                    onErr?.Invoke(req.responseCode, ReadableError(req));
                }
            }
        }

        // --------------------------------------------------------------- helpers

        // Map a non-2xx into a readable string. We deliberately surface the operational
        // error envelope's `message` (a human sentence) rather than a raw HTTP code to
        // the player (F2: never a bare 503/ERR_NETWORK). The status is kept separately
        // on the outcome for the wiring assertion / logs.
        /// <summary>Les montants d'un 2xx (débit, solde après) → l'issue ; clé absente ou corps illisible ⇒ null, jamais 0. Pur.</summary>
        public static void LireLesMontants(string corps, ActionOutcome issue)
        {
            MontantsServisDto m = null;
            try { m = JsonUtility.FromJson<MontantsServisEnvelope>(corps)?.payload?.data; }
            catch (ArgumentException) { }   // corps qui n'est pas du JSON : aucun montant
            if (m == null || issue == null) return;
            string debit = !string.IsNullOrEmpty(m.acquisition_price_cents) ? m.acquisition_price_cents
                : !string.IsNullOrEmpty(m.conversion_cost_cents) ? m.conversion_cost_cents
                : !string.IsNullOrEmpty(m.repair_cost_cents) ? m.repair_cost_cents
                : !string.IsNullOrEmpty(m.upgrade_cost_cents) ? m.upgrade_cost_cents : m.order_cost_cents;
            issue.DebitCents = string.IsNullOrEmpty(debit) ? null : debit;
            issue.SoldeApresCents = string.IsNullOrEmpty(m.cash_cents_after) ? null : m.cash_cents_after;
            issue.InjecteCents = string.IsNullOrEmpty(m.injected_cents) ? null : m.injected_cents;
        }

        /// <summary>Le corps brut de la fiche → le DTO ; `TypesOuvrablesServis` = `convertible_types` est dans le corps (forme G). Pur.</summary>
        public static BuildingCardDto LireFiche(string corps)
        {
            BuildingCardDto dto = JsonUtility.FromJson<BuildingCardEnvelope>(corps)?.payload?.data;
            if (dto != null)
            {
                dto.TypesOuvrablesServis = corps != null && corps.Contains("\"convertible_types\"");
                dto.PousseServie = corps != null && corps.Contains("\"grow_session\"");
                dto.CoutsDOuverture = MafiaCleanCity.I18n.VariablesDeRefus.LireObjetPlat(corps, "conversion_cost_cents_by_type");
            }
            return dto;
        }

        /// <summary>La clé `user_facing_i18n_key` de l'enveloppe d'erreur, ou null (atelier c2-bis).</summary>
        internal static string CleUtilisateur(UnityWebRequest req)
        {
            string text = req.downloadHandler != null ? req.downloadHandler.text : null;
            if (string.IsNullOrEmpty(text)) return null;
            try { return JsonUtility.FromJson<OpErrorEnvelope>(text)?.payload?.error?.user_facing_i18n_key; }
            catch { return null; }
        }

        private static string ReadableError(UnityWebRequest req)
        {
            string text = req.downloadHandler != null ? req.downloadHandler.text : null;
            if (!string.IsNullOrEmpty(text))
            {
                try
                {
                    OpErrorEnvelope env = JsonUtility.FromJson<OpErrorEnvelope>(text);
                    string msg = env?.payload?.error?.message;
                    if (!string.IsNullOrEmpty(msg)) return msg;
                }
                catch { /* fall through to a generic message */ }
            }
            return $"request failed ({req.responseCode}) {req.error}";
        }
    }

    // Minimal mirror of the non-success envelope (Tools/OPERATIONAL_CONTRACTS.md §9)
    // so the client can render the human `message` instead of a raw code (F2).
    [Serializable] public class OpErrorEnvelope { public OpErrorPayload payload; }
    [Serializable] public class OpErrorPayload { public OpError error; }
    [Serializable] public class OpError { public string code; public int http_status; public string message; public string user_facing_i18n_key; }
}
