using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;
using PFS.Application.DTOs.User;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminUserController : ControllerBase
    {
        private readonly IAdminUserService _adminUserService;

        public AdminUserController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        // GET: api/adminuser
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _adminUserService.GetAllUsersAsync();

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<List<AdminUserListDto>>.SuccessResponse(
                    SuccessApiMessages.UsersFetched,
                    users,
                    StatusCodes.Status200OK
                )
            );
        }

        // GET: api/adminuser/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _adminUserService.GetUserByIdAsync(id);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<AdminUserDetailsDto>.SuccessResponse(
                    SuccessApiMessages.UserFetched,
                    user,
                    StatusCodes.Status200OK
                )
            );
        }

        // PUT: api/adminuser/{id}/block
        [HttpPut("{id:guid}/block")]
        public async Task<IActionResult> BlockUser(Guid id)
        {
            await _adminUserService.BlockUserAsync(id);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.UserBlocked,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }

        // PUT: api/adminuser/{id}/unblock
        [HttpPut("{id:guid}/unblock")]
        public async Task<IActionResult> UnblockUser(Guid id)
        {
            await _adminUserService.UnblockUserAsync(id);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.UserUnBlocked,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }
    }
}
