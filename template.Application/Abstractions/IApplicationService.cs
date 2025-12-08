using template.Application.DTOs;
using template.Application.Services;

namespace template.Application.Abstractions;

public interface IApplicationService
{
    Task<RegisterResult> RegisterUserAsync(string email, string password);
    Task<AuthResults> LoginUserAsync(string email, string password);
    Task<AuthResults> LoginUserWithRefreshTokenAsync(string refreshToken);
    Task<bool> RevokeRefreshToken(Guid userId);
}