# 🎓 Öğrenme Yolu - Adım Adım Rehber

Merhaba! Bu dosya sana hangi sırayla öğrenmen gerektiğini gösterecek. 💚

## 📍 Başlangıç Seviyesi

### 1. SOLID Prensipleri (Temel)
Önce SOLID'i anlamak çok önemli. Sırayla:

1. **Single Responsibility** → `SOLID/SingleResponsibility/README.md`
   - En basit ve en önemli prensip
   - Her sınıf tek bir iş yapmalı
   
2. **Dependency Inversion** → `SOLID/DependencyInversion/INotificationService.cs`
   - Interface'lere bağımlı ol, concrete class'lara değil
   - IoC Container'ın temeli

### 2. Value Objects (DDD Temeli)
3. **Email Value Object** → `DDD/ValueObjects/Email.cs`
   - Primitive obsession'dan kurtul
   - string email yerine Email email kullan
   
4. **Money Value Object** → `DDD/ValueObjects/Money.cs`
   - Para işlemleri için güvenli yapı
   - Immutability kavramı

## 📚 Orta Seviye

### 3. Design Patterns
5. **Repository Pattern** → `Patterns/Repository/IRepository.cs`
   - Veri erişimini soyutla
   - Test edilebilir kod yaz
   
6. **Unit of Work** → `Patterns/Repository/IUnitOfWork.cs`
   - Transaction yönetimi
   - Atomicity garantisi

7. **Strategy Pattern** → `Patterns/Strategy/`
   - Farklı algoritmaları değiştirilebilir yap
   - if-else karmaşasından kurtul

### 4. Best Practices
8. **Result Pattern** → `BestPractices/ResultPattern/Result.cs`
   - Exception'sız hata yönetimi
   - Functional programming yaklaşımı
   
9. **Fluent Validation** → `BestPractices/FluentValidation/OrderValidator.cs`
   - Validation mantığını ayır
   - Okunabilir validation kuralları

## 🚀 İleri Seviye

### 5. Gerçek Dünya Uygulaması
10. Kendi servislerinde uygula:
    - OrderService'de Repository pattern kullan
    - PaymentService'de Strategy pattern kullan
    - Her yerde Result pattern kullan

## 💡 Öğrenme İpuçları

1. **Kod Oku**: Her örneği satır satır oku, yorumları atla
2. **Kendi Kodunu Yaz**: Kopyala-yapıştır yapma, kendin yaz
3. **Test Et**: Her pattern'i küçük bir console app'te dene
4. **Soru Sor**: Anlamadığın bir şey varsa sor!

## 🎯 Pratik Öneriler

### Bugün Yapabileceklerin:
- [ ] Single Responsibility README'yi oku
- [ ] Email Value Object'i incele
- [ ] Kendi Email Value Object'ini yaz

### Bu Hafta:
- [ ] Tüm SOLID prensiplerini öğren
- [ ] Repository pattern'i uygula
- [ ] Result pattern'i servislerinde kullan

### Bu Ay:
- [ ] Tüm pattern'leri öğren
- [ ] Kendi microservice'inde uygula
- [ ] Clean Architecture'ı tam anla

## 📖 Ek Kaynaklar

- **Clean Architecture** - Robert C. Martin
- **Domain-Driven Design** - Eric Evans
- **Design Patterns** - Gang of Four

Hadi başlayalım! 🚀
