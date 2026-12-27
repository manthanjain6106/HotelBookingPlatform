using HotelBooking.API.Data;
using HotelBooking.API.DTOs;
using HotelBooking.API.Interfaces;
using HotelBooking.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Services
{
    public class HotelService : IHotelService
    {
        private readonly ApplicationDbContext _context;

        public HotelService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Hotel> CreateHotelAsync(CreateHotelDto hotelDto)
        {
            var hotel = new Hotel
            {
                Name = hotelDto.Name,
                Description = hotelDto.Description,
                Address = hotelDto.Address,
                City = hotelDto.City,
                State = hotelDto.State,
                Country = hotelDto.Country,
                StarRating = hotelDto.StarRating
            };

            _context.Hotels.Add(hotel);

            await _context.SaveChangesAsync();

            return hotel;
        }

        public async Task<List<Hotel>> GetAllHotelsAsync()
        {
            var hotels = await _context.Hotels.ToListAsync();

            return hotels;
        }

        public async Task<Hotel?> GetHotelByIdAsync(int id)
        {
            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h => h.Id == id);

            return hotel;
        }

        public async Task<bool> UpdateHotelAsync(int id, UpdateHotelDto hotelDto)
        {
            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h => h.Id == id);

            if(hotel == null)
            {
                return false;
            }

            hotel.Name = hotelDto.Name;
            hotel.Description = hotelDto.Description;
            hotel.Address = hotelDto.Address;
            hotel.City = hotelDto.City;
            hotel.State = hotelDto.State;
            hotel.Country = hotelDto.Country;
            hotel.StarRating = hotelDto.StarRating;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteHotelAsync(int id)
        {
            var hotel = await _context.Hotels
                 .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null)
            {
                return false;
            }

            _context.Hotels.Remove(hotel);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Hotel>> SearchHotelByCityAsync(string city)
        {
            return await _context.Hotels
                .Where(h => h.City.ToLower() == city.ToLower() && h.IsActive)
                .ToListAsync();
        }
    }
}
