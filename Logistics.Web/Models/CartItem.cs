namespace Logistics.Web.Models
{
    /// <summary>
    /// Represents a single item in the shopping cart, stored in Session as JSON.
    /// </summary>
    public class CartItem
    {
        public int    ProductId     { get; set; }
        public string Name          { get; set; } = "";
        public string ImageEmoji    { get; set; } = "📦";
        public string ImageBgColor  { get; set; } = "#f0f2f2";
        public decimal Price        { get; set; }
        public decimal? OriginalPrice { get; set; }
        public int    Quantity      { get; set; } = 1;
        public int?   SellerId      { get; set; }
        public string? SellerName   { get; set; }
        public decimal LineTotal   => Price * Quantity;
    }
}