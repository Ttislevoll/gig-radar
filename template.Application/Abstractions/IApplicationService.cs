using template.Application.DTOs;

namespace template.Application.Abstractions;

public interface IApplicationService
{
    Task<RegisterResult> RegisterUserAsync(string email, string password);
}