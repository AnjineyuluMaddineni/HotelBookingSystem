using HotelBookingSystem.MVC.Models;
using HotelBookingSystem.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HotelBookingSystem.MVC.Controllers
{
    public class RoomController : Controller
    {
        Uri baseAddress =
        new Uri("http://localhost:5006/api/");

        private readonly HttpClient httpClient;

        public RoomController()
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = baseAddress;
        }
        public async Task<IActionResult> Index(int branchId)
        {
            ViewBag.BranchID = branchId;

            List<RoomViewModel> rooms = new();

            // Get Rooms
            HttpResponseMessage response =
                await httpClient.GetAsync($"Room/ByBranch/{branchId}");

            if (response.IsSuccessStatusCode)
            {
                string json =
                    await response.Content.ReadAsStringAsync();

                var result =
                    JsonConvert.DeserializeObject<GeneralResponse>(json);

                rooms =
                    JsonConvert.DeserializeObject<List<RoomViewModel>>
                    (
                        result.Data.ToString()
                    );
            }

            // Get Branch Details (to get HotelID)
            HttpResponseMessage branchResponse =
                await httpClient.GetAsync($"Branch/{branchId}");

            if (branchResponse.IsSuccessStatusCode)
            {
                string branchJson =
                    await branchResponse.Content.ReadAsStringAsync();

                var branchResult =
                    JsonConvert.DeserializeObject<GeneralResponse>(branchJson);

                BranchViewModel branch =
                    JsonConvert.DeserializeObject<BranchViewModel>
                    (
                        branchResult.Data.ToString()
                    );

                ViewBag.HotelID = branch.HotelID;
            }

            return View(rooms);
        }



        [HttpGet]
        public IActionResult Create(int branchId)
        {
            RoomViewModel model =
                new RoomViewModel();

            model.BranchID = branchId;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoomViewModel model)
        {

            if (!ModelState.IsValid)
                return View(model);

            HttpResponseMessage response =
                await httpClient.PostAsJsonAsync("Room", model);

            string result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", result);
                return View(model);
            }

            return RedirectToAction("Index",
                new { branchId = model.BranchID });
        }
    }
}
