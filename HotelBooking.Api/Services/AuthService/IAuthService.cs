using HotelBooking.Api.DTOs;
using System;
using System.Threading.Tasks;

namespace HotelBooking.Api.Services.AuthService
{
    public interface IAuthService
    {
        /// <summary>
        /// Authenticate user with username and password, returns JWT token
        /// </summary>
        Task<AuthResult> LoginAsync(LoginRequest request);

        /// <summary>
        /// Register a new user account
        /// </summary>
        Task<AuthResult> SignupAsync(SignupRequest request);

        /// <summary>
        /// Get current authenticated user information
        /// </summary>
        Task<AuthResult> GetCurrentUserAsync(Guid userId);
    }
}