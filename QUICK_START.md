# Quick Start Guide - Foodic Restaurant API

## Prerequisites
- .NET 10 SDK installed
- PostgreSQL installed and running
- Your favorite API client (Postman, Insomnia) or use Swagger UI

## Step 1: Configure Database
Edit `Foodic.Api/appsettings.json` and update the PostgreSQL connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=foodic_db;Username=postgres;Password=YOUR_PASSWORD_HERE"
}
```

## Step 2: Create Database
```bash
cd Foodic.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Step 3: Run the API
```bash
dotnet run
```

The API will start at:
- HTTPS: https://localhost:5001
- HTTP: http://localhost:5000
- Swagger: https://localhost:5001/swagger

## Step 4: Test with Swagger
1. Open https://localhost:5001/swagger in your browser
2. You'll see 3 endpoints:
   - GET /api/restaurants/me
   - PUT /api/restaurants/me
   - PUT /api/restaurants/me/settings

## Step 5: Generate JWT Token (External)
Since JWT generation is not part of this API, you'll need to create a token externally.

### JWT Token Requirements
Your token must include these claims:
```json
{
  "RestaurantId": "your-restaurant-guid-here",
  "UserId": "optional-user-id",
  "Role": "RestaurantStaff",
  "iss": "FoodicApi",
  "aud": "FoodicClients",
  "exp": 1234567890
}
```

### Quick JWT Token Generator (Using jwt.io)
1. Go to https://jwt.io
2. Use the following payload:
```json
{
  "RestaurantId": "11111111-1111-1111-1111-111111111111",
  "UserId": "user-123",
  "Role": "RestaurantStaff",
  "iss": "FoodicApi",
  "aud": "FoodicClients",
  "exp": 1893456000
}
```
3. Use this secret key (from appsettings.json):
```
YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32Characters
```

## Step 6: Seed Database (Manual)
Before testing, insert a restaurant record manually:

```sql
INSERT INTO "Restaurants" ("Id", "Name", "Email", "Phone", "Address", "City", "Country", "Status", "CreatedAt")
VALUES ('11111111-1111-1111-1111-111111111111', 'Test Restaurant', 'test@restaurant.com', '+1234567890', '123 Main St', 'New York', 'USA', 1, NOW());

INSERT INTO "RestaurantSettings" ("Id", "RestaurantId", "OrderAcceptanceEnabled", "TaxRate", "ServiceCharge", "Currency", "CreatedAt")
VALUES (gen_random_uuid(), '11111111-1111-1111-1111-111111111111', true, 0.10, 0.05, 'USD', NOW());
```

## Step 7: Test the Endpoints

### Using Swagger UI
1. Click the "Authorize" button (top right)
2. Enter: `Bearer your_generated_jwt_token`
3. Click "Authorize"
4. Now you can test all endpoints!

### Using curl

#### Get Restaurant
```bash
curl -X GET "https://localhost:5001/api/restaurants/me" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -k
```

#### Update Restaurant
```bash
curl -X PUT "https://localhost:5001/api/restaurants/me" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Updated Restaurant Name",
    "email": "updated@restaurant.com",
    "phone": "+1234567890",
    "address": "456 New Address",
    "city": "Los Angeles",
    "country": "USA",
    "status": 1
  }' \
  -k
```

#### Update Settings
```bash
curl -X PUT "https://localhost:5001/api/restaurants/me/settings" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "orderAcceptanceEnabled": true,
    "deliveryRadius": 10.5,
    "minimumOrderAmount": 25.0,
    "taxRate": 0.15,
    "serviceCharge": 0.10,
    "openingHours": "09:00",
    "closingHours": "23:00",
    "emailNotificationsEnabled": true,
    "smsNotificationsEnabled": false,
    "autoAcceptOrders": false,
    "prepTime": 30,
    "currency": "USD",
    "timezone": "America/New_York"
  }' \
  -k
```

## Troubleshooting

### Issue: "401 Unauthorized"
- Check that your JWT token is valid
- Verify the token contains the `RestaurantId` claim
- Ensure the token hasn't expired
- Verify the secret key matches between token generation and appsettings.json

### Issue: "404 Not Found"
- Make sure you've seeded the database with a restaurant record
- Verify the RestaurantId in your JWT matches the restaurant in the database

### Issue: "Cannot connect to database"
- Check PostgreSQL is running
- Verify connection string is correct
- Ensure database exists (`dotnet ef database update`)

### Issue: "SSL/TLS Certificate Error"
- Use the `-k` flag in curl to skip certificate validation (development only)
- OR install the ASP.NET Core development certificate: `dotnet dev-certs https --trust`

## Health Check
Test if the API is running:
```bash
curl -X GET "https://localhost:5001/health" -k
```

Expected response: `Healthy`

## Next Steps
- Add more restaurants
- Implement menu management
- Add order processing
- Integrate with frontend
- Set up continuous integration
- Deploy to production

## Development Tips
- Use `dotnet watch run` for automatic restarts on code changes
- Check logs in the console for errors
- Use Swagger UI for quick testing
- Keep the secret key secure in production (use environment variables or Azure Key Vault)

## Support
For issues, check:
1. Console output for error messages
2. Database connection
3. JWT token validity
4. PostgreSQL logs

---
Happy coding! 🚀
