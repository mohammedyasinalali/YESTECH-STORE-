namespace Logistics.Web.DesignPatterns.Behavioral.State
{
    // State Interface - defines every possible action an order can take
    public interface IOrderState
    {
        string GetStateName();
        void Approve(OrderContext order);
        void Prepare(OrderContext order);
        void Ship(OrderContext order);
        void Deliver(OrderContext order);
        void Cancel(OrderContext order);
        void Return(OrderContext order);
    }
}
