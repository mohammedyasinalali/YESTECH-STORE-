namespace Logistics.Web.DesignPatterns.Structural.Adapter
{
    // The standard interface our system expects
    public interface ICargoProvider
    {
        string GenerateTrackingNumber();
        decimal CalculateBasePrice(double weight, double distanceKm);
    }
}
