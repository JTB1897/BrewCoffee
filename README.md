# Brew Coffee - HTTP API for IoT Coffee Machine

## Requirements Implemented

### Functional Requirements ✅
- **Endpoint**: `GET /api/coffee/brew-coffee`
  - Returns `200 OK` with a JSON response containing a message and ISO-8601 formatted timestamp
  - On every 5th call: Returns `503 Service Unavailable` with empty body
  - On April 1st: Returns `418 I'm a teapot` with empty body  
  - When temperature > 30°C: Suggests iced coffee instead of hot coffee

### Non-Functional Requirements ✅
- Built with **.NET Core 8**
- Includes **comprehensive unit tests** (18 test cases)
- Uses dependency injection and Moq for mockable services
- Proper logging and error handling
- Configuration management via appsettings.json

### Extra Credit ✅
- Integrates with **OpenWeatherMap API**
- Fetches real-time temperature data
- Dynamically adjusts coffee recommendation based on weather

## Project Structure

```
Brew-Coffee/
├── BrewCoffee/                  # Main API project
│   ├── Controllers/
│   │   └── CoffeeController.cs    # HTTP endpoint handlers
│   ├── Services/
│   │   ├── ICoffeeMachineService.cs     # Business logic interface
│   │   ├── CoffeeMachineService.cs      # Core service implementation
│   │   ├── IWeatherService.cs           # Weather API interface
│   │   └── OpenWeatherMapService.cs     # Weather integration
│   ├── Models/
│   │   └── CoffeeResponse.cs      # Response DTO
│   ├── Program.cs                # DI configuration
│   ├── appsettings.json          # Configuration
│   └── BrewCoffee.csproj         # Project file
├── BrewCoffee.Tests/             # Test project
│   ├── CoffeeMachineServiceTests.cs     # Service unit tests (10 tests)
│   ├── CoffeeControllerTests.cs         # Controller unit tests (6 tests)
│   ├── OpenWeatherMapServiceTests.cs    # Weather service tests (2 tests)
│   └── BrewCoffee.Tests.csproj
└── README.md
```

## Architecture

### Design Patterns Used

1. **Dependency Injection**: Services injected via ASP.NET Core's built-in DI container
2. **Repository/Service Pattern**: Business logic separated into dedicated services
3. **Interface-Based Design**: All services depend on interfaces for testability
4. **Singleton Pattern**: Coffee machine service is singleton to maintain call count across requests

### Key Classes

#### CoffeeMachineService
- Tracks API call count for the 5-call rule
- Checks for April 1st (418 response)
- Calls weather service for temperature-based recommendations
- Returns appropriate status codes and messages

#### OpenWeatherMapService
- Fetches current temperature from OpenWeatherMap API
- Handles API failures gracefully
- Requires API key configuration

#### CoffeeController
- Exposes `GET /api/coffee/brew-coffee` endpoint
- Provides `POST /api/coffee/reset` for testing (resets call counter)
- Handles error cases and returns appropriate HTTP status codes

## How to Run

### Prerequisites
- .NET SDK 8.0+
- OpenWeatherMap API key (optional, for weather feature)

### Build
```powershell
cd BrewCoffee
dotnet build
```

### Run
```powershell
dotnet run
```

The API will be available at `https://localhost:5001`

### Run Tests
```powershell
cd BrewCoffee.Tests
dotnet test
```

## API Endpoints

### Brew Coffee
```
GET /api/coffee/brew-coffee
```

**Success Response (Normal)**:
```json
{
  "message": "Your piping hot coffee is ready",
  "prepared": "2024-03-28T15:30:45.1234567+09:00"
}
```
Status: `200 OK`

**Hot Day Response (Temperature > 30°C)**:
```json
{
  "message": "Your refreshing iced coffee is ready",
  "prepared": "2024-06-15T14:30:00.1234567+09:00"
}
```
Status: `200 OK`

**Out of Coffee Response (Every 5th call)**:
Status: `503 Service Unavailable`
Body: Empty

**April Fools Response (April 1st)**:
Status: `418 I'm a teapot`
Body: Empty

### Reset Counter (Testing Only)
```
POST /api/coffee/reset
```

Response: `204 No Content`

## Configuration

Edit `appsettings.json` to configure the weather service:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "OpenWeatherMap": {
    "ApiKey": "YOUR_API_KEY_HERE"
  }
}
```

To get an OpenWeatherMap API key:
1. Visit https://openweathermap.org/api
2. Sign up for a free account
3. Generate an API key
4. Add it to appsettings.json

## Testing

### Test Coverage

**Unit Tests** (18 total):
- **CoffeeMachineService** (10 tests)
  - First call returns 200 with correct format
  - Timestamp is ISO-8601 formatted
  - Every 5th call returns 503
  - Call 10 also returns 503
  - Non-5th-multiple calls return 200
  - Reset functionality
  - Temperature > 30°C suggests iced coffee
  - Temperature ≤ 30°C suggests hot coffee
  - Temperature = 30°C (edge case)
  - Weather service failure defaults to hot coffee

- **CoffeeController** (6 tests)
  - 200 OK response handling
  - 503 Service Unavailable handling
  - 418 I'm a teapot handling
  - Reset endpoint returns 204
  - Exception handling returns 500
  - Iced coffee message response

- **OpenWeatherMapService** (2 tests)
  - Returns null when API key missing
  - City parameter usage

### Running Specific Tests
```powershell
dotnet test --filter "ClassName=CoffeeMachineServiceTests"
dotnet test --filter "DisplayName~temperature"
```

## Development Considerations

### Pros of Current Implementation
✅ Clean separation of concerns  
✅ Highly testable with dependency injection  
✅ Stateless controller design  
✅ Easy to extend with new weather providers  
✅ Configuration-driven API key management  
✅ Comprehensive logging  

### Cons/Limitations
⚠️ Call count state is in-memory (lost on restart)  
⚠️ No database persistence  
⚠️ Single weather service provider  
⚠️ No caching of weather data (API call per request)  

### Potential Improvements (Mid → Senior Level)
- Implement distributed state with Redis for production multi-instance deployments
- Add caching layer for weather API responses
- Implement rate limiting and circuit breaker patterns
- Add health check endpoints
- Implement automated deployments with CI/CD
- Add API versioning
- Implement Swagger/OpenAPI documentation
- Add authentication/authorization
- Implement metrics and monitoring
- Database integration for persistent call history

## Technologies Used

- **Framework**: ASP.NET Core 8
- **Testing**: xUnit, Moq
- **Configuration**: Microsoft.Extensions.Configuration
- **Logging**: Microsoft.Extensions.Logging
- **HTTP**: HttpClient with async/await
- **JSON**: System.Text.Json
