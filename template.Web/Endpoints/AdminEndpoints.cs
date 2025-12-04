namespace template.Endpoints;

public static class AdminEndpoints
{
    
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/admin");

        group.MapGet("/", GetForecast)
            .WithName("GetAdminData");
    }
    
    private static String GetForecast()
    {
        return "Admin data";
    }
}

