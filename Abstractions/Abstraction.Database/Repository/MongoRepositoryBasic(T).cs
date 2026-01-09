using System.Linq.Expressions;
using Abstractions.Abstraction.Common;
using Abstractions.Abstraction.Common.Domain;
using Abstractions.Abstraction.Database.Extensions;
using MongoDB.Driver;
using ZstdSharp;

namespace Abstractions.Abstraction.Database.Repository
{
    public class MongoRepositoryBasic<T> : IMongoRepositoryBasic<T>
    where T : Entity
    {
        protected readonly IMongoCollection<T> _collection;

        public MongoRepositoryBasic(IMongoCollection<T> collection)
        {
            _collection = collection;
        }

        public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _collection.InsertOneAsync(entity, cancellationToken: cancellationToken);
            return entity;
        }

        public virtual async Task<bool> DeleteAsync(Guid Id, CancellationToken cancellationToken = default)
        {
            var result = await _collection.DeleteOneAsync(x => x.Id == Id, cancellationToken: cancellationToken);
            return result.DeletedCount > 0;
        }

        public virtual async Task<T> FindByConditionalAsync(Expression<Func<T, bool>> filter)
        {
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public virtual async Task<Pagination<T>> GetAllWithPaginationAsync(PaginationContent paginationRequest)
        {
            return await _collection.PaginationQueryAsync(paginationRequest);
        }

        public virtual async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            var result = await _collection.ReplaceOneAsync(x => x.Id == entity.Id, entity, cancellationToken: cancellationToken);
            if (result.ModifiedCount > 0) return entity;
            throw new Exception("Update failed");
        }
    }
}