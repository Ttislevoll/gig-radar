using template.Domain;
using template.Domain.Entities;

namespace template.Domain.Interfaces.Repositories;

public interface IApplicationRepository
{
    Task<List<User>> GetAllUsers();
    Task<string> GetAdminData();
    Task<string> GetUserData();
}