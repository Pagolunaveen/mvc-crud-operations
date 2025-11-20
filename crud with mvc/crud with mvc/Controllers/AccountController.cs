using crud_with_mvc.context;
using crud_with_mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace crud_with_mvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                _db.Users.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(model);
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(x => x.Email == email && x.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid login details";
                return View();
            }

            // Save name temporarily
            HttpContext.Session.SetString("FirstName", user.FirstName);

            return RedirectToAction("MyAccount");
        }

        // My Account Page
        public IActionResult MyAccount()
        {
            string name = HttpContext.Session.GetString("FirstName");

            if (name == null)
                return RedirectToAction("Login");

            ViewBag.Name = name;
            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
