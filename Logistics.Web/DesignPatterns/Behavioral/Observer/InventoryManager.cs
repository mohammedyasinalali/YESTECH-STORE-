using Logistics.Web.DesignPatterns.Creational.Singleton;
using Logistics.Web.DesignPatterns.Structural.Composite;

namespace Logistics.Web.DesignPatterns.Behavioral.Observer
{
    // Subject - the Inventory Manager that tracks stock and notifies observers
    public class InventoryManager
    {
        private readonly List<IStockObserver> _observers = new();
        private readonly int _stockThreshold;

        // Store all notification messages to show in the UI
        public List<string> NotificationMessages { get; } = new();

        public InventoryManager(int stockThreshold = 5)
        {
            _stockThreshold = stockThreshold;
        }

        // Subscribe
        public void Attach(IStockObserver observer) => _observers.Add(observer);

        // Unsubscribe
        public void Detach(IStockObserver observer) => _observers.Remove(observer);

        // Notify all attached observers
        private void Notify(IProductComponent product)
        {
            var logger = SystemLogger.GetInstance();
            foreach (var observer in _observers)
            {
                observer.Update(product, _stockThreshold);
                // Collect messages for display in the UI
                if (observer is PurchasingEmailAlert email)
                {
                    NotificationMessages.Add(email.LastAlertMessage);
                    logger.Log(email.LastAlertMessage, "System-Observer");
                }
                else if (observer is WarehouseAppAlert app)
                {
                    NotificationMessages.Add(app.LastAlertMessage);
                    logger.Log(app.LastAlertMessage, "System-Observer");
                }
            }
        }

        // Called when stock changes; checks threshold and notifies if needed
        public void CheckAndNotify(IProductComponent product)
        {
            if (product.GetStock() <= _stockThreshold)
                Notify(product);
        }
    }
}
