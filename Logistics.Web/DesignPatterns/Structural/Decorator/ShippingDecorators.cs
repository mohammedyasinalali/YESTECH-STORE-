namespace Logistics.Web.DesignPatterns.Structural.Decorator
{
    // Concrete Component - the base shipping cost (weight + distance only)
    public class BaseShippingCost : IShippingCostService
    {
        private readonly double _weight;
        private readonly double _distanceKm;

        public BaseShippingCost(double weight, double distanceKm)
        {
            _weight = weight;
            _distanceKm = distanceKm;
        }

        public decimal CalculateCost() => (decimal)((_weight * 8) + (_distanceKm * 0.3));

        public string GetDescription() => $"Base Shipping ({_weight}kg, {_distanceKm}km)";
    }

    // Abstract Decorator - wraps any IShippingCostService
    public abstract class ShippingDecorator : IShippingCostService
    {
        protected readonly IShippingCostService _wrappee;
        protected ShippingDecorator(IShippingCostService wrappee) => _wrappee = wrappee;

        public virtual decimal CalculateCost() => _wrappee.CalculateCost();
        public virtual string GetDescription() => _wrappee.GetDescription();
    }

    // Concrete Decorator 1: Insurance surcharge (+15%)
    public class InsuranceDecorator : ShippingDecorator
    {
        public InsuranceDecorator(IShippingCostService wrappee) : base(wrappee) { }

        public override decimal CalculateCost() => _wrappee.CalculateCost() * 1.15m;
        public override string GetDescription() => _wrappee.GetDescription() + " + Insurance (Sigorta +15%)";
    }

    // Concrete Decorator 2: Fragile item protection (+25 TL flat fee)
    public class FragileItemDecorator : ShippingDecorator
    {
        public FragileItemDecorator(IShippingCostService wrappee) : base(wrappee) { }

        public override decimal CalculateCost() => _wrappee.CalculateCost() + 25m;
        public override string GetDescription() => _wrappee.GetDescription() + " + Fragile Protection (Kırılacak +25₺)";
    }

    // Concrete Decorator 3: Express delivery (+50%)
    public class ExpressDeliveryDecorator : ShippingDecorator
    {
        public ExpressDeliveryDecorator(IShippingCostService wrappee) : base(wrappee) { }

        public override decimal CalculateCost() => _wrappee.CalculateCost() * 1.50m;
        public override string GetDescription() => _wrappee.GetDescription() + " + Express Delivery (Hızlı Teslimat +50%)";
    }
}
