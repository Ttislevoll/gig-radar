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
            await EnsureRoleExists(roleManager, Roles.Admin);
            await EnsureRoleExists(roleManager, Roles.User);
            await EnsureRoleExists(roleManager, Roles.Industry.FinanceUser);
            await EnsureRoleExists(roleManager, Roles.Industry.OperationUser);
            await EnsureRoleExists(roleManager, Roles.Industry.AdministratorUser);
        }
        
        private static async Task EnsureRoleExists(RoleManager<Role> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new Role(roleName));
            }
        }
    }
}