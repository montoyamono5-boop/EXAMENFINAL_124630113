using System.ComponentModel.DataAnnotations;

namespace IncidenciasApi.Aplicacion.DTOs
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string? Usuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string? Password { get; set; }
    }
}
