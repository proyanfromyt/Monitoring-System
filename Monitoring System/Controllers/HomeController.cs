using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace MonitoringSystem.Controllers
{
    public class HomeController : Controller
    {
        // Redirect /Home/Index to Dashboard
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        // Dashboard: check if user is logged in using Session
        public IActionResult Dashboard()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username))
            {
                // User is not logged in, redirect to login
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Username = username;
            ViewBag.Role = role;
            ViewBag.Message = TempData["Success"];

            return View();
        }
    }
}
