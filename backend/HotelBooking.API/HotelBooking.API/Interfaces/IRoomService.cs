using HotelBooking.API.DTOs;
using HotelBooking.API.Models;

namespace HotelBooking.API.Interfaces
{
    public interface IRoomService
    {
        Task<Room> CreateRoomAsync(CreateRoomDto roomDto);

        Task<List<Room>> GetAllRoomsAsync();

        Task<Room?> GetRoomByIdAsync(int id);

        Task<bool> UpdateRoomAsync(int id, UpdateRoomDto roomDto);

        Task<bool> DeleteRoomAsync(int id);

        Task<List<Room>> GetRoomByHotelIdAsync(int hotelId);

        Task<List<Room>> SearchRoomsAsync(decimal? maxPrice, int? capacity);
    }
}
