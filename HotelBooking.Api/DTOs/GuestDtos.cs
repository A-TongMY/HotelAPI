using System;

namespace HotelBooking.Api.DTOs;

public record GuestResponse(
    Guid Id,
    Guid AuthUserId,
    string FullName,
    string Email,
    string? Phone,
    string? Nationality,
    string? IcOrPassport
);

public record UpdateGuestRequest(
    string? FullName,
    string? Phone,
    string? Nationality,
    string? IcOrPassport
);
