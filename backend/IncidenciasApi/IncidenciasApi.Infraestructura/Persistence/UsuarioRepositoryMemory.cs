using System.Collections.Concurrent;
using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Dominio.Entities;
using Microsoft.Extensions.Configuration;

namespace IncidenciasApi.Infraestructura.Persistence
{
    /// <summary>
    /// Usuarios en memoria. Al arrancar crea la CUENTA DE PRUEBA leída de la configuración
    /// (sección "CuentaPrueba": Usuario y Password) y guarda solo el hash de la contraseña.
    /// </summary>
    public class UsuarioRepositoryMemory : IUsuarioRepository
    {
        private readonly ConcurrentDictionary<string, Usuario> _usuarios = new();

        public UsuarioRepositoryMemory(IConfiguration configuration, IPasswordHasher hasher)
        {
            var nombre = configuration["CuentaPrueba:Usuario"];
            var password = configuration["CuentaPrueba:Password"];

            if (!string.IsNullOrWhiteSpace(nombre) && !string.IsNullOrWhiteSpace(password))
            {
                var normalizado = nombre.Trim().ToLowerInvariant();
                _usuarios[normalizado] = new Usuario
                {
                    Id = 1,
                    NombreUsuario = normalizado,
                    PasswordHash = hasher.Hash(password)
                };
            }
        }

        public bool HayUsuarios => !_usuarios.IsEmpty;

        public Task<Usuario?> GetByNombreAsync(string nombreUsuario)
        {
            _usuarios.TryGetValue(nombreUsuario.Trim().ToLowerInvariant(), out var usuario);
            return Task.FromResult(usuario);
        }
    }
}
