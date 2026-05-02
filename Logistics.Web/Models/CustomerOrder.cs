using System.ComponentModel.DataAnnotations;

namespace Logistics.Web.Models
{
    /// <summary>
    /// Represents a customer order saved to the database after checkout.
    /// Status is managed via the State Design Pattern (see DesignPatterns/Behavioral/State).
    /// </summary>
    public class CustomerOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string OrderNumber { get; set; } = "";

        public int?   CustomerId   { get; set; }
        public string CustomerName { get; set; } = "Misafir";
        public int?   SellerId     { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Order status — changed via State Pattern (Pending → Processing → Shipped → Delivered / Cancelled)
        /// </summary>
        public string Status { get; set; } = "Pending";

        /// <summary>
        /// JSON-serialized list of items for display purposes (no separate OrderItem table needed for demo)
        /// </summary>
        public string ItemsSummary { get; set; } = "";

        public int ItemCount { get; set; }
    }
}