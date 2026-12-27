using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.DTOs
{
    public class UpdateRoomDto
    {
        [Required]
        [MaxLength(100)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string RoomType { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal PricePerNight { get; set; }

        [Range(1, 20)]
        public int Capacity { get; set; }

        public bool IsAvalible { get; set; }
    }
}
