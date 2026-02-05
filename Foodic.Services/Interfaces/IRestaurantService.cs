using Foodic.Domain.Entities;

namespace Foodic.Services.Interfaces;

public interface IRestaurantService
{
    Task<Restaurant?> GetMyRestaurantAsync(Guid restaurantId);
    Task<Restaurant> UpdateMyRestaurantAsync(Guid restaurantId, Restaurant restaurant);
    Task<RestaurantSettings> UpdateMyRestaurantSettingsAsync(Guid restaurantId, RestaurantSettings settings);
}
