using Moq;
using TimeSheetPortal.API.Models;
using TimeSheetPortal.API.Services;
using TimeSheetPortal.Domain.Entities;
using TimeSheetPortal.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using FluentAssertions;

namespace TimeSheetPortal.Tests.Services;

public class AuthenticationServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<IPasswordHasher> _mockPasswordHasher;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly AuthenticationService _service;

    public AuthenticationServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockPasswordHasher = new Mock<IPasswordHasher>();
        _mockConfiguration = new Mock<IConfiguration>();

        // Setup default configuration values
        _mockConfiguration.Setup(c => c["Jwt:SecretKey"]).Returns("ThisIsAVerySecureSecretKeyForJwtTokenGeneration123!@#");
        _mockConfiguration.Setup(c => c["Jwt:Issuer"]).Returns("TimeSheetPortalAPI");
        _mockConfiguration.Setup(c => c["Jwt:Audience"]).Returns("TimeSheetPortalClient");
        _mockConfiguration.Setup(c => c["Jwt:ExpirationInMinutes"]).Returns("60");

        _service = new AuthenticationService(
            _mockUserRepository.Object,
            _mockPasswordHasher.Object,
            _mockConfiguration.Object);
    }

    [Fact]
    public async Task AuthenticateAsync_WithValidCredentials_ReturnsLoginResponse()
    {
        // Arrange
        var username = "testuser";
        var password = "password123";
        var passwordHash = "hashedPassword";
        var passwordSalt = "salt123";

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = "test@example.com",
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            UserRoles = new List<UserRole>
            {
                new UserRole
                {
                    Role = new Role { Id = Guid.NewGuid(), Name = "Employee", Description = "Employee role" }
                }
            }
        };

        _mockUserRepository.Setup(r => r.GetByUsernameAsync(username))
            .ReturnsAsync(user);

        _mockPasswordHasher.Setup(h => h.VerifyPassword(password, passwordHash, passwordSalt))
            .Returns(true);

        var request = new LoginRequest { Username = username, Password = password };

        // Act
        var result = await _service.AuthenticateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result!.Token.Should().NotBeNullOrEmpty();
        result.UserId.Should().Be(user.Id);
        result.Roles.Should().ContainSingle().Which.Should().Be("Employee");
        result.ExpiresIn.Should().Be(3600); // 60 minutes * 60 seconds
    }

    [Fact]
    public async Task AuthenticateAsync_WithInvalidUsername_ReturnsNull()
    {
        // Arrange
        var request = new LoginRequest { Username = "nonexistent", Password = "password123" };

        _mockUserRepository.Setup(r => r.GetByUsernameAsync(request.Username))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _service.AuthenticateAsync(request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task AuthenticateAsync_WithInvalidPassword_ReturnsNull()
    {
        // Arrange
        var username = "testuser";
        var password = "wrongpassword";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = "hashedPassword",
            PasswordSalt = "salt",
            IsActive = true,
            UserRoles = new List<UserRole>()
        };

        _mockUserRepository.Setup(r => r.GetByUsernameAsync(username))
            .ReturnsAsync(user);

        _mockPasswordHasher.Setup(h => h.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
            .Returns(false);

        var request = new LoginRequest { Username = username, Password = password };

        // Act
        var result = await _service.AuthenticateAsync(request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task AuthenticateAsync_WithInactiveUser_ReturnsNull()
    {
        // Arrange
        var username = "inactiveuser";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = "hashedPassword",
            PasswordSalt = "salt",
            IsActive = false,
            UserRoles = new List<UserRole>()
        };

        _mockUserRepository.Setup(r => r.GetByUsernameAsync(username))
            .ReturnsAsync(user);

        var request = new LoginRequest { Username = username, Password = "password123" };

        // Act
        var result = await _service.AuthenticateAsync(request);

        // Assert
        result.Should().BeNull();
    }
}
