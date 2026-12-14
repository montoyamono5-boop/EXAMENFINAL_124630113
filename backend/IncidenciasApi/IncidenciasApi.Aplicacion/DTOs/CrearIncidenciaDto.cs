using System.ComponentModel.DataAnnotations;

namespace IncidenciasApi.Aplicacion.DTOs
{
    /// <summary>Cuerpo de POST /api/incidencias. Toda incidencia nueva nace "Abierta".</summary>
    public class CrearIncidenciaDto
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [MaxLength(120, ErrorMessage = "El título no puede superar 120 caracteres")]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [MaxLength(2000, ErrorMessage = "La descripción no puede superar 2000 caracteres")]
        public string? Descripcion { get; set; }
    }

    /// <summary>Cuerpo de PUT /api/incidencias/{id}.</summary>
    public class ActualizarIncidenciaDto
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [MaxLength(120, ErrorMessage = "El título no puede superar 120 caracteres")]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [MaxLength(2000, ErrorMessage = "La descripción no puede superar 2000 caracteres")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio (Abierta o Resuelta)")]
        public string? Estado { get; set; }
    }

    /// <summary>Cuerpo de PATCH /api/incidencias/{id}/estado.</summary>
    public class CambiarEstadoDto
    {
        [Required(ErrorMessage = "El estado es obligatorio (Abierta o Resuelta)")]
        public string? Estado { get; set; }
    }
}
