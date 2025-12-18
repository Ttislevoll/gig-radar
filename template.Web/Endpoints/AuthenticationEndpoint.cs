using System.Security.Claims;
using template.Application.Interfaces;
using template.Domain.DTOs;
using template.Domain.Entities;
using template.Domain.Entities.Auth;
using template.Exceptions;
using LoginRequest = Microsoft.AspNetCore.Identity.Data.LoginRequest;

namespace template.Endpoints;

public static class AuthenticationEndpoint
{
    public static void MapApplicationEndpoints(this IEndpointRouteBuilder app, IWebHostEnvironment env)
    {
        var group = app.MapGroup("/auth");
        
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
            }).AllowAnonymous();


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
            }).RequireAuthorization();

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

        group.MapPost("/impersonate",
            async (
                ImpersonationRequest request,
                IIdentityService identityService,
                IHttpContextAccessor accessor
            ) =>
            {
                var adminIdString = accessor.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!Guid.TryParse(adminIdString, out var adminId))
                    return Results.BadRequest("Invalid admin ID");

                var token = await identityService.ImpersonationLoginAsync(request);

                return Results.Ok(new { AccessToken = token });
            }).RequireAuthorization(policy =>
        {
            policy.RequireRole(ApplicationRole.Admin);
            policy.RequireClaim("typ", "admin"); // block if already impersonating
        });
    }
}