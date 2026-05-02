using System;

namespace Logistics.Web.DesignPatterns.Structural.Adapter
{
    // This adapter wraps the imaginary external "Aras" API
    public class ArasAdapter : ICargoProvider
    {
        public decimal CalculateBasePrice(double weight, double distanceKm)
        {
            // Aras specific pricing logic
            return (decimal)((weight * 10) + (distanceKm * 0.5));
        }

        public string GenerateTrackingNumber()
        {
            // Aras specific format
            return $"ARS-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
