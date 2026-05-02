namespace Logistics.Web.DesignPatterns.Behavioral.Strategy
{
    // Strategy Interface - every payment method must implement this
    public interface IPaymentStrategy
    {
        string GetMethodName();
        bool Pay(decimal amount, out string receiptInfo);
    }
}
