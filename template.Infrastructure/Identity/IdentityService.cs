using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using template.Application.Abstractions;
using template.Application.DTOs;
using template.Domain.Entities;
using template.Domain.Entities.Auth;
using template.Infrastructure.Data;

namespace template.Infrastructure.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    AppDbContext dbContext,
    IOptions<JwtOptions> options
) : IIdentityService
{
    public async Task<RegisterResult> RegisterUserAsync(string email, string password)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync();

        var user = new ApplicationUser { UserName = email, Email = email };

        IdentityResult result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            return new RegisterResult(false, []);

        await userManager.AddToRoleAsync(user, Roles.User);
        await transaction.CommitAsync();

        return new RegisterResult(true, []);
    }

    public async Task<LoginResult> LoginUserAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null || !await userManager.CheckPasswordAsync(user, password))
            return new LoginResult(false, ["Invalid credentials"]);

        var roles = await userManager.GetRolesAsync(user);

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(options.Value.SecretKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        List<Claim> claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            ..roles.Select(r => new Claim(ClaimTypes.Role, r))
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
        var token = new JwtSecurityTokenHandler().CreateToken(tokenDescriptor);
        
        string accessToken = tokenHandler.WriteToken(token);
        
        return new LoginResult(true, [], accessToken);
    }
}