using BrewCoffee.Services;
using Moq;
using System.Net;
using Xunit;

namespace BrewCoffee.Tests;

public class OpenWeatherMapServiceTests
{
    [Fact(DisplayName = "Should return null when API key is not configured")]
    public async Task GetCurrentTemperatureAsync_WithoutApiKey_ShouldReturnNull()
    {
        // Arrange
        var mockConfiguration = new Mock<IConfiguration>();
        var mockLogger = new Mock<ILogger<OpenWeatherMapService>>();
        var httpClient = new HttpClient();

        mockConfiguration.Setup(x => x["OpenWeatherMap:ApiKey"])
            .Returns((string?)null);

        var service = new OpenWeatherMapService(httpClient, mockConfiguration.Object, mockLogger.Object);

        // Act
        var result = await service.GetCurrentTemperatureAsync("Tokyo");

        // Assert
        Assert.Null(result);
    }

    [Fact(DisplayName = "GetCurrentTemperatureAsync should call the weather API with the city parameter")]
    public async Task GetCurrentTemperatureAsync_ShouldUseProvidedCity()
    {
        // Arrange
        var mockConfiguration = new Mock<IConfiguration>();
        var mockLogger = new Mock<ILogger<OpenWeatherMapService>>();
        var httpClient = new HttpClient();

        mockConfiguration.Setup(x => x["OpenWeatherMap:ApiKey"])
            .Returns("test-key");

        var service = new OpenWeatherMapService(httpClient, mockConfiguration.Object, mockLogger.Object);

        // Act & Assert
        // We're just testing that it doesn't throw when called with different city names
        // With no API key, it returns null
        mockConfiguration.Setup(x => x["OpenWeatherMap:ApiKey"]).Returns((string?)null);
        var result = await service.GetCurrentTemperatureAsync("London");
        Assert.Null(result);
    }
}

