
using template.Application.Abstractions;

namespace template.Application.Services;

public record RegisterResult(bool Succeeded, IEnumerable<string> Errors);
public record LoginResult(bool Succeeded, IEnumerable<string> Errors);


public class ApplicationService(IIdentityService identity) : IApplicationService
{
    public async Task<RegisterResult> RegisterUserAsync(string email, string password)
    {
        var (succeeded, errors) = await identity.RegisterUserAsync(email, password);

        return new RegisterResult(succeeded, errors);
    }

    public async Task<LoginResult> LoginUserASync(string email, string password)
    {
        var (succeeded, errors) = await identity.LoginUserAsync(email, password);
        return new LoginResult(succeeded, errors);    }
}

