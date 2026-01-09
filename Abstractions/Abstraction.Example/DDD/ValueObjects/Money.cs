namespace Abstractions.Abstraction.Example.DDD.ValueObjects
{
    /// <summary>
    /// Value Object Pattern - Money (Para)
    /// 
    /// Neden Money bir Value Object?
    /// - Para miktarı ve para birimi birlikte anlam ifade eder
    /// - 100 TL ile 100 USD farklıdır
    /// - Immutable olmalı (para değeri değişmez, yeni para oluşur)
    /// - Matematiksel işlemler yapılabilir
    /// </summary>
    public sealed class Money : IEquatable<Money>
    {
        public decimal Amount { get; }
        public string Currency { get; }
        
        private Money(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }
        
        public static Money Create(decimal amount, string currency)
        {
            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative", nameof(amount));
            
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency cannot be empty", nameof(currency));
            
            return new Money(amount, currency.ToUpperInvariant());
        }
        
        // Factory methods - Yaygın para birimleri için
        public static Money TRY(decimal amount) => Create(amount, "TRY");
        public static Money USD(decimal amount) => Create(amount, "USD");
        public static Money EUR(decimal amount) => Create(amount, "EUR");
        
        // Matematiksel işlemler - Yeni Money nesnesi döner (immutable)
        public Money Add(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot add {other.Currency} to {Currency}");
            
            return new Money(Amount + other.Amount, Currency);
        }
        
        public Money Subtract(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot subtract {other.Currency} from {Currency}");
            
            return new Money(Amount - other.Amount, Currency);
        }
        
        public Money Multiply(decimal multiplier)
        {
            return new Money(Amount * multiplier, Currency);
        }
        
        // Operator overloading
        public static Money operator +(Money left, Money right) => left.Add(right);
        public static Money operator -(Money left, Money right) => left.Subtract(right);
        public static Money operator *(Money money, decimal multiplier) => money.Multiply(multiplier);
        
        // Equality
        public bool Equals(Money? other)
        {
            if (other is null) return false;
            return Amount == other.Amount && Currency == other.Currency;
        }
        
        public override bool Equals(object? obj) => obj is Money money && Equals(money);
        public override int GetHashCode() => HashCode.Combine(Amount, Currency);
        public override string ToString() => $"{Amount:N2} {Currency}";
        
        public static bool operator ==(Money? left, Money? right) => Equals(left, right);
        public static bool operator !=(Money? left, Money? right) => !Equals(left, right);
    }
}
