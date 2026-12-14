namespace IncidenciasApi.Aplicacion.Interfaces
{
    /// <summary>Contrato para generar y verificar hashes de contraseñas.</summary>
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verificar(string password, string hash);
    }
}
