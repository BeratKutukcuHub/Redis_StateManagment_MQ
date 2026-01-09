using Abstractions.Abstraction.Common.Exceptions;

namespace Abstractions.Abstraction.Common
{
    public class ApiResponseFailure
    {
        public Exception Exception { get; set; }
        public bool IsSuccess = false; 
        public int StatusCode { get; set; }
        public ApiResponseFailure(Exception exception, int statusCode)
        {
            Exception = exception;
            StatusCode = statusCode;
        }
        
    }
}