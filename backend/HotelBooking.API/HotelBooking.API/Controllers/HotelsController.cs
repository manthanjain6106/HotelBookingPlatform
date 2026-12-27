using HotelBooking.API.DTOs;
using HotelBooking.API.Interfaces;
using HotelBooking.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class HotelsController : ControllerBase
    {   
            private readonly IHotelService _hotelService;
            private readonly IRoomService _roomService;

            public HotelsController(
                IHotelService hotelService,
                IRoomService roomService )
            {
                _hotelService = hotelService;
            _roomService = roomService;
            }

            [HttpPost]
            public async Task<IActionResult> CreateHotel(
                [FromBody] CreateHotelDto hotelDto)

            {
                var hotel = await _hotelService.CreateHotelAsync(hotelDto);

            return Created($"api/hotels/{hotel.Id}", hotel);
            }

        [HttpGet]
        public async Task<IActionResult> GetAllHotels()
        {
            var hotels = await _hotelService.GetAllHotelsAsync();

            return Ok(hotels);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchHotelByCity(
            [FromQuery] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "City is required!"
                });
            }

            var hotels = await _hotelService.SearchHotelByCityAsync(city);

            return Ok(hotels);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetHotelById(int id)
        {
            var hotel = await _hotelService.GetHotelByIdAsync(id);

            if(hotel == null)
            {
                return NotFound(new
                    {
                    success = false,
                    message = "Hotel not found!"
                });
            }

            return Ok(hotel);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateHotel(
            int id,
            [FromBody] UpdateHotelDto hotelDto)
        {
            var isUpdate = await _hotelService.UpdateHotelAsync(id, hotelDto);

            if (!isUpdate)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Hotel not found!"
                });
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            var isDeleted = await _hotelService.DeleteHotelAsync(id);

            if(!isDeleted)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Hotel not found!"
                });
            }

            return NoContent();
        }

        [HttpGet("{hotelId:int}/rooms")]
        public async Task<IActionResult> GetRoomsByHotelId(int hotelId)
        {
            var hotel = await _hotelService.GetHotelByIdAsync(hotelId);

            if(hotel == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Hotel not found!"
                });
            }

            var rooms = await _roomService.GetRoomByHotelIdAsync(hotelId);

            return Ok(rooms);
        }
    }
}
