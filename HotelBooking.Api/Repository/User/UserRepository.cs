using HotelBooking.Api.Data;
using HotelBooking.Api.Entities;
using HotelBooking.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace HotelBooking.Api.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get user by username with single database query
        /// </summary>
        public async Task<User> GetUserByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        /// <summary>
        /// Get user by email with single database query
        /// </summary>
        public async Task<User> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        /// <summary>
        /// Get user by ID - tracking enabled for modifications
        /// </summary>
        public async Task<User> GetUserByIdAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                return null;

            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        /// <summary>
        /// Check if username exists using efficient Any query
        /// </summary>
        public async Task<bool> UsernameExistsAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.Username == username);
        }

        /// <summary>
        /// Check if email exists using efficient Any query
        /// </summary>
        public async Task<bool> EmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.Email == email);
        }

        /// <summary>
        /// Create new user and return the created entity
        /// </summary>
        public async Task<User> CreateUserAsync(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            // Validate required fields
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Email))
                throw new InvalidOperationException("Username and Email are required");

            // Ensure ID is set
            if (user.Id == Guid.Empty)
                user.Id = Guid.NewGuid();

            // Add user to context
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;
        }

        /// <summary>
        /// Update last login timestamp for user
        /// </summary>
        public async Task UpdateLastLoginAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                return;

            // Find tracked entity to avoid separate query
            var user = await _context.Users.FindAsync(userId);
            
            if (user != null)
            {
                user.LastLogin = DateTime.UtcNow;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Save changes to database
        /// </summary>
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}