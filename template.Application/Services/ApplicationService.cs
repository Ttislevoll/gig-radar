using template.Application.Abstractions;
using template.Application.DTOs;
using template.Application.Interfaces;
using template.Domain.Entities;

namespace template.Application.Services;

public class ApplicationService(IIdentityService identity) : IApplicationService
{
    public async Task<RegisterResult> RegisterUserAsync(string email, string password, ApplicationRoleType applicationRole)
    {
        return await identity.RegisterUserAsync(email, password, applicationRole);
    }

    public async Task<AuthResults> LoginUserAsync(string email, string password)
    {
        return await identity.LoginUserAsync(email, password);
    }

    public async Task<AuthResults> LoginUserWithRefreshTokenAsync(string refreshToken)
    {
        return await identity.LoginUserWithRefreshTokenAsync(refreshToken);
    }

    public async Task<bool> RevokeRefreshToken(Guid userId)
    {
        return await identity.RevokeRefreshToken(userId);
    }
}