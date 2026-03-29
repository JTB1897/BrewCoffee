using System.Text.Json;

namespace BrewCoffee.Services;

public class OpenWeatherMapService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenWeatherMapService> _logger;

    public OpenWeatherMapService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenWeatherMapService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<double?> GetCurrentTemperatureAsync(string city = "Tokyo")
    {
        try
        {
            var apiKey = _configuration["OpenWeatherMap:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("OpenWeatherMap API key not configured");
                return null;
            }

            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&units=metric&appid={apiKey}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Failed to get weather data: {response.StatusCode}");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(content);
            var root = jsonDoc.RootElement;

            if (root.TryGetProperty("main", out var mainElement) && 
                mainElement.TryGetProperty("temp", out var tempElement) &&
                tempElement.TryGetDouble(out var temperature))
            {
                _logger.LogInformation($"Retrieved temperature for {city}: {temperature}°C");
                return temperature;
            }

            _logger.LogWarning("Temperature data not found in API response");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching weather data: {ex.Message}");
            return null;
        }
    }
}
