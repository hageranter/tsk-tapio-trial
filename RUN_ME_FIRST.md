# ✅ READY TO RUN!

## Database: SQLite (No external services needed!)

The API now uses **SQLite** - a file-based database that requires no installation or setup.

### Database file location:
`Foodic.Api/foodic.db`

### Already configured:
- ✅ Database created
- ✅ Migrations applied
- ✅ Test data seeded automatically on first run

## Test Restaurant Data
- **Restaurant ID**: `11111111-1111-1111-1111-111111111111`
- **Name**: Test Restaurant
- **Email**: test@restaurant.com
- **Phone**: +1234567890
- **Address**: 123 Main St, New York, USA

## Run the API

```powershell
cd Foodic.Api
dotnet run
```

The API will start at: **http://localhost:5294**

## Access Swagger UI
Open in browser: **http://localhost:5294/swagger**

## Generate JWT Token

### Option 1: Use jwt.io
1. Go to https://jwt.io
2. Paste this payload:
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
3. Use this secret (HMAC SHA256):
```
YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32Characters
```
4. Copy the generated token

### Option 2: PowerShell Script
```powershell
# Install JWT module (run once)
Install-Module -Name PSJwt -Force

# Generate token
$secret = "YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32Characters"
$payload = @{
    RestaurantId = "11111111-1111-1111-1111-111111111111"
    UserId = "user-123"
    Role = "RestaurantStaff"
    iss = "FoodicApi"
    aud = "FoodicClients"
    exp = 1893456000
}
New-Jwt -Claims $payload -Secret $secret -Algorithm HS256
```

## Test the API

### 1. In Swagger UI:
1. Click "Authorize" button (top right)
2. Enter: `Bearer YOUR_TOKEN_HERE`
3. Click "Authorize"
4. Test the 3 endpoints!

### 2. Using curl:
```powershell
# Get restaurant
$token = "YOUR_JWT_TOKEN_HERE"
curl http://localhost:5294/api/restaurants/me -H "Authorization: Bearer $token"

# Update restaurant
curl -X PUT http://localhost:5294/api/restaurants/me `
  -H "Authorization: Bearer $token" `
  -H "Content-Type: application/json" `
  -d '{
    "name": "Updated Restaurant",
    "email": "updated@restaurant.com",
    "phone": "+1234567890",
    "address": "456 New Address",
    "city": "Los Angeles",
    "country": "USA",
    "status": 1
  }'

# Update settings
curl -X PUT http://localhost:5294/api/restaurants/me/settings `
  -H "Authorization: Bearer $token" `
  -H "Content-Type: application/json" `
  -d '{
    "orderAcceptanceEnabled": true,
    "deliveryRadius": 15.0,
    "minimumOrderAmount": 30.0,
    "taxRate": 0.15,
    "serviceCharge": 0.10,
    "openingHours": "08:00",
    "closingHours": "22:00",
    "emailNotificationsEnabled": true,
    "smsNotificationsEnabled": true,
    "autoAcceptOrders": true,
    "prepTime": 45,
    "currency": "USD",
    "timezone": "America/New_York"
  }'
```

## Health Check
```powershell
curl http://localhost:5294/health
```

## Troubleshooting

### Port already in use?
Edit `Foodic.Api/Properties/launchSettings.json` and change the port number.

### Database issues?
Delete `Foodic.Api/foodic.db` and run again - it will recreate automatically!

### Can't generate JWT?
Use jwt.io - it's the simplest way!

## What Changed from Original Plan?
- ✅ **PostgreSQL → SQLite**: Simpler for development, no external services
- ✅ **Auto-seeding**: Test data added automatically on first run
- ✅ Everything else is the same!

## Ready for Production?
To switch back to PostgreSQL for production:
1. Install PostgreSQL
2. Update connection string in `appsettings.json`
3. Change `UseSqlite` to `UseNpgsql` in `ServiceCollectionExtensions.cs`
4. Add back the Npgsql package
5. Run migrations again

---

**🎉 Everything is ready! Just run `dotnet run` and test!**
