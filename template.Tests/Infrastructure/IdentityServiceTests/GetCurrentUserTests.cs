using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using template.Domain.Entities.Auth;
using template.Infrastructure.Identity;

namespace template.Tests.Infrastructure.IdentityService;

public class GetCurrentUserTests(DbFixture fixture) : IClassFixture<DbFixture>
{
    private template.Infrastructure.Identity.IdentityService CreateService(IHttpContextAccessor? accessor = null)
    {
        var jwtOptions = Options.Create(new JwtOptions
        {
            SecretKey = "TEST_SECRET_KEY_1234567890123456",
            ExpirationInMinutes = 30,
            Issuer = "TestIssuer",
            Audience = "TestAudience"
        });
        
        return new template.Infrastructure.Identity.IdentityService(
            fixture.UserManager,
            fixture.DbContext,
            jwtOptions,
            accessor ?? fixture.HttpContextAccessor
        );
    }
    
    

    
}