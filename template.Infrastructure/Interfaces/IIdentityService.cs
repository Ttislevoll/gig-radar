using template.Application.DTOs;
using template.Domain.Entities;

namespace template.Infrastructure.Interfaces;

public interface IIdentityService
{
    Task<RegisterResult> RegisterUserAsync(string email, string password, ApplicationRoleType applicationRole);
    Task<AuthResults> LoginUserAsync(string email, string password);
    
    Task<AuthResults> LoginUserWithRefreshTokenAsync(string refreshToken);
    
    Task<bool> RevokeRefreshToken(Guid userId);
}