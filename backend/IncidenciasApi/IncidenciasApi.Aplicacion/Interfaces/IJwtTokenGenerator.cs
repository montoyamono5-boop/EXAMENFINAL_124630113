namespace IncidenciasApi.Aplicacion.Interfaces
{
    public interface IJwtTokenGenerator
    {
        (string Token, DateTime Expiracion) GenerateToken(string usuario);
    }
}
