using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Infraestructura.Persistence;
using IncidenciasApi.Infraestructura.Security;
using Microsoft.Extensions.DependencyInjection;

namespace IncidenciasApi.Infraestructura
{
    /// <summary>Registra las implementaciones de Infraestructura para los contratos de Aplicación.</summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraestructura(this IServiceCollection services)
        {
            // Almacenamiento elegido: memoria (Singleton para que los datos vivan mientras corre la API).
            services.AddSingleton<IIncidenciaRepository, IncidenciaRepositoryMemory>();
            services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
            services.AddSingleton<IUsuarioRepository, UsuarioRepositoryMemory>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            return services;
        }
    }
}
