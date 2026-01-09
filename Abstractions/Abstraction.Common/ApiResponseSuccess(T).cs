namespace Abstractions.Abstraction.Common
{
    public class ApiResponseSuccess<T>
    {
        public T Data { get; set; }
        public bool IsSuccess = true;
        public int StatusCode { get; set; }
        public ApiResponseSuccess(T data, int statusCode)
        {
            Data = data;
            StatusCode = statusCode;
        }

        
    }   
}