using PFS.Application.DTOs.Category;

namespace PFS.Application.Interface
{
    public interface ICategoryService
    {
        // Admin
        Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto);
        Task<CategoryResponseDto> UpdateCategoryAsync(Guid id, UpdateCategoryDto dto);
        Task SoftDeleteCategoryAsync(Guid id);
        Task<List<CategoryResponseDto>> GetAllCategoriesForAdminAsync();
        Task<CategoryResponseDto> GetCategoryByIdForAdminAsync(Guid id);

        // User / Guest
        Task<List<CategoryResponseDto>> GetAllCategoriesAsync();
        Task<CategoryResponseDto> GetCategoryByIdAsync(Guid id);
    }
}
