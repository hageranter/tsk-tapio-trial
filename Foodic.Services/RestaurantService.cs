using Foodic.Domain.Entities;
using Foodic.Repositories.Interfaces;
using Foodic.Services.Interfaces;

namespace Foodic.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IRestaurantSettingsRepository _settingsRepository;

    public RestaurantService(
        IRestaurantRepository restaurantRepository,
        IRestaurantSettingsRepository settingsRepository)
    {
        _restaurantRepository = restaurantRepository;
        _settingsRepository = settingsRepository;
    }

    public async Task<Restaurant?> GetMyRestaurantAsync(Guid restaurantId)
    {
        return await _restaurantRepository.GetByIdWithSettingsAsync(restaurantId);
    }

    public async Task<Restaurant> UpdateMyRestaurantAsync(Guid restaurantId, Restaurant restaurant)
    {
        var existing = await _restaurantRepository.GetByIdAsync(restaurantId);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Restaurant with ID {restaurantId} not found");
        }

        existing.Name = restaurant.Name;
        existing.Email = restaurant.Email;
        existing.Phone = restaurant.Phone;
        existing.Address = restaurant.Address;
        existing.City = restaurant.City;
        existing.Country = restaurant.Country;
        existing.PostalCode = restaurant.PostalCode;
        existing.Logo = restaurant.Logo;
        existing.Description = restaurant.Description;
        existing.CuisineType = restaurant.CuisineType;
        existing.Status = restaurant.Status;

        return await _restaurantRepository.UpdateAsync(existing);
    }

    public async Task<RestaurantSettings> UpdateMyRestaurantSettingsAsync(Guid restaurantId, RestaurantSettings settings)
    {
        var existing = await _settingsRepository.GetByRestaurantIdAsync(restaurantId);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Settings for restaurant ID {restaurantId} not found");
        }

        existing.OrderAcceptanceEnabled = settings.OrderAcceptanceEnabled;
        existing.DeliveryRadius = settings.DeliveryRadius;
        existing.MinimumOrderAmount = settings.MinimumOrderAmount;
        existing.TaxRate = settings.TaxRate;
        existing.ServiceCharge = settings.ServiceCharge;
        existing.OpeningHours = settings.OpeningHours;
        existing.ClosingHours = settings.ClosingHours;
        existing.EmailNotificationsEnabled = settings.EmailNotificationsEnabled;
        existing.SmsNotificationsEnabled = settings.SmsNotificationsEnabled;
        existing.AutoAcceptOrders = settings.AutoAcceptOrders;
        existing.PrepTime = settings.PrepTime;
        existing.Currency = settings.Currency;
        existing.Timezone = settings.Timezone;

        return await _settingsRepository.UpdateAsync(existing);
    }
}
