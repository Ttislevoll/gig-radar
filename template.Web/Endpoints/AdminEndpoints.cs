using System.Security.Claims;
using template.Application.Interfaces;
using template.Domain.Entities;

namespace template.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app, IWebHostEnvironment env)
    {
        var group = app.MapGroup("/admin");


        group.RequireAuthorization(policy =>
            {
                policy.RequireRole(ApplicationRole.Admin);
                //Used to block admin endpoint when impersonating
                policy.RequireClaim("typ", "admin");
            }
        );


        group.MapGet("/users",
            async (
                IAdminService adminService,
                ILogger<Program> logger
            ) =>
            {
                var users = await adminService.GetAllCustomerUsersAsync();

                if (users.Count == 0)
                {
                    logger.LogWarning("No users found");
                    return Results.NotFound(new { message = "No users found" });
                }

                logger.LogInformation("Fetched {Count} users", users.Count);
                return Results.Ok(new { users });
            });
    }
}