using HotelBooking.Api.Data;
using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Api.GuestService;

public interface IGuestsService
{
    Task<List<GuestResponse>> GetAllAsync();
    Task<GuestResponse?> GetByIdAsync(Guid id);
    Task<GuestResponse?> GetByAuthUserIdAsync(Guid authUserId);
    Task<GuestResponse> GetOrCreateAsync(Guid authUserId, string email, string fullName);
    Task<GuestResponse?> UpdateAsync(Guid authUserId, UpdateGuestRequest req);
}

public class GuestsService(AppDbContext db) : IGuestsService
{
    public async Task<List<GuestResponse>> GetAllAsync() =>
        await db.Guests
            .OrderBy(g => g.FullName)
            .Select(g => ToResponse(g))
            .ToListAsync();

    public async Task<GuestResponse?> GetByIdAsync(Guid id) =>
        await db.Guests.Where(g => g.Id == id).Select(g => ToResponse(g)).FirstOrDefaultAsync();

    public async Task<GuestResponse?> GetByAuthUserIdAsync(Guid authUserId) =>
        await db.Guests.Where(g => g.AuthUserId == authUserId).Select(g => ToResponse(g)).FirstOrDefaultAsync();

    /// <summary>
    /// Returns the guest profile for the given user, creating it on first login.
    /// </summary>
    public async Task<GuestResponse> GetOrCreateAsync(Guid authUserId, string email, string fullName)
    {
        var existing = await db.Guests.FirstOrDefaultAsync(g => g.AuthUserId == authUserId);
        if (existing is not null) return ToResponse(existing);

        var guest = new Guest
        {
            AuthUserId = authUserId,
            Email      = email,
            FullName   = string.IsNullOrWhiteSpace(fullName) ? email : fullName,
        };
        db.Guests.Add(guest);
        await db.SaveChangesAsync();
        return ToResponse(guest);
    }

    public async Task<GuestResponse?> UpdateAsync(Guid authUserId, UpdateGuestRequest req)
    {
        var guest = await db.Guests.FirstOrDefaultAsync(g => g.AuthUserId == authUserId);
        if (guest is null) return null;

        if (req.FullName is not null)      guest.FullName      = req.FullName;
        if (req.Phone is not null)         guest.Phone         = req.Phone;
        if (req.Nationality is not null)   guest.Nationality   = req.Nationality;
        if (req.IcOrPassport is not null)  guest.IcOrPassport  = req.IcOrPassport;

        await db.SaveChangesAsync();
        return ToResponse(guest);
    }

    private static GuestResponse ToResponse(Guest g) => new(
        g.Id, g.AuthUserId, g.FullName, g.Email, g.Phone, g.Nationality, g.IcOrPassport
    );
}
