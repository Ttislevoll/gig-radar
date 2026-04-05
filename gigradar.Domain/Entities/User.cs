using Microsoft.AspNetCore.Identity;

namespace gigradar.Domain.Entities;
public sealed class User : IdentityUser<Guid>
{
}

public class Role : IdentityRole<Guid>
{
    public Role() : base() {}
    public Role(string roleName) : base(roleName) 
    { 
        NormalizedName = roleName.ToUpper();
    }
}