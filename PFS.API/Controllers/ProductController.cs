using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PFS.Application.DTOs.Product;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // ================= ADMIN =================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            var result = await _productService.CreateProductAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<ProductResponseDto>.SuccessResponse(
                    SuccessApiMessages.ProductCreated,
                    result,
                    StatusCodes.Status201Created
                )
            );
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductDto dto)
        {
            var result = await _productService.UpdateProductAsync(id, dto);

            return Ok(ApiResponse<ProductResponseDto>.SuccessResponse(
                SuccessApiMessages.ProductUpdated,
                result
            ));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            await _productService.DeleteProductAsync(id);

            return Ok(ApiResponse<string>.SuccessResponse(
                SuccessApiMessages.ProductDeleted
            ));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public async Task<IActionResult> GetAllProductsForAdmin()
        {
            var result = await _productService.GetAllProductsForAdminAsync();

            return Ok(ApiResponse<List<ProductResponseDto>>.SuccessResponse(
                SuccessApiMessages.ProductsFetched,
                result
            ));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/{id:guid}")]
        public async Task<IActionResult> GetProductByIdForAdmin(Guid id)
        {
            var result = await _productService.GetProductByIdForAdminAsync(id);

            return Ok(ApiResponse<ProductResponseDto>.SuccessResponse(
                SuccessApiMessages.ProductFetched,
                result
            ));
        }

        // ================= USER / GUEST =================

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _productService.GetAllProductsAsync();

            return Ok(ApiResponse<List<ProductResponseDto>>.SuccessResponse(
                SuccessApiMessages.ProductsFetched,
                result
            ));
        }

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var result = await _productService.GetProductByIdAsync(id);

            return Ok(ApiResponse<ProductResponseDto>.SuccessResponse(
                SuccessApiMessages.ProductFetched,
                result
            ));
        }

        [AllowAnonymous]
        [HttpGet("category/{categoryId:guid}")]
        public async Task<IActionResult> GetProductsByCategory(Guid categoryId)
        {
            var result = await _productService.GetProductsByCategoryAsync(categoryId);

            return Ok(ApiResponse<List<ProductResponseDto>>.SuccessResponse(
                SuccessApiMessages.ProductsFetched,
                result
            ));
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string query)
        {
            var result = await _productService.SearchProductsAsync(query);

            return Ok(ApiResponse<List<ProductResponseDto>>.SuccessResponse(
                SuccessApiMessages.ProductsFetched,
                result
            ));
        }

        [AllowAnonymous]
        [HttpGet("paginated")]
        public async Task<IActionResult> GetPaginatedProducts(
            [FromQuery] int pageNo,
            [FromQuery] int pageSize)
        {
            var result = await _productService.GetPaginatedProductsAsync(pageNo, pageSize);

            return Ok(ApiResponse<List<ProductResponseDto>>.SuccessResponse(
                SuccessApiMessages.ProductsFetched,
                result
            ));
        }
    }
}
