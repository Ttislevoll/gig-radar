using Microsoft.AspNetCore.Identity;

namespace template.Domain.Entities;
public sealed class ApplicationUser : IdentityUser
{
    public string Role { get; set; } = Roles.User; 
}