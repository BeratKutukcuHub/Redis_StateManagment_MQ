using System.Linq.Expressions;

namespace Abstractions.Abstraction.Example.Patterns.Repository
{
    /// <summary>
    /// Generic Repository Pattern - Veri erişim katmanını soyutlar
    /// 
    /// Neden kullanırız?
    /// - Veri erişim kodunu tekrar kullanılabilir hale getirir
    /// - Test edilebilirliği artırır (mock'lanabilir)
    /// - Veri kaynağı değişikliklerinde sadece repository değişir
    /// - SOLID prensiplerinden Dependency Inversion'ı uygular
    /// </summary>
    /// <typeparam name="T">Entity tipi</typeparam>
    public interface IRepository<T> where T : class
    {
        // Temel CRUD operasyonları
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
        Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        
        // Gelişmiş sorgular
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);
    }
}
