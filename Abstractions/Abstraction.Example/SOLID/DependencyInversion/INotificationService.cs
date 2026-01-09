namespace Abstractions.Abstraction.Example.SOLID.DependencyInversion
{
    /// <summary>
    /// Dependency Inversion Principle (DIP)
    /// 
    /// Prensip: Yüksek seviye modüller, düşük seviye modüllere bağımlı olmamalı.
    /// Her ikisi de soyutlamalara (abstraction) bağımlı olmalı.
    /// 
    /// Bu örnekte:
    /// - OrderService (yüksek seviye) → INotificationService (abstraction) ← EmailService (düşük seviye)
    /// - OrderService, EmailService'i direkt bilmiyor, sadece interface'i biliyor
    /// - İstediğimiz zaman EmailService yerine SmsService koyabiliriz
    /// </summary>
    public interface INotificationService
    {
        Task SendAsync(string recipient, string message, CancellationToken cancellationToken = default);
    }
    
    // Farklı implementasyonlar
    public class EmailNotificationService : INotificationService
    {
        public async Task SendAsync(string recipient, string message, CancellationToken cancellationToken = default)
        {
            // Email gönderme mantığı
            await Task.Delay(100, cancellationToken); // Simülasyon
            Console.WriteLine($"Email sent to {recipient}: {message}");
        }
    }
    
    public class SmsNotificationService : INotificationService
    {
        public async Task SendAsync(string recipient, string message, CancellationToken cancellationToken = default)
        {
            // SMS gönderme mantığı
            await Task.Delay(100, cancellationToken); // Simülasyon
            Console.WriteLine($"SMS sent to {recipient}: {message}");
        }
    }
    
    public class PushNotificationService : INotificationService
    {
        public async Task SendAsync(string recipient, string message, CancellationToken cancellationToken = default)
        {
            // Push notification mantığı
            await Task.Delay(100, cancellationToken); // Simülasyon
            Console.WriteLine($"Push notification sent to {recipient}: {message}");
        }
    }
    
    // Yüksek seviye modül - Sadece interface'e bağımlı
    public class OrderService
    {
        private readonly INotificationService _notificationService;
        
        // Constructor Injection ile bağımlılık enjekte ediliyor
        public OrderService(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        
        public async Task CreateOrderAsync(string customerEmail, CancellationToken cancellationToken = default)
        {
            // Sipariş oluşturma mantığı...
            
            // Bildirim gönder - Hangi servis olduğunu bilmiyoruz, umursamıyoruz!
            await _notificationService.SendAsync(
                customerEmail, 
                "Your order has been created successfully!", 
                cancellationToken
            );
        }
    }
}
