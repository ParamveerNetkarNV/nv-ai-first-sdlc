using TimeSheetPortal.Domain.Interfaces;

namespace TimeSheetPortal.Infrastructure.Services;

public class EmailService : IEmailService
{
    // This is a placeholder implementation
    // In production, integrate with SMTP or email service provider
    public async Task SendPasswordResetEmailAsync(string email, string resetToken, string resetUrl)
    {
        // TODO: Implement actual email sending logic
        // For now, log the reset information
        Console.WriteLine($"Password reset email for {email}");
        Console.WriteLine($"Reset URL: {resetUrl}?token={resetToken}");
        await Task.CompletedTask;
    }
}
