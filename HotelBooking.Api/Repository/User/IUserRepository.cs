using HotelBooking.Api.Entities;
using System;
using System.Threading.Tasks;

namespace HotelBooking.Api.Repositories.Interfaces
{
    public interface IUserRepository
    {
        /// <summary>
        /// Get user by username
        /// </summary>
        Task<User> GetUserByUsernameAsync(string username);

        /// <summary>
        /// Get user by email
        /// </summary>
        Task<User> GetUserByEmailAsync(string email);

        /// <summary>
        /// Get user by ID
        /// </summary>
        Task<User> GetUserByIdAsync(Guid userId);

        /// <summary>
        /// Check if username exists
        /// </summary>
        Task<bool> UsernameExistsAsync(string username);

        /// <summary>
        /// Check if email exists
        /// </summary>
        Task<bool> EmailExistsAsync(string email);

        /// <summary>
        /// Add new user
        /// </summary>
        Task<User> CreateUserAsync(User user);

        /// <summary>
        /// Update user last login timestamp
        /// </summary>
        Task UpdateLastLoginAsync(Guid userId);

        /// <summary>
        /// Save changes to database
        /// </summary>
        Task SaveChangesAsync();
    }
}