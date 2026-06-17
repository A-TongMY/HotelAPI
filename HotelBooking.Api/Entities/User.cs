using System.ComponentModel.DataAnnotations;
using System;

namespace HotelBooking.Api.Entities;

public class User
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Username { get; set; } = null!;

    [Required]
    [StringLength(200)]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Role { get; set; } = "guest"; // "admin", "staff", "guest"

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLogin { get; set; }
}