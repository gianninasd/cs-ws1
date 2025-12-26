using HelloWorldApi.Controllers;
using HelloWorldApi.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HelloWorldApi.Tests;

public class HelloControllerTests
{
    [Fact]
    public void Get_ReturnsPersonObject()
    {
        // Arrange
        var controller = new HelloController();

        // Act
        var result = controller.Get();

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public void Get_ReturnsOkResult()
    {
        // Arrange
        var controller = new HelloController();

        // Act
        var result = controller.Get();

        // Assert
        Assert.NotNull(result);
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public void Get_ReturnsPersonWithUsername()
    {
        // Arrange
        var controller = new HelloController();

        // Act
        var result = controller.Get();
        var okResult = Assert.IsType<OkObjectResult>(result);
        var person = Assert.IsType<Person>(okResult.Value);

        // Assert
        Assert.Equal("John Doe", person.Username);
    }

    [Fact]
    public void Get_ReturnsPersonWithAge()
    {
        // Arrange
        var controller = new HelloController();

        // Act
        var result = controller.Get();
        var okResult = Assert.IsType<OkObjectResult>(result);
        var person = Assert.IsType<Person>(okResult.Value);

        // Assert
        Assert.Equal(30, person.Age);
    }
}
