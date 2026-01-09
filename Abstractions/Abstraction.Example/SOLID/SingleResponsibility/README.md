# Single Responsibility Principle (SRP)

## 📖 Tanım
Bir sınıf sadece bir sorumluluğa sahip olmalı ve değişmek için sadece bir nedeni olmalıdır.

## ❌ Kötü Örnek

```csharp
public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    
    // Kullanıcı kaydı
    public void Register() { }
    
    // Email gönderme - YANLIŞ! Bu User'ın sorumluluğu değil
    public void SendEmail(string message) { }
    
    // Veritabanına kaydetme - YANLIŞ! Bu User'ın sorumluluğu değil
    public void SaveToDatabase() { }
    
    // Loglama - YANLIŞ! Bu User'ın sorumluluğu değil
    public void Log(string message) { }
}
```

## ✅ İyi Örnek

```csharp
// Her sınıf tek bir sorumluluğa sahip
public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
}

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly IEmailService _emailService;
    private readonly ILogger _logger;
    
    public async Task RegisterUserAsync(User user)
    {
        await _repository.AddAsync(user);
        await _emailService.SendWelcomeEmailAsync(user.Email);
        _logger.LogInformation($"User {user.Name} registered");
    }
}

public interface IUserRepository
{
    Task AddAsync(User user);
}

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string email);
}
```

## 🎯 Faydaları
- Kod daha okunabilir ve anlaşılır
- Test etmesi kolay
- Değişiklikler izole edilmiş
- Yeniden kullanılabilir

## 💡 Ne Zaman Uygulanır?
- Bir sınıf çok fazla iş yapıyorsa
- Bir sınıfın değişmek için birden fazla nedeni varsa
- Sınıf adı "ve" kelimesi içeriyorsa (UserAndEmailManager gibi)
