using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using template.Domain.Entities;
using template.Domain.Entities.Auth;
using template.Infrastructure.Data;
using template.Infrastructure.Identity;
using template.Tests.Infrastructure.Utils;

namespace template.Tests.Infrastructure;

public class IdentityServiceTests : IClassFixture<DbFixture>
{
    private readonly DbFixture _fixture;

    public IdentityServiceTests(DbFixture fixture)
    {
        this._fixture = fixture;
    }
    
    private IdentityService CreateService(IHttpContextAccessor? accessor = null)
    {
        var jwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "TEST_SECRET_KEY_1234567890123456",
            ExpirationInMinutes = 30,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        });
        
        return new IdentityService(
            _fixture.UserManager,
            _fixture.DbContext,
            jwtOptions,
            accessor ?? _fixture.HttpContextAccessor
        );
    }
    
    
    
    [Fact]
    public async Task Login_With_RefreshToken_Should_Generate_New_Tokens()
    {
        var service = CreateService();
        
        var role = new IdentityRole<Guid>
        {
            Id = Guid.NewGuid(),
            Name = Roles.User,
            NormalizedName = Roles.User.ToUpper()
        };

        _fixture.DbContext.Roles.Add(role);
        await _fixture.DbContext.SaveChangesAsync();
        
        await service.RegisterUserAsync("ref@test.com", "Password123!");
        var initial = await service.LoginUserAsync("ref@test.com", "Password123!");

        var result = await service.LoginUserWithRefreshTokenAsync(initial.RefreshToken!);

        Assert.True(result.Succeeded);
        Assert.NotEqual(initial.AccessToken, result.AccessToken);
        Assert.NotEqual(initial.RefreshToken, result.RefreshToken);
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

        await _fixture.UserManager.CreateAsync(user, "Password123!");

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = "abc",
            ExpiresOnUtc = DateTime.UtcNow.AddDays(1)
        };

        _fixture.DbContext.RefreshTokens.Add(refreshToken);
        await _fixture.DbContext.SaveChangesAsync();

        // Act
        var result = await service.RevokeRefreshToken(userId);

        // Clear the context and force a fresh query
        _fixture.DbContext.ChangeTracker.Clear();
    
        // Force the context to query the database again
        var tokensExist = await _fixture.DbContext.RefreshTokens
            .AsNoTracking()
            .AnyAsync(rt => rt.UserId == userId);

        // Assert
        Assert.True(result);
        Assert.False(tokensExist);
    }


    
}