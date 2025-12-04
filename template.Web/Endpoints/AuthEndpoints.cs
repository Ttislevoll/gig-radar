using Microsoft.EntityFrameworkCore;
using template.Application.Abstractions;
using template.Application.DTOs;
using template.Domain;
using template.Infrastructure.Data;



namespace template.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        // group.MapPost("/register", async (RegisterRequest req, AppDbContext db, IPasswordHasher hasher) =>
        // {
        //     if (await db.Users.AnyAsync(u => u.Email == req.Email))
        //         return Results.Conflict("User already exists");
        //
        //     var user = new User
        //     {
        //         Email = req.Email,
        //         Role = req.Role,
        //         PasswordHash = hasher.Hash(req.Password)
        //     };
        //
        //     db.Users.Add(user);
        //     await db.SaveChangesAsync();
        //
        //     return Results.Ok("User registered");
        // });
        //
        // group.MapPost("/login", async (LoginRequest req, AppDbContext db, IJwtProvider jwt, IPasswordHasher hasher) =>
        // {
        //     var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        //
        //     if (user is null || !hasher.Verify(req.Password, user.PasswordHash))
        //     {
        //         return Results.Unauthorized();
        //     }
        //
        //     var token = jwt.Generate(user);
        //     return Results.Ok(new AuthResponse(token, user.Email));
        // });
    }
}