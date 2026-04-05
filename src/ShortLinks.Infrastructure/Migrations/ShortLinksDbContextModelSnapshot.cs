using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace ShortLinks.Infrastructure.Migrations;

[DbContext(typeof(ShortLinksDbContext))]
public partial class ShortLinksDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.11");

        modelBuilder.Entity("ShortLinks.Domain.ShortLink", b =>
        {
            b.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("TEXT");

            b.Property<string>("Code")
                .IsRequired()
                .HasMaxLength(64)
                .HasColumnType("TEXT");

            b.Property<DateTimeOffset>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<long>("HitCount")
                .HasColumnType("INTEGER");

            b.Property<string>("TargetUrl")
                .IsRequired()
                .HasMaxLength(2048)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("Code")
                .IsUnique();

            b.ToTable("ShortLinks");
        });
    }
}
