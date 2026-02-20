using Microsoft.EntityFrameworkCore;
using PFS.Application.DTOs.Category;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Domain.Entites;
using PFS.Infrastructure.Data;

namespace PFS.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var name = dto.Name.Trim();

            var exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());

            if (exists)
                throw new AlreadyExisitException(FailureApiMessages.CategoryAlreadyExists);

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = dto.Description?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return MapToResponseDto(category);
        }

        public async Task<CategoryResponseDto> UpdateCategoryAsync(Guid id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                throw new NotFoundException(FailureApiMessages.CategoryNotFound);

            var name = dto.Name.Trim();

            var duplicate = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower() && c.Id != id);

            if (duplicate)
                throw new AlreadyExisitException(FailureApiMessages.CategoryAlreadyExists);

            category.Name = name;
            category.Description = dto.Description?.Trim();
            category.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return MapToResponseDto(category);
        }

        public async Task SoftDeleteCategoryAsync(Guid id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                throw new NotFoundException(FailureApiMessages.CategoryNotFound);

            category.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<List<CategoryResponseDto>> GetAllCategoriesForAdminAsync()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToResponseDto).ToList();
        }

        public async Task<CategoryResponseDto> GetCategoryByIdForAdminAsync(Guid id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                throw new NotFoundException(FailureApiMessages.CategoryNotFound);

            return MapToResponseDto(category);
        }

        public async Task<List<CategoryResponseDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return categories.Select(MapToResponseDto).ToList();
        }

        public async Task<CategoryResponseDto> GetCategoryByIdAsync(Guid id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (category == null)
                throw new NotFoundException(FailureApiMessages.CategoryNotFound);

            return MapToResponseDto(category);
        }

        private static CategoryResponseDto MapToResponseDto(Category category)
        {
            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt
            };
        }
    }
}
