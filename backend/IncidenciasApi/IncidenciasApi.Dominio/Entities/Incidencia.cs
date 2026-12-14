using IncidenciasApi.Dominio.Enums;
using IncidenciasApi.Dominio.Exceptions;

namespace IncidenciasApi.Dominio.Entities
{
    /// <summary>
    /// Entidad principal del dominio: identificador, título, descripción y estado (Abierta / Resuelta).
    /// </summary>
    public class Incidencia
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public EstadoIncidencia Estado { get; set; } = EstadoIncidencia.Abierta;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }

        /// <summary>Regla de negocio: título y descripción son obligatorios.</summary>
        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Titulo))
                throw new ValidationException("El título es obligatorio.");
            if (string.IsNullOrWhiteSpace(Descripcion))
                throw new ValidationException("La descripción es obligatoria.");
        }
    }
}
