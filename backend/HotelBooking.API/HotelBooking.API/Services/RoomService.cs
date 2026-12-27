using HotelBooking.API.Data;
using HotelBooking.API.DTOs;
using HotelBooking.API.Interfaces;
using HotelBooking.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Services
{
    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext _context;

        public RoomService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Room> CreateRoomAsync(CreateRoomDto roomDto)
        {
            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h => h.Id == roomDto.HotelId);
            
            if(hotel == null)
            {
                throw new Exception("Hotel not found!");
            }

            var isDuplicate = await _context.Rooms
                .AnyAsync(r =>
                r.HotelId == roomDto.HotelId &&
                r.RoomNumber == roomDto.RoomNumber);

            if (isDuplicate)
            {
                throw new InvalidOperationException(
                    "This room number already exists in this hotel!"
                    );
            }

            var room = new Room
            {
                RoomNumber = roomDto.RoomNumber,
                RoomType = roomDto.RoomType,
                PricePerNight = roomDto.PricePerNight,
                Capacity = roomDto.Capacity,
                HotelId = roomDto.HotelId
            };

            _context.Rooms.Add(room);

            await _context.SaveChangesAsync();

            return room;
        }

        public async Task<List<Room>> GetAllRoomsAsync()
        {
            return await _context.Rooms.ToListAsync();
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            return await _context.Rooms
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> UpdateRoomAsync(int id, UpdateRoomDto roomDto)
        {
            var room = await _context.Rooms
                .FirstOrDefaultAsync(r => r.Id == id);  

            if(room == null)
            {
                return false;
            }

            var isDuplicate = await _context.Rooms
                .AnyAsync(r =>
                r.HotelId == room.HotelId &&
                r.RoomNumber == roomDto.RoomNumber &&
                r.Id != id);

            if (isDuplicate)
            {
                throw new InvalidOperationException(
                    "This hotel room number already exists in this hotel!"
                    );
            }


            room.RoomNumber = roomDto.RoomNumber;
            room.RoomType = roomDto.RoomType;
            room.PricePerNight = roomDto.PricePerNight;
            room.Capacity = roomDto.Capacity;
            room.IsAvailable = roomDto.IsAvalible;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _context.Rooms
                .FirstOrDefaultAsync(r => r.Id == id);

            if(room == null)
            {
                return false;
            }

            _context.Rooms.Remove(room);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Room>> GetRoomByHotelIdAsync(int hotelId)
        {
            return await _context.Rooms
                .Where(r => r.HotelId == hotelId)
                .ToListAsync();
        }

        public async Task<List<Room>> SearchRoomsAsync(
            decimal? maxPrice,
            int? capacity)
        {
            var query = _context.Rooms
                .Where(r => r.IsAvailable)
                .AsQueryable();

            if (maxPrice.HasValue)
            {
                query = query.Where(r => r.PricePerNight <= maxPrice.Value);
            }

            if (capacity.HasValue)
            {
                query = query.Where(r => r.Capacity >= capacity.Value);
            }

            return await query.ToListAsync();
        }
    }
}
