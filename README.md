# Foodic Restaurant API

A .NET 10 REST API for restaurant management using Clean Architecture principles.

## Architecture

The solution follows Clean Architecture with the following layers:

- **Foodic.Api**: HTTP endpoints, middleware, DTOs
- **Foodic.Domain**: Business entities and enums
- **Foodic.Services**: Business logic and orchestration
- **Foodic.Repositories**: Data access and EF Core DbContext
- **Foodic.Shared**: Cross-cutting utilities

## Technology Stack

- **.NET 10**
- **ASP.NET Core**
- **Entity Framework Core 10**
- **PostgreSQL** (Npgsql)
- **JWT Authentication**
- **Swashbuckle** (Swagger/OpenAPI documentation)

## Restaurant API Endpoints

### Self-service management (JWT auto-scoped)

All endpoints require JWT authentication with `RestaurantId` claim.

#### GET /api/restaurants/me
Get current restaurant details including settings.

**Authorization**: Bearer token with `RestaurantId` claim

**Response**:
```json
{
  "id": "guid",
  "name": "string",
  "email": "string",
  "phone": "string",
  "address": "string",
  "city": "string",
  "country": "string",
  "postalCode": "string",
  "logo": "string",
  "description": "string",
  "cuisineType": "string",
  "status": "Active|Pending|Suspended|Closed",
  "createdAt": "datetime",
  "updatedAt": "datetime",
  "settings": {
    "id": "guid",
    "restaurantId": "guid",
    "orderAcceptanceEnabled": true,
    "deliveryRadius": 5.5,
    "minimumOrderAmount": 20.0,
    "taxRate": 0.15,
    "serviceCharge": 0.10,
    "openingHours": "09:00",
    "closingHours": "23:00",
    "emailNotificationsEnabled": true,
    "smsNotificationsEnabled": false,
    "autoAcceptOrders": false,
    "prepTime": 30,
    "currency": "USD",
    "timezone": "UTC",
    "createdAt": "datetime",
    "updatedAt": "datetime"
  }
}
```

#### PUT /api/restaurants/me
Update current restaurant information.

**Authorization**: Bearer token with `RestaurantId` claim

**Request Body**:
```json
{
  "name": "string",
  "email": "string",
  "phone": "string",
  "address": "string",
  "city": "string",
  "country": "string",
  "postalCode": "string",
  "logo": "string",
  "description": "string",
  "cuisineType": "string",
  "status": "Active|Pending|Suspended|Closed"
}
```

#### PUT /api/restaurants/me/settings
Configure current restaurant preferences.

**Authorization**: Bearer token with `RestaurantId` claim

**Request Body**:
```json
{
  "orderAcceptanceEnabled": true,
  "deliveryRadius": 5.5,
  "minimumOrderAmount": 20.0,
  "taxRate": 0.15,
  "serviceCharge": 0.10,
  "openingHours": "09:00",
  "closingHours": "23:00",
  "emailNotificationsEnabled": true,
  "smsNotificationsEnabled": false,
  "autoAcceptOrders": false,
  "prepTime": 30,
  "currency": "USD",
  "timezone": "UTC"
}
```

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=foodic_db;Username=postgres;Password=your_password"
  },
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32Characters",
    "Issuer": "FoodicApi",
    "Audience": "FoodicClients",
    "ExpirationInMinutes": 60
  }
}
```

### JWT Token Claims

The API expects JWT tokens with the following claims:

- `RestaurantId` (Guid): Identifies the restaurant (required for auto-scoping)
- `UserId` (optional): User identifier
- `Role` (optional): User role (e.g., "RestaurantStaff", "Manager", "Admin")

## Getting Started

### Prerequisites

- .NET 10 SDK
- PostgreSQL

### Setup Database

1. Update the connection string in `appsettings.json`
2. Run Entity Framework migrations:

```bash
cd Foodic.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Run the API

```bash
cd Foodic.Api
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## Project Structure

```
tsk-tapio/
├── Foodic.sln
├── Foodic.Api/
│   ├── Controllers/
│   │   └── RestaurantController.cs
│   ├── DTOs/
│   │   ├── RestaurantDto.cs
│   │   ├── UpdateRestaurantDto.cs
│   │   ├── RestaurantSettingsDto.cs
│   │   └── UpdateRestaurantSettingsDto.cs
│   ├── Extensions/
│   │   └── ServiceCollectionExtensions.cs
│   └── Program.cs
├── Foodic.Domain/
│   ├── Common/
│   │   └── BaseEntity.cs
│   ├── Entities/
│   │   ├── Restaurant.cs
│   │   └── RestaurantSettings.cs
│   └── Enums/
│       └── RestaurantStatus.cs
├── Foodic.Services/
│   ├── Interfaces/
│   │   └── IRestaurantService.cs
│   └── RestaurantService.cs
├── Foodic.Repositories/
│   ├── Data/
│   │   └── FoodicDbContext.cs
│   ├── Interfaces/
│   │   ├── IRestaurantRepository.cs
│   │   └── IRestaurantSettingsRepository.cs
│   ├── RestaurantRepository.cs
│   └── RestaurantSettingsRepository.cs
└── Foodic.Shared/
```

## Health Checks

The API includes a health check endpoint:

- **GET /health**: Returns the health status of the API

## Authentication

All restaurant endpoints require JWT Bearer authentication. Include the JWT token in the Authorization header:

```
Authorization: Bearer your_jwt_token_here
```

## Error Responses

The API uses standard HTTP status codes:

- **200 OK**: Successful request
- **401 Unauthorized**: Missing or invalid JWT token
- **404 Not Found**: Restaurant or settings not found
- **500 Internal Server Error**: Server error

Error responses include a message:

```json
{
  "message": "Error description"
}
```

## Future Enhancements

- **Temporal**: Workflow orchestration for payment reliability
- **Wolverine**: Event-driven architecture with NATS
- **Redis**: Caching layer
- **SignalR**: Real-time updates

## License

All rights reserved.
