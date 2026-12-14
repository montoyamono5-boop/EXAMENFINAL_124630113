using IncidenciasApi.Aplicacion.DTOs;
using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Dominio.Exceptions;

namespace IncidenciasApi.Aplicacion.Services
{
    /// <summary>Caso de uso de inicio de sesión: valida credenciales y emite un JWT.</summary>
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IUsuarioRepository usuarios, IPasswordHasher hasher, IJwtTokenGenerator jwtTokenGenerator)
        {
            _usuarios = usuarios;
            _hasher = hasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Usuario) || string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ValidationException("El usuario y la contraseña son obligatorios.");
            }

            var nombre = request.Usuario.Trim().ToLowerInvariant();
            var usuario = await _usuarios.GetByNombreAsync(nombre);

            // Mismo mensaje si el usuario no existe o la contraseña es incorrecta (no se revela qué cuentas existen).
            if (usuario == null || !_hasher.Verificar(request.Password, usuario.PasswordHash))
            {
                throw new UnauthorizedDomainException("Usuario o contraseña incorrectos.");
            }

            var (token, expiracion) = _jwtTokenGenerator.GenerateToken(usuario.NombreUsuario);

            return new LoginResponseDto
            {
                Token = token,
                TipoToken = "Bearer",
                ExpiraEn = expiracion,
                Usuario = usuario.NombreUsuario
            };
        }
    }
}
