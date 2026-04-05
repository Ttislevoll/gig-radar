using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using gigradar.Domain.Entities;
using gigradar.Domain.Entities.Auth;
using gigradar.Tests.Infrastructure.Utils;

namespace gigradar.Tests.Infrastructure.IdentityServiceTests;

public class RefreshTokenTests(DbFixture fixture) : IClassFixture<DbFixture>
{
    private gigradar.Infrastructure.Identity.IdentityService CreateService(IHttpContextAccessor? accessor = null)
    {
        var jwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "TEST_SECRET_KEY_1234567890123456",
            ExpirationInMinutes = 30,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        });
        
        return new gigradar.Infrastructure.Identity.IdentityService(
            fixture.UserManager,
            fixture.DbContext,
            jwtOptions,
            accessor ?? fixture.HttpContextAccessor
        );
    }
    
    
    [Fact]
    public async Task Revoke_Refresh_Token_Should_Delete_Tokens()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var accessor = HttpContextAccessorFactory.CreateWithUser(userId);
        var service = CreateService(accessor);

        var user = new User
        {
            Id = userId,
            UserName = "revoketest@test.com",
            Email = "revoketest@test.com",
            SecurityStamp = Guid.NewGuid().ToString()
        };

        await fixture.UserManager.CreateAsync(user, "Password123!");

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = "abc",
            ExpiresOnUtc = DateTime.UtcNow.AddDays(1)
        };

        fixture.DbContext.RefreshTokens.Add(refreshToken);
        await fixture.DbContext.SaveChangesAsync();

        // Act
        var result = await service.RevokeRefreshToken(userId);

        // Clear the context and force a fresh query
        fixture.DbContext.ChangeTracker.Clear();
    
        // Force the context to query the database again
        var tokensExist = await fixture.DbContext.RefreshTokens
            .AsNoTracking()
            .AnyAsync(rt => rt.UserId == userId);

        // Assert
        Assert.True(result);
        Assert.False(tokensExist);
    }


    
}