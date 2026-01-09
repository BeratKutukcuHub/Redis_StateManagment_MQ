namespace Abstractions.Abstraction.Example.Patterns.Strategy
{
    public class CreditCardPaymentStrategy : IPaymentStrategy
    {
        public async Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency)
        {
            await Task.Delay(100); // Simülasyon
            
            return new PaymentResult
            {
                IsSuccess = true,
                TransactionId = $"CC-{Guid.NewGuid()}",
                Message = $"Credit card payment of {amount} {currency} processed successfully"
            };
        }
        
        public string GetPaymentMethodName() => "Credit Card";
    }
    
    public class PayPalPaymentStrategy : IPaymentStrategy
    {
        public async Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency)
        {
            await Task.Delay(100);
            
            return new PaymentResult
            {
                IsSuccess = true,
                TransactionId = $"PP-{Guid.NewGuid()}",
                Message = $"PayPal payment of {amount} {currency} processed successfully"
            };
        }
        
        public string GetPaymentMethodName() => "PayPal";
    }
}
