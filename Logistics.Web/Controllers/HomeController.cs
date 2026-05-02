using Logistics.Web.DesignPatterns.Creational.Factory;
using Logistics.Web.DesignPatterns.Creational.Singleton;
using Logistics.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Logistics.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var logger = SystemLogger.GetInstance();
            var model = new ShipmentViewModel
            {
                Logs = logger.ReadAllLogs()
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult CreateShipment(ShipmentViewModel model)
        {
            var logger = SystemLogger.GetInstance();

            try
            {
                // 1. Use Factory Method to get the correct Adapter
                var provider = ShippingProviderFactory.CreateProvider(model.SelectedProvider);

                // 2. Use the provider (Adapter) to do the work
                model.TrackingNumber = provider.GenerateTrackingNumber();
                model.CalculatedPrice = provider.CalculateBasePrice(model.Weight, model.Distance);

                // 3. Log the successful action using Singleton
                logger.Log($"Shipment created via {model.SelectedProvider}. Tracking: {model.TrackingNumber}, Price: {model.CalculatedPrice:C}", "Admin");
            }
            catch (System.Exception ex)
            {
                logger.Log($"Error creating shipment: {ex.Message}", "System");
            }

            model.Logs = logger.ReadAllLogs();
            return View("Index", model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}