using HotelBooking.Api.DTOs;
using HotelBooking.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using HotelBooking.Api.GuestService;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/guests")]
[Authorize]
public class GuestsController(IGuestsService guestsService) : ControllerBase
{
    // GET api/guests  [staff]
    [HttpGet]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> GetAll() =>
        Ok(await guestsService.GetAllAsync());

    // GET api/guests/{id}  [staff]
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var guest = await guestsService.GetByIdAsync(id);
        return guest is null ? NotFound() : Ok(guest);
    }

    // GET api/guests/me  — returns own profile, creates it on first call
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var userId   = User.GetUserId();
        var email    = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email") ?? "";
        var fullName = User.FindFirstValue("user_metadata.full_name") ?? "";

        var profile = await guestsService.GetOrCreateAsync(userId, email, fullName);
        if (profile == null)
        {
            return NotFound("Failed to retrieve or create guest profile.");
        }
        return Ok(profile);
    }

    // PUT api/guests/me
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateGuestRequest req)
    {
        var userId = User.GetUserId();
        var result = await guestsService.UpdateAsync(userId, req);
        return result is null ? NotFound() : Ok(result);
    }
}
