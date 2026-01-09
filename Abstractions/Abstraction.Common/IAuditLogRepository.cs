using System.Linq.Expressions;

namespace Abstractions.Abstraction.Common
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditEntry auditLog);
        Task<Pagination<AuditEntry>> GetAuditLogsAsync(PaginationContent paginationContent);
        Task<Pagination<AuditEntry>> GetAuditLogsAsync
        (PaginationContent paginationContent, Expression<Func<AuditEntry, bool>> filter);
        Task AddRangeAsync(List<AuditEntry> auditLogs);
    }
}