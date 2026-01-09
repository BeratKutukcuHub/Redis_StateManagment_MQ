namespace Abstractions.Abstraction.Common.Exceptions
{
    public abstract class BaseException : Exception
    {
        public int StatusCode { get; }        
        public string ErrorCode { get; } = "SYSTEM_ERROR"; 
        public Dictionary<string, string> Errors { get; set; }
        protected BaseException(string message, int statusCode = 500, Dictionary<string, string> errors = null,
        string errorCode = "SYSTEM_ERROR")
        : base(message)
        {
            StatusCode = statusCode;
            Errors = errors;
            ErrorCode = errorCode ?? GetType().Name;
        }

        protected BaseException(string message, Exception innerException, Dictionary<string, string> errors = null,
        int statusCode = 500, string errorCode = "SYSTEM_ERROR")
            : base(message, innerException)
        {
            Errors = errors;
            StatusCode = statusCode;
            ErrorCode = errorCode ?? GetType().Name;
        }
    }
}