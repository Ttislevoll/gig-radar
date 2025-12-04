using template.Application.Abstractions;
using template.Application.DTOs;

namespace template.Application.Services;

public class ApplicationService(IIdentityService identity) : IApplicationService
{
    public async Task<RegisterResult> RegisterUserAsync(string email, string password)
    {
        return await identity.RegisterUserAsync(email, password);
    }

    public async Task<LoginResult> LoginUserASync(string email, string password)
    {
        return await identity.LoginUserAsync(email, password);
    }
}