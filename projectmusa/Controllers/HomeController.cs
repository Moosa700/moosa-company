using Microsoft.AspNetCore.Mvc;
using projectmusa.Models;
using projectmusa.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace projectmusa.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // ======== Register Page GET ========
        public IActionResult Register()
        {
            return View();
        }

        // ======== Register POST ========
        [HttpPost]
        public IActionResult Register(Reg model)
        {
            if (ModelState.IsValid)
            {
                // Check if email or username already exists
                if (_context.Register.Any(u => u.Email == model.Email || u.Username == model.Username))
                {
                    ModelState.AddModelError("", "Username or Email already exists.");
                    return View(model);
                }

                // Hash password and confirm password
                model.Password = HashPassword(model.Password);
                model.ConfirmPassword = HashPassword(model.ConfirmPassword);
                model.Role = "User"; // default role

                _context.Register.Add(model);
                _context.SaveChanges();

                ViewBag.Message = "Registration successful.";
                return RedirectToAction("Login");
            }

            return View(model);
        }


        public IActionResult Index()
        {
            return View();
        }
        // ======== Login Page GET ========
        public IActionResult Login()
        {
            return View();
        }

        // ======== Login POST ========
        [HttpPost]
        public IActionResult Login(Reg model)
        {
            if (ModelState.IsValid)
            {
                string hashedPassword = HashPassword(model.Password);
                var user = _context.Register
                            .FirstOrDefault(u => u.Username == model.Username && u.Password == hashedPassword);

                if (user != null)
                {
                    // Optional: Set session or cookie
                    ViewBag.Message = $"Welcome, {user.Username}!";
                    return RedirectToAction("Dashboard"); // or your home page
                }

                ModelState.AddModelError("", "Invalid username or password.");
            }

            return View(model);
        }

        // ======== Dashboard/Home Page ========
        public IActionResult Dashboard()
        {
            return View(); // Create this view
        }

        // ======== Hashing Helper ========
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
