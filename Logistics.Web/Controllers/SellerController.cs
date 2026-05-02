using Logistics.Web.Data;
using Logistics.Web.Enums;
using Logistics.Web.Models;
using Logistics.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers
{
    public class SellerController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SellerController(ApplicationDbContext db) => _db = db;

        private IActionResult? CheckAccess()
        {
            if (!AuthService.IsAuthenticated(HttpContext.Session))
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });
            if (!AuthService.HasRole(HttpContext.Session, UserRole.Seller, UserRole.Admin))
                return RedirectToAction("AccessDenied", "Account");
            return null;
        }

        public IActionResult Dashboard()
        {
            var check = CheckAccess();
            if (check != null) return check;

            var sellerId     = AuthService.GetUserId(HttpContext.Session)!.Value;
            var seller       = _db.Users.Find(sellerId);
            var myProducts   = _db.Products.Include(p => p.Category).Where(p => p.SellerId == sellerId).ToList();

            ViewBag.SellerName       = AuthService.GetUserName(HttpContext.Session);
            ViewBag.ShopName         = seller?.ShopName ?? "Mağazam";
            ViewBag.TotalProducts    = myProducts.Count;
            ViewBag.TotalStock       = myProducts.Sum(p => p.StockQuantity);
            ViewBag.BestSellerCount  = myProducts.Count(p => p.IsBestSeller);
            ViewBag.Categories       = _db.Categories.ToList();

            return View(myProducts);
        }

        [HttpPost]
        public IActionResult AddProduct(string name, string description, decimal price, decimal? originalPrice,
            int stockQuantity, int? categoryId, string? imageEmoji, string? imageBgColor, bool isFeatured)
        {
            var check = CheckAccess();
            if (check != null) return check;

            var sellerId = AuthService.GetUserId(HttpContext.Session)!.Value;
            var product  = new Product
            {
                Name           = name,
                Description    = description,
                Price          = price,
                OriginalPrice  = originalPrice,
                StockQuantity  = stockQuantity,
                CategoryId     = categoryId,
                SellerId       = sellerId,
                ImageEmoji     = imageEmoji ?? "📦",
                ImageBgColor   = imageBgColor ?? "#f0f2f2",
                IsFeatured     = isFeatured,
                Rating         = 0,
                ReviewCount    = 0
            };

            _db.Products.Add(product);
            _db.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int productId)
        {
            var check = CheckAccess();
            if (check != null) return check;

            var sellerId = AuthService.GetUserId(HttpContext.Session)!.Value;
            var product  = _db.Products.FirstOrDefault(p => p.Id == productId && p.SellerId == sellerId);
            if (product != null)
            {
                _db.Products.Remove(product);
                _db.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        public IActionResult Orders()
        {
            var check = CheckAccess();
            if (check != null) return check;

            var sellerId = AuthService.GetUserId(HttpContext.Session)!.Value;
            var orders = _db.CustomerOrders.Where(o => o.SellerId == sellerId).OrderByDescending(o => o.OrderDate).ToList();

            ViewBag.SellerName = AuthService.GetUserName(HttpContext.Session);
            return View(orders);
        }

        [HttpPost]
        public IActionResult UpdateOrderStatus(int orderId, string newStatus)
        {
            var check = CheckAccess();
            if (check != null) return check;

            var sellerId = AuthService.GetUserId(HttpContext.Session)!.Value;
            var order = _db.CustomerOrders.FirstOrDefault(o => o.Id == orderId && o.SellerId == sellerId);
            
            if (order != null)
            {
                order.Status = newStatus;
                _db.SaveChanges();
            }

            return RedirectToAction("Orders");
        }
    }
}