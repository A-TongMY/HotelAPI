using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using HotelBooking.Api.Extensions;
using HotelBooking.Api.GuestService;
using HotelBooking.Api.Services.ReservationService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/reservations")]
[Authorize]
public class ReservationsController(
    IReservationsService reservationsService,
    IGuestsService guestsService) : ControllerBase
{
    // GET api/reservations  [staff — all reservations]
    [HttpGet]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> GetAll() =>
        Ok(await reservationsService.GetAllAsync());

    // GET api/reservations/my  [guest — own reservations]
    [HttpGet("my")]
    public async Task<IActionResult> GetMine()
    {
        var userId = User.GetUserId();
        return Ok(await reservationsService.GetByGuestAsync(userId));
    }

    // GET api/reservations/{id}
    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid id)
    {
        var reservation = await reservationsService.GetByIdAsync(id);
        if (reservation is null) return NotFound();

        // Guests can only see their own reservations
        if (!User.IsStaff())
        {
            var userId = User.GetUserId();
            var guest = await guestsService.GetByAuthUserIdAsync(userId);
            if (guest is null || reservation.GuestId != guest.Id)
                return Forbid();
        }

        return Ok(reservation);
    }

    // POST api/reservations  [authenticated guest or staff]
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateReservationRequest req)
    {
        var userId = User.GetUserId();
        var (result, error) = await reservationsService.CreateAsync(userId, req);

        if (error is not null) return BadRequest(new { message = error });

        return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
    }

    // PUT api/reservations/{id}  [staff]
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReservationRequest req)
    {
        var result = await reservationsService.UpdateAsync(id, req);
        return result is null ? NotFound() : Ok(result);
    }

    // PATCH api/reservations/{id}/cancel
    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        // Guests can only cancel their own reservation
        if (!User.IsStaff())
        {
            var userId = User.GetUserId();
            var guest  = await guestsService.GetByAuthUserIdAsync(userId);
            var reservation = await reservationsService.GetByIdAsync(id);

            if (reservation is null) return NotFound();
            if (guest is null || reservation.GuestId != guest.Id) return Forbid();
        }

        var result = await reservationsService.SetStatusAsync(id, ReservationStatus.Cancelled);
        return result is null ? NotFound() : Ok(result);
    }

    // PATCH api/reservations/{id}/check-in  [staff]
    [HttpPatch("{id:guid}/check-in")]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> CheckIn(Guid id)
    {
        var result = await reservationsService.SetStatusAsync(id, ReservationStatus.CheckedIn);
        return result is null ? NotFound() : Ok(result);
    }

    // PATCH api/reservations/{id}/check-out  [staff]
    [HttpPatch("{id:guid}/check-out")]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> CheckOut(Guid id)
    {
        var result = await reservationsService.SetStatusAsync(id, ReservationStatus.CheckedOut);
        return result is null ? NotFound() : Ok(result);
    }
}
