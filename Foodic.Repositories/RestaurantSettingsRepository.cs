using Foodic.Domain.Entities;
using Foodic.Repositories.Data;
using Foodic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Foodic.Repositories;

public class RestaurantSettingsRepository : IRestaurantSettingsRepository
{
    private readonly FoodicDbContext _context;

    public RestaurantSettingsRepository(FoodicDbContext context)
    {
        _context = context;
    }

    public async Task<RestaurantSettings?> GetByRestaurantIdAsync(Guid restaurantId)
    {
        return await _context.RestaurantSettings
            .FirstOrDefaultAsync(s => s.RestaurantId == restaurantId);
    }

    public async Task<RestaurantSettings> UpdateAsync(RestaurantSettings settings)
    {
        settings.UpdatedAt = DateTime.UtcNow;
        _context.RestaurantSettings.Update(settings);
        await _context.SaveChangesAsync();
        return settings;
    }
}
