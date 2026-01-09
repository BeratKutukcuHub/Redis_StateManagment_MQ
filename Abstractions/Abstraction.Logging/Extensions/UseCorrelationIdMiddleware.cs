using Microsoft.AspNetCore.Http;

namespace Abstractions.Abstraction.Logging.Extensions
{
    public class UseCorrelationIdMiddleware : IMiddleware
    {
        private const string HeaderKey = "X-Correlation-ID";
        public Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            if (!context.Request.Headers.TryGetValue(HeaderKey, out var correlationId) || string.IsNullOrWhiteSpace(correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
                context.Request.Headers[HeaderKey] = correlationId;
            }

            return next(context);
        }
    }
}