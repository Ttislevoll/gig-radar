using Microsoft.EntityFrameworkCore;
using template.Domain;

namespace template.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
}