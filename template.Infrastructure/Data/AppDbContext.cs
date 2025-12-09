using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using template.Domain.Entities;
using template.Domain.Entities.Auth;

namespace template.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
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
        modelBuilder.Entity<RefreshToken>(entity => 
        {
            entity.HasOne(rt => rt.User)
                .WithMany()
                .HasForeignKey(rt => rt.UserId)
                .IsRequired();
        });
    }
    
    public DbSet<RefreshToken>  RefreshTokens { get; set; }
}

