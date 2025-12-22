using TimeSheetPortal.Domain.Interfaces;

namespace TimeSheetPortal.Infrastructure.Services;

public class PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password, out string salt)
    {
        salt = BCrypt.Net.BCrypt.GenerateSalt(12);
        return BCrypt.Net.BCrypt.HashPassword(password, salt);
    }

    public bool VerifyPassword(string password, string passwordHash, string salt)
    {
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
