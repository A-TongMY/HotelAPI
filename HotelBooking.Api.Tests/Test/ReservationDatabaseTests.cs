using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using HotelBooking.Api.Data;
using HotelBooking.Api.Entities;
using HotelBooking.Api.Services.ReservationService;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HotelBooking.Api.Tests.Repositories
{
    // Simplified database-backed tests targeting the repository workflow:
    // - Happy path: create reservation and read it back with includes
    // - Behaviour check: overlap detection
    public class ReservationDatabaseTests : IAsyncLifetime
    {
        private AppDbContext _context = null!;
        private IReservationRepository _repository = null!;

        public async Task InitializeAsync()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            await _context.Database.EnsureCreatedAsync();

            _repository = new ReservationRepository(_context);
        }

        public async Task DisposeAsync()
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.DisposeAsync();
        }

        [Fact]
        public async Task CreateReservation_HappyPath_CanCreateAndRetrieve()
        {
            // Arrange - create room type, room and guest
            var roomType = new RoomType
            {
                Id = Guid.NewGuid(),
                Name = "Standard",
                Capacity = 2,
                MaxAdults = 2
            };
            var room = new Room
            {
                Id = Guid.NewGuid(),
                RoomNumber = "101",
                RoomTypeId = roomType.Id,
                Floor = 1,
                PricePerNight = 280,
                Status = RoomStatus.Available
            };
            var guest = new Guest
            {
                Id = Guid.NewGuid(),
                AuthUserId = Guid.NewGuid(),
                FullName = "Test Guest",
                Email = "guest@example.com",
                CreatedAt = DateTime.UtcNow
            };

            _context.RoomTypes.Add(roomType);
            _context.Rooms.Add(room);
            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();

            var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
            var checkOut = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4)); // 3 nights
            var nights = checkOut.DayNumber - checkIn.DayNumber;

            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                RoomId = room.Id,
                GuestId = guest.Id,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                NumberOfGuests = 2,
                TotalPrice = room.PricePerNight * nights,
                Status = ReservationStatus.Confirmed,
                CreatedAt = DateTime.UtcNow
            };

            // Act
            var created = await _repository.CreateAsync(reservation);
            var fetched = await _repository.GetByIdWithIncludesAsync(created.Id);

            // Assert
            fetched.Should().NotBeNull();
            fetched!.Id.Should().Be(created.Id);
            fetched.RoomId.Should().Be(room.Id);
            fetched.GuestId.Should().Be(guest.Id);
            fetched.TotalPrice.Should().Be(room.PricePerNight * nights);
            fetched.Room.Should().NotBeNull();
            fetched.Guest.Should().NotBeNull();
        }

        [Fact]
        public async Task HasOverlapAsync_WhenOverlappingReservationExists_ReturnsTrue()
        {
            // Arrange - create room, guest and an existing reservation
            var room = new Room
            {
                Id = Guid.NewGuid(),
                RoomNumber = "201",
                RoomTypeId = Guid.NewGuid(),
                Floor = 2,
                PricePerNight = 350,
                Status = RoomStatus.Available
            };
            var guest = new Guest
            {
                Id = Guid.NewGuid(),
                AuthUserId = Guid.NewGuid(),
                FullName = "Overlap Guest",
                Email = "overlap@example.com",
                CreatedAt = DateTime.UtcNow
            };

            _context.Rooms.Add(room);
            _context.Guests.Add(guest);

            var existingCheckIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5));
            var existingCheckOut = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(8));

            var existingReservation = new Reservation
            {
                Id = Guid.NewGuid(),
                RoomId = room.Id,
                GuestId = guest.Id,
                CheckInDate = existingCheckIn,
                CheckOutDate = existingCheckOut,
                NumberOfGuests = 1,
                TotalPrice = room.PricePerNight * (existingCheckOut.DayNumber - existingCheckIn.DayNumber),
                Status = ReservationStatus.Confirmed,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reservations.Add(existingReservation);
            await _context.SaveChangesAsync();

            // Overlap window that intersects existing reservation
            var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(6));
            var checkOut = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(9));

            // Act
            var hasOverlap = await _repository.HasOverlapAsync(room.Id, checkIn, checkOut);

            // Assert
            hasOverlap.Should().BeTrue();
        }
    }
}