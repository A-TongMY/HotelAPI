namespace HotelBooking.Api.Entities;
using System;
using System.Collections.Generic;

public enum RoomStatus { Available, Occupied, Maintenance }

public class Room
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RoomNumber { get; set; } = string.Empty;  // "101"
    public Guid RoomTypeId { get; set; }
    public double PricePerNight { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public int Floor { get; set; }

    // Stored as comma-separated in DB, surfaced as list via EF value converter
    public List<string> Amenities { get; set; } = [];

    // Navigation
    public RoomType? RoomType { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = [];
}
