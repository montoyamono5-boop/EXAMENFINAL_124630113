namespace IncidenciasApi.Aplicacion.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string TipoToken { get; set; } = "Bearer";
        public DateTime ExpiraEn { get; set; }
        public string Usuario { get; set; } = string.Empty;
    }
}
