using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using template.Domain.Entities;
using template.Domain.Entities.Auth;

namespace template.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User, Role, Guid>(options)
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
        
        modelBuilder.Entity<ImpersonationAudit>(entity =>
        {
            entity.ToTable("ImpersonationAudits");

            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Admin)
                .WithMany()
                .HasForeignKey(x => x.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(x => x.StartedAtUtc)
                .IsRequired();

            entity.Property(x => x.Reason)
                .HasMaxLength(512);
        });
    }
    
    public DbSet<RefreshToken>  RefreshTokens { get; set; }
    public DbSet<ImpersonationAudit> ImpersonationAudits => Set<ImpersonationAudit>();
}

