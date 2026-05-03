using Logistics.Web.Data;
using Logistics.Web.Enums;
using Logistics.Web.Models;
using Logistics.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Web.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ShopController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(int? categoryId, string? search, string? sort)
        {
            ViewBag.Categories   = _db.Categories.ToList();
            ViewBag.UserName     = AuthService.GetUserName(HttpContext.Session);
            ViewBag.IsLoggedIn   = AuthService.IsAuthenticated(HttpContext.Session);
            ViewBag.UserRole     = AuthService.GetRole(HttpContext.Session);
            ViewBag.SelectedCat  = categoryId;
            ViewBag.SearchQuery  = search;

            var products = _db.Products.Include(p => p.Category).Include(p => p.Seller).AsQueryable();

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId);

            if (!string.IsNullOrEmpty(search))
                products = products.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

            products = sort switch
            {
                "price_asc"  => products.OrderBy(p => p.Price),
                "price_desc" => products.OrderByDescending(p => p.Price),
                "rating"     => products.OrderByDescending(p => p.Rating),
                _            => products.OrderByDescending(p => p.IsFeatured)
            };

            ViewBag.FeaturedProducts   = _db.Products.Include(p => p.Category).Where(p => p.IsFeatured).Take(5).ToList();
            ViewBag.BestSellerProducts = _db.Products.Include(p => p.Category).Where(p => p.IsBestSeller).Take(8).ToList();

            return View(products.ToList());
        }

        public IActionResult Product(int id)
        {
            var product = _db.Products.Include(p => p.Category).Include(p => p.Seller).FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            ViewBag.Related    = _db.Products.Where(p => p.CategoryId == product.CategoryId && p.Id != id).Take(4).ToList();
            ViewBag.UserName   = AuthService.GetUserName(HttpContext.Session);
            ViewBag.IsLoggedIn = AuthService.IsAuthenticated(HttpContext.Session);
            ViewBag.UserRole   = AuthService.GetRole(HttpContext.Session);
            ViewBag.Categories = _db.Categories.ToList();

            return View(product);
        }

        public IActionResult Orders()
        {
            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.UserName   = AuthService.GetUserName(HttpContext.Session);
            ViewBag.IsLoggedIn = AuthService.IsAuthenticated(HttpContext.Session);
            ViewBag.UserRole   = AuthService.GetRole(HttpContext.Session);

            var customerId = AuthService.GetUserId(HttpContext.Session);
            List<CustomerOrder> orders;

            if (customerId.HasValue)
                orders = _db.CustomerOrders
                            .Where(o => o.CustomerId == customerId)
                            .OrderByDescending(o => o.OrderDate)
                            .ToList();
            else
                orders = _db.CustomerOrders
                            .Where(o => o.CustomerId == null)
                            .OrderByDescending(o => o.OrderDate)
                            .Take(10)
                            .ToList();

            return View(orders);
        }

        public IActionResult OrderDetail(int id)
        {
            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.UserName   = AuthService.GetUserName(HttpContext.Session);
            ViewBag.IsLoggedIn = AuthService.IsAuthenticated(HttpContext.Session);
            ViewBag.UserRole   = AuthService.GetRole(HttpContext.Session);

            var order = _db.CustomerOrders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();

            // Fetch random products for recommendations
            ViewBag.RecommendedProducts = _db.Products.Take(5).ToList();

            return View(order);
        }
    }
}
