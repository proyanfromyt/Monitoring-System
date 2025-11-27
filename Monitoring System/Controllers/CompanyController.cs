using Microsoft.AspNetCore.Mvc;

namespace MonitoringSystem.Controllers
{
    public class CompanyController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
