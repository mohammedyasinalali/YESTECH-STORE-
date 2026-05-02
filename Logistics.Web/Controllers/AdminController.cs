using Logistics.Web.Data;
using Logistics.Web.Enums;
using Logistics.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) => _db = db;

        private IActionResult? CheckAccess()
        {
            if (!AuthService.IsAuthenticated(HttpContext.Session))
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });
            if (!AuthService.HasRole(HttpContext.Session, UserRole.Admin))
                return RedirectToAction("AccessDenied", "Account");
            return null;
        }

        public IActionResult Dashboard()
        {
            var check = CheckAccess();
            if (check != null) return check;

            ViewBag.AdminName     = AuthService.GetUserName(HttpContext.Session);
            ViewBag.TotalUsers    = _db.Users.Count();
            ViewBag.TotalProducts = _db.Products.Count();
            ViewBag.TotalSellers  = _db.Users.Count(u => u.Role == UserRole.Seller);
            ViewBag.TotalCustomers = _db.Users.Count(u => u.Role == UserRole.Customer);
            ViewBag.Users         = _db.Users.ToList();
            ViewBag.Products      = _db.Products.Include(p => p.Category).Include(p => p.Seller).ToList();
            ViewBag.Categories    = _db.Categories.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult ChangeRole(int userId, string role)
        {
            var check = CheckAccess();
            if (check != null) return check;

            var user = _db.Users.Find(userId);
            if (user != null && Enum.TryParse<UserRole>(role, out var newRole))
            {
                user.Role = newRole;
                _db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult DeleteUser(int userId)
        {
            var check = CheckAccess();
            if (check != null) return check;

            var user = _db.Users.Find(userId);
            if (user != null && user.Role != UserRole.Admin)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }
    }
}
