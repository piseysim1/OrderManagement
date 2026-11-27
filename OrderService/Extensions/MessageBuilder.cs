namespace OrderService.Extensions
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Result { get; set; }

        public static ApiResponse<T> Ok(T result, string message, int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Success = true,
                StatusCode = statusCode,
                Message = message,
                Result = result
            };
        }
        public static ApiResponse<T> ErrorResponse(string message, int statusCode = 400)
        {
            return new ApiResponse<T>
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Result = default
            };
        }
    }
    public static class Messages
    {
        public const string EmptyOrderItems = "Order must contain at least one item.";
        public const string OrderCreated = "Order created successfully.";
        public const string OrderUpdated = "Order updated successfully.";
        public const string Success = "Success.";
        public static string OrderNotFound(int id) => $"Order #{id} was not found.";
    }
}
