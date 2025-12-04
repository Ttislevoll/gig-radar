namespace template.Endpoints;

public static class UserEndpoints
{
    
    public static void MapUserEndpoints(this IEndpointRouteBuilder app, IHostEnvironment env)
    {
        var group = app.MapGroup("/user");

        if (!env.IsDevelopment())
        {
            group.RequireAuthorization();
        }

        group.MapGet("/", GetForecast)
            .WithName("GetUserData");
    }
    
    private static String GetForecast()
    {
        return "User data";
    }
}
