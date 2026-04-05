using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using gigradar.Domain.Entities;
using gigradar.Infrastructure.Data;

namespace gigradar.Tests.Infrastructure.Utils;

public static class UserManagerFactory
{
    public static UserManager<User> Create(AppDbContext dbContext)
    {
        var userStore = new UserStore<User, Role, AppDbContext, Guid>(dbContext);
        
        var options = new IdentityOptions
        {
            Password = new PasswordOptions
            {
                RequireDigit = false,
                RequiredLength = 6,
                RequireNonAlphanumeric = false,
                RequireUppercase = false,
                RequireLowercase = false
            }
        };
        
        return new UserManager<User>(
            userStore,
            Options.Create(options),
            new PasswordHasher<User>(),
            Array.Empty<IUserValidator<User>>(),
            Array.Empty<IPasswordValidator<User>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<User>>.Instance
        );
    }
}