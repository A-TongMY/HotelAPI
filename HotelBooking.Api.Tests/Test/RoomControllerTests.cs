using Xunit;
using Moq;
using FluentAssertions;
using HotelBooking.Api.Controllers;
using HotelBooking.Api.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using HotelBooking.Api.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBooking.Api.DTOs;
using HotelBooking.Api.Services.RoomService;

namespace HotelBooking.Api.Tests.Controllers
{
    public class RoomsControllerTests
    {
        private Mock<IRoomsService> MockRoomsService { get; }

        public RoomsControllerTests()
        {
            MockRoomsService = new Mock<IRoomsService>();
        }

        private RoomsController CreateController()
        {
            return new RoomsController(MockRoomsService.Object);
        }

        #region Get All Rooms Tests

        [Fact]
        public async Task GetAllRooms_ShouldReturnAllRooms()
        {
            // Arrange
            var rooms = new List<RoomResponse>
            {
                BookingTestFixtures.Rooms.CreateAvailableRoomResponse("101"),
                BookingTestFixtures.Rooms.CreateDeluxeRoomResponse("201"),
                BookingTestFixtures.Rooms.CreateSuiteRoomResponse("301")
            };

            MockRoomsService
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(rooms);

            var controller = CreateController();

            // Act
            var result = await controller.GetAll();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            ((List<RoomResponse>)okResult.Value).Should().HaveCount(3);
        }

        #endregion

        #region Get Room By ID Tests

        [Fact]
        public async Task GetRoomById_WithValidId_ShouldReturnRoom()
        {
            // Arrange
            var room = BookingTestFixtures.Rooms.CreateAvailableRoomResponse();

            MockRoomsService
                .Setup(x => x.GetByIdAsync(room.Id))
                .ReturnsAsync(room);

            var controller = CreateController();

            // Act
            var result = await controller.GetById(room.Id);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            ((RoomResponse)okResult.Value).RoomNumber.Should().Be("101");
        }

        [Fact]
        public async Task GetRoomById_WithNonExistentId_ShouldReturnNotFound()
        {
            // Arrange
            var roomId = Guid.NewGuid();

            MockRoomsService
                .Setup(x => x.GetByIdAsync(roomId))
                .ReturnsAsync((RoomResponse)null);

            var controller = CreateController();

            // Act
            var result = await controller.GetById(roomId);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Get Available Rooms Tests

        [Fact]
        public async Task GetAvailableRooms_WithValidDateRange_ShouldReturnAvailableRooms()
        {
            // Arrange
            var availableRooms = new List<RoomResponse>
            {
                BookingTestFixtures.Rooms.CreateAvailableRoomResponse("101"),
                BookingTestFixtures.Rooms.CreateDeluxeRoomResponse("201")
            };

            var checkInDate = DateOnly.FromDayNumber(1);
            var checkOutDate = DateOnly.FromDayNumber(3);

            MockRoomsService
                .Setup(x => x.GetAvailableAsync(new RoomAvailabilityQuery(checkInDate, checkOutDate, null)))
                .ReturnsAsync(availableRooms);

            var controller = CreateController();

            // Act
            var result = await controller.GetAvailable(checkInDate.ToString("yyyy-MM-dd"), checkOutDate.ToString("yyyy-MM-dd"), It.IsAny<Guid?>());

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            ((List<RoomResponse>)okResult.Value).Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAvailableRooms_WithInvalidDateRange_ShouldReturnBadRequest()
        {
            // Arrange
            var checkInDate = DateTime.UtcNow.AddDays(5).Date;
            var checkOutDate = DateTime.UtcNow.AddDays(1).Date;

            var controller = CreateController();

            // Act
            var result = await controller.GetAvailable(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Guid?>());

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion
    }
}