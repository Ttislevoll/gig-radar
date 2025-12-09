using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using template.Domain.Entities;
using template.Infrastructure.Data;

namespace template.Tests.Utils;

public static class UserManagerFactory
{
    public static UserManager<User> Create(AppDbContext db)
    {
        var store = new UserStore<User, IdentityRole<Guid>, AppDbContext, Guid>(db);

        return new UserManager<User>(
            store,
            null,
            new PasswordHasher<User>(),
            Enumerable.Empty<IUserValidator<User>>(),
            Enumerable.Empty<IPasswordValidator<User>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null, // services
            new LoggerFactory().CreateLogger<UserManager<User>>()
        );
    }
}