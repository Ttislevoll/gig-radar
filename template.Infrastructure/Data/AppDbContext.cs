using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using template.Domain.Entities;

namespace template.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //Used to override or add props to ApplicationUser -> IdentityUser
        // modelBuilder.Entity<ApplicationUser>(entity =>
        // {
        //     entity.Property(e => e.Email).HasMaxLength(30);
        // });
        
        modelBuilder.HasDefaultSchema("identity");
    }
}

