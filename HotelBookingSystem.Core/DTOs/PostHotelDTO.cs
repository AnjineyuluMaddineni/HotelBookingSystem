using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingSystem.Core.DTOs
{
    public class PostHotelDTO
    {
        [Required]
        public string Name { get; set; }
    }
}
