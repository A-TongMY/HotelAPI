using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using HotelBooking.Api.GuestService;
using HotelBooking.Api.Repositories.Interfaces;
using HotelBooking.Api.Services.TokenService;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HotelBooking.Api.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IGuestsService _guestsService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            ITokenService tokenService,
            IGuestsService guestsService,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _guestsService = guestsService;
            _logger = logger;
        }

        /// <summary>
        /// Facade method: Login orchestrates multiple operations
        /// 1. Get user by username
        /// 2. Verify user is active
        /// 3. Verify password
        /// 4. Update last login
        /// 5. Generate token
        /// </summary>
        public async Task<AuthResult> LoginAsync(LoginRequest request)
        {
            try
            {
                // Step 1: Validate input
                if (request == null)
                    return AuthResult.FailureResult("Login request cannot be null");

                if (string.IsNullOrWhiteSpace(request.Username))
                    return AuthResult.FailureResult("Username is required");

                if (string.IsNullOrWhiteSpace(request.Password))
                    return AuthResult.FailureResult("Password is required");

                // Step 2: Get user by username
                var user = await _userRepository.GetUserByUsernameAsync(request.Username);

                // Step 3: Verify user exists and is active
                if (user == null)
                {
                    _logger.LogWarning($"Login attempt with non-existent username: {request.Username}");
                    return AuthResult.FailureResult("Invalid username or password");
                }

                if (!user.IsActive)
                {
                    _logger.LogWarning($"Login attempt with inactive user: {user.Id}");
                    return AuthResult.FailureResult("User account is inactive");
                }

                // Step 4: Verify password
                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    _logger.LogWarning($"Failed login attempt for user: {user.Id}");
                    return AuthResult.FailureResult("Invalid username or password");
                }

                // Step 5: Update last login
                await _userRepository.UpdateLastLoginAsync(user.Id);
                _logger.LogInformation($"Successful login for user: {user.Id}");

                // Step 6: Generate token
                var token = _tokenService.GenerateToken(user);

                var response = new LoginResponse
                {
                    Token = token,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role
                };

                return AuthResult.SuccessResult(response, "Login successful");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login process");
                return AuthResult.FailureResult("An error occurred during login");
            }
        }

        /// <summary>
        /// Facade method: Signup orchestrates multiple operations
        /// 1. Validate input
        /// 2. Check username availability
        /// 3. Check email availability
        /// 4. Hash password
        /// 5. Create user
        /// 6. Return success response
        /// </summary>
        public async Task<AuthResult> SignupAsync(SignupRequest request)
        {
            try
            {
                // Step 1: Validate input
                if (request == null)
                    return AuthResult.FailureResult("Signup request cannot be null");

                if (string.IsNullOrWhiteSpace(request.Username))
                    return AuthResult.FailureResult("Username is required");

                if (string.IsNullOrWhiteSpace(request.Email))
                    return AuthResult.FailureResult("Email is required");

                if (string.IsNullOrWhiteSpace(request.Password))
                    return AuthResult.FailureResult("Password is required");

                // Step 2: Check username availability
                bool usernameExists = await _userRepository.UsernameExistsAsync(request.Username);
                if (usernameExists)
                {
                    _logger.LogWarning($"Signup attempted with existing username: {request.Username}");
                    return AuthResult.FailureResult("Username already exists");
                }

                // Step 3: Check email availability
                bool emailExists = await _userRepository.EmailExistsAsync(request.Email);
                if (emailExists)
                {
                    _logger.LogWarning($"Signup attempted with existing email: {request.Email}");
                    return AuthResult.FailureResult("Email already registered");
                }

                // Step 4: Hash password
                string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                // Step 5: Create user
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    Role = "User",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    LastLogin = null
                };

                await _userRepository.CreateUserAsync(user);

                _logger.LogInformation($"New user registered: {user.Id} ({user.Username})");

                await _guestsService.GetOrCreateAsync(user.Id, request.Email, request.Username);

                // Step 6: Return success response
                var response = new
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Message = "User registered successfully. You can now login."
                };

                return AuthResult.SuccessResult(response, "Signup successful");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during signup process");
                return AuthResult.FailureResult("An error occurred during signup");
            }
        }

        /// <summary>
        /// Facade method: Get current user
        /// 1. Validate user ID
        /// 2. Get user from repository
        /// 3. Return user information
        /// </summary>
        public async Task<AuthResult> GetCurrentUserAsync(Guid userId)
        {
            try
            {
                // Step 1: Validate user ID
                if (userId == Guid.Empty)
                    return AuthResult.FailureResult("Invalid user ID");

                // Step 2: Get user from repository
                var user = await _userRepository.GetUserByIdAsync(userId);

                // Step 3: Verify user exists
                if (user == null)
                {
                    _logger.LogWarning($"Attempt to get non-existent user: {userId}");
                    return AuthResult.FailureResult("User not found");
                }

                // Step 4: Return user information
                var response = new
                {
                    user.Id,
                    user.Username,
                    user.Email,
                    user.Role,
                    user.LastLogin,
                    user.IsActive,
                    user.CreatedAt
                };

                return AuthResult.SuccessResult(response, "User retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving current user");
                return AuthResult.FailureResult("An error occurred while retrieving user information");
            }
        }
    }
}