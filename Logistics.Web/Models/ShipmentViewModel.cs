namespace Logistics.Web.Models
{
    public class ShipmentViewModel
    {
        public string SelectedProvider { get; set; }
        public double Weight { get; set; }
        public double Distance { get; set; }
        
        // Results
        public string TrackingNumber { get; set; }
        public decimal CalculatedPrice { get; set; }
        public string Logs { get; set; }
    }
}
