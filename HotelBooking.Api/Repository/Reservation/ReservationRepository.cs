using HotelBooking.Api.Data;
using HotelBooking.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Api.Services.ReservationService;

public class ReservationRepository(AppDbContext db) : IReservationRepository
{
    public async Task<List<Reservation>> GetAllAsync() =>
        await db.Reservations
            .Include(r => r.Room).ThenInclude(r => r!.RoomType)
            .Include(r => r.Guest)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<Reservation?> GetByIdAsync(Guid id) =>
        await db.Reservations.FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Reservation?> GetByIdWithIncludesAsync(Guid id) =>
        await db.Reservations
            .Include(r => r.Room).ThenInclude(r => r!.RoomType)
            .Include(r => r.Guest)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<List<Reservation>> GetByGuestIdAsync(Guid guestId) =>
        await db.Reservations
            .Include(r => r.Room).ThenInclude(r => r!.RoomType)
            .Include(r => r.Guest)
            .Where(r => r.GuestId == guestId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<bool> HasOverlapAsync(Guid roomId, DateOnly checkIn, DateOnly checkOut)
    {
        var query = db.Reservations.Where(r =>
            r.RoomId == roomId &&
            r.Status != ReservationStatus.Cancelled &&
            r.Status != ReservationStatus.CheckedOut &&
            r.CheckInDate < checkOut &&
            r.CheckOutDate > checkIn);

        return await query.AnyAsync();
    }
    public async Task<(Reservation? Reservation, string? Error)> CreateAsync(
        Reservation reservation)
    {
        for (int attempt = 0; attempt < 3; attempt++)
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            try
            {
                bool overlaps = await HasOverlapAsync(
                    reservation.RoomId,
                    reservation.CheckInDate,
                    reservation.CheckOutDate);

                if (overlaps)
                {
                    await tx.RollbackAsync();
                    return (null, "Room is already booked for the selected dates.");
                }

                reservation.RowVersion = 0;
                db.Reservations.Add(reservation);
                await db.SaveChangesAsync();
                await tx.CommitAsync();
                return (reservation, null);
            }
            catch (DbUpdateConcurrencyException)
            {
                await tx.RollbackAsync();
                if (attempt == 2)
                    return (null, "Could not confirm booking. Please try again.");
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        return (null, "Booking failed. Please try again.");
    }

    public async Task<Reservation?> UpdateAsync(Reservation reservation)
    {
        var existing = await db.Reservations.FirstOrDefaultAsync(r => r.Id == reservation.Id);
        if (existing is null) return null;

        db.Entry(existing).CurrentValues.SetValues(reservation);

        await db.SaveChangesAsync();
        return existing;
    }

    public async Task<Reservation?> DeleteAsync(Guid id)
    {
        var reservation = await db.Reservations.FirstOrDefaultAsync(r => r.Id == id);
        if (reservation is null) return null;

        db.Reservations.Remove(reservation);
        await db.SaveChangesAsync();
        return reservation;
    }
}