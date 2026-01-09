using System.Text.Json;
using Abstractions.Abstraction.Common;
using Abstractions.Abstraction.Common.Exceptions;
using Abstractions.Abstraction.Logging.LogService;
using Abstractions.Abstraction.Logging.Provider;
using Microsoft.AspNetCore.Http;
namespace Abstractions.Abstraction.Core.Extensions
{
    
    public class UseGlobalExceptionHandler : IMiddleware
    {
        private readonly ILogService<UseGlobalExceptionHandler> _logger;

        public UseGlobalExceptionHandler(ILogService<UseGlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
                return;
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                if (ex is BaseException baseException)
                {
                    _logger.Error(baseException.Message, baseException,
                    new LogContent<UseGlobalExceptionHandler>(baseException.Errors));
                    context.Response.StatusCode = baseException.StatusCode;
                    await context.Response.WriteAsJsonAsync(new ApiResponseFailure(baseException, baseException.StatusCode));
                }
                else
                {
                    _logger.Error(ex.Message, ex, new LogContent<UseGlobalExceptionHandler>(
                    new Dictionary<string, string>() {
                        {"ErrorMessage" , ex.Message},
                        {"StackTrace" , ex.StackTrace} }
                ));
                    context.Response.StatusCode = 500;
                    await context.Response.WriteAsJsonAsync(new ApiResponseFailure(ex, 500));
                }
            }
        }
    }
}