using template.Application.Abstractions;
using template.Application.DTOs;
using template.Application.Interfaces;

namespace template.Application.Services;

public class ApplicationService(IIdentityService identity) : IApplicationService
{
    public async Task<RegisterResult> RegisterUserAsync(string email, string password)
    {
        return await identity.RegisterUserAsync(email, password);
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