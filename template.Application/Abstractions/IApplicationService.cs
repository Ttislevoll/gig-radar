using template.Application.DTOs;
using template.Application.Services;

namespace template.Application.Abstractions;

public interface IApplicationService
{
    Task<RegisterResult> RegisterUserAsync(string email, string password);
    Task<LoginResult> LoginUserASync(string email, string password);
}