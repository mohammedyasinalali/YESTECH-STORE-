using Logistics.Web.Enums;
using System.ComponentModel.DataAnnotations;

namespace Logistics.Web.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = ""; // Plain text for demo purposes

        public UserRole Role { get; set; }

        // Used only when Role = Seller
        public string? ShopName { get; set; }
        public string? ShopDescription { get; set; }
    }
}