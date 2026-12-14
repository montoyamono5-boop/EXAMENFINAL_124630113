# Sistema de Gestión de Incidencias — API REST (ASP.NET Core 8) + App Android (Kotlin)

Aplicación Android que inicia sesión y gestiona incidencias consumiendo una API REST propia en C# con ASP.NET Core, protegida con JWT. **Todos los datos son ficticios.**

Cada incidencia tiene **identificador**, **título**, **descripción** y **estado** (`Abierta` o `Resuelta`), además de las fechas de creación y actualización.

| Entrega | Valor |
|---|---|
| Repositorio público | https://github.com/montoyamono5-boop/EXAMEN2_124630113_ |
| Commit entregado (SHA) | `<pegar la salida de git rev-parse HEAD>` |
| Video (2 min) | `<pegar el enlace público al video>` |

---

## Contenido

1. [Estructura del repositorio](#1-estructura-del-repositorio)
2. [Arquitectura limpia de la API](#2-arquitectura-limpia-de-la-api)
3. [Endpoints y códigos HTTP](#3-endpoints-y-códigos-http)
4. [Seguridad JWT y diferencia con OAuth 2.0](#4-seguridad-jwt-y-diferencia-con-oauth-20)
5. [Compilar y ejecutar la API](#5-compilar-y-ejecutar-la-api)
6. [Crear la cuenta de prueba](#6-crear-la-cuenta-de-prueba)
7. [Compilar y ejecutar la app Android](#7-compilar-y-ejecutar-la-app-android)
8. [Configurar la URL de la API (emulador o dispositivo)](#8-configurar-la-url-de-la-api-emulador-o-dispositivo)
9. [Verificar el flujo completo](#9-verificar-el-flujo-completo)
10. [Entrega](#10-entrega)

---

## 1. Estructura del repositorio

```
EXAMEN2_124630113_/
├── app/                                         # App Android (Kotlin, MVVM, Retrofit + OkHttp)
├── backend/IncidenciasApi/                      # API REST .NET 8
│   ├── IncidenciasApi.sln                       # ← abrir esta solución en Visual Studio
│   ├── IncidenciasApi.Dominio/                  # Capa 1 (proyecto .csproj propio)
│   ├── IncidenciasApi.Aplicacion/               # Capa 2
│   ├── IncidenciasApi.Infraestructura/          # Capa 3
│   ├── IncidenciasApi.Presentacion/             # Capa 4 (proyecto de inicio)
│   └── IncidenciasApi.Tests/                    # Pruebas de integración (401, 400, 404, CRUD)
├── scripts/
│   ├── probar-api.ps1                           # Prueba de humo (Windows PowerShell 7)
│   └── probar-api.sh                            # Prueba de humo (Linux/macOS/Git Bash)
├── build.gradle.kts, settings.gradle.kts, gradle/ ...
└── README.md
```

## 2. Arquitectura limpia de la API

Cada capa es un **proyecto independiente** (`.csproj`), de modo que el compilador impide dependencias incorrectas:

```
Presentacion ──► Aplicacion ──► Dominio
      │               ▲
      └──► Infraestructura (implementa los contratos de Aplicacion)
```

| Capa | Contenido | Depende de |
|---|---|---|
| **Dominio** | `Entities/Incidencia.cs` (con la regla “título y descripción obligatorios”), `Entities/Usuario.cs`, `Enums/EstadoIncidencia.cs`, `Exceptions/DomainException.cs` (NotFound, Validation, Unauthorized). | Nada |
| **Aplicacion** | **Casos de uso**: `Services/IncidenciaService.cs`, `Services/AuthService.cs`. **Contratos**: `IIncidenciaRepository`, `IUsuarioRepository`, `IPasswordHasher`, `IJwtTokenGenerator`, `IIncidenciaService`, `IAuthService`. DTOs con validación. | Dominio |
| **Infraestructura** | **Persistencia en memoria** (`IncidenciaRepositoryMemory`, `UsuarioRepositoryMemory`, thread-safe, con datos ficticios), hash PBKDF2-SHA256 (`Pbkdf2PasswordHasher`), emisión de JWT (`JwtTokenGenerator`), registro DI (`DependencyInjection.cs`). | Aplicacion |
| **Presentacion** | **Endpoints**: `AuthController`, `IncidenciasController`; `ExceptionHandlingMiddleware` (excepciones → 400/401/404), `Seguridad/JwtEventos.cs` (respuesta 401), `Program.cs` (JWT Bearer, Swagger). | Aplicacion, Infraestructura |

**Almacenamiento elegido:** memoria (`ConcurrentDictionary`). Los datos ficticios se recrean cada vez que arranca la API. Para cambiar a una base de datos solo habría que añadir otra implementación de `IIncidenciaRepository` en Infraestructura.

## 3. Endpoints y códigos HTTP

Todo es HTTP + JSON. Los errores devuelven `{ "status", "error", "mensaje", "timestamp" }` (y `"errores"` por campo en las validaciones).

| Método | Ruta | Token | Cuerpo | Respuestas |
|---|---|---|---|---|
| POST | `/api/auth/login` | No | `{ "usuario", "password" }` | **200** token · **400** campos vacíos · **401** credenciales incorrectas |
| GET | `/api/incidencias` | Bearer | — | **200** · **401** |
| GET | `/api/incidencias/{id}` | Bearer | — | **200** · **404** · **401** |
| POST | `/api/incidencias` | Bearer | `{ "titulo", "descripcion" }` | **201** + `Location` · **400** · **401** |
| PUT | `/api/incidencias/{id}` | Bearer | `{ "titulo", "descripcion", "estado" }` | **200** · **400** · **404** · **401** |
| PATCH | `/api/incidencias/{id}/estado` | Bearer | `{ "estado": "Abierta" \| "Resuelta" }` | **200** · **400** · **404** · **401** |
| DELETE | `/api/incidencias/{id}` | Bearer | — | **204** · **404** · **401** |
| GET | `/` | No | — | **200** (comprobar que la API responde) |

Ejemplo de login correcto (200):

```json
{ "token": "eyJhbGciOiJIUzI1NiIs...", "tipoToken": "Bearer", "expiraEn": "2026-12-13T21:30:00Z", "usuario": "admin" }
```

Ejemplo de validación (400):

```json
{ "status": 400, "error": "BadRequest", "mensaje": "El título es obligatorio La descripción es obligatoria",
  "errores": { "titulo": ["El título es obligatorio"], "descripcion": ["La descripción es obligatoria"] } }
```

## 4. Seguridad JWT y diferencia con OAuth 2.0

### Implementación

- `POST /api/auth/login` busca el usuario y compara la contraseña con su **hash PBKDF2-SHA256** (con sal). Nunca se guarda la contraseña en texto plano.
- Si es correcta, emite un **JWT firmado con HMAC-SHA256** con los claims `sub`, `jti`, `iat`, `nbf` y **`exp`**. La expiración es de **30 minutos** (`JwtSettings:ExpirationInMinutes`).
- La API valida emisor, audiencia, firma y expiración con `ClockSkew = 0`.
- **Todos los endpoints exigen token** (política por defecto). Solo el login y `/` son públicos (`[AllowAnonymous]`).
- Sin token, con token inválido o con token expirado la API responde **401** en JSON. Si el token expiró, añade la cabecera `X-Token-Expired: true`.
- **Android** añade `Authorization: Bearer <token>` en cada petición mediante el interceptor de OkHttp `AuthInterceptor`. Ante un 401 borra el token y vuelve al login con el mensaje “Tu sesión ha expirado” o “Sesión inválida”.
- **La clave de firma no está en el repositorio.** Se lee de `JwtSettings:Secret` (user-secrets o variable de entorno). En desarrollo, si no existe, se genera una aleatoria al arrancar.

### JWT frente a OAuth 2.0

| Característica | **JWT (JSON Web Token)** | **OAuth 2.0** |
| :--- | :--- | :--- |
| **Qué es** | Un **formato de token** estándar (RFC 7519): `Header.Payload.Signature`, autocontenido y firmado. | Un **protocolo/marco de autorización** (RFC 6749) que define flujos y roles de delegación. |
| **Propósito** | Transportar afirmaciones (claims) firmadas de forma segura, verificables sin consultar la base de datos. | Permitir que una aplicación acceda a recursos de un usuario **sin conocer su contraseña**, mediante permisos delegados (*scopes*). |
| **Componentes** | Cabecera, carga útil y firma. | Roles: *Resource Owner*, *Client*, *Authorization Server*, *Resource Server*. Flujos: *Authorization Code* (+PKCE), *Client Credentials*, *Refresh Token*… |
| **Verificación** | La API valida la firma con su clave; no necesita guardar sesiones. | Un servidor de autorización emite, renueva y revoca *access* y *refresh tokens*. |
| **Uso típico** | Autenticación sin estado entre una app y su API propia (este proyecto). | “Iniciar sesión con Google/Microsoft”, apps de terceros que acceden a tus datos. |

**Relación:** no se excluyen. JWT define *cómo es el token*; OAuth 2.0 define *cómo se obtiene, renueva y revoca*. OAuth 2.0 suele usar JWT como formato de *access token*, y OpenID Connect (la capa de autenticación sobre OAuth 2.0) usa JWT como *ID token*.

**En este proyecto** se usa solo JWT: la propia API valida usuario y contraseña y emite el token, porque la app y la API son del mismo propietario. Si varias aplicaciones compartieran el inicio de sesión o se accediera a datos de otro proveedor, lo adecuado sería OAuth 2.0 (*Authorization Code + PKCE*) con un servidor de autorización externo.

## 5. Compilar y ejecutar la API

**Requisitos:** .NET SDK 8 o superior (`dotnet --version`) y Visual Studio 2022/Insiders con la carga de trabajo **“Desarrollo de ASP.NET y web”** (opcional).

### Con Visual Studio

1. Abre `backend/IncidenciasApi/IncidenciasApi.sln`.
2. **Compilar → Compilar solución** (`Ctrl+Mayús+B`).
3. **Prueba → Explorador de pruebas → Ejecutar todas** (deben pasar en verde).
4. Clic derecho en **IncidenciasApi.Presentacion → Establecer como proyecto de inicio**.
5. Elige el perfil **`http`** y pulsa ▶. Se abre Swagger en `http://localhost:5080/swagger`.

### Con la terminal

```bash
cd backend/IncidenciasApi
dotnet build
dotnet test
dotnet run --project IncidenciasApi.Presentacion          # http://localhost:5080
```

Comprobación: `http://localhost:5080/` → `{"servicio":"IncidenciasApi","estado":"ok"}`.

### Clave JWT (opcional)

Sin configurar nada, en desarrollo se genera una clave temporal al arrancar; al reiniciar la API, los tokens anteriores dejan de valer. Para fijarla sin subirla al repositorio:

```bash
cd backend/IncidenciasApi/IncidenciasApi.Presentacion
dotnet user-secrets set "JwtSettings:Secret" "una-clave-aleatoria-de-al-menos-32-caracteres"
```

También puedes usar la variable de entorno `JwtSettings__Secret`. En Visual Studio: clic derecho en el proyecto → **Administrar secretos de usuario**.

## 6. Crear la cuenta de prueba

La cuenta de prueba se crea **automáticamente al arrancar la API** a partir de la sección `CuentaPrueba` de la configuración. Se guarda en memoria con la contraseña hasheada.

**Cuenta por defecto (ficticia)**, definida en `IncidenciasApi.Presentacion/appsettings.Development.json`:

| Usuario | Contraseña |
|---|---|
| `admin` | `Admin2026!` |

**Para crear otra cuenta** sin modificar archivos del repositorio (tiene prioridad sobre el JSON):

```bash
cd backend/IncidenciasApi/IncidenciasApi.Presentacion
dotnet user-secrets set "CuentaPrueba:Usuario" "profesor"
dotnet user-secrets set "CuentaPrueba:Password" "OtraClave123!"
```

También puedes usar las variables de entorno `CuentaPrueba__Usuario` y `CuentaPrueba__Password`, o editar `appsettings.Development.json`. Reinicia la API para que se aplique. El usuario no distingue mayúsculas.

## 7. Compilar y ejecutar la app Android

**Requisitos:** Android Studio reciente, JDK 17+ y un emulador o dispositivo con Android 7.0 (API 24) o superior.

1. Arranca la API (§5).
2. En Android Studio: **File → Open** → selecciona la carpeta raíz del repositorio (la que contiene `settings.gradle.kts`).
3. Pulsa **Trust Project** y espera a que termine **Gradle Sync**.
4. Elige un emulador (**Tools → Device Manager** para crear uno) y pulsa **Run ▶**.
5. Inicia sesión con `admin` / `Admin2026!`.

Desde la terminal: `./gradlew assembleDebug` (Windows: `gradlew.bat assembleDebug`).

**Funciones de la app:**

- **Login:** campos obligatorios, indicador “Iniciando sesión…”, error de credenciales, error de conexión y aviso de sesión expirada o inválida.
- **Listado:** indicador de carga, *pull-to-refresh*, lista vacía, error de conexión en pantalla (“Desliza hacia abajo para reintentar”), chip de estado, botón **Marcar resuelta / Reabrir** (PATCH) y botón **Eliminar** con diálogo de confirmación.
- **Formulario (crear/editar):** título y descripción obligatorios; en edición permite elegir el estado (Abierta/Resuelta).
- **Sesión:** el token se guarda cifrado (`EncryptedSharedPreferences`). Si la API devuelve 401 o el token caduca, vuelve al login con el motivo. El menú tiene **Cerrar sesión**.

## 8. Configurar la URL de la API (emulador o dispositivo)

La URL se define en **`gradle.properties`** (`api.baseUrl`) y llega al código como `BuildConfig.API_BASE_URL`. La app añade `api/` automáticamente. Puedes sobrescribirla, sin subir el cambio, en **`local.properties`**, que está en `.gitignore`.

| Escenario | Valor de `api.baseUrl` | Pasos |
|---|---|---|
| **Emulador** (por defecto) | `http://10.0.2.2:5080/` | Nada. `10.0.2.2` es el `localhost` del PC visto desde el emulador. |
| **Dispositivo por USB** | `http://localhost:5080/` | Ejecuta `adb reverse tcp:5080 tcp:5080` y pon el valor en `local.properties`. |
| **Dispositivo por Wi-Fi** | `http://192.168.X.X:5080/` (IP del PC) | Arranca la API con el perfil **`red-local`** (escucha en `0.0.0.0:5080`), permite el puerto 5080 en el Firewall de Windows y pon el valor en `local.properties`. PC y móvil deben estar en la misma red. Obtén la IP con `ipconfig`. |

Después de cambiarla: **File → Sync Project with Gradle Files** y vuelve a ejecutar la app. El tráfico HTTP local está permitido con `usesCleartextTraffic="true"` en el `AndroidManifest.xml`.

## 9. Verificar el flujo completo

### 9.1 Pruebas automáticas de la API

```bash
cd backend/IncidenciasApi && dotnet test
```

Comprueban: **401 sin token**, 401 con token inválido, **401 con token expirado** (y cabecera `X-Token-Expired`), 401 con credenciales incorrectas, 400 en login vacío, token con expiración, **400** al crear sin título/descripción, 400 con estado inválido y el **CRUD completo** (201, 200, 204 y 404 tras eliminar).

Con la API en marcha también puedes ejecutar `pwsh ./scripts/probar-api.ps1` (Windows) o `./scripts/probar-api.sh`.

### 9.2 Petición sin token → 401

```bash
curl -i http://localhost:5080/api/incidencias
# HTTP/1.1 401 Unauthorized
# {"status":401,"error":"Unauthorized","mensaje":"Falta la cabecera Authorization: Bearer <token>.", ...}
```

También en Swagger: ejecuta `GET /api/incidencias` sin pulsar **Authorize** → 401. Luego haz login, pulsa **Authorize**, pega el token y repite → 200.

### 9.3 Flujo en la app

1. Pulsa **Ingresar** con los campos vacíos → errores de validación.
2. `admin` / `mala` → “Usuario o contraseña incorrectos.”
3. `admin` / `Admin2026!` → indicador de carga y listado con 3 incidencias ficticias.
4. **+** → guarda vacío (errores) → rellena y guarda → “Incidencia creada exitosamente”, aparece con estado *Abierta*.
5. Toca una incidencia (o el lápiz) → edita título/descripción y cambia el estado → “Incidencia actualizada exitosamente”.
6. Botón **Marcar resuelta / Reabrir** → cambia el chip de estado.
7. Papelera → diálogo de confirmación → **Eliminar** → “Incidencia eliminada exitosamente”.
8. Detén la API y desliza para recargar → mensaje de error de conexión. Vuelve a arrancarla y desliza otra vez.
9. **Sesión expirada:** arranca la API con un token de 1 minuto (`JwtSettings__ExpirationInMinutes=1`; en PowerShell `$env:JwtSettings__ExpirationInMinutes=1; dotnet run --project IncidenciasApi.Presentacion`). Inicia sesión, espera más de un minuto y recarga → vuelve al login con “Tu sesión ha expirado”.
10. **Sesión inválida:** sin clave JWT fija, reinicia la API y recarga en la app → “Sesión inválida. Inicia sesión de nuevo.”

## 10. Entrega

### Subir los cambios y obtener el SHA

```bash
git rm -r --cached backend/IncidenciasApi/IncidenciasApi.Presentacion/bin backend/IncidenciasApi/IncidenciasApi.Presentacion/obj .idea
git add .
git commit -m "Arquitectura en 4 proyectos, JWT sin secretos en el repo, PATCH de estado y mejoras de errores en Android"
git push
git rev-parse HEAD        # SHA del commit entregado
```

### Qué no se sube

- **No hay claves reales.** La clave JWT se genera al arrancar o se define con user-secrets o variables de entorno.
- `appsettings.Development.json` solo contiene la **cuenta de prueba ficticia** (`admin` / `Admin2026!`), necesaria para reproducir el proyecto.
- `.gitignore` excluye `bin/`, `obj/`, `.vs/`, `.idea/`, `build/`, `local.properties`, `appsettings.Production.json`, `secrets.json`, `.env` y keystores.

### Video (≈ 2 minutos)

Muestra el 401 sin token (Swagger o curl), y luego en la app los pasos 1 a 8 de §9.3. Sube el video con acceso “cualquiera con el enlace” y comprueba el enlace en una ventana de incógnito.
