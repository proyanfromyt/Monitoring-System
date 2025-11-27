using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using MonitoringSystem.Data;
using MonitoringSystem.Models;
using System.Linq;

namespace MonitoringSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 Login GET
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 🔹 Login POST
        [HttpPost]
        public IActionResult Login(string username, string password, string roleString)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(roleString))
            {
                ViewBag.Error = "Please fill all fields.";
                return View();
            }

            if (!Enum.TryParse(roleString, out Role selectedRole))
            {
                ViewBag.Error = "Invalid role selected.";
                return View();
            }

            var user = _context.Users
                .FirstOrDefault(u => u.Username == username
                                  && u.Password == password
                                  && u.Role == selectedRole);

            if (user == null)
            {
                ViewBag.Error = "Invalid username, password, or role.";
                return View();
            }

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role.ToString());

            switch (user.Role)
            {
                case Role.Admin:
                    return RedirectToAction("Attendance", "Admin");
                case Role.Student:
                    return RedirectToAction("Index", "Student");
                case Role.Company:
                    return RedirectToAction("Index", "Company");
                default:
                    return RedirectToAction("Dashboard", "Home");
            }
        }

        // 🔹 Register GET
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // 🔹 Register POST
        [HttpPost]
        public IActionResult Register(User model, string roleString)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_context.Users.Any(u => u.Username == model.Username))
            {
                ViewBag.Error = "Username already exists!";
                return View(model);
            }

            if (!Enum.TryParse(roleString, out Role selectedRole))
            {
                ViewBag.Error = "Invalid role selected.";
                return View(model);
            }

            model.Role = selectedRole;

            _context.Users.Add(model);
            _context.SaveChanges();

            TempData["Success"] = "Registration successful! You can now log in.";
            return RedirectToAction("Login");
        }

        // 🔹 Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
