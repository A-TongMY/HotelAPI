namespace HotelBooking.Api.Entities;
using System;
using System.Collections.Generic;

public class Guest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid AuthUserId { get; set; }

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Nationality { get; set; }
    public string? IcOrPassport { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Reservation> Reservations { get; set; } = [];
}
