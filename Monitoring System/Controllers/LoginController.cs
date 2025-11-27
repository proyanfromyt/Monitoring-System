using Microsoft.AspNetCore.Mvc;

namespace OJTMonitoringSystem.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Temporary login logic
            if (username == "admin" && password == "123")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else if (username == "student" && password == "123")
            {
                return RedirectToAction("Dashboard", "Student");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }
    }
}
