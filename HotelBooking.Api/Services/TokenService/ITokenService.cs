using HotelBooking.Api.Entities;

namespace HotelBooking.Api.Services.TokenService
{
    public interface ITokenService
    {
        /// <summary>
        /// Generate JWT token for authenticated user
        /// </summary>
        string GenerateToken(User user);
    }
}