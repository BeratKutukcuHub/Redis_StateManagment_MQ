
using Abstractions.Abstraction.Logging.Provider;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Abstractions.Abstraction.Logging.LogService
{
    public class LogService<T> : ILogService<T> where T : class
    {
        private readonly ILogger<T> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogService(ILogger<T> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }
        private string CorrelationId() => _httpContextAccessor.HttpContext.Request.Headers["X-Correlation-ID"];
        private string Message(string message) => message + " " + "{@Content} {CorrelationId}";
        public void Error<Log>(string message, Exception ex, LogContent<Log> content) 
        => _logger.LogError(ex, Message(message), content, CorrelationId());

        public void Information<Log>(string message, LogContent<Log> content) 
        => _logger.LogInformation(Message(message), content, CorrelationId());

        public void Warning<Log>(string message, Exception ex, LogContent<Log> content) 
        => _logger.LogWarning(ex, Message(message), content, CorrelationId());
        
        public void Warning<Log>(string message, LogContent<Log> content) 
        => _logger.LogWarning(Message(message), content, CorrelationId());
    }
}