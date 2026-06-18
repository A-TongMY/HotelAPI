using HotelBooking.Api.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelBooking.Api.Services.ReservationService;

public interface IReservationRepository
{
    Task<List<Reservation>> GetAllAsync();
    Task<Reservation?> GetByIdAsync(Guid id);
    Task<Reservation?> GetByIdWithIncludesAsync(Guid id);
    Task<List<Reservation>> GetByGuestIdAsync(Guid guestId);
    Task<bool> HasOverlapAsync(Guid roomId, DateOnly checkIn, DateOnly checkOut);
    Task<(Reservation? Reservation, string? Error)> CreateAsync(Reservation reservation);
    Task<Reservation?> UpdateAsync(Reservation reservation);
    Task<Reservation?> DeleteAsync(Guid id);
}