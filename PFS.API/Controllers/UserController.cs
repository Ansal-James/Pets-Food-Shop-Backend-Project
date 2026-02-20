using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFS.Application.DTOs.Auth;
using PFS.Application.Interface;
using PFS.Application.Resources;
using PFS.Application.Responses;

namespace PFS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IAuthService _authService;

        public UserController(IAuthService authService)
        {
            _authService = authService;
        }

        // SIGN UP
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] SignUpDto signUp)
        {
            await _authService.RegisterAsync(signUp);

            return StatusCode(
                StatusCodes.Status201Created,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.UserRegistered,
                    null,
                    StatusCodes.Status201Created
                )
            );
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            var result = await _authService.LoginAsync(login);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<LoginResponseDto>.SuccessResponse(
                    SuccessApiMessages.LoginSuccess,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.ResetLinkSent,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<string>.SuccessResponse(
                    SuccessApiMessages.PasswordResetSuccess,
                    null,
                    StatusCodes.Status200OK
                )
            );
        }


        // REFRESH TOKEN
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto);

            return StatusCode(
                StatusCodes.Status200OK,
                ApiResponse<LoginResponseDto>.SuccessResponse(
                    SuccessApiMessages.RefreshTokenSuccess,
                    result,
                    StatusCodes.Status200OK
                )
            );
        }
    }
}
