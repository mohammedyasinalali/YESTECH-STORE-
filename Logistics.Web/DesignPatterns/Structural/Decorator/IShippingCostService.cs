namespace Logistics.Web.DesignPatterns.Structural.Decorator
{
    // Component Interface - base for all shipping cost calculations
    public interface IShippingCostService
    {
        decimal CalculateCost();
        string GetDescription();
    }
}
