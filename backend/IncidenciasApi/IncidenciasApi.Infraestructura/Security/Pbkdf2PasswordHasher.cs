using System.Security.Cryptography;
using IncidenciasApi.Aplicacion.Interfaces;

namespace IncidenciasApi.Infraestructura.Security
{
    /// <summary>
    /// Hash de contraseñas con PBKDF2-SHA256 y sal aleatoria.
    /// Formato: PBKDF2$iteraciones$salBase64$hashBase64
    /// </summary>
    public class Pbkdf2PasswordHasher : IPasswordHasher
    {
        private const int Iteraciones = 100_000;

        public string Hash(string password)
        {
            var sal = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, sal, Iteraciones, HashAlgorithmName.SHA256, 32);
            return $"PBKDF2${Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
        }

        public bool Verificar(string password, string hash)
        {
            var partes = hash.Split('$');
            if (partes.Length != 4 || partes[0] != "PBKDF2" || !int.TryParse(partes[1], out var iteraciones))
                return false;

            try
            {
                var sal = Convert.FromBase64String(partes[2]);
                var esperado = Convert.FromBase64String(partes[3]);
                var calculado = Rfc2898DeriveBytes.Pbkdf2(password, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
