using Abstractions.Abstraction.Common;
using Microsoft.AspNetCore.Mvc;

namespace Abstractions.Abstraction.Core.Extensions
{
    public static class ApiResponseWrapper
    {
        public static IActionResult Wrap(object obj, int statusCode)
        {
            ApiResponseSuccess<object> response = new ApiResponseSuccess<object>(obj, statusCode);
            return response.StatusCode switch
            {
                200 => new OkObjectResult(response),
                201 => new CreatedResult("", response),
                204 => new NoContentResult(),
                _ => throw new Exception("Invalid status code")
            };
        } 
    }

}