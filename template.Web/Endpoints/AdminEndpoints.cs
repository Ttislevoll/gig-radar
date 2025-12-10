using template.Domain.Entities;

namespace template.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app, IWebHostEnvironment env)
    {
        var group = app.MapGroup("/admin");

        if (!env.IsDevelopment())
        {
            group.RequireAuthorization(policy => policy.RequireRole(ApplicationRole.Admin));
        }

        group.MapGet("/", GetForecast)
            .WithName("GetAdminData");
    }

    private static String GetForecast()
    {
        return "Admin data";
    }
}