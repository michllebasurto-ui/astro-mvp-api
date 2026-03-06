using AstroMvp.Api.DTOs;

namespace AstroMvp.Api.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto dto);
    Task<object?> GetCurrentUserAsync(int userId);
}
