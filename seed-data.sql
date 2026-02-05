-- Seed data for testing
INSERT INTO Restaurants (Id, Name, Email, Phone, Address, City, Country, Status, CreatedAt)
VALUES ('11111111-1111-1111-1111-111111111111', 'Test Restaurant', 'test@restaurant.com', '+1234567890', '123 Main St', 'New York', 'USA', 1, datetime('now'));

INSERT INTO RestaurantSettings (Id, RestaurantId, OrderAcceptanceEnabled, TaxRate, ServiceCharge, Currency, CreatedAt, DeliveryRadius, MinimumOrderAmount, OpeningHours, ClosingHours, EmailNotificationsEnabled, SmsNotificationsEnabled, AutoAcceptOrders, PrepTime, Timezone)
VALUES ('22222222-2222-2222-2222-222222222222', '11111111-1111-1111-1111-111111111111', 1, '0.10', '0.05', 'USD', datetime('now'), '10.5', '25.0', '09:00', '23:00', 1, 0, 0, 30, 'America/New_York');
