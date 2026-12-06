using HotelBookingSystem.Core.Enums;

namespace HotelBookingSystem.MVC.ViewModels
{
    public class RoomViewModel
    {
        public int Id { get; set; }

        public RoomType Type { get; set; }

        public int NumberOfAdults { get; set; }

        public int NumberOfChilds { get; set; }

        public bool IsBooked { get; set; }

        public int BranchID { get; set; }
    }
}
