using Admin_Api.Dtos;
using Admin_Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse.ErrorResponse("Invalid registration data", 400));

            try
            {
                var user = await _authService.RegisterAsync(dto);
                var response = await _authService.GenerateTokenAsync(user);

                return Created(string.Empty, ApiResponse<AuthResponse>.SuccessResponse(
                    response, "User registered successfully", 201));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse.ErrorResponse(ex.Message, 400));
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse.ErrorResponse("Invalid login data", 400));

            try
            {
                var user = await _authService.LoginAsync(dto);
                if (user == null)
                    return Unauthorized(ApiResponse.ErrorResponse("Invalid email or password", 401));

                var response = await _authService.GenerateTokenAsync(user);

                return Ok(ApiResponse<AuthResponse>.SuccessResponse(response, "Login successful", 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse($"Login error: {ex.Message}", 500));
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshTokenDto dto)
        {
            var result = await _authService.RefreshAsync(dto.RefreshToken);

            if (result == null)
                return Unauthorized(ApiResponse.ErrorResponse("Invalid refresh token"));

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(result, "Token refreshed"));
        }

    }
}
