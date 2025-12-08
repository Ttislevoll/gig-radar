using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using template.Domain;
using template.Domain.Entities;
using template.Infrastructure.Data;

namespace template.Infrastructure.Persistence
{
    public static class ApplicationDbInitializer
    {
        public static async Task InitializeAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.MigrateAsync();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
            if (!await roleManager.RoleExistsAsync(Roles.Admin))
            {
                // FIX 2: Create 'new Role', not 'new IdentityRole'
                await roleManager.CreateAsync(new Role(Roles.Admin));
            }

            if (!await roleManager.RoleExistsAsync(Roles.User))
            {
                await roleManager.CreateAsync(new Role(Roles.User));
            }
        }
    }
}