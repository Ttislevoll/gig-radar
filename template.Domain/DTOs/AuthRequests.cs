using template.Domain.Entities;

namespace template.Application.DTOs;

public class LoginRequest
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}

public class RegisterRequest
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required ApplicationRoleType ApplicationRole { get; set; }
}

public class LoginRefreshTokenRequest
{
    public required string RefreshToken { get; set; }
}