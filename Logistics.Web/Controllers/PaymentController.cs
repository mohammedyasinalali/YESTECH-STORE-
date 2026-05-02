using Logistics.Web.DesignPatterns.Behavioral.Strategy;
using Logistics.Web.DesignPatterns.Creational.Singleton;
using Logistics.Web.DesignPatterns.Structural.Decorator;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.Web.Controllers
{
    // Controller for demonstrating Strategy (Payment) + Decorator (Shipping Cost) patterns
    public class PaymentController : Controller
    {
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult ProcessPayment(
            string paymentMethod,
            decimal orderAmount,
            double weight,
            double distance,
            bool addInsurance,
            bool addFragile,
            bool addExpress)
        {
            var logger = SystemLogger.GetInstance();

            // 1. DECORATOR PATTERN: Build shipping cost layer by layer
            IShippingCostService shipping = new BaseShippingCost(weight, distance);
            if (addInsurance) shipping = new InsuranceDecorator(shipping);
            if (addFragile)   shipping = new FragileItemDecorator(shipping);
            if (addExpress)   shipping = new ExpressDeliveryDecorator(shipping);

            var shippingCost = shipping.CalculateCost();
            var totalAmount  = orderAmount + shippingCost;

            // 2. STRATEGY PATTERN: Choose and execute the correct payment method
            IPaymentStrategy strategy = paymentMethod switch
            {
                "credit_card"    => new CreditCardPayment("4111111111111234"),
                "bank_transfer"  => new BankTransferPayment("TR33 0006 1005 1978 6457 8413 26"),
                "crypto"         => new CryptoPayment("1A1zP1eP5QGefi2DMPTfTL5SLmv7Divf"),
                _ => throw new ArgumentException("Unknown payment method")
            };

            strategy.Pay(totalAmount, out string receiptInfo);
            logger.Log($"Payment processed via {strategy.GetMethodName()} for {totalAmount:C}. Shipping: {shipping.GetDescription()}", "Customer");

            ViewBag.ShippingDescription = shipping.GetDescription();
            ViewBag.ShippingCost        = shippingCost;
            ViewBag.OrderAmount         = orderAmount;
            ViewBag.TotalAmount         = totalAmount;
            ViewBag.ReceiptInfo         = receiptInfo;

            return View("Index");
        }
    }
}