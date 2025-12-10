
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using template.Domain.Entities;
using template.Domain.Entities.Auth;
using template.Infrastructure.Data;
using template.Tests.Infrastructure.Utils;

namespace template.Tests;



public class DbFixture : IAsyncLifetime
{
    private PostgreSqlTestcontainer _container = null!;
    public AppDbContext DbContext { get; private set; } = null!;
    public UserManager<User> UserManager { get; private set; } = null!;
    public RoleManager<Role> RoleManager{ get; set; } = null!;
    public IHttpContextAccessor HttpContextAccessor { get; set; } = null!;
    public IOptions<JwtOptions> JwtOptions { get; private set; } = null!;

    
    public async ValueTask InitializeAsync()
    {
        _container = new TestcontainersBuilder<PostgreSqlTestcontainer>()
            .WithDatabase(new PostgreSqlTestcontainerConfiguration
            {
                Database = "testdb",
                Username = "postgres",
                Password = "postgres"
            })
            .WithImage("postgres:16-alpine")
            .Build();

        await _container.StartAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_container.ConnectionString)
            .EnableSensitiveDataLogging()
            .Options;

        DbContext = new AppDbContext(options);
        await DbContext.Database.MigrateAsync();

        UserManager = UserManagerFactory.Create(DbContext);

        var roleStore = new RoleStore<Role, AppDbContext, Guid>(DbContext);
        RoleManager = new RoleManager<Role>(
            roleStore,
            new RoleValidator<Role>[0],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null
        );
        
        
        await SeedRolesAsync();
        JwtOptions = Options.Create(new JwtOptions());

        HttpContextAccessor = HttpContextAccessorFactory.Empty();
    }
    
    

    public async ValueTask DisposeAsync()
    {
        await DbContext.DisposeAsync();
        await _container.DisposeAsync();
    }
    
    public async Task CleanupAsync()
    {
        // Clean up test data between tests
        await DbContext.Users.ExecuteDeleteAsync();
        await DbContext.Roles.ExecuteDeleteAsync();
        await DbContext.UserRoles.ExecuteDeleteAsync();
        await DbContext.RefreshTokens.ExecuteDeleteAsync();
        DbContext.ChangeTracker.Clear();
    }
    
    
    
    public async Task SeedRolesAsync()
    {
        var roles = new[]
        {
            ApplicationRole.Admin,
            ApplicationRole.User,
            ApplicationRole.Industry.FinanceUser,
            ApplicationRole.Industry.OperationUser,
            ApplicationRole.Industry.SuperUser
        };

        foreach (var roleName in roles)
        {
            if (!await RoleManager.RoleExistsAsync(roleName))
            {
                await RoleManager.CreateAsync(new Role(roleName));
            }
        }
    }
    
    
}
