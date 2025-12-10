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
            async (
                RegisterRequest request,
                IApplicationService appService,
                ILoggerFactory loggerFactory
            ) =>
            {
                var logger = loggerFactory.CreateLogger("Auth.Register");
                var result = await appService.RegisterUserAsync(request.Email, request.Password, request.ApplicationRole);

                if (!result.Succeeded)
                {
                    logger.LogWarning("Registration failed: {@Request}", request);
                    throw new AppExceptions.BadRequestException("Registration failed.", result.Errors);
                }

                logger.LogInformation("User {@User} successfully registered", request.Email);
                return Results.Ok();
            });

        group.MapPost("/login",
            async (
                LoginRequest request,
                IApplicationService appService,
                ILoggerFactory loggerFactory
            ) =>
            {
                var logger = loggerFactory.CreateLogger("Auth.Login");
                var result = await appService.LoginUserAsync(request.Email, request.Password);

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
                IApplicationService appService,
                ILoggerFactory loggerFactory
            ) =>
            {
                var logger = loggerFactory.CreateLogger("Auth.Refresh");

                var result = await appService.LoginUserWithRefreshTokenAsync(request.RefreshToken);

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
                IApplicationService appService,
                ILoggerFactory loggerFactory
                ) =>
            {
                var logger = loggerFactory.CreateLogger("Auth.Refresh");

                var result = await appService.RevokeRefreshToken(id);

                if (!result)
                {
                    logger.LogWarning("Could not delete refresh-token");
                    return Results.BadRequest(result);
                }
                
                logger.LogInformation("Successfully deleted refresh-tokens");
                return Results.Ok();
            });
    }
}