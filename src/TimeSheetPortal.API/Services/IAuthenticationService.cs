using TimeSheetPortal.API.Models;

namespace TimeSheetPortal.API.Services;

public interface IAuthenticationService
{
    Task<LoginResponse?> AuthenticateAsync(LoginRequest request);
    Task<bool> ValidateTokenAsync(string token);
}
