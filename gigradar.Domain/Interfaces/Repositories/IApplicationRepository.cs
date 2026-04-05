using gigradar.Domain;
using gigradar.Domain.Entities;

namespace gigradar.Domain.Interfaces.Repositories;

public interface IApplicationRepository
{
    Task<List<User>> GetAllUsers();
    Task<string> GetAdminData();
    Task<string> GetUserData();
}