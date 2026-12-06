using HotelBookingSystem.API.Responses;
using HotelBookingSystem.Core.DTOs;
using HotelBookingSystem.Core.Interfaces;
using HotelBookingSystem.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomRepository roomRepository;
        private readonly IBranchRepository branchRepository;

        public RoomController(
            IRoomRepository roomRepository,
            IBranchRepository branchRepository)
        {
            this.roomRepository = roomRepository;
            this.branchRepository = branchRepository;
        }

        // ===========================================
        // Get All Rooms
        // ===========================================

        [HttpGet]
        public ActionResult<GeneralResponse> GetAll()
        {
            var rooms = roomRepository.FindAll().ToList();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Data = rooms
            };
        }

        // ===========================================
        // Get Room By Id
        // ===========================================

        [HttpGet("{id:int}")]
        public ActionResult<GeneralResponse> GetById(int id)
        {
            Room? room = roomRepository.GetById(id);

            if (room == null)
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message = "Room Not Found"
                };
            }

            return new GeneralResponse()
            {
                IsSuccess = true,
                Data = room
            };
        }

        // ===========================================
        // Add Room
        // ===========================================

        [HttpPost]
        public ActionResult<GeneralResponse> Add(PostRoomDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message = "Invalid Data"
                };
            }

            Branch? branch =
                branchRepository.GetById(dto.BranchID);

            if (branch == null)
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message =
                        $"Branch ({dto.BranchID}) Not Found"
                };
            }

            Room room = new Room()
            {
                Type = dto.Type,
                NumberOfAdults = dto.NumberOfAdults,
                NumberOfChilds = dto.NumberOfChilds,
                BranchID = dto.BranchID,
                IsBooked = false,
                BookingID = null
            };

            roomRepository.Add(room);
            roomRepository.Save();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Message = "Room Created Successfully",
                Data = room
            };
        }

        // ===========================================
        // Update Room
        // ===========================================

        [HttpPut("{id:int}")]
        public ActionResult<GeneralResponse> Update(int id, PostRoomDTO dto)
        {
            Room? room =
                roomRepository.GetById(id);

            if (room == null)
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message = "Room Not Found"
                };
            }

            room.Type = dto.Type;
            room.NumberOfAdults =
                dto.NumberOfAdults;

            room.NumberOfChilds =
                dto.NumberOfChilds;

            room.BranchID =
                dto.BranchID;

            roomRepository.Save();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Message =
                    "Room Updated Successfully"
            };
        }

        // ===========================================
        // Delete Room
        // ===========================================

        [HttpDelete("{id:int}")]
        public ActionResult<GeneralResponse> Delete(int id)
        {
            Room? room =
                roomRepository.GetById(id);

            if (room == null)
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message = "Room Not Found"
                };
            }

            roomRepository.Delete(room);
            roomRepository.Save();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Message =
                    "Room Deleted Successfully"
            };
        }

        // ===========================================
        // Available Rooms By Branch
        // ===========================================

        [HttpGet("Available/{branchId:int}")]
        public ActionResult<GeneralResponse> GetAvailableRooms(int branchId)
        {
            var rooms = roomRepository
                 .FindAll(
                       criteria: r =>
                         r.BranchID == branchId &&
                        !r.IsBooked)
                 .ToList();

            if (!rooms.Any())
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message =
                        "No Rooms Available"
                };
            }

            return new GeneralResponse()
            {
                IsSuccess = true,
                Message =
                    $"Available Rooms : {rooms.Count}",
                Data = rooms
            };
        }

        // ===========================================
        // Available Rooms Count
        // ===========================================

        [HttpGet("AvailableCount/{branchId:int}")]
        public ActionResult<GeneralResponse> GetAvailableCount(int branchId)
        {
            int count =
                  roomRepository
                    .FindAll(
                        criteria: r =>
                             r.BranchID == branchId &&
                             !r.IsBooked)
                    .Count();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Data = count,
                Message =
                    $"Available Rooms : {count}"
            };
        }

        [HttpGet("ByBranch/{branchId:int}")]
        public ActionResult<GeneralResponse> GetRoomsByBranch(int branchId)
        {
            var rooms =
                roomRepository
                    .FindAll(
                        criteria:
                            r => r.BranchID == branchId)
                    .ToList();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Data = rooms
            };
        }
    }
}