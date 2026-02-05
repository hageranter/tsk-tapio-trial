using Foodic.Domain.Entities;
using Foodic.Domain.Enums;
using Foodic.Repositories.Data;
using Microsoft.EntityFrameworkCore;

namespace Foodic.Api.Extensions;

public static class DatabaseSeeder
{
    public static void SeedDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FoodicDbContext>();
        
        // Check if already seeded
        if (context.Restaurants.Any())
        {
            return;
        }

        var restaurantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        
        var restaurant = new Restaurant
        {
            Id = restaurantId,
            Name = "Test Restaurant",
            Email = "test@restaurant.com",
            Phone = "+1234567890",
            Address = "123 Main St",
            City = "New York",
            Country = "USA",
            PostalCode = "10001",
            Logo = "https://example.com/logo.png",
            Description = "A wonderful test restaurant",
            CuisineType = "Italian",
            Status = RestaurantStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var settings = new RestaurantSettings
        {
            Id = Guid.NewGuid(),
            RestaurantId = restaurantId,
            OrderAcceptanceEnabled = true,
            DeliveryRadius = 10.5m,
            MinimumOrderAmount = 25.0m,
            TaxRate = 0.10m,
            ServiceCharge = 0.05m,
            OpeningHours = "09:00",
            ClosingHours = "23:00",
            EmailNotificationsEnabled = true,
            SmsNotificationsEnabled = false,
            AutoAcceptOrders = false,
            PrepTime = 30,
            Currency = "USD",
            Timezone = "America/New_York",
            CreatedAt = DateTime.UtcNow
        };

        context.Restaurants.Add(restaurant);
        context.RestaurantSettings.Add(settings);
        context.SaveChanges();
    }
}
