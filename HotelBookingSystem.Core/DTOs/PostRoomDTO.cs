using HotelBookingSystem.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Core.DTOs
{
    public class PostRoomDTO
    {
        [Required]
        public RoomType Type { get; set; }

        [Required]
        [Range(0, 10,
            ErrorMessage = "Must be from Zero to 10")]
        public int NumberOfAdults { get; set; }

        [Required]
        [Range(0, 10,
            ErrorMessage = "Must be from Zero to 10")]
        public int NumberOfChilds { get; set; }

        [Required]
        public int BranchID { get; set; }
    }
}