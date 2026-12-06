using HotelBookingSystem.API.Responses;
using HotelBookingSystem.Core.DTOs;
using HotelBookingSystem.Core.Interfaces;
using HotelBookingSystem.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IHotelRepository hotelRepository;
        private readonly IBranchRepository branchRepository;

        public BranchController(IHotelRepository hotelRepository, IBranchRepository branchRepository)
        {
            this.hotelRepository = hotelRepository;
            this.branchRepository = branchRepository;
        }

        //****************************************

        [HttpGet]
        public ActionResult<GeneralResponse> GetAll()
        {
            List<Branch> branches = branchRepository.FindAll().ToList();

            List<GetBranchDTO> getBranchDTOs = new List<GetBranchDTO>(branches.Count);

            foreach (Branch branch in branches)
            {
                GetBranchDTO dto = new GetBranchDTO()
                {
                    ID = branch.ID,
                    Country = branch.Country,
                    State = branch.State,
                    City = branch.City,
                    Street = branch.Street,
                    PostalCode = branch.PostalCode,
                    HotelID = branch.HotelID,
                };

                getBranchDTOs.Add(dto);
            }

            return new GeneralResponse()
            {
                IsSuccess = true,
                Data = getBranchDTOs,
            };
        }

        [HttpGet("{id:int}")]
        public ActionResult<GeneralResponse> GetByID(int id)
        {
            Branch? branch = branchRepository.GetById(id);

            if (branch is null)
            {
                return new GeneralResponse
                {
                    IsSuccess = false,
                    Message = "There is no branch found with this ID !"
                };
            }

            GetBranchDTO getBranchDTO = new GetBranchDTO()
            {
                ID = branch.ID,
                Country = branch.Country,
                State = branch.State,
                City = branch.City,
                Street = branch.Street,
                PostalCode = branch.PostalCode,
                HotelID = branch.HotelID,
            };

            return new GeneralResponse()
            {
                IsSuccess = true,
                Data = getBranchDTO,
            };
        }

        [HttpGet("byhotel/{id:int}")]
        public ActionResult<GeneralResponse> GetBranchesByHotelID(int id)
        {
            string[] localIncludes = { "Branches" };

            Hotel? hotel = hotelRepository.Find(criteria : h => h.ID == id , includes : localIncludes);

            if (hotel is null)
            {
                return new GeneralResponse
                {
                    IsSuccess = false,
                    Message = "There is no hotel found with this ID !"
                };
            }

            List<GetBranchDTO> getBranchDTOs = new List<GetBranchDTO>(hotel.Branches.Count);

            foreach (Branch branch in hotel.Branches)
            {
                GetBranchDTO dto = new GetBranchDTO()
                {
                    ID = branch.ID,
                    Country = branch.Country,
                    State = branch.State,
                    City = branch.City,
                    Street = branch.Street,
                    PostalCode = branch.PostalCode,
                    HotelID = branch.HotelID,
                };

                getBranchDTOs.Add(dto);
            }

            return new GeneralResponse()
            {
                IsSuccess = true,
                Data = getBranchDTOs,
            };
        }

        [HttpPost]
        public ActionResult<GeneralResponse> Create(PostBranchDTO dto)
        {
            var hotel = hotelRepository.GetById(dto.HotelID);

            if (hotel == null)
            {
                return BadRequest(
                    $"Invalid HotelID : {dto.HotelID}");
            }

            Branch branch = new Branch()
            {
                Country = dto.Country,
                State = dto.State,
                City = dto.City,
                Street = dto.Street,
                PostalCode = dto.PostalCode,
                HotelID = dto.HotelID
            };

            branchRepository.Add(branch);
            branchRepository.Save();

            return Ok(new GeneralResponse()
            {
                IsSuccess = true,
                Message = "Branch Created Successfully"
            });
        }

        [HttpPut("{id:int}")]
        public ActionResult<GeneralResponse> Update(int id, PostBranchDTO dto)
        {
            Branch? branch =
                branchRepository.GetById(id);

            if (branch == null)
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message = "Branch Not Found"
                };
            }

            branch.Country = dto.Country;
            branch.State = dto.State;
            branch.City = dto.City;
            branch.Street = dto.Street;
            branch.PostalCode = dto.PostalCode;
            branch.HotelID = dto.HotelID;

            branchRepository.Save();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Message = "Branch Updated Successfully"
            };
        }

        [HttpDelete("{id:int}")]
        public ActionResult<GeneralResponse> Delete(int id)
        {
            Branch? branch =
                branchRepository.GetById(id);

            if (branch == null)
            {
                return new GeneralResponse()
                {
                    IsSuccess = false,
                    Message = "Branch Not Found"
                };
            }

            branchRepository.Delete(branch);
            branchRepository.Save();

            return new GeneralResponse()
            {
                IsSuccess = true,
                Message = "Branch Deleted Successfully"
            };
        }

    }
}