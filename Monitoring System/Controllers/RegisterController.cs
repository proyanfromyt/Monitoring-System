using Microsoft.AspNetCore.Mvc;
using MonitoringSystem.Models;

namespace MonitoringSystem.Controllers
{
    public class RegisterController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(User user)
        {
            // In future: Save to Database
            // For now, just redirect to Login
            TempData["Success"] = "Account created successfully! You can now log in.";
            return RedirectToAction("Index", "Login");
        }
    }
}
