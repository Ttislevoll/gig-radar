using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using template.Application.Abstractions;
using template.Application.DTOs;
using template.Domain;
using template.Exceptions;

namespace template.Endpoints;

public static class ApplicationEndpoint
{
    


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
                    throw new AppExceptions.BadRequestException("Registration failed.", result.Errors);
                
                return Results.Ok();
            });

        group.MapPost("/login",
            async (LoginRequest request, IApplicationService appService) =>
            {
                var result = await appService.LoginUserAsync(request.Email, request.Password);

                if (!result.Succeeded)
                    return Results.BadRequest(result.Errors);

                return Results.Ok(new
                {
                    AccessToken = result.AccessToken,
                    RefreshToken = result.RefreshToken
                });
            });
        
        
        group.MapPost("/refresh",
            async (LoginRefreshTokenRequest request, IApplicationService appService) =>
            {
                var result = await appService.LoginUserWithRefreshTokenAsync(request.refreshToken);

                if (!result.Succeeded)
                    return Results.BadRequest(result.Errors);

                return Results.Ok(new
                {
                    AccessToken = result.AccessToken,
                    RefreshToken = result.RefreshToken
                });
            });
        group.MapDelete("/{id:guid}/refresh",
            async (Guid id, IApplicationService appService) =>
            {
                var result = await appService.RevokeRefreshToken(id);

                if (!result)
                    return Results.BadRequest(result);

                return Results.Ok();
            });
    }
}