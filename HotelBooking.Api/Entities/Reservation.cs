namespace HotelBooking.Api.Entities;
using System;
using System.ComponentModel.DataAnnotations;

public enum ReservationStatus
{
    Pending,
    Confirmed,
    CheckedIn,
    CheckedOut,
    Cancelled
}

public class Reservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RoomId { get; set; }
    public Guid GuestId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public double TotalPrice { get; set; }
    public int NumberOfGuests { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [ConcurrencyCheck]
    public uint RowVersion { get; set; }

    // Navigation
    public Room? Room { get; set; }
    public Guest? Guest { get; set; }

    // Computed
    public int Nights => CheckOutDate.DayNumber - CheckInDate.DayNumber;
}
