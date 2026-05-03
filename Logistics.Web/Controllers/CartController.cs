using Logistics.Web.Data;
using Logistics.Web.Models;
using Logistics.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var cart = CartService.GetCart(HttpContext.Session);
            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.UserName = AuthService.GetUserName(HttpContext.Session);
            ViewBag.IsLoggedIn = AuthService.IsAuthenticated(HttpContext.Session);
            ViewBag.UserRole = AuthService.GetRole(HttpContext.Session);
            return View(cart);
        }

        [HttpPost]
        public IActionResult Add(int productId, int quantity = 1, bool buyNow = false)
        {
            var product = _db.Products.Find(productId);
            if (product != null && product.StockQuantity >= quantity)
            {
                var cartItem = new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    SellerId = product.SellerId,
                    ImageEmoji = product.ImageEmoji,
                    ImageBgColor = product.ImageBgColor
                };
                CartService.AddItem(HttpContext.Session, cartItem);
            }

            if (buyNow)
            {
                return RedirectToAction("Index");
            }

            if (Request.Headers["Accept"].ToString().Contains("application/json"))
            {
                return Json(new { success = true, cartCount = CartService.GetItemCount(HttpContext.Session) });
            }

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                if (!referer.Contains("#")) 
                {
                    referer += $"#product-{productId}";
                }
                return Redirect(referer);
            }

            return RedirectToAction("Index", "Shop");
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            CartService.RemoveItem(HttpContext.Session, productId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var product = _db.Products.Find(productId);
            if (product != null && product.StockQuantity >= quantity)
            {
                CartService.UpdateQuantity(HttpContext.Session, productId, quantity);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Checkout()
        {
            var cart = CartService.GetCart(HttpContext.Session);
            if (!cart.Any()) return RedirectToAction("Index");

            var userId = AuthService.GetUserId(HttpContext.Session);
            var userName = AuthService.GetUserName(HttpContext.Session) ?? "Misafir";

            var groupedCart = cart.GroupBy(c => c.SellerId);
            var firstOrderId = 0;

            foreach (var group in groupedCart)
            {
                var summary = string.Join(", ", group.Select(c => $"{c.Quantity}x {c.Name}"));
                var order = new CustomerOrder
                {
                    OrderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(10, 99),
                    CustomerId = userId,
                    CustomerName = userName,
                    SellerId = group.Key,
                    OrderDate = DateTime.Now,
                    TotalAmount = group.Sum(c => c.LineTotal),
                    Status = "Beklemede",
                    ItemsSummary = summary.Length > 200 ? summary.Substring(0, 197) + "..." : summary,
                    ItemCount = group.Sum(c => c.Quantity)
                };
                
                // Deduct stock
                foreach (var item in group)
                {
                    var p = _db.Products.Find(item.ProductId);
                    if (p != null)
                    {
                        p.StockQuantity -= item.Quantity;
                        if (p.StockQuantity < 0) p.StockQuantity = 0;
                    }
                }

                _db.CustomerOrders.Add(order);
                _db.SaveChanges();
                
                if (firstOrderId == 0) firstOrderId = order.Id;
            }

            CartService.ClearCart(HttpContext.Session);

            return RedirectToAction("Success", new { orderId = firstOrderId });
        }

        public IActionResult Success(int orderId)
        {
            var order = _db.CustomerOrders.Find(orderId);
            if (order == null) return RedirectToAction("Index", "Shop");

            ViewBag.Categories = _db.Categories.ToList();
            ViewBag.UserName = AuthService.GetUserName(HttpContext.Session);
            ViewBag.IsLoggedIn = AuthService.IsAuthenticated(HttpContext.Session);
            ViewBag.UserRole = AuthService.GetRole(HttpContext.Session);

            return View(order);
        }
    }
}
