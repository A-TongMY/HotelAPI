using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using System;

namespace HotelBooking.Api.HotelBooking.Api.Tests.Test
{
    /// <summary>
    /// Central location for test data and fixtures
    /// </summary>
    public static class TestFixtures
    {
        public static class Users
        {
            public static readonly Guid AdminId = new Guid("11111111-0000-0000-0000-000000000011");
            public static readonly Guid UserId = new Guid("22222222-0000-0000-0000-000000000022");
            public static readonly Guid NonExistentUserId = new Guid("99999999-0000-0000-0000-000000000099");

            public static User CreateAdminUser() => new()
            {
                Id = AdminId,
                Username = "admin",
                Email = "admin@hotel.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                LastLogin = DateTime.UtcNow
            };

            public static User CreateRegularUser() => new()
            {
                Id = UserId,
                Username = "testuser",
                Email = "testuser@hotel.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                LastLogin = DateTime.UtcNow.AddHours(-2)
            };

            public static User CreateInactiveUser() => new()
            {
                Id = new Guid("33333333-0000-0000-0000-000000000033"),
                Username = "inactiveuser",
                Email = "inactive@hotel.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = "User",
                IsActive = false,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                LastLogin = null
            };
        }

        public static class LoginRequests
        {
            public static LoginRequest CreateValidRequest() => new()
            {
                Username = "admin",
                Password = "admin123"
            };

            public static LoginRequest CreateInvalidPasswordRequest() => new()
            {
                Username = "admin",
                Password = "wrongpassword"
            };

            public static LoginRequest CreateNonExistentUserRequest() => new()
            {
                Username = "nonexistent",
                Password = "password123"
            };
        }

        public static class SignupRequests
        {
            public static SignupRequest CreateValidRequest() => new()
            {
                Username = "newuser",
                Email = "newuser@hotel.com",
                Password = "NewPassword123!"
            };

            public static SignupRequest CreateDuplicateUsernameRequest() => new()
            {
                Username = "admin",
                Email = "different@hotel.com",
                Password = "Password123!"
            };

            public static SignupRequest CreateDuplicateEmailRequest() => new()
            {
                Username = "differentuser",
                Email = "admin@hotel.com",
                Password = "Password123!"
            };

            public static SignupRequest CreateMismatchPasswordRequest() => new()
            {
                Username = "newuser",
                Email = "newuser@hotel.com",
                Password = "Password123!"
            };
        }
    }
}