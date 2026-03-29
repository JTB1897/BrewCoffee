using BrewCoffee.Models;

namespace BrewCoffee.Services;

public interface ICoffeeMachineService
{
    Task<(CoffeeResponse? Response, int StatusCode)> BrewCoffeeAsync();
    void ResetCallCount();
}
