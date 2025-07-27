using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories;

namespace OrderManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // GET /api/products
        [HttpGet]
        [AllowAnonymous] // نسمح لأي شخص برؤية المنتجات
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products);
        }

        // GET /api/products/{productId}
        [HttpGet("{productId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetProductById(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                return NotFound($"Product with ID {productId} not found.");
            }
            return Ok(product);
        }

        // POST /api/products
        [HttpPost]
        [Authorize(Roles = "Admin")] // فقط الأدمن يمكنه إضافة منتج
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            // نرجع المنتج الذي تم إنشاؤه مع رابط للوصول إليه
            return CreatedAtAction(nameof(GetProductById), new { productId = product.ProductId }, product);
        }

        // PUT /api/products/{productId}
        [HttpPut("{productId}")]
        [Authorize(Roles = "Admin")] // فقط الأدمن يمكنه تحديث منتج
        public async Task<IActionResult> UpdateProduct(int productId, [FromBody] Product updatedProduct)
        {
            if (productId != updatedProduct.ProductId)
            {
                return BadRequest("Product ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingProduct = await _productRepository.GetByIdAsync(productId);
            if (existingProduct == null)
            {
                return NotFound($"Product with ID {productId} not found.");
            }

            // نقوم بتحديث الخصائص يدوياً لتجنب مشاكل التتبع في EF Core
            existingProduct.Name = updatedProduct.Name;
            existingProduct.Price = updatedProduct.Price;
            existingProduct.Stock = updatedProduct.Stock;

            _productRepository.Update(existingProduct);
            await _productRepository.SaveChangesAsync();

            return NoContent(); // 204 No Content يعني النجاح وعدم إرجاع أي محتوى
        }
    }
}