namespace TaskManager.Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public object? Errors { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Request completed successfully") =>
        new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message, object? errors = null) =>
        new() { Success = false, Message = message, Errors = errors };

    public static ApiResponse<T> Created(T data, string message = "Resource created successfully") =>
        new() { Success = true, Message = message, Data = data };
}

public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Errors { get; set; }

    public static ApiResponse Ok(string message = "Request completed successfully") =>
        new() { Success = true, Message = message };

    public static ApiResponse Fail(string message,  object? errors = null) =>
        new() { Success = false, Message = message, Errors = errors };
}
