using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using template.Application.Abstractions;
using template.Domain;

namespace template.Endpoints;

public static class ApplicationEndpoint
{
    public record RegisterRequest(String Email, String Password);


    public static void MapApplicationEndpoints(this IEndpointRouteBuilder app, IWebHostEnvironment env)
    {
        var group = app.MapGroup("/auth");

        if (!env.IsDevelopment())
        {
            group.RequireAuthorization();
        }

        group.MapPost("/register",
            async (RegisterRequest request, IApplicationService appService) =>
            {
                var result = await appService.RegisterUserAsync(request.Email, request.Password);

                if (!result.Succeeded)
                    return Results.BadRequest(result.Errors);

                return Results.Ok();
            });
        
        group.MapPost("/login",
            async (RegisterRequest request, IApplicationService appService) =>
            {
                var result = await appService.LoginUserASync(request.Email, request.Password);

                if (!result.Succeeded)
                    return Results.BadRequest(result.Errors);

                return Results.Ok(result.AccessToken);
            });
        
        
    }
}