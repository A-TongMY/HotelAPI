namespace HotelBooking.Api.DTOs;
using System;

// ── Responses ────────────────────────────────────────────
public record ReservationResponse(
    Guid Id,
    Guid RoomId,
    Guid GuestId,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    string Status,
    double TotalPrice,
    string? Notes,
    string CreatedAt,
    // Joined fields
    string? RoomNumber,
    string? RoomTypeName,
    string? GuestName,
    string? GuestEmail
);

// ── Requests ─────────────────────────────────────────────
public record CreateReservationRequest(
    Guid RoomId,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    int NumberOfGuests,
    string? Notes
);

public record UpdateReservationRequest(
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    string? Status,
    string? Notes
);
