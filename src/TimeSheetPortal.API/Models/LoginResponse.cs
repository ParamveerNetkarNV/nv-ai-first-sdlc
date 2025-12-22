namespace TimeSheetPortal.API.Models;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public Guid UserId { get; set; }
    public string[] Roles { get; set; } = Array.Empty<string>();
}
