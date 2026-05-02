namespace Logistics.Web.Enums
{
    public enum UserRole
    {
        Admin,           // Full access - system administrator
        Seller,          // Manage own products and see their orders
        Customer,        // Browse store, place orders
        WarehouseWorker, // Manage warehouse inventory
        Courier          // Update shipment status
    }
}