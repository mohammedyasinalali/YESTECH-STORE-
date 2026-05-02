namespace Logistics.Web.DesignPatterns.Behavioral.State
{
    // State: Pending - can be Approved or Cancelled
    public class PendingState : IOrderState
    {
        public string GetStateName() => "⏳ Beklemede";
        public void Approve(OrderContext order) => order.SetState(new ApprovedState());
        public void Cancel(OrderContext order)  => order.SetState(new CancelledState());
        public void Prepare(OrderContext order) => throw new InvalidOperationException("Order must be Approved first.");
        public void Ship(OrderContext order)    => throw new InvalidOperationException("Order must be Approved first.");
        public void Deliver(OrderContext order) => throw new InvalidOperationException("Order must be Approved first.");
        public void Return(OrderContext order)  => throw new InvalidOperationException("Cannot return a pending order.");
    }

    // State: Approved - can be Prepared or Cancelled
    public class ApprovedState : IOrderState
    {
        public string GetStateName() => "✅ Onaylandı";
        public void Prepare(OrderContext order) => order.SetState(new PreparingState());
        public void Cancel(OrderContext order)  => order.SetState(new CancelledState());
        public void Approve(OrderContext order) => throw new InvalidOperationException("Already approved.");
        public void Ship(OrderContext order)    => throw new InvalidOperationException("Order must be Prepared first.");
        public void Deliver(OrderContext order) => throw new InvalidOperationException("Order must be Shipped first.");
        public void Return(OrderContext order)  => throw new InvalidOperationException("Cannot return an approved order.");
    }

    // State: Preparing - can only be Shipped
    public class PreparingState : IOrderState
    {
        public string GetStateName() => "📦 Hazırlanıyor";
        public void Ship(OrderContext order)    => order.SetState(new ShippedState());
        public void Approve(OrderContext order) => throw new InvalidOperationException("Already approved.");
        public void Prepare(OrderContext order) => throw new InvalidOperationException("Already preparing.");
        public void Deliver(OrderContext order) => throw new InvalidOperationException("Must ship first.");
        public void Cancel(OrderContext order)  => throw new InvalidOperationException("Cannot cancel while preparing.");
        public void Return(OrderContext order)  => throw new InvalidOperationException("Cannot return while preparing.");
    }

    // State: Shipped - can be Delivered or Returned (if defective)
    public class ShippedState : IOrderState
    {
        public string GetStateName() => "🚚 Kargoda";
        public void Deliver(OrderContext order) => order.SetState(new DeliveredState());
        public void Return(OrderContext order)  => order.SetState(new ReturnedState());
        public void Approve(OrderContext order) => throw new InvalidOperationException("Already shipped.");
        public void Prepare(OrderContext order) => throw new InvalidOperationException("Already shipped.");
        public void Ship(OrderContext order)    => throw new InvalidOperationException("Already shipped.");
        // KEY RULE: Cannot cancel a shipped order
        public void Cancel(OrderContext order)  => throw new InvalidOperationException("❌ Cannot cancel a SHIPPED order. Use Return instead.");
    }

    // State: Delivered - terminal state, can only be Returned
    public class DeliveredState : IOrderState
    {
        public string GetStateName() => "🎉 Teslim Edildi";
        public void Return(OrderContext order)  => order.SetState(new ReturnedState());
        public void Approve(OrderContext order) => throw new InvalidOperationException("Order is already delivered.");
        public void Prepare(OrderContext order) => throw new InvalidOperationException("Order is already delivered.");
        public void Ship(OrderContext order)    => throw new InvalidOperationException("Order is already delivered.");
        public void Deliver(OrderContext order) => throw new InvalidOperationException("Order is already delivered.");
        public void Cancel(OrderContext order)  => throw new InvalidOperationException("Order is already delivered.");
    }

    // State: Cancelled - terminal state
    public class CancelledState : IOrderState
    {
        public string GetStateName() => "🚫 İptal Edildi";
        public void Approve(OrderContext order) => throw new InvalidOperationException("Order is cancelled.");
        public void Prepare(OrderContext order) => throw new InvalidOperationException("Order is cancelled.");
        public void Ship(OrderContext order)    => throw new InvalidOperationException("Order is cancelled.");
        public void Deliver(OrderContext order) => throw new InvalidOperationException("Order is cancelled.");
        public void Cancel(OrderContext order)  => throw new InvalidOperationException("Already cancelled.");
        public void Return(OrderContext order)  => throw new InvalidOperationException("Order is cancelled.");
    }

    // State: Returned
    public class ReturnedState : IOrderState
    {
        public string GetStateName() => "↩️ İade Edildi";
        public void Approve(OrderContext order) => throw new InvalidOperationException("Order is returned.");
        public void Prepare(OrderContext order) => throw new InvalidOperationException("Order is returned.");
        public void Ship(OrderContext order)    => throw new InvalidOperationException("Order is returned.");
        public void Deliver(OrderContext order) => throw new InvalidOperationException("Order is returned.");
        public void Cancel(OrderContext order)  => throw new InvalidOperationException("Order is returned.");
        public void Return(OrderContext order)  => throw new InvalidOperationException("Already returned.");
    }
}
