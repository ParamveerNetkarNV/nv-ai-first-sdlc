using Moq;
using TimeSheetPortal.API.Services;
using TimeSheetPortal.Domain.Entities;
using TimeSheetPortal.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using FluentAssertions;

namespace TimeSheetPortal.Tests.Services;

public class PasswordRecoveryServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<IPasswordHasher> _mockPasswordHasher;
    private readonly Mock<IEmailService> _mockEmailService;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly PasswordRecoveryService _service;

    public PasswordRecoveryServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockPasswordHasher = new Mock<IPasswordHasher>();
        _mockEmailService = new Mock<IEmailService>();
        _mockConfiguration = new Mock<IConfiguration>();

        _mockConfiguration.Setup(c => c["App:ResetPasswordUrl"])
            .Returns("http://localhost:5000/reset-password");

        _service = new PasswordRecoveryService(
            _mockUserRepository.Object,
            _mockPasswordHasher.Object,
            _mockEmailService.Object,
            _mockConfiguration.Object);
    }

    [Fact]
    public async Task InitiatePasswordResetAsync_WithValidEmail_SendsEmail()
    {
        // Arrange
        var email = "test@example.com";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Username = "testuser",
            PasswordHash = "hash",
            PasswordSalt = "salt",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockUserRepository.Setup(r => r.GetByEmailAsync(email))
            .ReturnsAsync(user);

        _mockUserRepository.Setup(r => r.UpdateAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        _mockEmailService.Setup(e => e.SendPasswordResetEmailAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.InitiatePasswordResetAsync(email);

        // Assert
        result.Should().BeTrue();
        _mockUserRepository.Verify(r => r.UpdateAsync(It.Is<User>(u =>
            u.ResetPasswordToken != null &&
            u.ResetPasswordTokenExpiry != null &&
            u.ResetPasswordTokenExpiry > DateTime.UtcNow)), Times.Once);
        _mockEmailService.Verify(e => e.SendPasswordResetEmailAsync(
            email,
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task InitiatePasswordResetAsync_WithNonExistentEmail_ReturnsTrue()
    {
        // Arrange - Returns true to prevent email enumeration
        var email = "nonexistent@example.com";

        _mockUserRepository.Setup(r => r.GetByEmailAsync(email))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _service.InitiatePasswordResetAsync(email);

        // Assert
        result.Should().BeTrue();
        _mockUserRepository.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
        _mockEmailService.Verify(e => e.SendPasswordResetEmailAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_WithValidToken_ResetsPassword()
    {
        // Arrange
        var token = "valid-token";
        var newPassword = "newPassword123";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "oldHash",
            PasswordSalt = "oldSalt",
            ResetPasswordToken = token,
            ResetPasswordTokenExpiry = DateTime.UtcNow.AddHours(1),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockUserRepository.Setup(r => r.GetByResetTokenAsync(token))
            .ReturnsAsync(user);

        _mockPasswordHasher.Setup(h => h.HashPassword(newPassword, out It.Ref<string>.IsAny))
            .Returns((string password, out string salt) =>
            {
                salt = "newSalt";
                return "newHash";
            });

        _mockUserRepository.Setup(r => r.UpdateAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.ResetPasswordAsync(token, newPassword);

        // Assert
        result.Should().BeTrue();
        _mockUserRepository.Verify(r => r.UpdateAsync(It.Is<User>(u =>
            u.PasswordHash == "newHash" &&
            u.PasswordSalt == "newSalt" &&
            u.ResetPasswordToken == null &&
            u.ResetPasswordTokenExpiry == null)), Times.Once);
    }

    [Fact]
    public async Task ResetPasswordAsync_WithExpiredToken_ReturnsFalse()
    {
        // Arrange
        var token = "expired-token";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            ResetPasswordToken = token,
            ResetPasswordTokenExpiry = DateTime.UtcNow.AddHours(-1), // Expired
            PasswordHash = "hash",
            PasswordSalt = "salt",
            Username = "testuser",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockUserRepository.Setup(r => r.GetByResetTokenAsync(token))
            .ReturnsAsync(user);

        // Act
        var result = await _service.ResetPasswordAsync(token, "newPassword");

        // Assert
        result.Should().BeFalse();
        _mockUserRepository.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_WithInvalidToken_ReturnsFalse()
    {
        // Arrange
        var token = "invalid-token";

        _mockUserRepository.Setup(r => r.GetByResetTokenAsync(token))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _service.ResetPasswordAsync(token, "newPassword");

        // Assert
        result.Should().BeFalse();
        _mockUserRepository.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
    }
}
