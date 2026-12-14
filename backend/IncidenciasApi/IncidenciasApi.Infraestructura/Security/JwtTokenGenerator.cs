using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IncidenciasApi.Aplicacion.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace IncidenciasApi.Infraestructura.Security
{
    /// <summary>
    /// Genera JWT firmados con HMAC-SHA256 y con expiración (claim "exp").
    /// La clave se lee de JwtSettings:Secret (user-secrets o variable de entorno); NUNCA está en el repositorio.
    /// </summary>
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly IConfiguration _configuration;

        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime Expiracion) GenerateToken(string usuario)
        {
            var secretKey = _configuration["JwtSettings:Secret"];
            if (string.IsNullOrWhiteSpace(secretKey))
                throw new InvalidOperationException("Falta la configuración JwtSettings:Secret.");

            var issuer = _configuration["JwtSettings:Issuer"] ?? "IncidenciasApi";
            var audience = _configuration["JwtSettings:Audience"] ?? "IncidenciasApp";
            var expirationMinutes = int.TryParse(_configuration["JwtSettings:ExpirationInMinutes"], out var m) ? m : 30;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, usuario)
            };

            var ahora = DateTime.UtcNow;
            var expiracion = ahora.AddMinutes(expirationMinutes);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                IssuedAt = ahora,
                NotBefore = ahora,
                Expires = expiracion,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return (tokenHandler.WriteToken(token), expiracion);
        }
    }
}
