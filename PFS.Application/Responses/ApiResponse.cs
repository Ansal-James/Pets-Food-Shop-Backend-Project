
namespace PFS.Application.Responses
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        // SUCCESS
        public static ApiResponse<T> SuccessResponse(
            string message,
            T? data = default,
            int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                IsSuccess = true,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }

        // FAILURE
        public static ApiResponse<T> FailureResponse(
            string message,
            int statusCode,
            T? data = default)
        {
            return new ApiResponse<T>
            {
                IsSuccess = false,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }
    }
}
