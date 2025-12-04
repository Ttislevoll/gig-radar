namespace template.Endpoints;

public static class UserEndpoints
{
    
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/user");

        group.MapGet("/", GetForecast)
            .WithName("GetUserData");
    }
    
    private static String GetForecast()
    {
        return "User data";
    }
}
