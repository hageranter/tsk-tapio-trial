namespace Foodic.Api.DTOs;

public class UpdateRestaurantSettingsDto
{
    public bool OrderAcceptanceEnabled { get; set; }
    public decimal? DeliveryRadius { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public decimal TaxRate { get; set; }
    public decimal ServiceCharge { get; set; }
    public string? OpeningHours { get; set; }
    public string? ClosingHours { get; set; }
    public bool EmailNotificationsEnabled { get; set; }
    public bool SmsNotificationsEnabled { get; set; }
    public bool AutoAcceptOrders { get; set; }
    public int? PrepTime { get; set; }
    public string? Currency { get; set; }
    public string? Timezone { get; set; }
}
