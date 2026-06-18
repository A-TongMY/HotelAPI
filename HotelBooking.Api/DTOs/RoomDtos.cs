using System;
using System.Collections.Generic;

namespace HotelBooking.Api.DTOs;

// ── Responses ────────────────────────────────────────────
public record RoomTypeResponse(
    Guid Id,
    string Name,
    string Description,
    int Capacity,
    int MaxAdults
);

public record RoomResponse(
    Guid Id,
    string RoomNumber,
    Guid RoomTypeId,
    RoomTypeResponse? RoomType,
    double PricePerNight,
    string Status,
    int Floor,
    List<string> Amenities
);

// ── Requests ─────────────────────────────────────────────
public record CreateRoomRequest(
    string RoomNumber,
    Guid RoomTypeId,
    double PricePerNight,
    int Floor,
    List<string>? Amenities
);

public record UpdateRoomRequest(
    string? RoomNumber = null,
    Guid? RoomTypeId = null,
    double? PricePerNight = null,
    string? Status = null,
    int? Floor = null,
    List<string>? Amenities = null
);

public record RoomAvailabilityQuery(
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    Guid? RoomTypeId
);
