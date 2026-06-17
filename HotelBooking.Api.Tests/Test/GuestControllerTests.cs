using Xunit;
using Moq;
using FluentAssertions;
using HotelBooking.Api.Controllers;
using HotelBooking.Api.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HotelBooking.Api.HotelBooking.Api.Tests.Test;
using HotelBooking.Api.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using HotelBooking.Api.GuestService;

namespace HotelBooking.Api.Tests.Controllers
{
    public class GuestsControllerTests
    {
        private Mock<IGuestsService> MockGuestsService { get; }

        public GuestsControllerTests()
        {
            MockGuestsService = new Mock<IGuestsService>();
        }

        private GuestsController CreateController()
        {
            return new GuestsController(MockGuestsService.Object);
        }

        private void SetupAuthenticatedUser(GuestsController controller, Guid userId)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
            };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var principal = new ClaimsPrincipal(identity);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        #region Get My Profile Tests

        [Fact]
        public async Task GetMyProfile_WithValidUser_ShouldReturnGuestProfile()
        {
            // Arrange
            var userId = TestFixtures.Users.UserId;
            var guest = BookingTestFixtures.Guests.CreateGuestResponse();

            MockGuestsService
                .Setup(x => x.GetOrCreateAsync(userId, It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(guest);

            var controller = CreateController();
            SetupAuthenticatedUser(controller, userId);

            // Act
            var result = await controller.GetMe();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            ((GuestResponse)okResult.Value).FullName.Should().Be("John Doe");
        }

        [Fact]
        public async Task GetMyProfile_WithNonExistentUser_ShouldReturnNotFound()
        {
            // Arrange
            var userId = TestFixtures.Users.UserId;

            MockGuestsService
                .Setup(x => x.GetByAuthUserIdAsync(userId))
                .ReturnsAsync((GuestResponse)null);

            var controller = CreateController();
            SetupAuthenticatedUser(controller, userId);

            // Act
            var result = await controller.GetMe();

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region Update Profile Tests

        [Fact]
        public async Task UpdateProfile_WithValidData_ShouldReturnUpdatedGuest()
        {
            // Arrange
            var userId = TestFixtures.Users.UserId;
            var guest = BookingTestFixtures.Guests.CreateGuestResponse();
            var updateDto = new UpdateGuestRequest(
                "Jane Doe",
                "+9876543210",
                "Canadian",
                "B9876543"
            );

            var updatedGuest = new GuestResponse
            (
                guest.Id,
                guest.AuthUserId,
                updateDto.FullName,
                guest.Email,
                updateDto.Phone,
                updateDto.Nationality,
                updateDto.IcOrPassport
            );

            MockGuestsService
                .Setup(x => x.GetByAuthUserIdAsync(userId))
                .ReturnsAsync(guest);

            MockGuestsService
                .Setup(x => x.UpdateAsync(guest.AuthUserId, updateDto))
                .ReturnsAsync(updatedGuest);

            var controller = CreateController();
            SetupAuthenticatedUser(controller, userId);

            // Act
            var result = await controller.UpdateMe(updateDto);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            ((GuestResponse)okResult.Value).FullName.Should().Be("Jane Doe");

            MockGuestsService.Verify(
                x => x.UpdateAsync(guest.AuthUserId, updateDto),
                Times.Once
            );
        }

        #endregion
    }
}