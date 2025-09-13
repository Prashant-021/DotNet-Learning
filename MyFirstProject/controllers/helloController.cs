using Microsoft.AspNetCore.Mvc;

namespace MyFirstProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello from .NET Controller API!");
        }

        [HttpGet("greet")]
        public IActionResult Greet()
        {
            return Ok("Greetings from the Greet endpoint!");
        }

        [HttpGet("{name}")]
        public IActionResult GetByName(string name)
        {
            return Ok($"Hello, {name}!");
        }

        [HttpGet("welcome")]
        public IActionResult Welcome([FromQuery] string name)
        {
            return Ok($"Welcome, {name}!");
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase{
        [HttpGet]
        public IActionResult Get(){
            return Ok("Hello from Test Controller API!");
        }
    }
}