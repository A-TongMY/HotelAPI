using HotelBooking.Api.Services.RoomService;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HotelBooking.Api.Controllers;

[ApiController]
[Route("api/room-types")]
public class RoomTypesController(IRoomsService roomsService) : ControllerBase
{
    // GET api/room-types
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await roomsService.GetRoomTypesAsync());
}
