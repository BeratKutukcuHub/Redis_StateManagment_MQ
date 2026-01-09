using System.Linq.Expressions;
using Abstractions.Abstraction.Common.Domain;

namespace Abstractions.Abstraction.Common
{
    public interface IMongoRepositoryAdvanced<T> where T : Entity
    {
        Task<Pagination<T>> GetAllWithPaginationAsync(PaginationContent paginationRequest);
        Task<Pagination<T>> GetAllWithPaginationAsync(PaginationContent paginationRequest, Expression<Func<T, bool>> filter);
        Task<T> FindByConditionalAsync(Expression<Func<T, bool>> filter);
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
        Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid Id, CancellationToken cancellationToken = default);
        Task<bool> DeleteBulkAsync(List<Guid> Ids, CancellationToken cancellationToken = default);
        Task<List<T>> AddBulkAsync(List<T> entities, CancellationToken cancellationToken = default);
    }
}