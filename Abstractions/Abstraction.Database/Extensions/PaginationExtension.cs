using System.Linq.Expressions;
using Abstractions.Abstraction.Common;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Abstractions.Abstraction.Database.Extensions
{
    public static class PaginationExtension
    {
        public static async Task<Pagination<T>> PaginationQueryAsync<T>
        (this IMongoCollection<T> collection, PaginationContent metadata, Expression<Func<T, bool>>? filter = null)
        {
            var pag =
            await collection.
            Find(filter is null? x => true : filter).
            Skip((metadata.Page - 1) * metadata.PageSize).
            Limit(metadata.PageSize).ToListAsync();
            var totalCount = (int)collection.CountDocuments<T>(x => true);
            var totalPage = (int)Math.Ceiling(totalCount / (double)metadata.PageSize);
            metadata.AddMetadata(
                totalPage,
                totalCount,
                metadata.Page < totalPage,
                metadata.Page > 1
            );
            return new Pagination<T>(pag, metadata);
        }
    }
}