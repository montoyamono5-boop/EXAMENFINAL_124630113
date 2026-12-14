using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace IncidenciasApi.Presentacion.Seguridad
{
    /// <summary>
    /// Respuesta 401 en JSON indicando si falta el token, si es inválido o si expiró
    /// (en ese caso añade la cabecera X-Token-Expired: true para que Android lo distinga).
    /// </summary>
    public static class JwtEventos
    {
        public static JwtBearerEvents Crear() => new()
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();

                var expirado = context.AuthenticateFailure is SecurityTokenExpiredException;
                var sinToken = string.IsNullOrEmpty(context.Request.Headers.Authorization.ToString());

                var mensaje = expirado
                    ? "El token ha expirado. Inicie sesión de nuevo."
                    : sinToken
                        ? "Falta la cabecera Authorization: Bearer <token>."
                        : "El token no es válido.";

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                context.Response.Headers["WWW-Authenticate"] = "Bearer";
                if (expirado)
                    context.Response.Headers["X-Token-Expired"] = "true";

                var cuerpo = new { status = 401, error = "Unauthorized", mensaje, timestamp = DateTime.UtcNow };
                await context.Response.WriteAsync(JsonSerializer.Serialize(cuerpo,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            }
        };
    }
}
