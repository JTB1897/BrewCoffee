using BrewCoffee.Controllers;
using BrewCoffee.Services;
using Moq;
using Xunit;

namespace BrewCoffee.Tests;

public class CoffeeControllerTests
{
    private readonly Mock<ICoffeeMachineService> _mockCoffeeMachineService;
    private readonly Mock<ILogger<CoffeeController>> _mockLogger;
    private readonly CoffeeController _controller;

    public CoffeeControllerTests()
    {
        _mockCoffeeMachineService = new Mock<ICoffeeMachineService>();
        _mockLogger = new Mock<ILogger<CoffeeController>>();
        _controller = new CoffeeController(_mockCoffeeMachineService.Object, _mockLogger.Object);
    }

    [Fact(DisplayName = "BrewCoffee endpoint should return 200 OK with coffee response")]
    public async Task BrewCoffee_WithStatusCode200_ShouldReturnOkResult()
    {
        // Arrange
        var coffeeResponse = new BrewCoffee.Models.CoffeeResponse
        {
            Message = "Your piping hot coffee is ready",
            Prepared = "2021-02-03T11:56:24+0900"
        };

        _mockCoffeeMachineService.Setup(x => x.BrewCoffeeAsync())
            .ReturnsAsync((coffeeResponse, 200));

        // Act
        var result = await _controller.BrewCoffee();

        // Assert
        var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(coffeeResponse, okResult.Value);
    }

    [Fact(DisplayName = "BrewCoffee endpoint should return 503 Service Unavailable on 5th call")]
    public async Task BrewCoffee_WithStatusCode503_ShouldReturnStatusCode503()
    {
        // Arrange
        _mockCoffeeMachineService.Setup(x => x.BrewCoffeeAsync())
            .ReturnsAsync(((BrewCoffee.Models.CoffeeResponse?)null, 503));

        // Act
        var result = await _controller.BrewCoffee();

        // Assert
        var statusCodeResult = Assert.IsType<Microsoft.AspNetCore.Mvc.StatusCodeResult>(result);
        Assert.Equal(503, statusCodeResult.StatusCode);
    }

    [Fact(DisplayName = "BrewCoffee endpoint should return 418 I'm a teapot on April 1st")]
    public async Task BrewCoffee_WithStatusCode418_ShouldReturnStatusCode418()
    {
        // Arrange
        _mockCoffeeMachineService.Setup(x => x.BrewCoffeeAsync())
            .ReturnsAsync(((BrewCoffee.Models.CoffeeResponse?)null, 418));

        // Act
        var result = await _controller.BrewCoffee();

        // Assert
        var statusCodeResult = Assert.IsType<Microsoft.AspNetCore.Mvc.StatusCodeResult>(result);
        Assert.Equal(418, statusCodeResult.StatusCode);
    }

    [Fact(DisplayName = "ResetCounter endpoint should return 204 No Content")]
    public void ResetCounter_ShouldReturnNoContent()
    {
        // Act
        var result = _controller.ResetCounter();

        // Assert
        var noContentResult = Assert.IsType<Microsoft.AspNetCore.Mvc.NoContentResult>(result);
        Assert.Equal(204, noContentResult.StatusCode);
        
        // Verify that the service reset method was called
        _mockCoffeeMachineService.Verify(x => x.ResetCallCount(), Times.Once);
    }

    [Fact(DisplayName = "BrewCoffee should handle service exceptions gracefully")]
    public async Task BrewCoffee_WithServiceException_ShouldReturnInternalServerError()
    {
        // Arrange
        _mockCoffeeMachineService.Setup(x => x.BrewCoffeeAsync())
            .ThrowsAsync(new Exception("Unexpected error"));

        // Act
        var result = await _controller.BrewCoffee();

        // Assert
        var statusCodeResult = Assert.IsType<Microsoft.AspNetCore.Mvc.ObjectResult>(result);
        Assert.Equal(500, statusCodeResult.StatusCode);
    }

    [Fact(DisplayName = "BrewCoffee endpoint should handle iced coffee response")]
    public async Task BrewCoffee_WithIcedCoffee_ShouldReturnModifiedMessage()
    {
        // Arrange
        var coffeeResponse = new BrewCoffee.Models.CoffeeResponse
        {
            Message = "Your refreshing iced coffee is ready",
            Prepared = "2024-06-15T14:30:00+0900"
        };

        _mockCoffeeMachineService.Setup(x => x.BrewCoffeeAsync())
            .ReturnsAsync((coffeeResponse, 200));

        // Act
        var result = await _controller.BrewCoffee();

        // Assert
        var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
        var response = okResult.Value as BrewCoffee.Models.CoffeeResponse;
        Assert.NotNull(response);
        Assert.Equal("Your refreshing iced coffee is ready", response.Message);
    }
}
