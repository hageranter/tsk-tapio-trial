using Foodic.Api.DTOs;
using Foodic.Domain.Entities;
using Foodic.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Foodic.Api.Controllers;

[ApiController]
[Route("api/restaurants")]
[Authorize]
public class RestaurantController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;
    private readonly ILogger<RestaurantController> _logger;

    public RestaurantController(
        IRestaurantService restaurantService,
        ILogger<RestaurantController> logger)
    {
        _restaurantService = restaurantService;
        _logger = logger;
    }

    private Guid GetRestaurantIdFromToken()
    {
        var restaurantIdClaim = User.FindFirst("RestaurantId")?.Value;
        if (string.IsNullOrEmpty(restaurantIdClaim) || !Guid.TryParse(restaurantIdClaim, out var restaurantId))
        {
            throw new UnauthorizedAccessException("RestaurantId not found in token");
        }
        return restaurantId;
    }

    /// <summary>
    /// Get my restaurant details (JWT auto-scoped)
    /// </summary>
    [HttpGet("me")]
    public async Task<ActionResult<RestaurantDto>> GetMyRestaurant()
    {
        try
        {
            var restaurantId = GetRestaurantIdFromToken();
            var restaurant = await _restaurantService.GetMyRestaurantAsync(restaurantId);

            if (restaurant == null)
            {
                return NotFound(new { message = "Restaurant not found" });
            }

            var dto = new RestaurantDto
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Email = restaurant.Email,
                Phone = restaurant.Phone,
                Address = restaurant.Address,
                City = restaurant.City,
                Country = restaurant.Country,
                PostalCode = restaurant.PostalCode,
                Logo = restaurant.Logo,
                Description = restaurant.Description,
                CuisineType = restaurant.CuisineType,
                Status = restaurant.Status,
                CreatedAt = restaurant.CreatedAt,
                UpdatedAt = restaurant.UpdatedAt,
                Settings = restaurant.Settings != null ? new RestaurantSettingsDto
                {
                    Id = restaurant.Settings.Id,
                    RestaurantId = restaurant.Settings.RestaurantId,
                    OrderAcceptanceEnabled = restaurant.Settings.OrderAcceptanceEnabled,
                    DeliveryRadius = restaurant.Settings.DeliveryRadius,
                    MinimumOrderAmount = restaurant.Settings.MinimumOrderAmount,
                    TaxRate = restaurant.Settings.TaxRate,
                    ServiceCharge = restaurant.Settings.ServiceCharge,
                    OpeningHours = restaurant.Settings.OpeningHours,
                    ClosingHours = restaurant.Settings.ClosingHours,
                    EmailNotificationsEnabled = restaurant.Settings.EmailNotificationsEnabled,
                    SmsNotificationsEnabled = restaurant.Settings.SmsNotificationsEnabled,
                    AutoAcceptOrders = restaurant.Settings.AutoAcceptOrders,
                    PrepTime = restaurant.Settings.PrepTime,
                    Currency = restaurant.Settings.Currency,
                    Timezone = restaurant.Settings.Timezone,
                    CreatedAt = restaurant.Settings.CreatedAt,
                    UpdatedAt = restaurant.Settings.UpdatedAt
                } : null
            };

            return Ok(dto);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting restaurant details");
            return StatusCode(500, new { message = "An error occurred while processing your request" });
        }
    }

    /// <summary>
    /// Update my restaurant settings (JWT auto-scoped)
    /// </summary>
    [HttpPut("me")]
    public async Task<ActionResult<RestaurantDto>> UpdateMyRestaurant([FromBody] UpdateRestaurantDto updateDto)
    {
        try
        {
            var restaurantId = GetRestaurantIdFromToken();

            var restaurant = new Restaurant
            {
                Name = updateDto.Name,
                Email = updateDto.Email,
                Phone = updateDto.Phone,
                Address = updateDto.Address,
                City = updateDto.City,
                Country = updateDto.Country,
                PostalCode = updateDto.PostalCode,
                Logo = updateDto.Logo,
                Description = updateDto.Description,
                CuisineType = updateDto.CuisineType,
                Status = updateDto.Status
            };

            var updated = await _restaurantService.UpdateMyRestaurantAsync(restaurantId, restaurant);

            var dto = new RestaurantDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Email = updated.Email,
                Phone = updated.Phone,
                Address = updated.Address,
                City = updated.City,
                Country = updated.Country,
                PostalCode = updated.PostalCode,
                Logo = updated.Logo,
                Description = updated.Description,
                CuisineType = updated.CuisineType,
                Status = updated.Status,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt
            };

            return Ok(dto);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating restaurant");
            return StatusCode(500, new { message = "An error occurred while processing your request" });
        }
    }

    /// <summary>
    /// Configure my restaurant preferences (JWT auto-scoped)
    /// </summary>
    [HttpPut("me/settings")]
    public async Task<ActionResult<RestaurantSettingsDto>> UpdateMyRestaurantSettings([FromBody] UpdateRestaurantSettingsDto updateDto)
    {
        try
        {
            var restaurantId = GetRestaurantIdFromToken();

            var settings = new RestaurantSettings
            {
                RestaurantId = restaurantId,
                OrderAcceptanceEnabled = updateDto.OrderAcceptanceEnabled,
                DeliveryRadius = updateDto.DeliveryRadius,
                MinimumOrderAmount = updateDto.MinimumOrderAmount,
                TaxRate = updateDto.TaxRate,
                ServiceCharge = updateDto.ServiceCharge,
                OpeningHours = updateDto.OpeningHours,
                ClosingHours = updateDto.ClosingHours,
                EmailNotificationsEnabled = updateDto.EmailNotificationsEnabled,
                SmsNotificationsEnabled = updateDto.SmsNotificationsEnabled,
                AutoAcceptOrders = updateDto.AutoAcceptOrders,
                PrepTime = updateDto.PrepTime,
                Currency = updateDto.Currency,
                Timezone = updateDto.Timezone
            };

            var updated = await _restaurantService.UpdateMyRestaurantSettingsAsync(restaurantId, settings);

            var dto = new RestaurantSettingsDto
            {
                Id = updated.Id,
                RestaurantId = updated.RestaurantId,
                OrderAcceptanceEnabled = updated.OrderAcceptanceEnabled,
                DeliveryRadius = updated.DeliveryRadius,
                MinimumOrderAmount = updated.MinimumOrderAmount,
                TaxRate = updated.TaxRate,
                ServiceCharge = updated.ServiceCharge,
                OpeningHours = updated.OpeningHours,
                ClosingHours = updated.ClosingHours,
                EmailNotificationsEnabled = updated.EmailNotificationsEnabled,
                SmsNotificationsEnabled = updated.SmsNotificationsEnabled,
                AutoAcceptOrders = updated.AutoAcceptOrders,
                PrepTime = updated.PrepTime,
                Currency = updated.Currency,
                Timezone = updated.Timezone,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt
            };

            return Ok(dto);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating restaurant settings");
            return StatusCode(500, new { message = "An error occurred while processing your request" });
        }
    }
}
