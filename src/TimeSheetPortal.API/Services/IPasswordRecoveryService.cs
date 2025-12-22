namespace TimeSheetPortal.API.Services;

public interface IPasswordRecoveryService
{
    Task<bool> InitiatePasswordResetAsync(string email);
    Task<bool> ResetPasswordAsync(string token, string newPassword);
}
