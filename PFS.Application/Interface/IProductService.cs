using PFS.Application.DTOs.Product;

namespace PFS.Application.Interface
{
    public interface IProductService
    {
        // ================= ADMIN =================
        Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto);
        Task<ProductResponseDto> UpdateProductAsync(Guid id, UpdateProductDto dto);
        Task DeleteProductAsync(Guid id);
        Task<List<ProductResponseDto>> GetAllProductsForAdminAsync();
        Task<ProductResponseDto> GetProductByIdForAdminAsync(Guid id);

        // ================= USER / GUEST =================
        Task<List<ProductResponseDto>> GetAllProductsAsync();
        Task<ProductResponseDto> GetProductByIdAsync(Guid id);
        Task<List<ProductResponseDto>> GetProductsByCategoryAsync(Guid categoryId);
        Task<List<ProductResponseDto>> SearchProductsAsync(string searchTerm);
        Task<List<ProductResponseDto>> GetPaginatedProductsAsync(int pageNo, int pageSize);
    }
}
