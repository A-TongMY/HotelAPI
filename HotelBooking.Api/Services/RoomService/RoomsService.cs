using HotelBooking.Api.Data;
using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Api.Services.RoomService;

public interface IRoomsService
{
    Task<List<RoomResponse>> GetAllAsync();
    Task<RoomResponse?> GetByIdAsync(Guid id);
    Task<List<RoomResponse>> GetAvailableAsync(RoomAvailabilityQuery queryRequest);
    Task<List<RoomTypeResponse>> GetRoomTypesAsync();
    Task<RoomResponse> CreateAsync(CreateRoomRequest req);
    Task<RoomResponse?> UpdateAsync(Guid id, UpdateRoomRequest req);
    Task<bool> DeleteAsync(Guid id);
}

public class RoomsService(AppDbContext db) : IRoomsService
{
    public async Task<List<RoomResponse>> GetAllAsync() =>
        await db.Rooms
            .Include(r => r.RoomType)
            .OrderBy(r => r.RoomNumber)
            .Select(r => ToResponse(r))
            .ToListAsync();

    public async Task<RoomResponse?> GetByIdAsync(Guid id) =>
        await db.Rooms
            .Include(r => r.RoomType)
            .Where(r => r.Id == id)
            .Select(r => ToResponse(r))
            .FirstOrDefaultAsync();

    public async Task<List<RoomResponse>> GetAvailableAsync(RoomAvailabilityQuery queryRequest)
    {
        // A room is unavailable if it has a reservation that overlaps the requested dates
        var bookedRoomIds = await db.Reservations
            .Where(r =>
                r.Status != ReservationStatus.Cancelled &&
                r.Status != ReservationStatus.CheckedOut &&
                r.CheckInDate < queryRequest.CheckOutDate &&
                r.CheckOutDate > queryRequest.CheckInDate)
            .Select(r => r.RoomId)
            .Distinct()
            .ToListAsync();

        var query = db.Rooms
            .Include(r => r.RoomType)
            .Where(r =>
                r.Status == RoomStatus.Available &&
                !bookedRoomIds.Contains(r.Id));

        if (queryRequest.RoomTypeId.HasValue)
            query = query.Where(r => r.RoomTypeId == queryRequest.RoomTypeId.Value);

        return await query
            .OrderBy(r => r.PricePerNight)
            .Select(r => ToResponse(r))
            .ToListAsync();
    }

    public async Task<List<RoomTypeResponse>> GetRoomTypesAsync() =>
        await db.RoomTypes
            .OrderBy(t => t.Name)
            .Select(t => new RoomTypeResponse(t.Id, t.Name, t.Description, t.Capacity, t.MaxAdults))
            .ToListAsync();

    public async Task<RoomResponse> CreateAsync(CreateRoomRequest req)
    {
        var room = new Room
        {
            RoomNumber    = req.RoomNumber,
            RoomTypeId    = req.RoomTypeId,
            PricePerNight = req.PricePerNight,
            Floor         = req.Floor,
            Amenities     = req.Amenities,
        };
        db.Rooms.Add(room);
        await db.SaveChangesAsync();

        await db.Entry(room).Reference(r => r.RoomType).LoadAsync();
        return ToResponse(room);
    }

    public async Task<RoomResponse?> UpdateAsync(Guid id, UpdateRoomRequest req)
    {
        var room = await db.Rooms.Include(r => r.RoomType).FirstOrDefaultAsync(r => r.Id == id);
        if (room is null) return null;

        if (req.RoomNumber is not null)  room.RoomNumber    = req.RoomNumber;
        if (req.RoomTypeId is not null)  room.RoomTypeId    = req.RoomTypeId.Value;
        if (req.PricePerNight is not null) room.PricePerNight = req.PricePerNight.Value;
        if (req.Floor is not null)       room.Floor         = req.Floor.Value;
        if (req.Amenities is not null)   room.Amenities     = req.Amenities;
        if (req.Status is not null && Enum.TryParse<RoomStatus>(req.Status, true, out var status))
            room.Status = status;

        await db.SaveChangesAsync();
        await db.Entry(room).Reference(r => r.RoomType).LoadAsync();
        return ToResponse(room);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var room = await db.Rooms.FindAsync(id);
        if (room is null) return false;

        db.Rooms.Remove(room);
        await db.SaveChangesAsync();
        return true;
    }

    private static RoomResponse ToResponse(Room r) => new(
        r.Id,
        r.RoomNumber,
        r.RoomTypeId,
        r.RoomType is null ? null : new RoomTypeResponse(
            r.RoomType.Id,
            r.RoomType.Name,
            r.RoomType.Description,
            r.RoomType.Capacity,
            r.RoomType.MaxAdults),
        r.PricePerNight,
        r.Status.ToString().ToLower(),
        r.Floor,
        r.Amenities
    );
}
