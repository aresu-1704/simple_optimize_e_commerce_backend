using Microsoft.AspNetCore.Mvc;
using WebBanHang.Application.DTOs;
using WebBanHang.Application.Interfaces.Services;
using WebBanHang.Domain.Entities;

namespace WebBanHang.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] Guid? cursor, [FromQuery] int limit = 10)
        {
            var result = await _productService.GetSummariesCursorAsync(cursor, limit);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Sản phẩm không tồn tại." });
            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Price = dto.Price
            };

            await _productService.CreateProductAsync(product, dto.InitialStock);
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }
    }
}
