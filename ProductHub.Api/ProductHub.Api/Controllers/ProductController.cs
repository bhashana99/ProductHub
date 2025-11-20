using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductHub.Api.DTOs;
using ProductHub.Api.Repositories;

namespace ProductHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductRepo _productRepo;

        public ProductController(ProductRepo productRepo)
        {
            _productRepo = productRepo;
        }


        [HttpPost]
        public IActionResult CreateProduct([FromBody] ProductDto productDto)
        {
            if (productDto == null)
            {
                return BadRequest("Product Data is null");
            }

            var createdProduct =  _productRepo.AddProduct(productDto);

            return CreatedAtAction(nameof(GetProductById),
                new { id = createdProduct.Id },
                createdProduct);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _productRepo.GetProductById(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }


        [HttpGet]
        public IActionResult GetAllProduct()
        {
            var products = _productRepo.GetAllProducts();

            if (products == null || products.Count == 0)
                return NotFound("No products found");

            return Ok(products);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] ProductDto productDto)
        {
            if (productDto == null || productDto.Id != id)
                return BadRequest("Product data is invalid");

            _productRepo.UpdateProduct(productDto);

            return Ok(productDto); 
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                _productRepo.DeleteProduct(id);
                return Ok(new { Message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }


    }
}
