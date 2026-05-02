using System.ComponentModel.DataAnnotations;

namespace Logistics.Web.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string Icon { get; set; } = "📦";  // emoji icon for display
        public string Slug { get; set; } = "";
    }
}