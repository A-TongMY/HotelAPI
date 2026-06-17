namespace HotelBooking.Api.Entities;
using System;
using System.Collections.Generic;

public class RoomType
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;        // "Deluxe Suite"
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int MaxAdults { get; set; }

    // Navigation
    public ICollection<Room> Rooms { get; set; } = [];
}
