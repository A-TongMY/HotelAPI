namespace HotelBooking.Api.DTOs;
using System;
using System.Collections.Generic;

public record RoomStatusCount(string Status, int Count);

public record RoomWithCurrentBooking(
    Guid RoomId,
    string RoomNumber,
    string RoomType,
    double PricePerNight,
    int Floor,
    string RoomStatus,
    // Null when room is vacant
    Guid? ReservationId,
    string? GuestName,
    string? GuestEmail,
    DateOnly? CheckInDate,
    DateOnly? CheckOutDate,
    string? BookingStatus
);

public record DashboardSummaryResponse(
    // Totals
    int TotalRooms,
    int AvailableRooms,
    int OccupiedRooms,
    int MaintenanceRooms,

    // Today's activity
    int TodayCheckIns,
    int TodayCheckOuts,
    int PendingReservations,
    int ConfirmedReservations,
    int ActiveReservations,    // Pending + Confirmed + CheckedIn

    // Revenue snapshot
    double RevenueThisMonth,
    double RevenueTotal,

    // Per-status breakdown
    List<RoomStatusCount> RoomStatusBreakdown,

    // All rooms with live booking state (for the room grid)
    List<RoomWithCurrentBooking> Rooms
);

public record BookingHistoryEntry(
    Guid Id,
    string RoomNumber,
    string RoomType,
    string GuestName,
    string GuestEmail,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    int Nights,
    string Status,
    double TotalPrice,
    string? Notes,
    string CreatedAt
);

public record DashboardBookingsResponse(
    List<BookingHistoryEntry> Active,    // Pending / Confirmed / CheckedIn
    List<BookingHistoryEntry> History    // CheckedOut / Cancelled
);