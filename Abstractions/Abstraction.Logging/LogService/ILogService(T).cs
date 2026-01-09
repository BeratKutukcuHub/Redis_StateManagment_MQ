using Abstractions.Abstraction.Logging.Provider;

namespace Abstractions.Abstraction.Logging.LogService
{
    public interface ILogService<T> 
    {
        void Information<TLog>(string message, LogContent<TLog> content);
        void Error<TLog>(string message, Exception ex, LogContent<TLog> content);
        void Warning<TLog>(string message, Exception ex, LogContent<TLog> content);
        void Warning<TLog>(string message, LogContent<TLog> content);
    }
}