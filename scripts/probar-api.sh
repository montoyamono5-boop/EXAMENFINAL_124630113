#!/usr/bin/env bash
# Prueba de humo de la API (Linux/macOS/Git Bash). Con la API en ejecución:
#   ./scripts/probar-api.sh [URL] [USUARIO] [PASSWORD]
set -u
BASE="${1:-http://localhost:5080}"
USUARIO="${2:-admin}"
PASSWORD="${3:-Admin2026!}"
FALLOS=0

codigo() { curl -s -o /tmp/resp.json -w "%{http_code}" "$@"; }
comprobar() { if [ "$2" = "$3" ]; then echo "  OK    $1 -> $3"; else echo "  FALLO $1 -> esperado $2, obtenido $3"; FALLOS=$((FALLOS+1)); fi; }
J="Content-Type: application/json"

echo "== API: $BASE"
comprobar "GET sin token"            401 "$(codigo "$BASE/api/incidencias")"
comprobar "Login incorrecto"         401 "$(codigo -H "$J" -d "{\"usuario\":\"$USUARIO\",\"password\":\"mal\"}" "$BASE/api/auth/login")"
comprobar "Login vacío"              400 "$(codigo -H "$J" -d '{"usuario":"","password":""}' "$BASE/api/auth/login")"
comprobar "Login correcto"           200 "$(codigo -H "$J" -d "{\"usuario\":\"$USUARIO\",\"password\":\"$PASSWORD\"}" "$BASE/api/auth/login")"
TOKEN=$(sed -n 's/.*"token":"\([^"]*\)".*/\1/p' /tmp/resp.json)
[ -z "$TOKEN" ] && { echo "No se obtuvo token."; exit 1; }
A="Authorization: Bearer $TOKEN"

comprobar "GET con token"            200 "$(codigo -H "$A" "$BASE/api/incidencias")"
comprobar "POST vacío"               400 "$(codigo -H "$A" -H "$J" -d '{"titulo":"","descripcion":""}' "$BASE/api/incidencias")"
comprobar "POST válido"              201 "$(codigo -H "$A" -H "$J" -d '{"titulo":"Prueba script","descripcion":"Creada por probar-api.sh"}' "$BASE/api/incidencias")"
ID=$(sed -n 's/.*"id":\([0-9]*\).*/\1/p' /tmp/resp.json)
comprobar "GET /$ID"                 200 "$(codigo -H "$A" "$BASE/api/incidencias/$ID")"
comprobar "PUT /$ID"                 200 "$(codigo -X PUT -H "$A" -H "$J" -d '{"titulo":"Editada","descripcion":"Texto","estado":"Abierta"}' "$BASE/api/incidencias/$ID")"
comprobar "PATCH estado inválido"    400 "$(codigo -X PATCH -H "$A" -H "$J" -d '{"estado":"Pendiente"}' "$BASE/api/incidencias/$ID/estado")"
comprobar "PATCH estado Resuelta"    200 "$(codigo -X PATCH -H "$A" -H "$J" -d '{"estado":"Resuelta"}' "$BASE/api/incidencias/$ID/estado")"
comprobar "DELETE /$ID"              204 "$(codigo -X DELETE -H "$A" "$BASE/api/incidencias/$ID")"
comprobar "GET tras eliminar"        404 "$(codigo -H "$A" "$BASE/api/incidencias/$ID")"

[ "$FALLOS" -eq 0 ] && echo "Todas las comprobaciones pasaron." || { echo "$FALLOS fallaron."; exit 1; }
