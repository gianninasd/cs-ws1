using Microsoft.AspNetCore.Mvc;
using HelloWorldApi.Models;

namespace HelloWorldApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var person = new Person { Username = "John Doe", Age = 30 };
        return Ok(person);
    }
}
