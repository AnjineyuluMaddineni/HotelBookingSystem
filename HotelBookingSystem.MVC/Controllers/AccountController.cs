using HotelBookingSystem.Core.DTOs;
using HotelBookingSystem.MVC.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace HotelBookingSystem.MVC.Controllers
{
    public class AccountController : Controller
    {
        //Uri baseAddress = new Uri("http://localhost:5006/api/");

        private readonly HttpClient httpClient;
        //private readonly IHttpClientFactory httpClientFactory;

        public AccountController
          (IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = new Uri("http://localhost:5006/api/");
        }

        //***********************************************

        public IActionResult Index()
        {
            return View("Register");
        }

        [HttpGet]
        public IActionResult Register()
        {
            Logout();

            return View("Register");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterUserDTO userVM)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                HttpResponseMessage httpResponse = await httpClient.PostAsJsonAsync("Account/Register", userVM);

                if (httpResponse.IsSuccessStatusCode)
                {
                    string jsonResponse = await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize the entire response into GeneralResponse
                    GeneralResponse? generalResponse = JsonConvert.DeserializeObject<GeneralResponse>(jsonResponse);

                    if (generalResponse?.IsSuccess ?? false)
                    {
                        return RedirectToAction("RegisterSuccess");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, $"Server : {generalResponse.Data}");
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

            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return Logout();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LogInUserDTO userVM)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                HttpResponseMessage httpResponse =
                    await httpClient.PostAsJsonAsync("Account/Login", userVM);

                if (httpResponse.IsSuccessStatusCode)
                {
                    string jsonResponse =
                        await httpResponse.Content.ReadAsStringAsync();

                    // Deserialize the API response
                    GeneralResponse? generalResponse =
                        JsonConvert.DeserializeObject<GeneralResponse>(jsonResponse);

                    if (generalResponse?.IsSuccess ?? false)
                    {
                        // Customer ID
                        long customerIdLong = generalResponse.Data;
                        int customerId = (int)customerIdLong;

                        // Store Session
                        HttpContext.Session.SetString(
                            "Token",
                            generalResponse.Token ?? "");

                        HttpContext.Session.SetString(
                            "TokenExpires",
                            generalResponse.Expired?.ToString() ?? "");

                        HttpContext.Session.SetString(
                            "CustomerID",
                            customerId.ToString());

                        HttpContext.Session.SetString(
                            "Role",
                            generalResponse.Role ?? "");

                        // Create Claims
                        List<Claim> claims = new List<Claim>()
                        {
                         new Claim(ClaimTypes.Name, userVM.UserName),
                            new Claim(ClaimTypes.Role, generalResponse.Role ?? ""),
                            new Claim("CustomerID", customerId.ToString())
                         };

                        ClaimsIdentity identity = new ClaimsIdentity(
                            claims,
                            CookieAuthenticationDefaults.AuthenticationScheme);

                        ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            principal);

                        return RedirectToAction("LoginSuccess");
                    }
                    else
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            "Invalid username or password. Please try again.");
                    }
                }
                else
                {
                    // Handle unsuccessful HTTP response
                    ViewBag.ResponseMessage =
                        "A server error occurred. Please contact the administrator.";

                    ModelState.AddModelError(
                        string.Empty,
                        "A server error occurred. Please contact the administrator.");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ResponseMessage =
                    $"An error occurred: {ex.Message}";

                ModelState.AddModelError(
                    string.Empty,
                    $"An error occurred: {ex.Message}");
            }

            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("account/RegisterSuccess")]
        public IActionResult RegisterSuccess()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("account/LoginSuccess")]
        [Authorize]
        public IActionResult LoginSuccess()
        {
            return View();
        }

        [HttpGet]
        [Route("account/debug-session")]
        public IActionResult DebugSession()
        {
            var token = HttpContext.Session.GetString("Token");
            var tokenExpired = HttpContext.Session.GetString("TokenExpires");

            if (string.IsNullOrEmpty(token))
            {
                return Content("Token was not found in the session.");
            }

            return Content($"Token found in the session: {token} and the Expire Date: {tokenExpired}");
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

        public IActionResult Logout()
        {
            bool tokenExisted = CheckSessionToken();

            if (tokenExisted)
            {
                // clear session first before registering new customer
                HttpContext.Session.Clear();
            }

            // to make sure Session is Empty :

            bool tokenExistedAgain = CheckSessionToken();

            if (tokenExistedAgain)
            {
                throw new Exception("Can't Clear Session before Regisering a new User .");
            }

            return View("Login");
        }

        public IActionResult SessionData()
        {
            string role = HttpContext.Session.GetString("Role");
            string customerId = HttpContext.Session.GetString("CustomerID");
            string token = HttpContext.Session.GetString("Token");

            return Content(
                $"Role : {role}\n" +
                $"CustomerID : {customerId}\n" +
                $"Token : {token}");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}