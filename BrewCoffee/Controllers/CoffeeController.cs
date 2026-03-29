using BrewCoffee.Services;
using Microsoft.AspNetCore.Mvc;

namespace BrewCoffee.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoffeeController : ControllerBase
{
    private readonly ICoffeeMachineService _coffeeMachineService;
    private readonly ILogger<CoffeeController> _logger;

    public CoffeeController(ICoffeeMachineService coffeeMachineService, ILogger<CoffeeController> logger)
    {
        _coffeeMachineService = coffeeMachineService;
        _logger = logger;
    }

    /// <summary>
    /// Brew coffee endpoint
    /// </summary>
    /// <remarks>
    /// Returns coffee status with timestamp in ISO-8601 format
    /// On every 5th call, returns 503 Service Unavailable
    /// On April 1st, returns 418 I'm a teapot
    /// With temperature > 30°C, suggests iced coffee instead
    /// </remarks>
    [HttpGet("brew-coffee")]
    [Produces("application/json")]
    public async Task<IActionResult> BrewCoffee()
    {
        try
        {
            var (response, statusCode) = await _coffeeMachineService.BrewCoffeeAsync();
            
            return statusCode switch
            {
                200 => Ok(response),
                418 => StatusCode(418),
                503 => StatusCode(503),
                _ => BadRequest()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error in BrewCoffee endpoint: {ex.Message}");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// Reset the call counter (for testing purposes)
    /// </summary>
    [HttpPost("reset")]
    public IActionResult ResetCounter()
    {
        _coffeeMachineService.ResetCallCount();
        return NoContent();
    }
}
