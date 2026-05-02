using Logistics.Web.DesignPatterns.Behavioral.State;
using Logistics.Web.DesignPatterns.Creational.Singleton;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Web.Controllers
{
    // Controller for demonstrating the State Pattern (Order Lifecycle)
    public class OrderController : Controller
    {
        // Simulate a single order in session-like static variable for demo purposes
        private static OrderContext? _demoOrder = null;
        private static string _lastError = "";

        public IActionResult Index()
        {
            if (_demoOrder == null)
                _demoOrder = new OrderContext(1001, "Laptop HP (Order Demo)");
            
            ViewBag.Order = _demoOrder;
            ViewBag.Error = _lastError;
            _lastError = "";
            return View();
        }

        [HttpPost]
        public IActionResult DoAction(string action)
        {
            if (_demoOrder == null)
                _demoOrder = new OrderContext(1001, "Laptop HP (Order Demo)");

            var logger = SystemLogger.GetInstance();
            _lastError = "";

            try
            {
                switch (action)
                {
                    case "approve":  _demoOrder.Approve();  break;
                    case "prepare":  _demoOrder.Prepare();  break;
                    case "ship":     _demoOrder.Ship();     break;
                    case "deliver":  _demoOrder.Deliver();  break;
                    case "cancel":   _demoOrder.Cancel();   break;
                    case "return":   _demoOrder.Return();   break;
                    case "reset":
                        _demoOrder = new OrderContext(new Random().Next(1000, 9999), "Sample Product");
                        break;
                }
                logger.Log($"Order #{_demoOrder.OrderId}: Action '{action}' → {_demoOrder.GetCurrentStateName()}", "Admin");
            }
            catch (InvalidOperationException ex)
            {
                _lastError = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
