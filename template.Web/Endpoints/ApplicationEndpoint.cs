using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using template.Application.DTOs;
using template.Exceptions;
using template.Infrastructure.Interfaces;
using LoginRequest = Microsoft.AspNetCore.Identity.Data.LoginRequest;

namespace template.Endpoints;

public static class ApplicationEndpoint
{
    public static void MapApplicationEndpoints(this IEndpointRouteBuilder app, IWebHostEnvironment env)
    {
        var group = app.MapGroup("/auth");

        // if (!env.IsDevelopment())
        // {
        //     group.RequireAuthorization();
        // }

        group.MapPost("/register",
            async (RegisterRequest request, IIdentityService identityService, ILogger<Program> logger) =>
            {
                
                var result = await identityService.RegisterUserAsync(
                    request.Email,
                    request.Password,
                    request.ApplicationRole);

                if (!result.Succeeded)
                {
                    logger.LogWarning("Registration failed: {@Request}", request);
                    throw new AppExceptions.BadRequestException("Registration failed.", result.Errors);
                }

                logger.LogInformation("User {Email} successfully registered", request.Email);
                return Results.Ok();
            }).RequireAuthorization();

        group.MapPost("/login",
            async (
                LoginRequest request,
                IIdentityService identityService,
                ILogger<Program> logger
            ) =>
            {
                var result = await identityService.LoginUserAsync(request.Email, request.Password);

                if (!result.Succeeded)
                {
                    logger.LogWarning("Login failed: {@Request}", request);
                    return Results.BadRequest(result.Errors);
                }

                logger.LogInformation("User {@User} successfully logged in", request.Email);
                return Results.Ok(new
                {
                    AccessToken = result.AccessToken,
                    RefreshToken = result.RefreshToken
                });
            });


        group.MapPost("/refresh",
            async (
                LoginRefreshTokenRequest request,
                IIdentityService identityService,
                ILogger<Program> logger
            ) =>
            {
                var result = await identityService.LoginUserWithRefreshTokenAsync(request.RefreshToken);
                if (!result.Succeeded)
                {
                    logger.LogWarning("Bad request: {@Request}", request);
                    return Results.BadRequest(result.Errors);
                }
    
                logger.LogInformation("Successfully logged in with refresh-token");
                return Results.Ok(new
                {
                    AccessToken = result.AccessToken,
                    RefreshToken = result.RefreshToken
                });
            });

        group.MapDelete("/{id:guid}/refresh",
            async (
                Guid id,
                IIdentityService identityService,
                ILogger<Program> logger
            ) =>
            {
                var result = await identityService.RevokeRefreshToken(id);

                if (!result)
                {
                    logger.LogWarning("Could not delete refresh-token");
                    return Results.BadRequest(result);
                }

                logger.LogInformation("Successfully deleted refresh-tokens");
                return Results.Ok();
            }).RequireAuthorization();
    }
}