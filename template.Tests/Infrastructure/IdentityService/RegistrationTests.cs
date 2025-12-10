using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using template.Domain.Entities;
using template.Domain.Entities.Auth;
using template.Infrastructure.Identity;
using template.Tests.Infrastructure.Utils;

namespace template.Tests.Infrastructure.IdentityService;

public class RegistrationTests(DbFixture fixture) : IClassFixture<DbFixture>, IAsyncLifetime
{
    private Registration CreateService(IHttpContextAccessor? accessor = null)
    {
        var jwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "TEST_SECRET_KEY_1234567890123456",
            ExpirationInMinutes = 30,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        });

        return new Registration(
            fixture.UserManager,
            fixture.DbContext,
            jwtOptions,
            accessor ?? fixture.HttpContextAccessor
        );
    }

    [Theory]
    [InlineData(ApplicationRole.Admin)]
    [InlineData(ApplicationRole.User)]
    [InlineData(ApplicationRole.Industry.FinanceUser)]
    [InlineData(ApplicationRole.Industry.OperationUser)]
    [InlineData(ApplicationRole.Industry.SuperUser)]
    public async Task Should_register_new_user_with_user_role(string role)
    {
        var userId = Guid.NewGuid();
        var accessor = HttpContextAccessorFactory.CreateWithUser(userId);
        var service = CreateService(accessor);

        var user = new User
        {
            Id = userId,
            UserName = $"registertest-{Guid.NewGuid()}@test.com",
            Email = $"registertest-{Guid.NewGuid()}@test.com",
            SecurityStamp = Guid.NewGuid().ToString()
        };

        await fixture.UserManager.CreateAsync(user, "Password123!");
        await fixture.UserManager.AddToRoleAsync(user, role);

        var createdUser = await fixture.UserManager.FindByIdAsync(userId.ToString());
        Assert.NotNull(createdUser);

        var roles = await fixture.UserManager.GetRolesAsync(createdUser!);
        Assert.Single(roles);
        Assert.Contains(role, roles);   
        fixture.DbContext.ChangeTracker.Clear();
    }


    public async ValueTask DisposeAsync()
    {
        await fixture.DbContext.Users.ExecuteDeleteAsync();
        await fixture.DbContext.RefreshTokens.ExecuteDeleteAsync();
        fixture.DbContext.ChangeTracker.Clear();
    }

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;
}