using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logistics.Web.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Price { get; set; }

        public decimal? OriginalPrice { get; set; } // Strike-through price for discounts

        public int StockQuantity { get; set; }

        public bool IsComposite { get; set; }

        public double Rating { get; set; } = 4.2;

        public int ReviewCount { get; set; } = 0;

        public bool IsFeatured { get; set; } = false;

        public bool IsBestSeller { get; set; } = false;

        public string? ImageEmoji { get; set; } = "📦"; // Emoji for placeholder image

        public string? ImageBgColor { get; set; } = "#f0f2f2"; // Background for product card

        // Foreign Keys
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public int? SellerId { get; set; }
        public AppUser? Seller { get; set; }
    }
}