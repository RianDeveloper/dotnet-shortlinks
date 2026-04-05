using Microsoft.EntityFrameworkCore;
using ShortLinks.Domain;

namespace ShortLinks.Infrastructure;

public sealed class ShortLinksDbContext : DbContext
{
    public ShortLinksDbContext(DbContextOptions<ShortLinksDbContext> options)
        : base(options)
    {
    }

    public DbSet<ShortLink> ShortLinks => Set<ShortLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortLink>(entity =>
        {
            entity.ToTable("ShortLinks");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(64).IsRequired();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.Property(e => e.TargetUrl).HasMaxLength(2048).IsRequired();
            entity.Property(e => e.HitCount).IsRequired();
            entity.Property(e => e.CreatedAtUtc).IsRequired();
        });
    }
}
