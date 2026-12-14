# Prueba de humo de la API (Windows PowerShell 7+). Con la API en ejecución:
#   pwsh ./scripts/probar-api.ps1
param(
    [string]$Base = "http://localhost:5080",
    [string]$Usuario = "admin",
    [string]$Password = "Admin2026!"
)

$script:fallos = 0
function Pedir($metodo, $url, $cuerpo = $null, $token = $null) {
    $h = @{}
    if ($token) { $h["Authorization"] = "Bearer $token" }
    $p = @{ Method = $metodo; Uri = $url; Headers = $h; SkipHttpErrorCheck = $true }
    if ($null -ne $cuerpo) { $p["Body"] = ($cuerpo | ConvertTo-Json); $p["ContentType"] = "application/json" }
    Invoke-WebRequest @p
}
function Probar($descripcion, $esperado, $respuesta) {
    $codigo = [int]$respuesta.StatusCode
    if ($codigo -eq $esperado) { Write-Host "  OK    $descripcion -> $codigo" -ForegroundColor Green }
    else { Write-Host "  FALLO $descripcion -> esperado $esperado, obtenido $codigo" -ForegroundColor Red; $script:fallos++ }
    return $respuesta
}

Write-Host "== API: $Base"
Probar "GET /api/incidencias SIN token" 401 (Pedir GET "$Base/api/incidencias") | Out-Null
Probar "Login con contraseña incorrecta" 401 (Pedir POST "$Base/api/auth/login" @{ usuario = $Usuario; password = "mal" }) | Out-Null
Probar "Login vacío" 400 (Pedir POST "$Base/api/auth/login" @{ usuario = ""; password = "" }) | Out-Null
$login = Probar "Login correcto" 200 (Pedir POST "$Base/api/auth/login" @{ usuario = $Usuario; password = $Password })
$token = ($login.Content | ConvertFrom-Json).token

Probar "GET con token" 200 (Pedir GET "$Base/api/incidencias" $null $token) | Out-Null
Probar "POST sin título ni descripción" 400 (Pedir POST "$Base/api/incidencias" @{ titulo = ""; descripcion = "" } $token) | Out-Null
$creada = Probar "POST válido" 201 (Pedir POST "$Base/api/incidencias" @{ titulo = "Prueba script"; descripcion = "Creada por probar-api.ps1" } $token)
$id = ($creada.Content | ConvertFrom-Json).id
Probar "GET /$id" 200 (Pedir GET "$Base/api/incidencias/$id" $null $token) | Out-Null
Probar "PUT /$id" 200 (Pedir PUT "$Base/api/incidencias/$id" @{ titulo = "Editada"; descripcion = "Texto editado"; estado = "Abierta" } $token) | Out-Null
Probar "PATCH estado inválido" 400 (Pedir PATCH "$Base/api/incidencias/$id/estado" @{ estado = "Pendiente" } $token) | Out-Null
Probar "PATCH estado Resuelta" 200 (Pedir PATCH "$Base/api/incidencias/$id/estado" @{ estado = "Resuelta" } $token) | Out-Null
Probar "DELETE /$id" 204 (Pedir DELETE "$Base/api/incidencias/$id" $null $token) | Out-Null
Probar "GET tras eliminar" 404 (Pedir GET "$Base/api/incidencias/$id" $null $token) | Out-Null

if ($script:fallos -eq 0) { Write-Host "`nTodas las comprobaciones pasaron." -ForegroundColor Green }
else { Write-Host "`n$($script:fallos) comprobación(es) fallaron." -ForegroundColor Red; exit 1 }
