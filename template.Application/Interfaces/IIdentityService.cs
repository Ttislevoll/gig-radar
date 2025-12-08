using template.Application.DTOs;

namespace template.Application.Interfaces;

public interface IIdentityService
{
    Task<RegisterResult> RegisterUserAsync(string email, string password);
    Task<AuthResults> LoginUserAsync(string email, string password);
    
    Task<AuthResults> LoginUserWithRefreshTokenAsync(string refreshToken);
    
    Task<bool> RevokeRefreshToken(Guid userId);
}