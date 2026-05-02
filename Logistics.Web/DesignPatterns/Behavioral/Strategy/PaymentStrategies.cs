namespace Logistics.Web.DesignPatterns.Behavioral.Strategy
{
    // Concrete Strategy 1: Credit Card Payment
    public class CreditCardPayment : IPaymentStrategy
    {
        private readonly string _cardNumber;
        public CreditCardPayment(string cardNumber) => _cardNumber = cardNumber;

        public string GetMethodName() => "Credit Card";

        public bool Pay(decimal amount, out string receiptInfo)
        {
            // Simulate card validation and charging
            receiptInfo = $"✅ Credit Card payment of {amount:C} successful. " +
                          $"Card: ****{_cardNumber[^4..]}. Auth code: CC-{Guid.NewGuid().ToString()[..6].ToUpper()}";
            return true;
        }
    }

    // Concrete Strategy 2: Bank Transfer
    public class BankTransferPayment : IPaymentStrategy
    {
        private readonly string _iban;
        public BankTransferPayment(string iban) => _iban = iban;

        public string GetMethodName() => "Bank Transfer (Havale)";

        public bool Pay(decimal amount, out string receiptInfo)
        {
            receiptInfo = $"✅ Bank Transfer of {amount:C} initiated to IBAN: {_iban}. " +
                          $"Reference: BT-{Guid.NewGuid().ToString()[..8].ToUpper()}. Processing in 1-2 business days.";
            return true;
        }
    }

    // Concrete Strategy 3: Crypto Payment (future-ready - demonstrates extensibility of Strategy pattern)
    public class CryptoPayment : IPaymentStrategy
    {
        private readonly string _walletAddress;
        public CryptoPayment(string walletAddress) => _walletAddress = walletAddress;

        public string GetMethodName() => "Crypto (Bitcoin)";

        public bool Pay(decimal amount, out string receiptInfo)
        {
            // Simulate a BTC conversion (1 BTC ≈ 3,500,000 TL - fictional rate for demo)
            var btcAmount = amount / 3_500_000m;
            receiptInfo = $"✅ Crypto payment of {btcAmount:F8} BTC (≈{amount:C}) sent to wallet: " +
                          $"{_walletAddress[..6]}...{_walletAddress[^4..]}. TX: {Guid.NewGuid().ToString()[..16].ToUpper()}";
            return true;
        }
    }
}
