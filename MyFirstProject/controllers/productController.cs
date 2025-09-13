using Microsoft.AspNetCore.Mvc;

namespace MyFirstProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<string> Products = new();

        [HttpGet("get")]
        public IActionResult GetProducts()
        {
            return Ok(Products);
        }

        [HttpPost("add")]
        public IActionResult AddProduct([FromBody] string product)
        {
            Products.Add(product);
            return Ok($"Product '{product}' added successfully.");
        }

        [HttpPost("update/{index}")]
        public IActionResult UpdateProduct(int index, [FromBody] string newProduct)
        {
            if (index < 0 || index >= Products.Count)
            {
                return BadRequest("Invalid product index.");
            }

            Products[index - 1] = newProduct;
            return Ok($"Product at index {index} updated to '{newProduct}'.");
        }
    }
}