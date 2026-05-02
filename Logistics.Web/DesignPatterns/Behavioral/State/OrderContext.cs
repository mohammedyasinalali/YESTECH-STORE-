namespace Logistics.Web.DesignPatterns.Behavioral.State
{
    // Context class - represents an Order that has a current state
    public class OrderContext
    {
        public int OrderId { get; }
        public string ProductName { get; }
        public IOrderState CurrentState { get; private set; }
        public List<string> History { get; } = new();

        public OrderContext(int orderId, string productName)
        {
            OrderId = orderId;
            ProductName = productName;
            // Orders always start in Pending state
            SetState(new PendingState());
        }

        public void SetState(IOrderState state)
        {
            CurrentState = state;
            History.Add($"→ Moved to: {state.GetStateName()}");
        }

        public string GetCurrentStateName() => CurrentState.GetStateName();

        // Delegate actions to the current state
        public void Approve() => CurrentState.Approve(this);
        public void Prepare() => CurrentState.Prepare(this);
        public void Ship()    => CurrentState.Ship(this);
        public void Deliver() => CurrentState.Deliver(this);
        public void Cancel()  => CurrentState.Cancel(this);
        public void Return()  => CurrentState.Return(this);
    }
}