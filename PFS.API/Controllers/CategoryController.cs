using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFS.Application.DTOs.Category;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // ================= ADMIN =================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
        {
            var result = await _categoryService.CreateCategoryAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<CategoryResponseDto>.SuccessResponse(
                    SuccessApiMessages.CategoryCreated,
                    result,
                    StatusCodes.Status201Created
                )
            );
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCategory(Guid id, UpdateCategoryDto dto)
        {
            var result = await _categoryService.UpdateCategoryAsync(id, dto);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<CategoryResponseDto>.SuccessResponse(
                    SuccessApiMessages.CategoryUpdated,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> SoftDeleteCategory(Guid id)
        {
            await _categoryService.SoftDeleteCategoryAsync(id);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.CategoryDeleted,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public async Task<IActionResult> GetAllCategoriesForAdmin()
        {
            var result = await _categoryService.GetAllCategoriesForAdminAsync();

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<List<CategoryResponseDto>>.SuccessResponse(
                    SuccessApiMessages.CategoriesFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/{id:guid}")]
        public async Task<IActionResult> GetCategoryByIdForAdmin(Guid id)
        {
            var result = await _categoryService.GetCategoryByIdForAdminAsync(id);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<CategoryResponseDto>.SuccessResponse(
                    SuccessApiMessages.CategoryFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }

        // ================= USER / GUEST =================

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _categoryService.GetAllCategoriesAsync();

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<List<CategoryResponseDto>>.SuccessResponse(
                    SuccessApiMessages.CategoriesFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }

        [AllowAnonymous]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<CategoryResponseDto>.SuccessResponse(
                    SuccessApiMessages.CategoryFetched,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }
    }
}
