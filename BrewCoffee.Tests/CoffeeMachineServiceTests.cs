using BrewCoffee.Services;
using Moq;
using Xunit;

namespace BrewCoffee.Tests;

public class CoffeeMachineServiceTests
{
    private ICoffeeMachineService CreateService(Mock<IWeatherService>? mockWeatherService = null)
    {
        mockWeatherService ??= new Mock<IWeatherService>();
        var mockLogger = new Mock<ILogger<CoffeeMachineService>>();
        return new CoffeeMachineService(mockWeatherService.Object, mockLogger.Object);
    }

    [Fact(DisplayName = "First call should return 200 OK with coffee response")]
    public async Task FirstCall_ShouldReturn200OkWithCoffeeResponse()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync((double?)25);
        var service = CreateService(mockWeatherService);

        // Act
        var (response, statusCode) = await service.BrewCoffeeAsync();

        // Assert
        Assert.Equal(200, statusCode);
        Assert.NotNull(response);
        Assert.Equal("Your piping hot coffee is ready", response.Message);
        Assert.NotEmpty(response.Prepared);
    }

    [Fact(DisplayName = "Response should contain ISO-8601 formatted timestamp")]
    public async Task FirstCall_ShouldReturnIso8601Timestamp()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync((double?)25);
        var service = CreateService(mockWeatherService);

        // Act
        var (response, _) = await service.BrewCoffeeAsync();

        // Assert
        Assert.NotNull(response);
        Assert.True(DateTime.TryParse(response.Prepared, out _), "Prepared timestamp should be valid ISO-8601");
    }

    [Fact(DisplayName = "Every 5th call should return 503 Service Unavailable")]
    public async Task FifthCall_ShouldReturn503ServiceUnavailable()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync((double?)25);
        var service = CreateService(mockWeatherService);

        // Act - Make 5 calls
        for (int i = 1; i < 5; i++)
        {
            await service.BrewCoffeeAsync();
        }

        // Fifth call
        var (response, statusCode) = await service.BrewCoffeeAsync();

        // Assert
        Assert.Equal(503, statusCode);
        Assert.Null(response);
    }

    [Fact(DisplayName = "Call 10 should also return 503 Service Unavailable")]
    public async Task TenthCall_ShouldReturn503ServiceUnavailable()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync((double?)25);
        var service = CreateService(mockWeatherService);

        // Act - Make 10 calls
        for (int i = 1; i < 10; i++)
        {
            await service.BrewCoffeeAsync();
        }

        var (response, statusCode) = await service.BrewCoffeeAsync();

        // Assert
        Assert.Equal(503, statusCode);
        Assert.Null(response);
    }

    [Fact(DisplayName = "Call 1, 2, 3, 4, 6 should return 200 OK (excluding multiples of 5)")]
    public async Task NonFifthCalls_ShouldReturn200Ok()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync((double?)25);
        var service = CreateService(mockWeatherService);

        var expectedStatuses = new[] { 200, 200, 200, 200, 503, 200 }; // 1,2,3,4,5,6
        var actualStatuses = new List<int>();

        // Act & Assert
        for (int i = 0; i < 6; i++)
        {
            var (_, statusCode) = await service.BrewCoffeeAsync();
            actualStatuses.Add(statusCode);
        }

        // Fifth call (index 4) should be 503
        Assert.Equal(200, actualStatuses[0]);
        Assert.Equal(200, actualStatuses[1]);
        Assert.Equal(200, actualStatuses[2]);
        Assert.Equal(200, actualStatuses[3]);
        Assert.Equal(503, actualStatuses[4]);
        Assert.Equal(200, actualStatuses[5]);
    }

    [Fact(DisplayName = "Reset should reset call counter")]
    public async Task ResetCallCount_ShouldResetCounter()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync((double?)25);
        var service = CreateService(mockWeatherService);

        // Act - Make 5 calls to trigger 503
        for (int i = 0; i < 5; i++)
        {
            await service.BrewCoffeeAsync();
        }

        // Reset
        service.ResetCallCount();

        // Call again - should be 200, not 503
        var (response, statusCode) = await service.BrewCoffeeAsync();

        // Assert
        Assert.Equal(200, statusCode);
        Assert.NotNull(response);
    }

    [Fact(DisplayName = "Temperature > 30°C should suggest iced coffee")]
    public async Task TemperatureAbove30_ShouldSuggestIcedCoffee()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync(35.5);
        var service = CreateService(mockWeatherService);

        // Act
        var (response, _) = await service.BrewCoffeeAsync();

        // Assert
        Assert.NotNull(response);
        Assert.Equal("Your refreshing iced coffee is ready", response.Message);
    }

    [Fact(DisplayName = "Temperature <= 30°C should suggest hot coffee")]
    public async Task TemperatureBelowOrEqual30_ShouldSuggestHotCoffee()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync(25);
        var service = CreateService(mockWeatherService);

        // Act
        var (response, _) = await service.BrewCoffeeAsync();

        // Assert
        Assert.NotNull(response);
        Assert.Equal("Your piping hot coffee is ready", response.Message);
    }

    [Fact(DisplayName = "Temperature exactly 30°C should suggest hot coffee")]
    public async Task TemperatureExactly30_ShouldSuggestHotCoffee()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync(30.0);
        var service = CreateService(mockWeatherService);

        // Act
        var (response, _) = await service.BrewCoffeeAsync();

        // Assert
        Assert.NotNull(response);
        Assert.Equal("Your piping hot coffee is ready", response.Message);
    }

    [Fact(DisplayName = "Weather service failure should default to hot coffee")]
    public async Task WeatherServiceReturnsNull_ShouldDefaultToHotCoffee()
    {
        // Arrange
        var mockWeatherService = new Mock<IWeatherService>();
        mockWeatherService.Setup(x => x.GetCurrentTemperatureAsync(It.IsAny<string>()))
            .ReturnsAsync((double?)null);
        var service = CreateService(mockWeatherService);

        // Act
        var (response, _) = await service.BrewCoffeeAsync();

        // Assert
        Assert.NotNull(response);
        Assert.Equal("Your piping hot coffee is ready", response.Message);
    }
}
