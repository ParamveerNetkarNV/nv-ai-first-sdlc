using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeSheetPortal.API.Models;
using TimeSheetPortal.API.Services;

namespace TimeSheetPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IPasswordRecoveryService _passwordRecoveryService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthenticationService authenticationService,
        IPasswordRecoveryService passwordRecoveryService,
        ILogger<AuthController> logger)
    {
        _authenticationService = authenticationService;
        _passwordRecoveryService = passwordRecoveryService;
        _logger = logger;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status423Locked)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var response = await _authenticationService.AuthenticateAsync(request);
            if (response == null)
            {
                _logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
                return Unauthorized(new ApiResponse { Message = "Invalid credentials" });
            }

            _logger.LogInformation("Successful login for username: {Username}", request.Username);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for username: {Username}", request.Username);
            return StatusCode(500, new ApiResponse { Message = "An error occurred during login" });
        }
    }

    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _passwordRecoveryService.InitiatePasswordResetAsync(request.Email);
            _logger.LogInformation("Password reset initiated for email: {Email}", request.Email);
            
            // Always return success to prevent email enumeration
            return Ok(new ApiResponse { Message = "If the email exists, a password reset link has been sent" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset initiation for email: {Email}", request.Email);
            return StatusCode(500, new ApiResponse { Message = "An error occurred while processing your request" });
        }
    }

    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var success = await _passwordRecoveryService.ResetPasswordAsync(request.Token, request.NewPassword);
            if (!success)
            {
                _logger.LogWarning("Failed password reset attempt with invalid or expired token");
                return Unauthorized(new ApiResponse { Message = "Invalid or expired reset token" });
            }

            _logger.LogInformation("Password reset successful");
            return Ok(new ApiResponse { Message = "Password has been reset successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset");
            return StatusCode(500, new ApiResponse { Message = "An error occurred while resetting your password" });
        }
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Logout()
    {
        // With JWT tokens, logout is handled client-side by removing the token
        // Optional: Implement token blacklisting for enhanced security
        _logger.LogInformation("User logged out");
        return Ok(new ApiResponse { Message = "Logged out successfully" });
    }
}
