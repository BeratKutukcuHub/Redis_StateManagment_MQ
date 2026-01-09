using System.Text.RegularExpressions;

namespace Abstractions.Abstraction.Example.DDD.ValueObjects
{
    /// <summary>
    /// Value Object Pattern - Email
    /// 
    /// Value Object Nedir?
    /// - Kimliği olmayan, sadece değeriyle tanımlanan nesneler
    /// - Immutable (değiştirilemez) olmalı
    /// - Equality değere göre yapılır (reference'a göre değil)
    /// - Kendi validasyonunu içerir
    /// 
    /// Neden kullanırız?
    /// - Domain kurallarını kapsüller
    /// - Primitive obsession'dan kurtarır (string email yerine Email email)
    /// - Type safety sağlar
    /// - Validasyon mantığını merkezileştirir
    /// </summary>
    public sealed class Email : IEquatable<Email>
    {
        public string Value { get; }
        
        private Email(string value)
        {
            Value = value;
        }
        
        // Factory Method Pattern - Validasyonlu oluşturma
        public static Email Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty", nameof(email));
            
            if (!IsValidEmail(email))
                throw new ArgumentException("Invalid email format", nameof(email));
            
            return new Email(email.ToLowerInvariant().Trim());
        }
        
        private static bool IsValidEmail(string email)
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return emailRegex.IsMatch(email);
        }
        
        // Value Object'ler için equality önemli
        public bool Equals(Email? other)
        {
            if (other is null) return false;
            return Value == other.Value;
        }
        
        public override bool Equals(object? obj)
        {
            return obj is Email email && Equals(email);
        }
        
        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
        
        public override string ToString() => Value;
        
        // Operator overloading
        public static bool operator ==(Email? left, Email? right)
        {
            return Equals(left, right);
        }
        
        public static bool operator !=(Email? left, Email? right)
        {
            return !Equals(left, right);
        }
        
        // Implicit conversion
        public static implicit operator string(Email email) => email.Value;
    }
}
