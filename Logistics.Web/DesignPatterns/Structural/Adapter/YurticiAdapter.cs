using System;

namespace Logistics.Web.DesignPatterns.Structural.Adapter
{
    // This adapter wraps the imaginary external "Yurtiçi" API
    public class YurticiAdapter : ICargoProvider
    {
        public decimal CalculateBasePrice(double weight, double distanceKm)
        {
            // Yurtiçi specific pricing logic (more expensive for weight, cheaper for distance)
            return (decimal)((weight * 15) + (distanceKm * 0.2));
        }

        public string GenerateTrackingNumber()
        {
            // Yurtiçi specific format
            return $"YRT-{DateTime.Now.Ticks}";
        }
    }
}
