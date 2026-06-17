using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Api.DTOs;

public class LoginRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Username { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; }
}