using Foodic.Domain.Entities;
using Foodic.Repositories.Data;
using Foodic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Foodic.Repositories;

public class RestaurantRepository : IRestaurantRepository
{
    private readonly FoodicDbContext _context;

    public RestaurantRepository(FoodicDbContext context)
    {
        _context = context;
    }

    public async Task<Restaurant?> GetByIdAsync(Guid id)
    {
        return await _context.Restaurants.FindAsync(id);
    }

    public async Task<Restaurant?> GetByIdWithSettingsAsync(Guid id)
    {
        return await _context.Restaurants
            .Include(r => r.Settings)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Restaurant> UpdateAsync(Restaurant restaurant)
    {
        restaurant.UpdatedAt = DateTime.UtcNow;
        _context.Restaurants.Update(restaurant);
        await _context.SaveChangesAsync();
        return restaurant;
    }
}
