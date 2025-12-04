using Microsoft.AspNetCore.Identity;
using template.Application.Abstractions;
using template.Domain.Entities;
using template.Infrastructure.Data;

namespace template.Infrastructure.Identity;

public class IdentityService(UserManager<ApplicationUser> userManager, AppDbContext dbContext) : IIdentityService
{
    public async Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterUserAsync(string email, string password)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();
        
        var user = new ApplicationUser { UserName = email, Email = email };

        IdentityResult result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            return (false, result.Errors.Select(e => e.Description));

        await userManager.AddToRoleAsync(user, Roles.User);
        await transaction.CommitAsync();

        return (true, Enumerable.Empty<string>());
    }
}