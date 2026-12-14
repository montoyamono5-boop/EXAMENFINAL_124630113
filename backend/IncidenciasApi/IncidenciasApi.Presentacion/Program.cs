using System.Security.Cryptography;
using System.Text;
using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Aplicacion.Services;
using IncidenciasApi.Infraestructura;
using IncidenciasApi.Presentacion.Middlewares;
using IncidenciasApi.Presentacion.Seguridad;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Clave JWT: se lee de JwtSettings:Secret (user-secrets o variable de entorno JwtSettings__Secret).
// No se guarda en el repositorio. En desarrollo, si falta, se genera una temporal al arrancar.
// ---------------------------------------------------------------------------
var jwtSecret = builder.Configuration["JwtSettings:Secret"];
var claveTemporal = false;
if (string.IsNullOrWhiteSpace(jwtSecret))
{
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException(
            "Falta JwtSettings:Secret. Configúrala con 'dotnet user-secrets' o la variable de entorno JwtSettings__Secret.");

    jwtSecret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    builder.Configuration["JwtSettings:Secret"] = jwtSecret;
    claveTemporal = true;
}
if (Encoding.UTF8.GetByteCount(jwtSecret) < 32)
    throw new InvalidOperationException("JwtSettings:Secret debe tener al menos 32 caracteres.");

var jwtIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "IncidenciasApi";
var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "IncidenciasApp";

// ---------------------------------------------------------------------------
// Capas: Aplicación (casos de uso) + Infraestructura (persistencia, hash, JWT)
// ---------------------------------------------------------------------------
builder.Services.AddTransient<IAuthService, AuthService>();
builder.Services.AddTransient<IIncidenciaService, IncidenciaService>();
builder.Services.AddInfraestructura();

// ---------------------------------------------------------------------------
// Presentación
// ---------------------------------------------------------------------------
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Errores de validación (400) con el mismo formato JSON que el resto de errores.
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    e => string.IsNullOrEmpty(e.Key) ? "body" : char.ToLowerInvariant(e.Key[0]) + e.Key[1..],
                    e => e.Value!.Errors.Select(x => string.IsNullOrEmpty(x.ErrorMessage) ? "Valor no válido." : x.ErrorMessage).ToArray());

            var mensaje = string.Join(" ", errores.Values.SelectMany(v => v));
            return new BadRequestObjectResult(new
            {
                status = 400,
                error = "BadRequest",
                mensaje = string.IsNullOrWhiteSpace(mensaje) ? "La petición no es válida." : mensaje,
                errores,
                timestamp = DateTime.UtcNow
            });
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API REST de Gestión de Incidencias",
        Version = "v1",
        Description = "API con arquitectura limpia (Dominio, Aplicación, Infraestructura, Presentación) y autenticación JWT."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega solo el token devuelto por /api/auth/login (sin la palabra Bearer)."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.Zero // el token caduca exactamente a su hora
        };
        options.Events = JwtEventos.Crear();
    });

// Todo endpoint exige JWT salvo los marcados con [AllowAnonymous].
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

if (claveTemporal)
    app.Logger.LogWarning("JwtSettings:Secret no configurada: se generó una clave temporal (los tokens dejan de valer al reiniciar).");

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Endpoint público para comprobar que la API responde (útil desde el navegador del móvil).
app.MapGet("/", () => Results.Ok(new { servicio = "IncidenciasApi", estado = "ok" })).AllowAnonymous();
app.MapControllers();

app.Run();

// Necesario para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program { }
