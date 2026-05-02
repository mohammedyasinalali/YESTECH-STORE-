using Logistics.Web.DesignPatterns.Structural.Composite;

namespace Logistics.Web.DesignPatterns.Behavioral.Observer
{
    // Concrete Observer 1: Sends an email notification to the Purchasing Department
    public class PurchasingEmailAlert : IStockObserver
    {
        public string LastAlertMessage { get; private set; } = string.Empty;

        public void Update(IProductComponent product, int threshold)
        {
            LastAlertMessage = $"[EMAIL to Purchasing] ⚠️ URGENT: '{product.GetName()}' stock is LOW! " +
                               $"Current: {product.GetStock()}, Threshold: {threshold}. Please reorder immediately.";
            // In a real system: emailService.Send("purchasing@company.com", LastAlertMessage);
        }
    }
}
