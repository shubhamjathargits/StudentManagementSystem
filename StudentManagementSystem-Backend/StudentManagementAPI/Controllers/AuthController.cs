using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models.DTOs;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    /// <summary>
    /// Handles login and JWT token issuance.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Authenticates a user and returns a JWT bearer token.
        /// Demo credentials: admin / Admin@123 (see appsettings.json).
        /// </summary>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto login)
        {
            var token = _authService.Authenticate(login);

            if (token == null)
            {
                _logger.LogWarning("Failed login attempt for username {Username}", login.Username);
                return Unauthorized(ApiResponse<object>.FailureResponse("Invalid username or password."));
            }

            _logger.LogInformation("User {Username} logged in successfully", login.Username);
            return Ok(ApiResponse<object>.SuccessResponse(new { token }, "Login successful"));
        }
    }
}
