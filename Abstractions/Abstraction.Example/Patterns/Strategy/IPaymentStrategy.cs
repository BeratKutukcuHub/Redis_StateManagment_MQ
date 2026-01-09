namespace Abstractions.Abstraction.Example.Patterns.Strategy
{
    /// <summary>
    /// Strategy Pattern - Ödeme stratejileri
    /// 
    /// Neden kullanırız?
    /// - Farklı algoritmaları değiştirilebilir yapar
    /// - if-else veya switch-case karmaşasından kurtarır
    /// - Open/Closed prensibine uyar (yeni strateji eklemek kolay)
    /// - Runtime'da strateji değiştirilebilir
    /// </summary>
    public interface IPaymentStrategy
    {
        Task<PaymentResult> ProcessPaymentAsync(decimal amount, string currency);
        string GetPaymentMethodName();
    }
    
    public class PaymentResult
    {
        public bool IsSuccess { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
