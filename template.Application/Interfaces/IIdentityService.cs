using template.Application.DTOs;

namespace template.Application.Abstractions;

public interface IIdentityService
{
    Task<RegisterResult> RegisterUserAsync(string email, string password);
    Task<LoginResult> LoginUserAsync(string email, string password);
}