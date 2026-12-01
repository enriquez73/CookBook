using Cookbook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Infrastructure.Persistence;

public sealed class CookbookDbContext(DbContextOptions<CookbookDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<CookingAppliance> CookingAppliances => Set<CookingAppliance>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Recipe>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(4000);
            e.Property(x => x.CookerFunction).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.RiceCups).HasConversion<double>();
            e.HasMany(x => x.CookingAppliances).WithOne().HasForeignKey(x => x.RecipeId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Ingredients).WithOne().HasForeignKey(x => x.RecipeId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Steps).WithOne().HasForeignKey(x => x.RecipeId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Media).WithOne().HasForeignKey(x => x.RecipeId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Tags).WithMany(x => x.Recipes);
        });
        b.Entity<RecipeIngredient>().Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Entity<RecipeIngredient>().Property(x => x.Quantity).HasMaxLength(100);
        b.Entity<RecipeIngredient>().Property(x => x.Group).HasMaxLength(100);
        b.Entity<RecipeStep>(e =>
        {
            e.Property(x => x.Text).HasMaxLength(4000).IsRequired();
            e.Property(x => x.ImageFileName).HasMaxLength(300);
            e.Property(x => x.ImageContentType).HasMaxLength(100);
        });
        b.Entity<CookingAppliance>(e =>
        {
            e.ToTable("CookingAppliances");
            e.Property(x => x.Slug).HasMaxLength(CookingAppliance.MaxSlugLength).IsRequired();
            e.Property(x => x.Name).HasMaxLength(CookingAppliance.MaxNameLength).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.HasIndex(x => x.Name).IsUnique();
        });
        b.Entity<RecipeCookingAppliance>(e =>
        {
            e.ToTable("RecipeCookingAppliances");
            e.HasKey(x => new { x.RecipeId, x.ApplianceId });
            e.HasOne(x => x.Appliance).WithMany().HasForeignKey(x => x.ApplianceId).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<Tag>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });
        b.Entity<RecipeMedia>(e =>
        {
            e.Property(x => x.Kind).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Url).HasMaxLength(2000);
            e.Property(x => x.Caption).HasMaxLength(300);
        });
    }
}
