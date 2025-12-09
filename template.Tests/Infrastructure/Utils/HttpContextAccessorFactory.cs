using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace template.Tests.Infrastructure.Utils;

public static class HttpContextAccessorFactory
{
    public static IHttpContextAccessor CreateWithUser(Guid userId)
    {
        var accessor = new HttpContextAccessor();
        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        ], "TestAuth");

        accessor.HttpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(identity)
        };

        return accessor;
    }

    public static IHttpContextAccessor Empty() =>
        new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
}