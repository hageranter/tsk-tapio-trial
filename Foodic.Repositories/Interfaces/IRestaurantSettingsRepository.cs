using Foodic.Domain.Entities;

namespace Foodic.Repositories.Interfaces;

public interface IRestaurantSettingsRepository
{
    Task<RestaurantSettings?> GetByRestaurantIdAsync(Guid restaurantId);
    Task<RestaurantSettings> UpdateAsync(RestaurantSettings settings);
}
