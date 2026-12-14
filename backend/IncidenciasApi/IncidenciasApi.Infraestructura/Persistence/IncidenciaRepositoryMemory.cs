using System.Collections.Concurrent;
using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Dominio.Entities;
using IncidenciasApi.Dominio.Enums;

namespace IncidenciasApi.Infraestructura.Persistence
{
    /// <summary>
    /// Persistencia en memoria (thread-safe) con datos ficticios de ejemplo.
    /// Los datos se reinician cada vez que se arranca la API.
    /// </summary>
    public class IncidenciaRepositoryMemory : IIncidenciaRepository
    {
        private readonly ConcurrentDictionary<int, Incidencia> _incidencias = new();
        private int _ultimoId = 0;

        public IncidenciaRepositoryMemory()
        {
            SeedData();
        }

        private void SeedData()
        {
            AddInternal(new Incidencia
            {
                Titulo = "Error 500 al iniciar sesión",
                Descripcion = "Los usuarios con rol operador experimentan error interno al ingresar credenciales válidas.",
                Estado = EstadoIncidencia.Abierta,
                FechaCreacion = DateTime.UtcNow.AddHours(-10)
            });

            AddInternal(new Incidencia
            {
                Titulo = "Lentitud en procesamiento de pagos",
                Descripcion = "La pasarela de pago responde con tiempo de espera superior a 15 segundos en horas pico.",
                Estado = EstadoIncidencia.Abierta,
                FechaCreacion = DateTime.UtcNow.AddHours(-5)
            });

            AddInternal(new Incidencia
            {
                Titulo = "Fallo en generación de reporte PDF",
                Descripcion = "El reporte mensual de incidencias genera un archivo corrupto al incluir imágenes adjuntas.",
                Estado = EstadoIncidencia.Resuelta,
                FechaCreacion = DateTime.UtcNow.AddDays(-2)
            });
        }

        private Incidencia AddInternal(Incidencia incidencia)
        {
            incidencia.Id = Interlocked.Increment(ref _ultimoId);
            _incidencias.TryAdd(incidencia.Id, incidencia);
            return incidencia;
        }

        public Task<IEnumerable<Incidencia>> GetAllAsync()
        {
            var result = _incidencias.Values.OrderByDescending(x => x.FechaCreacion).AsEnumerable();
            return Task.FromResult(result);
        }

        public Task<Incidencia?> GetByIdAsync(int id)
        {
            _incidencias.TryGetValue(id, out var incidencia);
            return Task.FromResult(incidencia);
        }

        public Task<Incidencia> AddAsync(Incidencia incidencia)
        {
            var creada = AddInternal(incidencia);
            return Task.FromResult(creada);
        }

        public Task<Incidencia?> UpdateAsync(Incidencia incidencia)
        {
            if (_incidencias.ContainsKey(incidencia.Id))
            {
                _incidencias[incidencia.Id] = incidencia;
                return Task.FromResult<Incidencia?>(incidencia);
            }
            return Task.FromResult<Incidencia?>(null);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var removed = _incidencias.TryRemove(id, out _);
            return Task.FromResult(removed);
        }
    }
}
