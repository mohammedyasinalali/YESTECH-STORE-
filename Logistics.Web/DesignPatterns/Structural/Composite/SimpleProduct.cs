namespace Logistics.Web.DesignPatterns.Structural.Composite
{
    // Leaf Node - represents a simple, indivisible product (e.g., a pen, a mouse)
    public class SimpleProduct : IProductComponent
    {
        private readonly string _name;
        private decimal _price;
        private int _stock;

        public SimpleProduct(string name, decimal price, int stock)
        {
            _name = name;
            _price = price;
            _stock = stock;
        }

        public string GetName() => _name;
        public decimal GetPrice() => _price;
        public int GetStock() => _stock;
        public bool IsComposite() => false;

        public void DecreaseStock(int qty)
        {
            if (qty > _stock)
                throw new InvalidOperationException($"Not enough stock for {_name}.");
            _stock -= qty;
        }
    }
}
