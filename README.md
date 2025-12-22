# TimeSheet Management Portal - Login Flow

A secure authentication and authorization system for the TimeSheet Management Portal, built with .NET 10 and featuring JWT-based authentication, role-based access control, and password recovery functionality.

## Features

- **Secure Login**: JWT-based authentication with role-based authorization
- **Password Recovery**: Forgot password and reset password functionality with token-based verification
- **Role Management**: Support for Admin, Manager, and Employee roles
- **Session Management**: JWT token expiration and inactivity timeout
- **Rate Limiting**: Protection against brute force attacks on authentication endpoints
- **Password Hashing**: Secure password storage using BCrypt
- **Email Integration**: Password reset email notifications (placeholder implementation)
- **API Documentation**: Swagger/OpenAPI documentation

## Architecture

The solution follows a clean architecture pattern with the following projects:

- **TimeSheetPortal.Domain**: Core entities, enums, and interfaces
- **TimeSheetPortal.Infrastructure**: Data access, repositories, and external service implementations
- **TimeSheetPortal.API**: RESTful API controllers, services, and configuration
- **TimeSheetPortal.Tests**: Unit tests for services and controllers

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server (LocalDB or full instance)
- Optional: Visual Studio 2024, VS Code, or Rider

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/ParamveerNetkarNV/nv-ai-first-sdlc.git
cd nv-ai-first-sdlc
```

### 2. Configure Database

Update the connection string in `src/TimeSheetPortal.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TimeSheetPortalDb;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### 3. Apply Database Migrations

```bash
cd src/TimeSheetPortal.Infrastructure
dotnet ef database update --startup-project ../TimeSheetPortal.API/TimeSheetPortal.API.csproj
```

This will create the database with:
- Users table
- Roles table (pre-seeded with Admin, Manager, Employee)
- UserRoles junction table

### 4. Run the Application

```bash
cd ../TimeSheetPortal.API
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: http://localhost:5000/swagger

### 5. Run Tests

```bash
cd ../..
dotnet test
```

## API Endpoints

### Authentication

#### POST /api/auth/login
Authenticate user and receive JWT token.

**Request:**
```json
{
  "username": "testuser",
  "password": "password123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600,
  "userId": "guid",
  "roles": ["Employee"]
}
```

**Error Responses:**
- 400: Invalid request format
- 401: Invalid credentials
- 423: User account is locked or inactive

#### POST /api/auth/forgot-password
Request password reset email.

**Request:**
```json
{
  "email": "user@example.com"
}
```

**Response (200 OK):**
```json
{
  "message": "If the email exists, a password reset link has been sent"
}
```

#### POST /api/auth/reset-password
Reset password using token from email.

**Request:**
```json
{
  "token": "reset-token-from-email",
  "newPassword": "newPassword123"
}
```

**Response (200 OK):**
```json
{
  "message": "Password has been reset successfully"
}
```

**Error Responses:**
- 401: Invalid or expired token

#### POST /api/auth/logout
Logout user (requires authentication).

**Headers:**
```
Authorization: Bearer {jwt-token}
```

**Response (200 OK):**
```json
{
  "message": "Logged out successfully"
}
```

## Configuration

### JWT Settings

Configure in `appsettings.json`:

```json
{
  "Jwt": {
    "SecretKey": "your-secret-key-at-least-32-characters",
    "Issuer": "TimeSheetPortalAPI",
    "Audience": "TimeSheetPortalClient",
    "ExpirationInMinutes": "60"
  }
}
```

⚠️ **Important**: Change the `SecretKey` in production and store it securely (e.g., Azure Key Vault, AWS Secrets Manager).

### Rate Limiting

Configure in `appsettings.json`:

```json
{
  "IpRateLimiting": {
    "EnableEndpointRateLimiting": true,
    "GeneralRules": [
      {
        "Endpoint": "*/api/auth/login",
        "Period": "1m",
        "Limit": 5
      },
      {
        "Endpoint": "*/api/auth/forgot-password",
        "Period": "1m",
        "Limit": 3
      }
    ]
  }
}
```

### Email Service

The current implementation uses a placeholder email service. To implement actual email sending:

1. Update `src/TimeSheetPortal.Infrastructure/Services/EmailService.cs`
2. Configure SMTP settings in `appsettings.json`:

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.example.com",
    "SmtpPort": 587,
    "SmtpUsername": "your-username",
    "SmtpPassword": "your-password",
    "FromEmail": "noreply@example.com",
    "FromName": "TimeSheet Portal"
  }
}
```

## Security Considerations

- Passwords are hashed using BCrypt with a work factor of 12
- JWT tokens are signed using HMAC-SHA256
- Password reset tokens are cryptographically random and expire after 1 hour
- Rate limiting prevents brute force attacks
- Email enumeration is prevented (forgot password always returns success)
- HTTPS is enforced in production
- Input validation on all endpoints
- Role-based authorization using JWT claims

## Testing

The solution includes comprehensive unit tests covering:

- Authentication service
- Password recovery service
- API controllers
- Business logic validation

Run tests with:
```bash
dotnet test --verbosity normal
```

## Future Enhancements

- [ ] Multi-factor authentication (MFA)
- [ ] OAuth2/OpenID Connect integration
- [ ] Account lockout after failed attempts
- [ ] Password complexity requirements
- [ ] Token refresh mechanism
- [ ] Audit logging for authentication events
- [ ] Integration tests
- [ ] UI client implementation
- [ ] Docker containerization

## License

This project is part of the AI-First SDLC demonstration.