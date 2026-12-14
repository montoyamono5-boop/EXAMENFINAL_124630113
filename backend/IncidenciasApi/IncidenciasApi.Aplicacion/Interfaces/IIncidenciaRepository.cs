using IncidenciasApi.Dominio.Entities;

namespace IncidenciasApi.Aplicacion.Interfaces
{
    public interface IIncidenciaRepository
    {
        Task<IEnumerable<Incidencia>> GetAllAsync();
        Task<Incidencia?> GetByIdAsync(int id);
        Task<Incidencia> AddAsync(Incidencia incidencia);
        Task<Incidencia?> UpdateAsync(Incidencia incidencia);
        Task<bool> DeleteAsync(int id);
    }
}
