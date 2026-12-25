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

            public HotelsController(IHotelService hotelService)
            {
                _hotelService = hotelService;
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
    }
}
