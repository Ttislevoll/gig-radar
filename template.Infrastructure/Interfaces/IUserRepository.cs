using template.Domain.Entities;

namespace template.Infrastructure.Interfaces;

public interface IUserRepository
{
    public Task<List<User>> GetAllUsersAsync();
}