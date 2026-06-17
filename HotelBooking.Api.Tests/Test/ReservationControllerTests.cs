using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Xunit;
using Moq;
using FluentAssertions;
using HotelBooking.Api.Services.ReservationService;
using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using HotelBooking.Api.GuestService;
using HotelBooking.Api.Services.RoomService;

namespace HotelBooking.Api.Tests.Controllers
{
    public class ReservationControllerTests
    {
        private readonly Mock<IReservationRepository> _repo = new();
        private readonly Mock<IGuestsService> _guests = new();
        private readonly Mock<IRoomsService> _rooms = new();

        private ReservationsService CreateService() =>
            new ReservationsService(_repo.Object, _guests.Object, _rooms.Object);

        [Fact]
        public async Task CreateReservation_ReturnsCreatedReservation()
        {
            // Arrange
            var service = CreateService();

            var authUserId = Guid.NewGuid();
            var guestId = Guid.NewGuid();
            var roomId = Guid.NewGuid();

            var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
            var checkOut = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4)); // 3 nights

            var req = new CreateReservationRequest(
                RoomId: roomId,
                CheckInDate: checkIn,
                CheckOutDate: checkOut,
                NumberOfGuests: 2,
                Notes: "Please provide a crib"
            );

            _guests.Setup(x => x.GetByAuthUserIdAsync(authUserId))
                   .ReturnsAsync(new GuestResponse(guestId, authUserId, "John Doe", "john@example.com", "+123", null, null));

            _rooms.Setup(x => x.GetByIdAsync(roomId))
                  .ReturnsAsync(new RoomResponse(roomId, "101", Guid.NewGuid(), null, 280, RoomStatus.Available.ToString(), 1, new List<string>()));

            _repo.Setup(x => x.HasOverlapAsync(roomId, checkIn, checkOut))
                 .ReturnsAsync(false);

            Reservation? createdReservation = null;

            _repo.Setup(x => x.CreateAsync(It.IsAny<Reservation>()))
                 .ReturnsAsync((Reservation r) =>
                 {
                     r.Id = Guid.NewGuid();
                     r.CreatedAt = DateTime.UtcNow;
                     // populate navigation props if your ToResponse expects them
                     r.Room = new Room { Id = r.RoomId, RoomNumber = "101", PricePerNight = 280, RoomType = new RoomType { Name = "Standard" } };
                     r.Guest = new Guest { Id = r.GuestId, FullName = "John Doe", Email = "john@example.com" };
                     createdReservation = r;
                     return r;
                 });

            _repo.Setup(x => x.GetByIdWithIncludesAsync(It.IsAny<Guid>()))
                 .ReturnsAsync((Guid id) => id == createdReservation?.Id ? createdReservation : null);

            // Act
            var (result, error) = await service.CreateAsync(authUserId, req);

            // Assert
            error.Should().BeNull();
            result.Should().NotBeNull();
            var expectedNights = checkOut.DayNumber - checkIn.DayNumber;
            result!.TotalPrice.Should().Be(280 * expectedNights);
            result.RoomId.Should().Be(roomId);
            result.GuestId.Should().Be(guestId);
        }

        [Fact]
        public async Task CreateReservation_InvalidDates_ReturnsError()
        {
            // Arrange
            var service = CreateService();
            var authUserId = Guid.NewGuid();
            var roomId = Guid.NewGuid();

            var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5));
            var checkOut = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)); // checkout before checkin

            var req = new CreateReservationRequest(roomId, checkIn, checkOut, 1, null);

            // Act
            var (result, error) = await service.CreateAsync(authUserId, req);

            // Assert
            result.Should().BeNull();
            error.Should().NotBeNull();
            error.Should().Contain("Check-out must be after check-in");
        }

        [Fact]
        public async Task CreateReservation_OverlappingDates_ReturnsError()
        {
            // Arrange
            var service = CreateService();
            var authUserId = Guid.NewGuid();
            var guestId = Guid.NewGuid();
            var roomId = Guid.NewGuid();

            var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
            var checkOut = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2));

            var req = new CreateReservationRequest(roomId, checkIn, checkOut, 1, null);

            _guests.Setup(x => x.GetByAuthUserIdAsync(authUserId))
                   .ReturnsAsync(new GuestResponse(guestId, authUserId, "John Doe", "john@example.com", null, null, null));

            _rooms.Setup(x => x.GetByIdAsync(roomId))
                  .ReturnsAsync(new RoomResponse(roomId, "101", Guid.NewGuid(), null, 280, RoomStatus.Available.ToString(), 1, new List<string>()));

            _repo.Setup(x => x.HasOverlapAsync(roomId, checkIn, checkOut))
                 .ReturnsAsync(true);

            // Act
            var (result, error) = await service.CreateAsync(authUserId, req);

            // Assert
            result.Should().BeNull();
            error.Should().NotBeNull();
            error.Should().Contain("already booked");
        }
    }
}