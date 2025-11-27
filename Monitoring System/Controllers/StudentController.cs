using Microsoft.AspNetCore.Mvc;

namespace MonitoringSystem.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
