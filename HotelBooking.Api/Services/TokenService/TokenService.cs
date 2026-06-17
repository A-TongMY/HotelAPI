using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HotelBooking.Api.Entities;
using Microsoft.IdentityModel.Tokens;
using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace HotelBooking.Api.Services.TokenService
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<TokenService> _logger;

        public TokenService(IConfiguration configuration, ILogger<TokenService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Generate JWT token with proper claims
        /// </summary>
        public string GenerateToken(User user)
        {
            try
            {
                if (user == null)
                    throw new ArgumentNullException(nameof(user));

                var jwtSecret = _configuration["Jwt:Secret"];
                var jwtIssuer = _configuration["Jwt:Issuer"];
                var jwtAudience = _configuration["Jwt:Audience"];
                var jwtExpirationMinutes = int.TryParse(_configuration["Jwt:ExpirationMinutes"], out var minutes) ? minutes : 60;

                if (string.IsNullOrEmpty(jwtSecret) || jwtSecret.Length < 32)
                    throw new InvalidOperationException("JWT Secret must be at least 32 characters long");

                if (string.IsNullOrEmpty(jwtIssuer))
                    throw new InvalidOperationException("JWT Issuer is not configured");

                if (string.IsNullOrEmpty(jwtAudience))
                    throw new InvalidOperationException("JWT Audience is not configured");

                // Create security key
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Create claims - IMPORTANT: NameIdentifier is used by [Authorize] and the /me endpoint
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),      // User ID
                    new Claim(ClaimTypes.Name, user.Username),                      // Username
                    new Claim(ClaimTypes.Email, user.Email),                        // Email
                    new Claim(ClaimTypes.Role, user.Role),                          // Role for [Authorize(Roles = "...")]
                };

                // Create JWT token
                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(jwtExpirationMinutes),
                    Issuer = jwtIssuer,
                    Audience = jwtAudience,
                    SigningCredentials = credentials
                });

                var jwt = tokenHandler.WriteToken(token);
                _logger.LogInformation($"JWT token generated successfully for user: {user.Id}");

                return jwt;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating JWT token");
                throw;
            }
        }
    }
}