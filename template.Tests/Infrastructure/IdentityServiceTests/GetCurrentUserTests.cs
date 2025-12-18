using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using template.Application.Services;
using template.Domain.Entities.Auth;

namespace template.Tests.Infrastructure.IdentityServiceTests;

public class GetCurrentUserTests(DbFixture fixture) : IClassFixture<DbFixture>
{
    private IdentityService CreateService(IHttpContextAccessor? accessor = null)
    {
        var jwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "TEST_SECRET_KEY_1234567890123456",
            ExpirationInMinutes = 30,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        });
        
        return new Application.Services.IdentityService(
            fixture.UserManager,
            fixture.DbContext,
            jwtOptions,
            accessor ?? fixture.HttpContextAccessor
        );
    }
    
    

    
}