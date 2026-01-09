namespace Abstractions.Abstraction.Example.Patterns.Strategy
{
    /// <summary>
    /// Strategy Context - Stratejiyi kullanan sınıf
    /// </summary>
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;
        
        public PaymentContext(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }
        
        // Runtime'da strateji değiştirilebilir
        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }
        
        public async Task<PaymentResult> ExecutePaymentAsync(decimal amount, string currency)
        {
            Console.WriteLine($"Processing payment with {_strategy.GetPaymentMethodName()}");
            return await _strategy.ProcessPaymentAsync(amount, currency);
        }
    }
}
