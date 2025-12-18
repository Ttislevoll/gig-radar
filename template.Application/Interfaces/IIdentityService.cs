using template.Domain.DTOs;
using template.Domain.Entities;
using template.Domain.Entities.Auth;

namespace template.Application.Interfaces;

public interface IIdentityService
{
    Task<RegisterResult> RegisterUserAsync(string email, string password, ApplicationRoleType applicationRole);
    Task<AuthResults> LoginUserAsync(string email, string password);

    Task<AuthResults> LoginUserWithRefreshTokenAsync(string refreshToken);

    Task<bool> RevokeRefreshToken(Guid userId);

    Task<AuthResults> ImpersonationLoginAsync(ImpersonationRequest request);
}