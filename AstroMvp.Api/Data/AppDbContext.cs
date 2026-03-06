using Microsoft.EntityFrameworkCore;
using AstroMvp.Api.Models;

namespace AstroMvp.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasIndex(t => t.Slug).IsUnique();
            entity.HasIndex(t => t.Subdomain).IsUnique();
        });

        modelBuilder.Entity<Page>(entity =>
        {
            entity.HasOne(p => p.Tenant)
                  .WithMany(t => t.Pages)
                  .HasForeignKey(p => p.TenantId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => new { p.TenantId, p.Path }).IsUnique();
        });

        modelBuilder.Entity<Template>(entity =>
        {
            entity.HasIndex(t => t.Path).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
        });
    }
}
