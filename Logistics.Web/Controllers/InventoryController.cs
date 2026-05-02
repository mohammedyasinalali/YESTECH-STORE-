using Logistics.Web.DesignPatterns.Behavioral.Observer;
using Logistics.Web.DesignPatterns.Structural.Composite;
using Logistics.Web.DesignPatterns.Creational.Singleton;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Web.Controllers
{
    // Controller for demonstrating Composite + Observer patterns
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            // Build demo products using Composite pattern
            var products = GetDemoProducts();
            return View(products);
        }

        [HttpPost]
        public IActionResult Consume(string productName, int qty)
        {
            var products = GetDemoProducts();
            var logger = SystemLogger.GetInstance();

            // Setup Observer
            var manager = new InventoryManager(stockThreshold: 5);
            manager.Attach(new PurchasingEmailAlert());
            manager.Attach(new WarehouseAppAlert());

            var product = products.FirstOrDefault(p => p.GetName() == productName);
            if (product != null)
            {
                try
                {
                    product.DecreaseStock(qty);
                    logger.Log($"Stock decreased: {productName} by {qty}. Remaining: {product.GetStock()}", "Warehouse");
                    manager.CheckAndNotify(product);
                    ViewBag.Notifications = manager.NotificationMessages;
                }
                catch (InvalidOperationException ex)
                {
                    ViewBag.Error = ex.Message;
                }
            }

            return View("Index", products);
        }

        private List<IProductComponent> GetDemoProducts()
        {
            // Simple products (Leaf nodes)
            var mouse = new SimpleProduct("Logitech Mouse", 500m, 50);
            var keyboard = new SimpleProduct("Mech Keyboard", 1200m, 20);

            // Composite product: a PC Bundle (CompositeProduct)
            var pcBundle = new CompositeProduct("HP Gaming PC Bundle");
            pcBundle.Add(new SimpleProduct("CPU Intel i7", 8000m, 4));  // Only 4 left - low stock!
            pcBundle.Add(new SimpleProduct("RAM 16GB DDR5", 2500m, 15));
            pcBundle.Add(new SimpleProduct("SSD 512GB", 1800m, 12));

            return new List<IProductComponent> { mouse, keyboard, pcBundle };
        }
    }
}
