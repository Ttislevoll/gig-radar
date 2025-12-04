namespace template.Endpoints;

public static class ApplicationEndpoint
{
    public static void MapApplicationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/application");

        group.MapGet("/", GetData)
            .WithName("GetAppData");
    }
    
    private static String GetData()
    {
        return "App data";
    }
}