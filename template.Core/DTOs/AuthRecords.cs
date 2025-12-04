using template.Domain;

namespace template.Application.DTOs;

public record LoginRequest(string Email, string Password);
public record RegisterRequest(string Email, string Password, Role Role);
public record AuthResponse(string Token, string Email);

