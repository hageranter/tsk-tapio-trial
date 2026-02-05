using Foodic.Domain.Entities;

namespace Foodic.Repositories.Interfaces;

public interface IRestaurantRepository
{
    Task<Restaurant?> GetByIdAsync(Guid id);
    Task<Restaurant?> GetByIdWithSettingsAsync(Guid id);
    Task<Restaurant> UpdateAsync(Restaurant restaurant);
}
