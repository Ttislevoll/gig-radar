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

public class GetCurrentUserTests : IClassFixture<DbFixture>
{
    private readonly DbFixture _fixture;

    public GetCurrentUserTests(DbFixture fixture)
    {
        this._fixture = fixture;
    }
    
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
            _fixture.UserManager,
            _fixture.DbContext,
            jwtOptions,
            accessor ?? _fixture.HttpContextAccessor
        );
    }
    
    

    
}