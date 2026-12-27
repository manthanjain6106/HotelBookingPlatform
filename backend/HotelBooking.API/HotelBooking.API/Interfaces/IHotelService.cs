using HotelBooking.API.DTOs;
using HotelBooking.API.Models;

namespace HotelBooking.API.Interfaces
{
    public interface IHotelService
    {
        Task<Hotel> CreateHotelAsync(CreateHotelDto hotelDto);
        Task<List<Hotel>> GetAllHotelsAsync();
        Task<Hotel?> GetHotelByIdAsync(int id);
        Task<bool> UpdateHotelAsync(int id, UpdateHotelDto hotelDto);
        Task<bool> DeleteHotelAsync(int id);
        Task<List<Hotel>> SearchHotelByCityAsync(string city);

    }
}
