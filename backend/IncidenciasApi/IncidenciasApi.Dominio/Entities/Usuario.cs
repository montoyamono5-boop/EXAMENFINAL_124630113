namespace IncidenciasApi.Dominio.Entities
{
    /// <summary>
    /// Usuario que puede iniciar sesión. Solo se guarda el hash de la contraseña, nunca la contraseña.
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
