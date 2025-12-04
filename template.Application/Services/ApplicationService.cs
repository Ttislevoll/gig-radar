using template.Application.Abstractions;
using template.Application.DTOs;
using template.Domain;

namespace template.Application.Services;

public class ApplicationService(IIdentityService identity) : IApplicationService
{
    public async Task<RegisterResult> RegisterUserAsync(string email, string password)
    {
        var (succeeded, errors) = await identity.RegisterUserAsync(email, password);
        return new RegisterResult(succeeded, errors);
    }
}

