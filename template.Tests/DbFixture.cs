
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using template.Domain.Entities;
using template.Domain.Entities.Auth;
using template.Infrastructure.Data;
using template.Tests.Infrastructure.Utils;
using template.Tests.Utils;

namespace template.Tests;



public class DbFixture : IAsyncLifetime
{
    private PostgreSqlTestcontainer _container = null!;
    public AppDbContext DbContext { get; private set; } = null!;
    public UserManager<User> UserManager { get; private set; } = null!;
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

        JwtOptions = Options.Create(new JwtOptions());

        HttpContextAccessor = HttpContextAccessorFactory.Empty();
    }

    public async ValueTask DisposeAsync()
    {
        await DbContext.DisposeAsync();
        await _container.DisposeAsync();
    }
    
    
}
