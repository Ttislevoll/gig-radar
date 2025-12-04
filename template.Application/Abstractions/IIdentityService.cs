namespace template.Application.Abstractions;

public interface IIdentityService
{
    Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterUserAsync(string email, string password);
}