using Foodic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Foodic.Repositories.Data;

public class FoodicDbContext : DbContext
{
    public FoodicDbContext(DbContextOptions<FoodicDbContext> options) : base(options)
    {
    }

    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<RestaurantSettings> RestaurantSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.Logo).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.CuisineType).HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired();
            
            entity.HasOne(e => e.Settings)
                  .WithOne(e => e.Restaurant)
                  .HasForeignKey<RestaurantSettings>(e => e.RestaurantId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RestaurantSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RestaurantId).IsRequired();
            entity.Property(e => e.TaxRate).HasPrecision(5, 2);
            entity.Property(e => e.ServiceCharge).HasPrecision(5, 2);
            entity.Property(e => e.DeliveryRadius).HasPrecision(10, 2);
            entity.Property(e => e.MinimumOrderAmount).HasPrecision(10, 2);
            entity.Property(e => e.OpeningHours).HasMaxLength(50);
            entity.Property(e => e.ClosingHours).HasMaxLength(50);
            entity.Property(e => e.Currency).HasMaxLength(10);
            entity.Property(e => e.Timezone).HasMaxLength(100);
        });
    }
}
