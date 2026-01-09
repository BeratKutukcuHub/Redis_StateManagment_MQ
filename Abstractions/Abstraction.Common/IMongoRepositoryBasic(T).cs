using System.Linq.Expressions;
using Abstractions.Abstraction.Common.Domain;

namespace Abstractions.Abstraction.Common
{
    public interface IMongoRepositoryBasic<T> where T : Entity
    {
        Task<Pagination<T>> GetAllWithPaginationAsync(PaginationContent paginationRequest);
        Task<T> FindByConditionalAsync(Expression<Func<T, bool>> filter);
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
        Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid Id, CancellationToken cancellationToken = default);
    }
}