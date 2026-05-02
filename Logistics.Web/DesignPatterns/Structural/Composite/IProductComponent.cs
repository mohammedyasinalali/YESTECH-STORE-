namespace Logistics.Web.DesignPatterns.Structural.Composite
{
    // Component Interface - works for both simple and complex products
    public interface IProductComponent
    {
        string GetName();
        decimal GetPrice();
        int GetStock();
        void DecreaseStock(int qty);
        bool IsComposite();
    }
}