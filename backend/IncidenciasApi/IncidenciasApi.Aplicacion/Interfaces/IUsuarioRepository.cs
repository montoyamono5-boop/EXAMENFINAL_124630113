using IncidenciasApi.Dominio.Entities;

namespace IncidenciasApi.Aplicacion.Interfaces
{
    /// <summary>Contrato de persistencia de usuarios (se implementa en Infraestructura).</summary>
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetByNombreAsync(string nombreUsuario);
    }
}
