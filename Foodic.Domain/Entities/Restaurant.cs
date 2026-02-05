using Foodic.Domain.Common;
using Foodic.Domain.Enums;

namespace Foodic.Domain.Entities;

public class Restaurant : BaseEntity
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? Logo { get; set; }
    public string? Description { get; set; }
    public string? CuisineType { get; set; }
    public RestaurantStatus Status { get; set; } = RestaurantStatus.Active;
    
    public virtual RestaurantSettings? Settings { get; set; }
}
