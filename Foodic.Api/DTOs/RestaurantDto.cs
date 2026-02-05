using Foodic.Domain.Enums;

namespace Foodic.Api.DTOs;

public class RestaurantDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? Logo { get; set; }
    public string? Description { get; set; }
    public string? CuisineType { get; set; }
    public RestaurantStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public RestaurantSettingsDto? Settings { get; set; }
}
