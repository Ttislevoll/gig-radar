using Microsoft.EntityFrameworkCore;
using template.Domain.Entities;
using template.Infrastructure.Data;
using template.Infrastructure.Interfaces;

namespace template.Infrastructure.Repository;

public class UserRepository(
    AppDbContext dbContext
) : IUserRepository
{
    public async Task<List<User>> GetAllUsersAsync()
    {
        return await dbContext.Users.ToListAsync();
    }
}