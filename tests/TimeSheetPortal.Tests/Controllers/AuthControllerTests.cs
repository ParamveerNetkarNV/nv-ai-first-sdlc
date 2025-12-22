using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TimeSheetPortal.API.Controllers;
using TimeSheetPortal.API.Models;
using TimeSheetPortal.API.Services;
using FluentAssertions;

namespace TimeSheetPortal.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthenticationService> _mockAuthService;
    private readonly Mock<IPasswordRecoveryService> _mockPasswordRecoveryService;
    private readonly Mock<ILogger<AuthController>> _mockLogger;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _mockAuthService = new Mock<IAuthenticationService>();
        _mockPasswordRecoveryService = new Mock<IPasswordRecoveryService>();
        _mockLogger = new Mock<ILogger<AuthController>>();

        _controller = new AuthController(
            _mockAuthService.Object,
            _mockPasswordRecoveryService.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkWithToken()
    {
        // Arrange
        var request = new LoginRequest { Username = "testuser", Password = "password123" };
        var expectedResponse = new LoginResponse
        {
            Token = "jwt-token",
            ExpiresIn = 3600,
            UserId = Guid.NewGuid(),
            Roles = new[] { "Employee" }
        };

        _mockAuthService.Setup(s => s.AuthenticateAsync(request))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Login(request);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<LoginResponse>().Subject;
        response.Token.Should().Be(expectedResponse.Token);
        response.UserId.Should().Be(expectedResponse.UserId);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var request = new LoginRequest { Username = "testuser", Password = "wrongpassword" };

        _mockAuthService.Setup(s => s.AuthenticateAsync(request))
            .ReturnsAsync((LoginResponse?)null);

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task ForgotPassword_WithValidEmail_ReturnsOk()
    {
        // Arrange
        var request = new ForgotPasswordRequest { Email = "test@example.com" };

        _mockPasswordRecoveryService.Setup(s => s.InitiatePasswordResetAsync(request.Email))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.ForgotPassword(request);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse>().Subject;
        response.Message.Should().Contain("If the email exists");
    }

    [Fact]
    public async Task ResetPassword_WithValidToken_ReturnsOk()
    {
        // Arrange
        var request = new ResetPasswordRequest
        {
            Token = "valid-token",
            NewPassword = "newPassword123"
        };

        _mockPasswordRecoveryService.Setup(s => s.ResetPasswordAsync(request.Token, request.NewPassword))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.ResetPassword(request);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse>().Subject;
        response.Message.Should().Contain("successfully");
    }

    [Fact]
    public async Task ResetPassword_WithInvalidToken_ReturnsUnauthorized()
    {
        // Arrange
        var request = new ResetPasswordRequest
        {
            Token = "invalid-token",
            NewPassword = "newPassword123"
        };

        _mockPasswordRecoveryService.Setup(s => s.ResetPasswordAsync(request.Token, request.NewPassword))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.ResetPassword(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public void Logout_ReturnsOk()
    {
        // Act
        var result = _controller.Logout();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse>().Subject;
        response.Message.Should().Contain("Logged out");
    }
}
