using HotelBooking.Api.DTOs;
using HotelBooking.Api.Services.DashboardService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HotelBooking.Api.Controllers;

/// <summary>
/// Staff-only dashboard endpoints that power the hotel management UI.
/// </summary>
[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "staff,admin")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    /// <summary>
    /// Returns a full hotel snapshot: room availability, today's check-ins/outs,
    /// active reservation counts, revenue figures, and a per-room occupancy grid.
    /// </summary>
    /// <remarks>
    /// Designed to populate the top-level staff dashboard page.
    /// The `rooms` array can be used to render a live room-status grid where each
    /// cell shows the room number, its physical status, and the current guest if occupied.
    /// </remarks>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryResponse), 200)]
    public async Task<IActionResult> GetSummary() =>
        Ok(await dashboardService.GetSummaryAsync());

    /// <summary>
    /// Returns two booking lists:
    /// - `active`  — Pending / Confirmed / CheckedIn reservations (needs action)
    /// - `history` — CheckedOut / Cancelled reservations (read-only audit trail)
    ///
    /// Each entry includes room number, room type, guest name/email,
    /// check-in/out dates, nights, status, price and notes.
    /// </summary>
    [HttpGet("bookings")]
    [ProducesResponseType(typeof(DashboardBookingsResponse), 200)]
    public async Task<IActionResult> GetBookings() =>
        Ok(await dashboardService.GetBookingsAsync());
}