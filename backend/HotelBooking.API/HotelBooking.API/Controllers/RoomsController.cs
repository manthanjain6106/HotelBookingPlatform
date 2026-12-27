using HotelBooking.API.DTOs;
using HotelBooking.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom(
            [FromBody] CreateRoomDto roomDto)
        {
            try
            {
                var room = await _roomService.CreateRoomAsync(roomDto);

                return Created($"/api/rooms/{room.Id}", room);
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch(Exception ex)
            {
                return BadRequest(new {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {
            var rooms = await _roomService.GetAllRoomsAsync();

            return Ok(rooms);
        }


        [HttpGet("search")]
        public async Task<IActionResult> SearchRooms(
            [FromQuery] decimal? maxPrice,
            [FromQuery] int? capacity)
        {
            if(maxPrice.HasValue && maxPrice.Value <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Maximum price must be greater then zero!"
                });
            }

            if(capacity.HasValue && capacity.Value <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Capacity must be greater then zero!"
                });
            }

            var rooms = await _roomService.SearchRoomsAsync(maxPrice, capacity);

            return Ok(rooms);
        }



        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);

            if(room == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Room not found!"
                });
            }
            return Ok(room);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoom(
            int id,
            [FromBody] UpdateRoomDto roomDto)
        {
            try
            {
                var isUpdate = await _roomService.UpdateRoomAsync(id, roomDto);

                if (!isUpdate)
                {
                    return NotFound(new
                     {
                        success = false,
                        message = "Room not found!"
                    });
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new 
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var isDeleted = await _roomService.DeleteRoomAsync(id);

            if (!isDeleted)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Room not found!"
                });
            }

            return NoContent();
        }
    }
}
