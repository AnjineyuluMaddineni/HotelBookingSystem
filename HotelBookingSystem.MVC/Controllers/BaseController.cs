using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.MVC.Controllers
{
    public class BaseController : Controller
    {
        protected bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        protected bool IsCustomer()
        {
            return HttpContext.Session.GetString("Role") == "Customer";
        }

        protected IActionResult AccessDenied()
        {
            return RedirectToAction("AccessDenied", "Account");
        }
    }
}