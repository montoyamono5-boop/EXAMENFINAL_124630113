using IncidenciasApi.Aplicacion.DTOs;

namespace IncidenciasApi.Aplicacion.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    }
}
