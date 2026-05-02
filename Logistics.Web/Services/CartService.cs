using Logistics.Web.Models;
using System.Text.Json;

namespace Logistics.Web.Services
{
    /// <summary>
    /// Cart service that persists the shopping cart in ASP.NET Core Session as JSON.
    /// Simple and effective for demo purposes without requiring a DB table.
    /// </summary>
    public static class CartService
    {
        private const string CartKey = "ShoppingCart";

        public static List<CartItem> GetCart(ISession session)
        {
            var json = session.GetString(CartKey);
            if (string.IsNullOrEmpty(json))
                return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        public static void SaveCart(ISession session, List<CartItem> cart)
        {
            session.SetString(CartKey, JsonSerializer.Serialize(cart));
        }

        public static void AddItem(ISession session, CartItem item)
        {
            var cart = GetCart(session);
            var existing = cart.FirstOrDefault(c => c.ProductId == item.ProductId);
            if (existing != null)
                existing.Quantity += item.Quantity;
            else
                cart.Add(item);
            SaveCart(session, cart);
        }

        public static void RemoveItem(ISession session, int productId)
        {
            var cart = GetCart(session);
            cart.RemoveAll(c => c.ProductId == productId);
            SaveCart(session, cart);
        }

        public static void UpdateQuantity(ISession session, int productId, int qty)
        {
            var cart = GetCart(session);
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                if (qty <= 0)
                    cart.Remove(item);
                else
                    item.Quantity = qty;
            }
            SaveCart(session, cart);
        }

        public static void ClearCart(ISession session) =>
            session.Remove(CartKey);

        public static int GetItemCount(ISession session) =>
            GetCart(session).Sum(c => c.Quantity);

        public static decimal GetTotal(ISession session) =>
            GetCart(session).Sum(c => c.LineTotal);
    }
}
