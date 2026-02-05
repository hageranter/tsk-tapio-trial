using Foodic.Domain.Common;

namespace Foodic.Domain.Entities;

public class RestaurantSettings : BaseEntity
{
    public Guid RestaurantId { get; set; }
    public bool OrderAcceptanceEnabled { get; set; } = true;
    public decimal? DeliveryRadius { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public decimal TaxRate { get; set; } = 0;
    public decimal ServiceCharge { get; set; } = 0;
    public string? OpeningHours { get; set; }
    public string? ClosingHours { get; set; }
    public bool EmailNotificationsEnabled { get; set; } = true;
    public bool SmsNotificationsEnabled { get; set; } = false;
    public bool AutoAcceptOrders { get; set; } = false;
    public int? PrepTime { get; set; }
    public string? Currency { get; set; } = "USD";
    public string? Timezone { get; set; }
    
    public virtual Restaurant? Restaurant { get; set; }
}
