using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using gigradar.Domain.Entities;
using gigradar.Domain.Entities.Auth;
using gigradar.Tests.Infrastructure.Utils;


namespace gigradar.Tests.Infrastructure.IdentityServiceTests;

public class LoginTests(DbFixture fixture) : IClassFixture<DbFixture>
{
    [Fact]
    public async Task Login_succeed_and_generates_tokens()
    {
        var userId = Guid.NewGuid();
        var uniqueEmail = $"logintest-{Guid.NewGuid()}@test.com";
        var accessor = HttpContextAccessorFactory.CreateWithUser(userId);

        fixture.JwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "TEST_SECRET_KEY_1234567890123456",
            ExpirationInMinutes = 30,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        });

        var service = CreateService(accessor);

        var user = new User
        {
            Id = userId,
            UserName = uniqueEmail,
            Email = uniqueEmail,
            SecurityStamp = Guid.NewGuid().ToString()
        };

        await fixture.UserManager.CreateAsync(user, "Password123!");
        await fixture.UserManager.AddToRoleAsync(user, ApplicationRole.User);

        var result = await service.LoginUserAsync(uniqueEmail, "Password123!");
        var refreshTokenResult = await fixture.DbContext.RefreshTokens
            .FirstOrDefaultAsync(token => token.Token == result.RefreshToken,
                cancellationToken: TestContext.Current.CancellationToken);


        Assert.True(result.Succeeded);
        Assert.NotNull(result.AccessToken);
        Assert.NotNull(result.RefreshToken);
        Assert.NotNull(refreshTokenResult);

        fixture.DbContext.ChangeTracker.Clear();
    }


    [Fact]
    public async Task Login_with_invalid_credentials_fails()
    {
        var userId = Guid.NewGuid();
        var uniqueEmail = $"logintest-{Guid.NewGuid()}@test.com";
        var accessor = HttpContextAccessorFactory.CreateWithUser(userId);

        fixture.JwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "TEST_SECRET_KEY_1234567890123456",
            ExpirationInMinutes = 30,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        });

        var service = CreateService(accessor);

        var user = new User
        {
            Id = userId,
            UserName = uniqueEmail,
            Email = uniqueEmail,
            SecurityStamp = Guid.NewGuid().ToString()
        };

        await fixture.UserManager.CreateAsync(user, "Password123!");
        await fixture.UserManager.AddToRoleAsync(user, ApplicationRole.User);

        var result = await service.LoginUserAsync(uniqueEmail, "WrongPassword!");
        Assert.False(result.Succeeded, "Login should fail with invalid password");
        Assert.Contains("Invalid credentials", result.Errors);
    }

    private gigradar.Infrastructure.Identity.IdentityService CreateService(IHttpContextAccessor accessor)
    {
        return new gigradar.Infrastructure.Identity.IdentityService(
            fixture.UserManager,
            fixture.DbContext,
            fixture.JwtOptions,
            accessor
        );
    }
}