using HotelBookingSystem.Core.DTOs;
using HotelBookingSystem.MVC.Models;
using HotelBookingSystem.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace HotelBookingSystem.MVC.Controllers
{
    //[Authorize(Roles = "Customer")]
    
    public class HotelController : BaseController
    {
        Uri baseAddress = new Uri("http://localhost:5006/api/");

        private readonly HttpClient httpClient;

        public HotelController()
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = baseAddress;
        }

        public async Task<IActionResult> Index()
        {
            bool tokenExisted = CheckSessionToken();

            if (!tokenExisted)
            {
                return RedirectToAction("Register", "Account");
            }

            List<HotelViewModel> hotelViewModels = new List<HotelViewModel>();

            try
            {
                HttpResponseMessage httpResponse = await httpClient.GetAsync("Hotel/GetAll");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string jsonResponse = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize the entire response into GeneralResponse
                    GeneralResponse? generalResponse = JsonConvert.DeserializeObject<GeneralResponse>(jsonResponse);

                    if (generalResponse?.IsSuccess ?? false)
                    {
                        // Deserialize data into List<GetHotelDTO>
                        hotelViewModels = JsonConvert.DeserializeObject<List<HotelViewModel>>(generalResponse?.Data?.ToString());
                    }
                    else
                    {
                        // Handle unsuccessful response
                        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                    }
                }
                else
                {
                    // Handle unsuccessful HTTP response
                    ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                }
            }
            catch (Exception ex)
            {
                // Here we're just adding a model error
                ModelState.AddModelError(string.Empty, $"Error occurred: {ex.Message}");
            }

            return View(hotelViewModels);
        }

        public async Task<IActionResult> HotelBranches(int id)
        {
            bool tokenExisted = CheckSessionToken();

            ViewBag.HotelID = id;

            if (!tokenExisted)
            {
                return RedirectToAction("Register", "Account");
            }

            List<BranchViewModel> branchViewModels = new List<BranchViewModel>();

            try
            {
                HttpResponseMessage httpResponse = await httpClient.GetAsync($"Branch/byhotel/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string jsonResponse = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize the entire response into GeneralResponse
                    GeneralResponse? generalResponse = JsonConvert.DeserializeObject<GeneralResponse>(jsonResponse);

                    if (generalResponse?.IsSuccess ?? false)
                    {
                        // Deserialize data into List<GetHotelDTO>
                        branchViewModels = JsonConvert.DeserializeObject<List<BranchViewModel>>(generalResponse?.Data?.ToString());
                    }
                    else
                    {
                        // Handle unsuccessful response
                        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                    }
                }
                else
                {
                    // Handle unsuccessful HTTP response
                    ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                }
            }
            catch (Exception ex)
            {
                // Here we're just adding a model error
                ModelState.AddModelError(string.Empty, $"Error occurred: {ex.Message}");
            }

            return View("HotelBranches", branchViewModels);
        }

        public async Task<IActionResult> CustomerBookings(int page = 1)
        {
            bool tokenExisted = CheckSessionToken();

            if (!tokenExisted)
                return RedirectToAction("Register", "Account");

            List<GetBookingDTO> bookings = new();

            int pageSize = 5;

            try
            {
                int? customerID = await GetCustomerIDFromSession();

                if (customerID == null)
                    return RedirectToAction("Login", "Account");

                HttpResponseMessage response =
                    await httpClient.GetAsync($"Booking/GetByCustomerID/{customerID}");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();

                    GeneralResponse general =
                        JsonConvert.DeserializeObject<GeneralResponse>(json);

                    bookings =
                        JsonConvert.DeserializeObject<List<GetBookingDTO>>
                        (general.Data.ToString());
                }
            }
            catch
            {
            }

            // Sort latest bookings first
            bookings = bookings
                .OrderByDescending(x => x.ID)       // or x.CheckIn
                .ToList();

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages =
                (int)Math.Ceiling((double)bookings.Count / pageSize);

            bookings = bookings
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return View(bookings);
        }

        public async Task<IActionResult> BookingDetails(int id)
        {
            bool tokenExisted = CheckSessionToken();

            if (!tokenExisted)
            {
                return RedirectToAction("Register", "Account");
            }

            //-------------------------------------------------

            GetBookingWithRoomsDTO getBookingWithRoomsDTO = new GetBookingWithRoomsDTO();

            try
            {
                HttpResponseMessage httpResponse = await httpClient.GetAsync($"Booking/GetByID/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string jsonResponse = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize the entire response into GeneralResponse
                    GeneralResponse? generalResponse = JsonConvert.DeserializeObject<GeneralResponse>(jsonResponse);

                    if (generalResponse?.IsSuccess ?? false)
                    {
                        // Deserialize data into List<GetHotelDTO>
                        getBookingWithRoomsDTO = JsonConvert.DeserializeObject<GetBookingWithRoomsDTO>(generalResponse?.Data?.ToString());
                    }
                    else
                    {
                        // Handle unsuccessful response
                        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                    }
                }
                else
                {
                    // Handle unsuccessful HTTP response
                    ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                }
            }
            catch (Exception ex)
            {
                // Here we're just adding a model error
                ModelState.AddModelError(string.Empty, $"Error occurred: {ex.Message}");
            }

            return View("BookingDetails", getBookingWithRoomsDTO);
        }

        [HttpGet]
        public async Task<IActionResult> Book(int branchID)
        {
            bool tokenExisted = CheckSessionToken();

            if (!tokenExisted)
            {
                return RedirectToAction("Register", "Account");
            }

            //-------------------------------------------

            int? customerID = await GetCustomerIDFromSession();

            if (customerID is null)
            {
                ModelState.AddModelError(string.Empty, $"Can't Parse CustomerID ({customerID}) from Session , " +
                                                       $"Not found or Invalid Format");

                return RedirectToAction("Login", "Account");
            }
            else
            {
                PostBookingDTO postBookingDTO = new PostBookingDTO();
                postBookingDTO.BranchID = branchID;
                postBookingDTO.customerID = (int)customerID;

                return View(postBookingDTO);
            }


            //if (int.TryParse(HttpContext.Session.GetString("CustomerID"), out int customerID))
            //{
            //    GetCustomerDTO? getCustomerDTO = await GetCustomerByID(customerID);

            //    if (getCustomerDTO is null)
            //    {
            //        ModelState.AddModelError(string.Empty, $"Can't find customer with this ID : ({customerID})");
            //        return RedirectToAction("Login", "Account");
            //    }
            //    else
            //    {
            //        PostBookingDTO postBookingDTO = new PostBookingDTO();
            //        postBookingDTO.BranchID = branchID;
            //        postBookingDTO.customerID = customerID;

            //        return View(postBookingDTO);
            //    }
            //}
            //else
            //{
            //    ModelState.AddModelError(string.Empty, "Can't Parse CustomerID from Session , Not found or Invalid Format");
            //    return RedirectToAction("Login", "Account");
            //}
        }

        [HttpPost]
        public IActionResult BookRooms(PostBookingDTO postBookingDTO)
        {
            bool tokenExisted = CheckSessionToken();

            if (!tokenExisted)
            {
                return RedirectToAction("Register", "Account");
            }

            //-------------------------------------------

            if (postBookingDTO?.NumberOfRooms == 0)
            {
                ModelState.AddModelError(string.Empty, $"Number Of Rooms Must be bigger than Zero .");

                return RedirectToAction("Book", new { branchID = postBookingDTO.BranchID });
            }

            if (postBookingDTO.CheckIn <= DateTime.Now ||
                postBookingDTO.CheckOut <= DateTime.Now ||
                postBookingDTO.CheckIn >= postBookingDTO.CheckOut)
            {
                //ModelState.AddModelError(string.Empty, $"Invalid Check-in and Check-out Times ," +
                //                                        $"both times should be in the future not past , " +
                //                                        $"Checkout Date must be after Checkin Date");

                return RedirectToAction("Book");
            }

            List<PostRoomDTO> postRoomDTOs = new List<PostRoomDTO>(postBookingDTO.NumberOfRooms);

            postBookingDTO.postRoomDTOs = postRoomDTOs;

            //ViewBag.NoOfRooms = postBookingDTO.NumberOfRooms;

            return View(postBookingDTO);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitBooking(PostBookingDTO postBookingDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                HttpResponseMessage httpResponse = await httpClient.PostAsJsonAsync("Booking/Add", postBookingDTO);

                if (httpResponse.IsSuccessStatusCode)
                {
                    string jsonResponse = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize the entire response into GeneralResponse
                    GeneralResponse? generalResponse = JsonConvert.DeserializeObject<GeneralResponse>(jsonResponse);

                    if (generalResponse?.IsSuccess ?? false)
                    {
                        //HttpContext.Session.Set("CustomerID", Encoding.UTF8.GetBytes(generalResponse.Data.ToJson()));

                        if (int.TryParse(HttpContext.Session.GetString("CustomerID"), out int customerID))
                        {
                            GetCustomerDTO? getCustomerDTO = await GetCustomerByID(customerID);

                            if (getCustomerDTO is null)
                            {
                                ModelState.AddModelError(string.Empty, $"Can't find customer with this ID : ({customerID})");
                            }
                            else
                            {

                                return RedirectToAction("BookingSuccess");

                            }
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Can't Parse CustomerID from Session , Not found or Invalid Format");
                        }

                        return View("Login");
                    }
                    else
                    {
                        // Handle unsuccessful response
                        ModelState.AddModelError(string.Empty, $"Server Message : {generalResponse?.Message} ");
                    }
                }
                else
                {
                    // Handle unsuccessful HTTP response
                    ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Error occurred: {ex.Message}");
            }

            return View("Book");
        }

        private bool CheckSessionToken()
        {
            var token = HttpContext.Session.GetString("Token");
            var tokenExpired = HttpContext.Session.GetString("TokenExpires");

            if (string.IsNullOrEmpty(token))
            {
                return false;
            }
            return true;
        }

        private async Task<GetCustomerDTO> GetCustomerByID(int id)
        {
            GetCustomerDTO? getCustomerDTO = new GetCustomerDTO();

            try
            {
                HttpResponseMessage httpResponse = await httpClient.GetAsync($"Customer/GetByID/{id}");

                if (httpResponse.IsSuccessStatusCode)
                {
                    string jsonResponse = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize the entire response into GeneralResponse
                    GeneralResponse? generalResponse = JsonConvert.DeserializeObject<GeneralResponse>(jsonResponse);

                    if (generalResponse?.IsSuccess ?? false)
                    {
                        // Deserializing data 
                        getCustomerDTO = JsonConvert.DeserializeObject<GetCustomerDTO>(generalResponse?.Data?.ToString());
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                    }
                }
                else
                {
                    // Handle unsuccessful HTTP response
                    ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                }
            }
            catch (Exception ex)
            {
                // Here we're just adding a model error
                ModelState.AddModelError(string.Empty, $"Error occurred: {ex.Message}");
            }

            return getCustomerDTO;
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Hotel/BookingSuccess")]
        public IActionResult BookingSuccess()
        {
            return View();
        }

        private async Task<int?> GetCustomerIDFromSession()
        {
            if (int.TryParse(HttpContext.Session.GetString("CustomerID"), out int customerID))
            {
                GetCustomerDTO? getCustomerDTO = await GetCustomerByID(customerID);

                if (getCustomerDTO is null)
                {
                    ModelState.AddModelError(string.Empty, $"Can't find customer with this ID : ({customerID})");
                    //RedirectToAction("Login", "Account");
                    return null;
                }
                else
                {
                    //PostBookingDTO postBookingDTO = new PostBookingDTO();
                    //postBookingDTO.BranchID = branchID;
                    //postBookingDTO.customerID = customerID;

                    //return View(postBookingDTO);
                    return customerID;
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can't Parse CustomerID from Session , Not found or Invalid Format");
                //return RedirectToAction("Login", "Account");
                return null;
            }

        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin())
                return AccessDenied();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HotelViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (!IsAdmin())
                return AccessDenied();

            var response =
                await httpClient.PostAsJsonAsync(
                    "Hotel/Create",
                    model);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
                return AccessDenied();
            HotelViewModel hotel =
                new HotelViewModel();

            HttpResponseMessage response =
                await httpClient.GetAsync(
                    $"Hotel/GetByID/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json =
                    await response.Content
                        .ReadAsStringAsync();

                var result =
                    JsonConvert.DeserializeObject
                    <GeneralResponse>(json);

                hotel =
                    JsonConvert.DeserializeObject
                    <HotelViewModel>
                    (result.Data.ToString());
            }

            return View(hotel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HotelViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (!IsAdmin())
                return AccessDenied();

            HttpResponseMessage response =
                await httpClient.PutAsJsonAsync(
                    $"Hotel/Update/{id}",
                    model);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            HotelViewModel hotel =
                new HotelViewModel();
            if (!IsAdmin())
                return AccessDenied();

            HttpResponseMessage response =
                await httpClient.GetAsync(
                    $"Hotel/GetByID/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json =
                    await response.Content
                        .ReadAsStringAsync();

                var result =
                    JsonConvert.DeserializeObject
                    <GeneralResponse>(json);

                hotel =
                    JsonConvert.DeserializeObject
                    <HotelViewModel>
                    (result.Data.ToString());
            }

            return View(hotel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            HttpResponseMessage response =
                await httpClient.DeleteAsync(
                    $"Hotel/Delete/{id}");
            if (!IsAdmin())
                return AccessDenied();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CreateBranch(int hotelId)
        {
            BranchViewModel model =
                new BranchViewModel();

            model.HotelID = hotelId;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBranch(BranchViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (!IsAdmin())
                return AccessDenied();

            try
            {
                HttpResponseMessage response =
                    await httpClient.PostAsJsonAsync(
                        "Branch",
                        model);

                string result =
                    await response.Content
                        .ReadAsStringAsync();

                ModelState.AddModelError(
                    "",
                    $"Status : {response.StatusCode}");

                ModelState.AddModelError(
                    "",
                    $"Response : {result}");

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(
                        "HotelBranches",
                        new { id = model.HotelID });
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    ex.ToString());
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditBranch(int id)
        {
            if (!IsAdmin())
                return AccessDenied();
            BranchViewModel branch = new BranchViewModel();

            HttpResponseMessage response =
                await httpClient.GetAsync($"Branch/{id}");

            if (response.IsSuccessStatusCode)
            {
                string json =
                    await response.Content.ReadAsStringAsync();

                GeneralResponse result =
                    JsonConvert.DeserializeObject<GeneralResponse>(json);

                branch =
                    JsonConvert.DeserializeObject<BranchViewModel>(
                        result.Data.ToString());
            }

            return View(branch);
        }
        [HttpPost]
        public async Task<IActionResult> EditBranch(BranchViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (!IsAdmin())
                return AccessDenied();

            PostBranchDTO dto = new PostBranchDTO()
            {
                Country = model.Country,
                State = model.State,
                City = model.City,
                Street = model.Street,
                PostalCode = model.PostalCode,
                HotelID = model.HotelID
            };

            HttpResponseMessage response =
                await httpClient.PutAsJsonAsync(
                    $"Branch/{model.ID}",
                    dto);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(
                    "HotelBranches",
                    new
                    {
                        hotelId = model.HotelID
                    });
            }

            string error =
                await response.Content.ReadAsStringAsync();

            ModelState.AddModelError("", error);

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            if (!IsAdmin())
                return AccessDenied();
            BranchViewModel branch = new();

            HttpResponseMessage response =
                await httpClient.GetAsync($"Branch/{id}");

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();

                GeneralResponse result =
                    JsonConvert.DeserializeObject<GeneralResponse>(json);

                branch =
                    JsonConvert.DeserializeObject<BranchViewModel>(
                        result.Data.ToString());
            }

            return View(branch);
        }

        [HttpPost, ActionName("DeleteBranch")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> DeleteBranchConfirmed(int id, int hotelId)
        {
            HttpResponseMessage response =
                await httpClient.DeleteAsync($"Branch/{id}");
            if (!IsAdmin())
                return AccessDenied();

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("HotelBranches",
                    new { hotelId });
            }

            return View();
        }
    }
}