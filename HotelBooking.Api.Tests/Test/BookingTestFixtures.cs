using HotelBooking.Api.Entities;
using HotelBooking.Api.HotelBooking.Api.Tests.Test;
using HotelBooking.Api.DTOs;
using System;
using System.Collections.Generic;

namespace HotelBooking.Api.Tests.Fixtures
{
    /// <summary>
    /// Test fixtures for reservation/booking related tests
    /// </summary>
    public static class BookingTestFixtures
    {
        public static class RoomTypes
        {
            public static readonly Guid StandardId = new Guid("11111111-0000-0000-0000-000000000001");
            public static readonly Guid DeluxeId = new Guid("11111111-0000-0000-0000-000000000002");
            public static readonly Guid SuiteId = new Guid("11111111-0000-0000-0000-000000000003");

            public static RoomType CreateStandardRoomType() => new()
            {
                Id = StandardId,
                Name = "Standard",
                Description = "Comfortable room with essential amenities.",
                Capacity = 2,
                MaxAdults = 2
            };

            public static RoomType CreateDeluxeRoomType() => new()
            {
                Id = DeluxeId,
                Name = "Deluxe",
                Description = "Spacious room with premium furnishings and city view.",
                Capacity = 2,
                MaxAdults = 3
            };

            public static RoomType CreateSuiteRoomType() => new()
            {
                Id = SuiteId,
                Name = "Suite",
                Description = "Luxurious suite with separate living area and panoramic view.",
                Capacity = 4,
                MaxAdults = 4
            };

            public static RoomTypeResponse CreateStandardRoomTypeResponse() => new(
                StandardId,
                "Standard",
                "Comfortable room with essential amenities.",
                2,
                2
            );

            public static RoomTypeResponse CreateDeluxeRoomTypeResponse() => new(
                DeluxeId,
                "Deluxe",
                "Spacious room with premium furnishings and city view.",
                2,
                3
            );

            public static RoomTypeResponse CreateSuiteRoomTypeResponse() => new(
                SuiteId,
                "Suite",
                "Luxurious suite with separate living area and panoramic view.",
                4,
                4
            );
        }

        public static class Rooms
        {
            public static readonly Guid Room101Id = Guid.NewGuid();
            public static readonly Guid Room102Id = Guid.NewGuid();
            public static readonly Guid Room201Id = Guid.NewGuid();
            public static readonly Guid Room202Id = Guid.NewGuid();
            public static readonly Guid Room301Id = Guid.NewGuid();

            public static Room CreateAvailableRoom(string roomNumber = "101", double pricePerNight = 280)
            {
                return new()
                {
                    Id = Room101Id,
                    RoomNumber = roomNumber,
                    RoomTypeId = RoomTypes.StandardId,
                    Floor = 1,
                    PricePerNight = pricePerNight,
                    Status = RoomStatus.Available,
                    Amenities = new List<string> { "WiFi", "Air Conditioning", "TV" }
                };
            }

            public static RoomResponse CreateAvailableRoomResponse(string roomNumber = "101", double pricePerNight = 280)
            {
                return new(
                    Room101Id,
                    roomNumber,
                    RoomTypes.StandardId,
                    RoomTypes.CreateStandardRoomTypeResponse(),
                    pricePerNight,
                    RoomStatus.Available.ToString(),
                    1,
                    new List<string> { "WiFi", "Air Conditioning", "TV" }
                );
            }

            public static Room CreateOccupiedRoom(string roomNumber = "102") => new()
            {
                Id = Room102Id,
                RoomNumber = roomNumber,
                RoomTypeId = RoomTypes.StandardId,
                Floor = 1,
                PricePerNight = 280,
                Status = RoomStatus.Occupied,
                Amenities = new List<string> { "WiFi", "Air Conditioning", "TV" }
            };

            public static RoomResponse CreateOccupiedRoomResponse(string roomNumber = "102") => new(
                Room102Id,
                roomNumber,
                RoomTypes.StandardId,
                RoomTypes.CreateStandardRoomTypeResponse(),
                280,
                RoomStatus.Occupied.ToString(),
                1,
                new List<string> { "WiFi", "Air Conditioning", "TV" }
            );

            public static Room CreateMaintenanceRoom(string roomNumber = "103") => new()
            {
                Id = Guid.NewGuid(),
                RoomNumber = roomNumber,
                RoomTypeId = RoomTypes.StandardId,
                Floor = 1,
                PricePerNight = 280,
                Status = RoomStatus.Maintenance,
                Amenities = new List<string> { "WiFi", "Air Conditioning", "TV" }
            };

            public static RoomResponse CreateMaintenanceRoomResponse(string roomNumber = "103") => new(
                Guid.NewGuid(),
                roomNumber,
                RoomTypes.StandardId,
                RoomTypes.CreateStandardRoomTypeResponse(),
                280,
                RoomStatus.Maintenance.ToString(),
                1,
                new List<string> { "WiFi", "Air Conditioning", "TV" }
            );

            public static Room CreateDeluxeRoom(string roomNumber = "201") => new()
            {
                Id = Room201Id,
                RoomNumber = roomNumber,
                RoomTypeId = RoomTypes.DeluxeId,
                Floor = 2,
                PricePerNight = 450,
                Status = RoomStatus.Available,
                Amenities = new List<string> { "WiFi", "Air Conditioning", "TV", "Mini Bar", "City View" }
            };

            public static RoomResponse CreateDeluxeRoomResponse(string roomNumber = "201") => new(
                Room201Id,
                roomNumber,
                RoomTypes.DeluxeId,
                RoomTypes.CreateDeluxeRoomTypeResponse(),
                450,
                RoomStatus.Available.ToString(),
                2,
                new List<string> { "WiFi", "Air Conditioning", "TV", "Mini Bar", "City View" }
            );

            public static Room CreateSuiteRoom(string roomNumber = "301") => new()
            {
                Id = Room301Id,
                RoomNumber = roomNumber,
                RoomTypeId = RoomTypes.SuiteId,
                Floor = 3,
                PricePerNight = 880,
                Status = RoomStatus.Available,
                Amenities = new List<string> { "WiFi", "Air Conditioning", "TV", "Mini Bar", "Jacuzzi", "Panoramic View", "Living Room" }
            };

            public static RoomResponse CreateSuiteRoomResponse(string roomNumber = "301") => new(
                Room301Id,
                roomNumber,
                RoomTypes.SuiteId,
                RoomTypes.CreateSuiteRoomTypeResponse(),
                880,
                RoomStatus.Available.ToString(),
                3,
                new List<string> { "WiFi", "Air Conditioning", "TV", "Mini Bar", "Jacuzzi", "Panoramic View", "Living Room" }
            );
        }

        public static class Guests
        {
            public static readonly Guid GuestId = Guid.NewGuid();
            public static readonly Guid AuthUserId = TestFixtures.Users.UserId;

            public static Guest CreateGuest(string fullName = "John Doe", string email = "john@example.com") => new()
            {
                Id = GuestId,
                AuthUserId = AuthUserId,
                FullName = fullName,
                Email = email,
                Phone = "+1234567890",
                CreatedAt = DateTime.UtcNow
            };

            public static GuestResponse CreateGuestResponse(
                string fullName = "John Doe",
                string email = "john@example.com",
                string? phone = "+1234567890",
                string? nationality = null,
                string? icOrPassport = null) => new(
                    Id: GuestId,
                    AuthUserId: AuthUserId,
                    FullName: fullName,
                    Email: email,
                    Phone: phone,
                    Nationality: nationality,
                    IcOrPassport: icOrPassport
                );
        }

        public static class Reservations
        {
            public static Reservation CreateValidReservation(
                Guid? guestId = null,
                Guid? roomId = null,
                DateTime? CheckInDateTime = null,
                DateTime? CheckOutDateTime = null,
                ReservationStatus status = ReservationStatus.Confirmed)
            {
                guestId ??= Guests.GuestId;
                roomId ??= Rooms.Room101Id;

                DateTime UTCNow = DateTime.UtcNow;

                CheckInDateTime ??= UTCNow.AddDays(1);
                CheckOutDateTime ??= UTCNow.AddDays(3);

                DateOnly CheckInDate = DateOnly.FromDateTime(CheckInDateTime.Value);
                DateOnly CheckOutDate = DateOnly.FromDateTime(CheckInDateTime.Value);

                var numberOfNights = CheckOutDate.DayNumber - CheckInDate.DayNumber;
                var pricePerNight = 280;
                var totalPrice = numberOfNights * pricePerNight;

                return new()
                {
                    Id = Guid.NewGuid(),
                    GuestId = guestId.Value,
                    RoomId = roomId.Value,
                    CheckInDate = CheckInDate,
                    CheckOutDate = CheckOutDate,
                    NumberOfGuests = 2,
                    TotalPrice = totalPrice,
                    Status = status,
                    Notes = "Late CheckOutDate if possible",
                    CreatedAt = DateTime.UtcNow
                };
            }

            public static ReservationResponse CreateValidReservationResponse(
                Guid? reservationId = null,
                Guid? guestId = null,
                Guid? roomId = null,
                DateTime? CheckInDateTime = null,
                DateTime? CheckOutDateTime = null,
                string status = "Confirmed")
            {
                reservationId ??= Guid.NewGuid();
                guestId ??= Guests.GuestId;
                roomId ??= Rooms.Room101Id;

                DateTime UTCNow = DateTime.UtcNow;

                CheckInDateTime ??= UTCNow.AddDays(1);
                CheckOutDateTime ??= UTCNow.AddDays(3);

                DateOnly CheckInDate = DateOnly.FromDateTime(CheckInDateTime.Value);
                DateOnly CheckOutDate = DateOnly.FromDateTime(CheckOutDateTime.Value);

                var numberOfNights = CheckOutDate.DayNumber - CheckInDate.DayNumber;
                var pricePerNight = 280;
                var totalPrice = numberOfNights * pricePerNight;

                return new(
                    Id: reservationId.Value,
                    RoomId: roomId.Value,
                    GuestId: guestId.Value,
                    CheckInDate: CheckInDate,
                    CheckOutDate: CheckOutDate,
                    Status: status,
                    TotalPrice: totalPrice,
                    Notes: "Late CheckOutDate if possible",
                    CreatedAt: DateTime.UtcNow.ToString("O"),
                    RoomNumber: "101",
                    RoomTypeName: "Standard",
                    GuestName: "John Doe",
                    GuestEmail: "john@example.com"
                );
            }

            public static Reservation CreateCancelledReservation() => new()
            {
                Id = Guid.NewGuid(),
                GuestId = Guests.GuestId,
                RoomId = Rooms.Room102Id,
                CheckInDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
                CheckOutDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3)),
                NumberOfGuests = 2,
                TotalPrice = 560,
                Status = ReservationStatus.Cancelled,
                CreatedAt = DateTime.UtcNow
            };

            public static ReservationResponse CreateCancelledReservationResponse() => new(
                Id: Guid.NewGuid(),
                RoomId: Rooms.Room102Id,
                GuestId: Guests.GuestId,
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3)),
                Status: "Cancelled",
                TotalPrice: 560,
                Notes: null,
                CreatedAt: DateTime.UtcNow.ToString("O"),
                RoomNumber: "102",
                RoomTypeName: "Standard",
                GuestName: "John Doe",
                GuestEmail: "john@example.com"
            );

            public static Reservation CreateCheckedInReservation() => new()
            {
                Id = Guid.NewGuid(),
                GuestId = Guests.GuestId,
                RoomId = Rooms.Room102Id,
                CheckInDate = DateOnly.FromDayNumber(-1),
                CheckOutDate = DateOnly.FromDayNumber(2),
                NumberOfGuests = 2,
                TotalPrice = 840,
                Status = ReservationStatus.CheckedIn,
                CreatedAt = DateTime.UtcNow
            };

            public static ReservationResponse CreateCheckedInReservationResponse() => new(
                Id: Guid.NewGuid(),
                RoomId: Rooms.Room102Id,
                GuestId: Guests.GuestId,
                CheckInDate: DateOnly.FromDayNumber(-1),
                CheckOutDate: DateOnly.FromDayNumber(2),
                Status: "CheckedIn",
                TotalPrice: 840,
                Notes: null,
                CreatedAt: DateTime.UtcNow.ToString("O"),
                RoomNumber: "102",
                RoomTypeName: "Standard",
                GuestName: "John Doe",
                GuestEmail: "john@example.com"
            );
        }

        public static class CreateReservationRequests
        {
            public static CreateReservationRequest CreateValidRequest(
                Guid? roomId = null,
                DateTime? CheckInDate = null,
                DateTime? CheckOutDate = null) => new(
                    RoomId: roomId ?? Rooms.Room101Id,
                    CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                    CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
                    NumberOfGuests: 2,
                    Notes: "Late CheckOutDate if possible"
                );

            public static CreateReservationRequest CreatePastDateRequest() => new(
                RoomId: Rooms.Room101Id,
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3)),
                NumberOfGuests: 2,
                Notes: null
            );

            public static CreateReservationRequest CreateInvalidDateRangeRequest() => new(
                RoomId: Rooms.Room101Id,
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                NumberOfGuests: 2,
                Notes: null
            );

            public static CreateReservationRequest CreateExcessiveGuestsRequest() => new(
                RoomId: Rooms.Room101Id,
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
                NumberOfGuests: 10,
                Notes: null
            );

            public static CreateReservationRequest CreateSameDayCheckInDateOutRequest() => new(
                RoomId: Rooms.Room101Id,
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                NumberOfGuests: 2,
                Notes: null
            );
        }

        public static class UpdateReservationRequests
        {
            public static UpdateReservationRequest CreateValidUpdateRequest(
                DateTime? CheckInDate = null,
                DateTime? CheckOutDate = null,
                string status = "Confirmed") => new(
                    CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),
                    CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4)),
                    Status: status,
                    Notes: "Early CheckOutDate preferred"
                );

            public static UpdateReservationRequest CreateCancellationRequest() => new(
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(4)),
                Status: "Cancelled",
                Notes: "Guest cancelled reservation"
            );

            public static UpdateReservationRequest CreateCheckInDateRequest() => new(
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
                Status: "CheckedIn",
                Notes: null
            );

            public static UpdateReservationRequest CreateInvalidDateUpdateRequest() => new(
                CheckInDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
                CheckOutDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
                Status: "Confirmed",
                Notes: null
            );
        }
    }
}