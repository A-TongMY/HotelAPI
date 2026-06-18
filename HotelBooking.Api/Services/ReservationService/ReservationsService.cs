using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using HotelBooking.Api.Extensions;
using HotelBooking.Api.GuestService;
using HotelBooking.Api.Services.RoomService;

namespace HotelBooking.Api.Services.ReservationService;

public class ReservationsService(
    IReservationRepository reservationRepository,
    IGuestsService guestsService,
    IRoomsService roomsService) : IReservationsService
{
    public async Task<List<ReservationResponse>> GetAllAsync()
    {
        var reservations = await reservationRepository.GetAllAsync();
        return reservations.Select(ToResponse).ToList();
    }

    public async Task<List<ReservationResponse>> GetByGuestAsync(Guid authUserId)
    {
        var guest = await guestsService.GetByAuthUserIdAsync(authUserId);
        if (guest is null) return [];

        var reservations = await reservationRepository.GetByGuestIdAsync(guest.Id);
        return reservations.Select(ToResponse).ToList();
    }

    public async Task<ReservationResponse?> GetByIdAsync(Guid id)
    {
        var reservation = await reservationRepository.GetByIdWithIncludesAsync(id);
        return reservation is null ? null : ToResponse(reservation);
    }

    public async Task<(ReservationResponse? Result, string? Error)> CreateAsync(
        Guid authUserId, CreateReservationRequest req)
    {
        var checkIn = req.CheckInDate;
        var checkOut = req.CheckOutDate;
        if (checkOut <= checkIn)
            return (null, "Check-out must be after check-in.");

        if (checkOut == checkIn)
            return (null, "Check-in and check-out cannot be on the same date.");

        if (checkIn < DateOnly.FromDateTime(DateTime.UtcNow))
            return (null, "Check-in cannot be in the past.");

        var guest = await guestsService.GetByAuthUserIdAsync(authUserId);
        if (guest is null)
            return (null, "Guest profile not found. Please complete your profile first.");

        var room = await roomsService.GetByIdAsync(req.RoomId);
        if (room is null)
            return (null, "Room not found.");

        if (!room.Status.EqualIgnoreCase(RoomStatus.Available.ToString()))
            return (null, "Room is not available.");

        var nights = checkOut.DayNumber - checkIn.DayNumber;
        var total = double.Parse(room.PricePerNight.ToString()) * nights;

        var reservation = new Reservation
        {
            RoomId = req.RoomId,
            GuestId = guest.Id,
            CheckInDate = checkIn,
            CheckOutDate = checkOut,
            NumberOfGuests = req.NumberOfGuests,
            TotalPrice = total,
            Notes = req.Notes,
            Status = ReservationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var (created, error) = await reservationRepository.CreateAsync(reservation);
        if (error is not null) return (null, error);

        var result = await GetByIdAsync(created!.Id);
        return (result, null);
    }

    public async Task<ReservationResponse?> UpdateAsync(Guid id, UpdateReservationRequest req)
    {
        var reservation = await reservationRepository.GetByIdAsync(id);
        if (reservation is null) return null;

        if (req.Status is not null && Enum.TryParse<ReservationStatus>(req.Status, true, out var status))
            reservation.Status = status;

        if (req.Notes is not null)
            reservation.Notes = req.Notes;

        await reservationRepository.UpdateAsync(reservation);
        return await GetByIdAsync(id);
    }

    public async Task<ReservationResponse?> SetStatusAsync(Guid id, ReservationStatus status)
    {
        var reservation = await reservationRepository.GetByIdWithIncludesAsync(id);
        if (reservation is null) return null;

        var room = await roomsService.GetByIdAsync(reservation.RoomId);
        if (room is null) return null;

        reservation.Status = status;

        // Keep room status in sync with check-in/out
        if (status == ReservationStatus.CheckedIn)
            await roomsService.UpdateAsync(reservation.RoomId, new UpdateRoomRequest { Status = RoomStatus.Occupied.ToString() });
        else if (status == ReservationStatus.CheckedOut || status == ReservationStatus.Cancelled)
            await roomsService.UpdateAsync(reservation.RoomId, new UpdateRoomRequest { Status = RoomStatus.Available.ToString() });

        await reservationRepository.UpdateAsync(reservation);
        return await GetByIdAsync(id);
    }
    private static ReservationResponse ToResponse(Reservation r) => new(
        r.Id,
        r.RoomId,
        r.GuestId,
        r.CheckInDate,
        r.CheckOutDate,
        r.Status.ToString(),
        r.TotalPrice,
        r.Notes,
        r.CreatedAt.ToString("O"),
        r.Room?.RoomNumber,
        r.Room?.RoomType?.Name,
        r.Guest?.FullName,
        r.Guest?.Email
    );
}