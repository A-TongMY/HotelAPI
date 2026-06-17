using HotelBooking.Api.DTOs;
using HotelBooking.Api.Services.RoomService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
[Authorize]
public class RoomsController(IRoomsService roomsService) : ControllerBase
{
    // GET api/rooms
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() =>
        Ok(await roomsService.GetAllAsync());

    // GET api/rooms/available?checkIn=2024-12-20&checkOut=2024-12-23&roomTypeId=...
    [HttpGet("available")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailable(
        [FromQuery] [Required] string checkIn,
        [FromQuery][Required]  string checkOut,
        [FromQuery] Guid? roomTypeId)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!DateOnly.TryParse(checkIn, out var ci) ||
            !DateOnly.TryParse(checkOut, out var co))
            return BadRequest("Invalid date format. Use yyyy-MM-dd.");

        if (co <= ci)
            return BadRequest("Check-out must be after check-in.");

        return Ok(await roomsService.GetAvailableAsync(new RoomAvailabilityQuery(ci, co, roomTypeId)));
    }

    // GET api/rooms/{id}
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var room = await roomsService.GetByIdAsync(id);
        return room is null ? NotFound() : Ok(room);
    }

    // POST api/rooms  [staff]
    [HttpPost]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> Create([FromBody] CreateRoomRequest req)
    {
        var room = await roomsService.CreateAsync(req);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    // PUT api/rooms/{id}  [staff]
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomRequest req)
    {
        var room = await roomsService.UpdateAsync(id, req);
        return room is null ? NotFound() : Ok(room);
    }

    // DELETE api/rooms/{id}  [staff]
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "staff")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await roomsService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
