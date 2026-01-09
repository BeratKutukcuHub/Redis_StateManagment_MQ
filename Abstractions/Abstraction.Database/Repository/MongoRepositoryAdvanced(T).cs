using System.Linq.Expressions;
using Abstractions.Abstraction.Common;
using Abstractions.Abstraction.Common.Domain;
using Abstractions.Abstraction.Database.Extensions;
using MongoDB.Driver;

namespace Abstractions.Abstraction.Database.Repository
{
    public class MongoRepositoryAdvanced<T> : MongoRepositoryBasic<T>, IMongoRepositoryAdvanced<T>
     where T : Entity
    {
        public MongoRepositoryAdvanced(IMongoCollection<T> collection) : base(collection)
        {
        }
        public async Task<List<T>> AddBulkAsync(List<T> entities, CancellationToken cancellationToken = default)
        {
            await _collection.InsertManyAsync(entities, cancellationToken: cancellationToken);
            return entities;
        }

        public async Task<bool> DeleteBulkAsync(List<Guid> Ids, CancellationToken cancellationToken = default)
        {
            var result = await _collection.DeleteManyAsync(x => Ids.Contains(x.Id), cancellationToken: cancellationToken);
            return result.DeletedCount == Ids.Count;
        }

        public async Task<Pagination<T>> GetAllWithPaginationAsync(PaginationContent paginationRequest, Expression<Func<T, bool>> filter)
        {
            return await _collection.PaginationQueryAsync(paginationRequest, filter);
        }

    }
}