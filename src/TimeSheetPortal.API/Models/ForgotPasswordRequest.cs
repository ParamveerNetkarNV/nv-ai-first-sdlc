using System.ComponentModel.DataAnnotations;

namespace TimeSheetPortal.API.Models;

public class ForgotPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
