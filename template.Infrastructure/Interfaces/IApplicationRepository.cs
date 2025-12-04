using template.Domain;

namespace template.Infrastructure.Interfaces;

public interface IApplicationRepository
{
    Task<List<User>> GetAllUsers();
    Task<string> GetAdminData();
    Task<string> GetUserData();
}