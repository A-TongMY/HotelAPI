using HotelBooking.Api.Data;
using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelBooking.Api.Services.DashboardService;

public class DashboardService(AppDbContext db) : IDashboardService
{
    public async Task<DashboardSummaryResponse> GetSummaryAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var firstOfMonth = new DateOnly(today.Year, today.Month, 1);

        // ── Rooms ──────────────────────────────────────────────────────────────────
        var rooms = await db.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Reservations.Where(res =>
                res.Status != ReservationStatus.Cancelled &&
                res.Status != ReservationStatus.CheckedOut &&
                res.CheckInDate <= today &&
                res.CheckOutDate > today))
            .ThenInclude(res => res.Guest)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();

        var totalRooms = rooms.Count;
        var available = rooms.Count(r => r.Status == RoomStatus.Available);
        var occupied = rooms.Count(r => r.Status == RoomStatus.Occupied);
        var maintenance = rooms.Count(r => r.Status == RoomStatus.Maintenance);

        // ── Today's activity ───────────────────────────────────────────────────────
        var todayCheckIns = await db.Reservations.CountAsync(r =>
            r.CheckInDate == today &&
            r.Status != ReservationStatus.Cancelled);

        var todayCheckOuts = await db.Reservations.CountAsync(r =>
            r.CheckOutDate == today &&
            r.Status != ReservationStatus.Cancelled);

        var pendingCount = await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending);
        var confirmedCount = await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Confirmed);
        var checkedInCount = await db.Reservations.CountAsync(r => r.Status == ReservationStatus.CheckedIn);

        // ── Revenue ────────────────────────────────────────────────────────────────
        var revenueThisMonth = await db.Reservations
            .Where(r => r.Status == ReservationStatus.CheckedOut &&
                        r.CheckOutDate >= firstOfMonth &&
                        r.CheckOutDate <= today)
            .SumAsync(r => (double?)r.TotalPrice) ?? 0;

        var revenueTotal = await db.Reservations
            .Where(r => r.Status == ReservationStatus.CheckedOut)
            .SumAsync(r => (double?)r.TotalPrice) ?? 0;

        // ── Room status breakdown ──────────────────────────────────────────────────
        var statusBreakdown = new List<RoomStatusCount>
        {
            new("Available",   available),
            new("Occupied",    occupied),
            new("Maintenance", maintenance)
        };

        // ── Room grid (each room + its current occupant if any) ────────────────────
        var roomGrid = rooms.Select(r =>
        {
            var current = r.Reservations.FirstOrDefault();
            return new RoomWithCurrentBooking(
                RoomId: r.Id,
                RoomNumber: r.RoomNumber,
                RoomType: r.RoomType?.Name ?? string.Empty,
                PricePerNight: r.PricePerNight,
                Floor: r.Floor,
                RoomStatus: r.Status.ToString(),
                ReservationId: current?.Id,
                GuestName: current?.Guest?.FullName,
                GuestEmail: current?.Guest?.Email,
                CheckInDate: current?.CheckInDate,
                CheckOutDate: current?.CheckOutDate,
                BookingStatus: current?.Status.ToString()
            );
        }).ToList();

        return new DashboardSummaryResponse(
            TotalRooms: totalRooms,
            AvailableRooms: available,
            OccupiedRooms: occupied,
            MaintenanceRooms: maintenance,
            TodayCheckIns: todayCheckIns,
            TodayCheckOuts: todayCheckOuts,
            PendingReservations: pendingCount,
            ConfirmedReservations: confirmedCount,
            ActiveReservations: pendingCount + confirmedCount + checkedInCount,
            RevenueThisMonth: revenueThisMonth,
            RevenueTotal: revenueTotal,
            RoomStatusBreakdown: statusBreakdown,
            Rooms: roomGrid
        );
    }

    public async Task<DashboardBookingsResponse> GetBookingsAsync()
    {
        var all = await db.Reservations
            .Include(r => r.Room).ThenInclude(r => r!.RoomType)
            .Include(r => r.Guest)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var active = all
            .Where(r => r.Status is ReservationStatus.Pending
                                 or ReservationStatus.Confirmed
                                 or ReservationStatus.CheckedIn)
            .Select(ToHistoryEntry)
            .ToList();

        var history = all
            .Where(r => r.Status is ReservationStatus.CheckedOut
                                 or ReservationStatus.Cancelled)
            .Select(ToHistoryEntry)
            .ToList();

        return new DashboardBookingsResponse(active, history);
    }

    private static BookingHistoryEntry ToHistoryEntry(Reservation r) => new(
        r.Id,
        r.Room?.RoomNumber ?? string.Empty,
        r.Room?.RoomType?.Name ?? string.Empty,
        r.Guest?.FullName ?? string.Empty,
        r.Guest?.Email ?? string.Empty,
        r.CheckInDate,
        r.CheckOutDate,
        r.Nights,
        r.Status.ToString(),
        r.TotalPrice,
        r.Notes,
        r.CreatedAt.ToString("O")
    );
}