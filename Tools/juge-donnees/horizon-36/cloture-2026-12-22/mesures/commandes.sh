#!/usr/bin/env bash
# Juge données ⊥ — ㊱ L'horizon des possibles — clôture — 2026-12-22
# Pile de dev : http://localhost · build mesuré dans CHAQUE corps
# (`response_meta.server_build_ref.git_sha` = 64537793ca928205ab61b50e3226110b6f21e243 — le SHA du dossier).
# Bornes du dossier respectées : routes JOUEUR seulement, compte NEUF par signup, aucune écriture
# hors des routes joueur (aucun seed, aucune route `_test`, aucun INSERT/UPDATE SQL).
# ⛔ Les jetons, mots de passe et callsigns restent dans le scratchpad de session : ils ne sont PAS
#    dans ce dossier. Les corps publiés ici ont jetons et UUID MASQUÉS.

set -e

# ── Compte A (toutes les LECTURES) ────────────────────────────────────────────────────────────────
# signup — Idempotency-Key REQUIS (auth.controller.ts:255-257) ; jeton à payload.data.access_token
# (c'est là que le client le lit : Assets/Scripts/CityMap/AuthClient.cs:50,100).
KEY=$(python3 -c 'import uuid;print(uuid.uuid4())'); CS="jd36a-$(date +%s)"
curl -s -X POST http://localhost/v1/auth/signup -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $KEY" -d "{\"callsign\":\"$CS\",\"password\":\"pw-$CS\"}" > signup.json
TOKEN=$(python3 -c "import json;print(json.load(open('signup.json'))['payload']['data']['access_token'])")

# session/open — `client_version` REQUIS, sinon 422 VALIDATION_FAILED (session.controller.ts:68-71).
# C'est l'événement `session_opened` qui déclenche le surfaçage des cartes
# (`HorizonCardSurfacingService.processSessionOpened`, horizon-card-surfacing.service.ts:113).
curl -s -X POST http://localhost/v1/session/open -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $(python3 -c 'import uuid;print(uuid.uuid4())')" \
  -H "Authorization: Bearer $TOKEN" -d '{"client_version":"jd36"}' > session-open.json

# Les routes de LECTURE du domaine (et de son voisinage immédiat).
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/meta/horizon-feed      > horizon-feed.json
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/progression            > progression.json
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/meta/complexity-budget > complexity-budget.json
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/meta/capability-debts  > capability-debts.json
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/meta/pressure          > pressure.json
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/meta/benchmark         > benchmark.json
curl -s -H "Authorization: Bearer $TOKEN" http://localhost/v1/meta/horizon/execution-plans > execution-plans-422.json

# Le catalogue i18n SERVI par la pile (c'est lui qui décide si une clé de carte a un texte).
curl -s -H "Authorization: Bearer $TOKEN" "http://localhost/v1/i18n/bundle?locale=fr" > bundle-fr.json
curl -s -H "Authorization: Bearer $TOKEN" "http://localhost/v1/i18n/bundle?locale=en" > bundle-en.json

# ── Compte B (les trois GESTES, après que TOUTES les lectures sont capturées) ─────────────────────
# Le flux est vide sur compte neuf : les trois gestes ne peuvent être exercés que sur une carte
# INEXISTANTE. Le corps obtenu est donc le 404 de chaque route — ce qui prouve qu'elles répondent et
# donne la classe d'erreur que le client lit, sans écrire une seule ligne en base.
KEYB=$(python3 -c 'import uuid;print(uuid.uuid4())'); CSB="jd36b-$(date +%s)"
curl -s -X POST http://localhost/v1/auth/signup -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $KEYB" -d "{\"callsign\":\"$CSB\",\"password\":\"pw-$CSB\"}" > signupB.json
TOKB=$(python3 -c "import json;print(json.load(open('signupB.json'))['payload']['data']['access_token'])")
FAKE=$(python3 -c 'import uuid;print(uuid.uuid4())')

curl -s -X POST http://localhost/v1/meta/horizon/adopt -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $(python3 -c 'import uuid;print(uuid.uuid4())')" \
  -H "Authorization: Bearer $TOKB" -d "{\"card_id\":\"$FAKE\"}" > adopt-404.json
curl -s -X POST "http://localhost/v1/meta/horizon-feed/$FAKE/defer" -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $(python3 -c 'import uuid;print(uuid.uuid4())')" \
  -H "Authorization: Bearer $TOKB" -d '{}' > defer-404.json
curl -s -X POST "http://localhost/v1/meta/horizon-feed/$FAKE/dismiss" -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $(python3 -c 'import uuid;print(uuid.uuid4())')" \
  -H "Authorization: Bearer $TOKB" -d '{}' > dismiss-404.json
curl -s -X POST http://localhost/v1/meta/horizon/advance-tier -H 'Content-Type: application/json' \
  -H "Idempotency-Key: $(python3 -c 'import uuid;print(uuid.uuid4())')" \
  -H "Authorization: Bearer $TOKB" -d '{}' > advance-tier-422.json

# ── Codes HTTP relevés (collés tels quels) ────────────────────────────────────────────────────────
#   POST /v1/auth/signup                              201
#   POST /v1/session/open  (sans client_version)      422  VALIDATION_FAILED
#   POST /v1/session/open  (avec client_version)      200
#   GET  /v1/meta/horizon-feed                        200   payload.data.cards = []
#   GET  /v1/progression                              200
#   GET  /v1/meta/complexity-budget                   200
#   GET  /v1/meta/capability-debts                    200   debts = []
#   GET  /v1/meta/pressure                            200
#   GET  /v1/meta/benchmark                           200   metrics = []
#   GET  /v1/meta/horizon/execution-plans             422  VALIDATION_FAILED « lieutenant_id query param is required. »
#   GET  /v1/i18n/bundle?locale=fr                    200   2365 clés
#   GET  /v1/i18n/bundle?locale=en                    200   2365 clés
#   POST /v1/meta/horizon/adopt            (UUID inconnu) 404 RESOURCE_NOT_FOUND / error.resource.not_found
#   POST /v1/meta/horizon-feed/:id/defer   (UUID inconnu) 404 RESOURCE_NOT_FOUND / error.resource.not_found
#   POST /v1/meta/horizon-feed/:id/dismiss (UUID inconnu) 404 RESOURCE_NOT_FOUND / error.resource.not_found
#   POST /v1/meta/horizon/advance-tier     (corps vide)   422 VALIDATION_FAILED « lieutenant_id must be a UUID »
