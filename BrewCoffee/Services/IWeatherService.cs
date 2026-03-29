namespace BrewCoffee.Services;

public interface IWeatherService
{
    Task<double?> GetCurrentTemperatureAsync(string city = "Tokyo");
}
