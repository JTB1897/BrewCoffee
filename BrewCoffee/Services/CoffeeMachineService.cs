using BrewCoffee.Models;

namespace BrewCoffee.Services;

public class CoffeeMachineService : ICoffeeMachineService
{
    private int _callCount = 0;
    private readonly IWeatherService _weatherService;
    private readonly ILogger<CoffeeMachineService> _logger;

    public CoffeeMachineService(IWeatherService weatherService, ILogger<CoffeeMachineService> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    public async Task<(CoffeeResponse? Response, int StatusCode)> BrewCoffeeAsync()
    {
        _callCount++;
        _logger.LogInformation($"Brew coffee called. Call count: {_callCount}");

        // Requirement #3: Check if date is April 1st
        if (IsAprilFoolsDay())
        {
            _logger.LogInformation("April 1st detected - returning 418 I'm a teapot");
            return (null, 418);
        }

        // Requirement #2: Every fifth call returns 503 Service Unavailable
        if (_callCount % 5 == 0)
        {
            _logger.LogInformation($"Fifth call detected (call #{_callCount}) - returning 503");
            return (null, 503);
        }

        // Build the response message based on temperature
        var message = "Your piping hot coffee is ready";
        
        // Extra Credit: Check weather and adjust message if temperature > 30°C
        var temperature = await _weatherService.GetCurrentTemperatureAsync();
        if (temperature.HasValue && temperature.Value > 30)
        {
            message = "Your refreshing iced coffee is ready";
            _logger.LogInformation($"Temperature is {temperature}°C - suggesting iced coffee");
        }

        var response = new CoffeeResponse
        {
            Message = message,
            Prepared = DateTime.Now.ToString("O") // ISO-8601 format
        };

        _logger.LogInformation("Coffee brewed successfully");
        return (response, 200);
    }

    public void ResetCallCount()
    {
        _callCount = 0;
        _logger.LogInformation("Call count reset");
    }

    private static bool IsAprilFoolsDay()
    {
        return DateTime.Now.Month == 4 && DateTime.Now.Day == 1;
    }
}
