using Logistics.Web.Data;
using Logistics.Web.Enums;
using Logistics.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (AuthService.IsAuthenticated(HttpContext.Session))
                return RedirectBasedOnRole();

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password, string? returnUrl = null)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
            {
                ViewBag.Error = "E-posta veya şifre hatalı!";
                return View();
            }

            AuthService.SignIn(HttpContext.Session, user);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectBasedOnRole();
        }

        public IActionResult Logout()
        {
            AuthService.SignOut(HttpContext.Session);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectBasedOnRole()
        {
            var role = AuthService.GetRole(HttpContext.Session);
            return role switch
            {
                UserRole.Admin           => RedirectToAction("Dashboard", "Admin"),
                UserRole.Seller          => RedirectToAction("Dashboard", "Seller"),
                UserRole.WarehouseWorker => RedirectToAction("Index", "Inventory"),
                _                        => RedirectToAction("Index", "Shop")
            };
        }
    }
}