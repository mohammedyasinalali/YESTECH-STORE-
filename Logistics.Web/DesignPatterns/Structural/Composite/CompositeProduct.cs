namespace Logistics.Web.DesignPatterns.Structural.Composite
{
    // Composite Node - represents a complex product made of other products (e.g., a computer)
    // Price = sum of all children. Stock = min stock among children.
    public class CompositeProduct : IProductComponent
    {
        private readonly string _name;
        private readonly List<IProductComponent> _children = new();

        public CompositeProduct(string name)
        {
            _name = name;
        }

        public void Add(IProductComponent component) => _children.Add(component);
        public void Remove(IProductComponent component) => _children.Remove(component);
        public IReadOnlyList<IProductComponent> GetChildren() => _children;

        public string GetName() => _name;

        // Total price = sum of all parts
        public decimal GetPrice() => _children.Sum(c => c.GetPrice());

        // Stock = minimum available across all parts
        public int GetStock() => _children.Any() ? _children.Min(c => c.GetStock()) : 0;

        public bool IsComposite() => true;

        public void DecreaseStock(int qty)
        {
            foreach (var child in _children)
                child.DecreaseStock(qty);
        }
    }
}
