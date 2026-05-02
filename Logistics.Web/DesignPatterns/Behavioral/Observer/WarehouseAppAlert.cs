using Logistics.Web.DesignPatterns.Structural.Composite;

namespace Logistics.Web.DesignPatterns.Behavioral.Observer
{
    // Concrete Observer 2: Sends an in-app notification to the Warehouse Worker
    public class WarehouseAppAlert : IStockObserver
    {
        public string LastAlertMessage { get; private set; } = string.Empty;

        public void Update(IProductComponent product, int threshold)
        {
            LastAlertMessage = $"[APP NOTIFICATION to Warehouse] 🔔 Stock alert for '{product.GetName()}': " +
                               $"Only {product.GetStock()} units left (min: {threshold}). Please check inventory.";
        }
    }
}
