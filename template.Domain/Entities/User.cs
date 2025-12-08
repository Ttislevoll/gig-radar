using Microsoft.AspNetCore.Identity;

namespace template.Domain.Entities;
public sealed class User : IdentityUser<Guid>
{
    public string Role { get; set; } = Roles.User; 
}

public class Role : IdentityRole<Guid>
{
    public Role() : base() {}
    public Role(string roleName) : base(roleName) {}
}