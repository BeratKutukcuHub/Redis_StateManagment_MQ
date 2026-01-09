namespace Abstractions.Abstraction.Example.Patterns.Repository
{
    /// <summary>
    /// Unit of Work Pattern - Transaction yönetimi
    /// 
    /// Neden kullanırız?
    /// - Birden fazla repository işlemini tek bir transaction'da toplar
    /// - Atomicity sağlar (ya hepsi başarılı olur ya hiçbiri)
    /// - Database connection yönetimini merkezileştirir
    /// - Consistency garantisi verir
    /// 
    /// Örnek Senaryo:
    /// Sipariş oluştururken hem Order hem de OrderItems hem de Stock güncellenir.
    /// Bunlardan biri başarısız olursa hepsi geri alınmalı (rollback).
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Repository'lere erişim
        IRepository<T> Repository<T>() where T : class;
        
        // Transaction yönetimi
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
