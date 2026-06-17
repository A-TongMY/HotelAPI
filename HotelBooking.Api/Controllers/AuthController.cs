using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HotelBooking.Api.DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using HotelBooking.Api.Services.AuthService;

namespace HotelBooking.Api.Controllers
{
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
        /// Login with username and password to get JWT token
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(request);

            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(result.Data);
        }

        /// <summary>
        /// Register a new user account
        /// </summary>
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] SignupRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.SignupAsync(request);

            if (!result.Success)
                return Conflict(new { message = result.Message });

            return CreatedAtAction(nameof(GetMe), result.Data);
        }

        /// <summary>
        /// Get current authenticated user info
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMe()
        {
            var userId = GetAuthenticatedUserId();
            if (userId == Guid.Empty)
            {
                _logger.LogWarning("Failed to extract user ID from token");
                return Unauthorized(new { message = "Invalid or missing user ID in token" });
            }

            var result = await _authService.GetCurrentUserAsync(userId);

            if (!result.Success)
                return NotFound(new { message = result.Message });

            return Ok(result.Data);
        }

        /// <summary>
        /// Get authenticated user ID from claims
        /// </summary>
        private Guid GetAuthenticatedUserId()
        {
            // Try multiple claim types to extract user ID
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                _logger.LogWarning("No user ID claim found in token. Available claims: {Claims}", 
                    string.Join(", ", User.Claims.Select(c => c.Type)));
                return Guid.Empty;
            }

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning($"Invalid user ID format in claim: {userIdClaim.Value}");
                return Guid.Empty;
            }

            _logger.LogDebug($"Extracted user ID from token: {userId}");
            return userId;
        }
    }
}