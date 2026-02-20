using Microsoft.EntityFrameworkCore;
using PFS.Application.DTOs.Product;
using PFS.Application.Execeptions;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Domain.Entites;
using PFS.Infrastructure.Data;

namespace PFS.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId && c.IsActive);

            if (!categoryExists)
                throw new NotFoundException(FailureApiMessages.CategoryNotFound);

            var exists = await _context.Products
                .AnyAsync(p => p.Name.ToLower() == dto.Name.ToLower());

            if (exists)
                throw new AlreadyExisitException(FailureApiMessages.ProductAlreadyExists);

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            await _context.Entry(product)
                .Reference(p => p.Category)
                .LoadAsync();

            return MapToResponseDto(product);
        }

        public async Task<ProductResponseDto> UpdateProductAsync(Guid id, UpdateProductDto dto)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new NotFoundException(FailureApiMessages.ProductNotFound);

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId && c.IsActive);

            if (!categoryExists)
                throw new NotFoundException(FailureApiMessages.CategoryNotFound);

            var duplicate = await _context.Products
                .AnyAsync(p =>
                    p.Name.ToLower() == dto.Name.ToLower() &&
                    p.Id != id);

            if (duplicate)
                throw new AlreadyExisitException(FailureApiMessages.ProductAlreadyExists);

            product.Name = dto.Name.Trim();
            product.Description = dto.Description?.Trim();
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl;
            product.CategoryId = dto.CategoryId;
            product.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            await _context.Entry(product)
                .Reference(p => p.Category)
                .LoadAsync();

            return MapToResponseDto(product);
        }

        public async Task DeleteProductAsync(Guid id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new NotFoundException(FailureApiMessages.ProductNotFound);

            product.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<List<ProductResponseDto>> GetAllProductsForAdminAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return products.Select(MapToResponseDto).ToList();
        }

        public async Task<ProductResponseDto> GetProductByIdForAdminAsync(Guid id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new NotFoundException(FailureApiMessages.ProductNotFound);

            return MapToResponseDto(product);
        }

        // ================= USER / GUEST =================

        public async Task<List<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Category.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return products.Select(MapToResponseDto).ToList();
        }

        public async Task<ProductResponseDto> GetProductByIdAsync(Guid id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    p.IsActive &&
                    p.Category.IsActive);

            if (product == null)
                throw new NotFoundException(FailureApiMessages.ProductNotFound);

            return MapToResponseDto(product);
        }

        public async Task<List<ProductResponseDto>> GetProductsByCategoryAsync(Guid categoryId)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == categoryId && c.IsActive);

            if (!categoryExists)
                throw new NotFoundException(FailureApiMessages.CategoryNotFound);

            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p =>
                    p.CategoryId == categoryId &&
                    p.IsActive &&
                    p.Category.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return products.Select(MapToResponseDto).ToList();
        }

        public async Task<List<ProductResponseDto>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<ProductResponseDto>();

            searchTerm = searchTerm.Trim();

            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p =>
                    p.IsActive &&
                    p.Category.IsActive &&
                    EF.Functions.Like(p.Name, $"%{searchTerm}%"))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return products.Select(MapToResponseDto).ToList();
        }

        public async Task<List<ProductResponseDto>> GetPaginatedProductsAsync(int pageNo, int pageSize)
        {
            if (pageNo <= 0 || pageSize <= 0)
                throw new BadRequestException(FailureApiMessages.InvalidPagination);

            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Category.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return products.Select(MapToResponseDto).ToList();
        }

        private static ProductResponseDto MapToResponseDto(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            };
        }
    }
}
