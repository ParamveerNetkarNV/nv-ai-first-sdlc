using System.Security.Cryptography;
using TimeSheetPortal.Domain.Interfaces;

namespace TimeSheetPortal.API.Services;

public class PasswordRecoveryService : IPasswordRecoveryService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public PasswordRecoveryService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _configuration = configuration;
    }

    public async Task<bool> InitiatePasswordResetAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
        {
            // Return true even if user doesn't exist to prevent email enumeration
            return true;
        }

        // Generate a secure reset token
        var resetToken = GenerateResetToken();
        user.ResetPasswordToken = resetToken;
        user.ResetPasswordTokenExpiry = DateTime.UtcNow.AddHours(1);

        await _userRepository.UpdateAsync(user);

        // Send email with reset link
        var resetUrl = _configuration["App:ResetPasswordUrl"] ?? "http://localhost:5000/reset-password";
        await _emailService.SendPasswordResetEmailAsync(user.Email, resetToken, resetUrl);

        return true;
    }

    public async Task<bool> ResetPasswordAsync(string token, string newPassword)
    {
        var user = await _userRepository.GetByResetTokenAsync(token);
        if (user == null)
        {
            return false;
        }

        // Validate token expiry
        if (user.ResetPasswordTokenExpiry == null || user.ResetPasswordTokenExpiry < DateTime.UtcNow)
        {
            return false;
        }

        // Hash new password
        var passwordHash = _passwordHasher.HashPassword(newPassword, out var salt);
        user.PasswordHash = passwordHash;
        user.PasswordSalt = salt;

        // Invalidate reset token
        user.ResetPasswordToken = null;
        user.ResetPasswordTokenExpiry = null;

        await _userRepository.UpdateAsync(user);

        return true;
    }

    private static string GenerateResetToken()
    {
        var randomBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes).Replace("+", "-").Replace("/", "_");
    }
}
