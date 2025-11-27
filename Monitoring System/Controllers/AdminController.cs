using Microsoft.AspNetCore.Mvc;

namespace MonitoringSystem.Controllers
{
    public class AdminController : Controller
    {
        // Attendance page
        public IActionResult Attendance()
        {
            return View();
        }

        // Users page
        public IActionResult Users()
        {
            return View();
        }

        // Messages page
        public IActionResult Messages()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View("Reports");
        }

    }
}
