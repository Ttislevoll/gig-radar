using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using gigradar.Application.DTOs;
using gigradar.Domain.Entities;
using gigradar.Domain.Entities.Auth;
using gigradar.Infrastructure.Data;
using gigradar.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;


namespace gigradar.Infrastructure.Identity;

public class IdentityService(
    UserManager<User> userManager,
    AppDbContext dbContext,
    IOptions<JwtOptions> options,
    IHttpContextAccessor httpContextAccessor
) : IIdentityService
{
    public async Task<RegisterResult> RegisterUserAsync(string email, string password,
        ApplicationRoleType applicationRole)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var applicationRoleString = MapRole(applicationRole);

            var user = new User { UserName = email, Email = email };
            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                return new RegisterResult(false, result.Errors.Select(e => e.Description));
            }

            await userManager.AddToRoleAsync(user, applicationRoleString);
            await transaction.CommitAsync();

            return new RegisterResult(true, []);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<AuthResults> LoginUserAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null || !await userManager.CheckPasswordAsync(user, password))
            return new AuthResults(false, ["Invalid credentials"]);

        var accessToken = await GenerateJwtAccessTokenAsync(user);

        var refreshTokenEntity = CreateRefreshTokenEntity(user);

        dbContext.RefreshTokens.Add(refreshTokenEntity);
        await dbContext.SaveChangesAsync();
        
        return new AuthResults(true, [], accessToken, refreshTokenEntity.Token);
    }

    public async Task<AuthResults> LoginUserWithRefreshTokenAsync(string requestRefreshToken)
    {
        var existingToken = await dbContext.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(t => t.Token == requestRefreshToken);

        if (existingToken is null)
        {
            return new AuthResults(false, ["Invalid refresh token"]);
        }

        if (existingToken.ExpiresOnUtc < DateTime.UtcNow)
        {
            // Clean up expired token
            dbContext.RefreshTokens.Remove(existingToken);
            await dbContext.SaveChangesAsync();
            return new AuthResults(false, ["Refresh token has expired"]);
        }

        var user = existingToken.User;
        if (user is null) return new AuthResults(false, ["User not found"]);


        dbContext.RefreshTokens.Remove(existingToken);

        var newRefreshTokenEntity = CreateRefreshTokenEntity(user);
        dbContext.RefreshTokens.Add(newRefreshTokenEntity);

        await dbContext.SaveChangesAsync();

        var newAccessToken = await GenerateJwtAccessTokenAsync(user);

        return new AuthResults(true, [], newAccessToken, newRefreshTokenEntity.Token);
    }


    private async Task<string> GenerateJwtAccessTokenAsync(User user)
    {
        var roles = await userManager.GetRolesAsync(user);

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(options.Value.SecretKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];

        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(options.Value.ExpirationInMinutes),
            SigningCredentials = credentials,
            Issuer = options.Value.Issuer,
            Audience = options.Value.Audience,
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }

    private RefreshToken CreateRefreshTokenEntity(User user)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)),
            ExpiresOnUtc = DateTime.UtcNow.AddDays(7),
        };
    }

    public async Task<bool> RevokeRefreshToken(Guid userId)
    {
        if (userId != GetCurrentUserId())
        {
            throw new ApplicationException("Invalid operation");
        }

        await dbContext.RefreshTokens
            .Where(r => r.UserId == userId)
            .ExecuteDeleteAsync();

        return true;
    }

    private Guid? GetCurrentUserId()
    {
        var idString = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(idString, out Guid parsedGuid) ? parsedGuid : null;
    }

    private static string MapRole(ApplicationRoleType role) =>
        role switch
        {
            ApplicationRoleType.Admin => ApplicationRole.Admin,
            ApplicationRoleType.User => ApplicationRole.User,
            ApplicationRoleType.IndustryFinanceUser => ApplicationRole.Industry.FinanceUser,
            ApplicationRoleType.IndustryOperationUser => ApplicationRole.Industry.OperationUser,
            ApplicationRoleType.IndustrySuperUser => ApplicationRole.Industry.SuperUser,
            _ => throw new ArgumentOutOfRangeException(nameof(role))
        };
}