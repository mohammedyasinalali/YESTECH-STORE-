using Logistics.Web.DesignPatterns.Structural.Composite;

namespace Logistics.Web.DesignPatterns.Behavioral.Observer
{
    // Observer Interface - anyone who wants to be notified about low stock implements this
    public interface IStockObserver
    {
        void Update(IProductComponent product, int threshold);
    }
}
