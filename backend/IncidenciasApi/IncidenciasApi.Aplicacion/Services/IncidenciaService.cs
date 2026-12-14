using IncidenciasApi.Aplicacion.DTOs;
using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Dominio.Entities;
using IncidenciasApi.Dominio.Enums;
using IncidenciasApi.Dominio.Exceptions;

namespace IncidenciasApi.Aplicacion.Services
{
    /// <summary>Casos de uso CRUD de incidencias.</summary>
    public class IncidenciaService : IIncidenciaService
    {
        private readonly IIncidenciaRepository _repository;

        public IncidenciaService(IIncidenciaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<IncidenciaDto>> ObtenerTodasAsync()
        {
            var incidencias = await _repository.GetAllAsync();
            return incidencias.Select(MapToDto).ToList();
        }

        public async Task<IncidenciaDto> ObtenerPorIdAsync(int id)
        {
            var incidencia = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Incidencia con ID {id} no encontrada.");
            return MapToDto(incidencia);
        }

        public async Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto request)
        {
            var nueva = new Incidencia
            {
                Titulo = request.Titulo?.Trim() ?? string.Empty,
                Descripcion = request.Descripcion?.Trim() ?? string.Empty,
                Estado = EstadoIncidencia.Abierta,
                FechaCreacion = DateTime.UtcNow
            };
            nueva.Validar(); // 400 si título o descripción están vacíos

            var creada = await _repository.AddAsync(nueva);
            return MapToDto(creada);
        }

        public async Task<IncidenciaDto> ActualizarAsync(int id, ActualizarIncidenciaDto request)
        {
            var estado = ParseEstado(request.Estado);

            var existente = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Incidencia con ID {id} no encontrada.");

            var actualizada = new Incidencia
            {
                Id = existente.Id,
                Titulo = request.Titulo?.Trim() ?? string.Empty,
                Descripcion = request.Descripcion?.Trim() ?? string.Empty,
                Estado = estado,
                FechaCreacion = existente.FechaCreacion,
                FechaActualizacion = DateTime.UtcNow
            };
            actualizada.Validar();

            var guardada = await _repository.UpdateAsync(actualizada)
                ?? throw new NotFoundException($"Incidencia con ID {id} no encontrada.");
            return MapToDto(guardada);
        }

        public async Task<IncidenciaDto> CambiarEstadoAsync(int id, CambiarEstadoDto request)
        {
            var estado = ParseEstado(request.Estado);

            var existente = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Incidencia con ID {id} no encontrada.");

            var actualizada = new Incidencia
            {
                Id = existente.Id,
                Titulo = existente.Titulo,
                Descripcion = existente.Descripcion,
                Estado = estado,
                FechaCreacion = existente.FechaCreacion,
                FechaActualizacion = DateTime.UtcNow
            };

            var guardada = await _repository.UpdateAsync(actualizada)
                ?? throw new NotFoundException($"Incidencia con ID {id} no encontrada.");
            return MapToDto(guardada);
        }

        public async Task EliminarAsync(int id)
        {
            var eliminado = await _repository.DeleteAsync(id);
            if (!eliminado)
            {
                throw new NotFoundException($"Incidencia con ID {id} no encontrada para eliminar.");
            }
        }

        private static IncidenciaDto MapToDto(Incidencia i) => new()
        {
            Id = i.Id,
            Titulo = i.Titulo,
            Descripcion = i.Descripcion,
            Estado = i.Estado.ToString(),
            FechaCreacion = i.FechaCreacion,
            FechaActualizacion = i.FechaActualizacion
        };

        /// <summary>Solo acepta "Abierta" o "Resuelta" (sin distinguir mayúsculas). Otro valor = 400.</summary>
        private static EstadoIncidencia ParseEstado(string? estado)
        {
            if (!string.IsNullOrWhiteSpace(estado)
                && !int.TryParse(estado, out _)
                && Enum.TryParse<EstadoIncidencia>(estado.Trim(), ignoreCase: true, out var resultado)
                && Enum.IsDefined(resultado))
            {
                return resultado;
            }
            throw new ValidationException("El estado debe ser 'Abierta' o 'Resuelta'.");
        }
    }
}
