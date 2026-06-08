using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestaurantReview.API.Models;

namespace RestaurantReview.API.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Cuisine> Cuisines => Set<Cuisine>();
    public DbSet<RestaurantCuisine> RestaurantCuisines => Set<RestaurantCuisine>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // RestaurantCuisine composite PK
        builder.Entity<RestaurantCuisine>()
            .HasKey(rc => new { rc.RestaurantId, rc.CuisineId });

        builder.Entity<RestaurantCuisine>()
            .HasOne(rc => rc.Restaurant)
            .WithMany(r => r.RestaurantCuisines)
            .HasForeignKey(rc => rc.RestaurantId);

        builder.Entity<RestaurantCuisine>()
            .HasOne(rc => rc.Cuisine)
            .WithMany(c => c.RestaurantCuisines)
            .HasForeignKey(rc => rc.CuisineId);

        // One review per reviewer per restaurant
        builder.Entity<Review>()
            .HasIndex(r => new { r.RestaurantId, r.ReviewerId })
            .IsUnique();

        builder.Entity<Review>()
            .HasOne(r => r.Restaurant)
            .WithMany(r => r.Reviews)
            .HasForeignKey(r => r.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Review>()
            .HasOne(r => r.Reviewer)
            .WithMany(u => u.Reviews)
            .HasForeignKey(r => r.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Restaurant>()
            .HasOne(r => r.Owner)
            .WithMany(u => u.Restaurants)
            .HasForeignKey(r => r.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Review>()
            .Property(r => r.Rating)
            .IsRequired();
    }
}
