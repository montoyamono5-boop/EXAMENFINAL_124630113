using IncidenciasApi.Aplicacion.DTOs;

namespace IncidenciasApi.Aplicacion.Interfaces
{
    /// <summary>Casos de uso de incidencias.</summary>
    public interface IIncidenciaService
    {
        Task<IEnumerable<IncidenciaDto>> ObtenerTodasAsync();
        Task<IncidenciaDto> ObtenerPorIdAsync(int id);
        Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto request);
        Task<IncidenciaDto> ActualizarAsync(int id, ActualizarIncidenciaDto request);
        Task<IncidenciaDto> CambiarEstadoAsync(int id, CambiarEstadoDto request);
        Task EliminarAsync(int id);
    }
}
