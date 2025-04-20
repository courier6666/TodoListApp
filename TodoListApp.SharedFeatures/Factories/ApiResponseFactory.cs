using TodoListApp.SharedFeatures.Models;

namespace TodoListApp.SharedFeatures.Factories;
public static class ApiResponseFactory
{
    public static ApiResponse<T> SuccessResponse<T>(T data) => new ApiResponse<T> { Success = true, Data = data };

    public static ApiResponse<T> ErrorResponse<T>(string errorMessage, IEnumerable<string>? errors = null) =>
        new ApiResponse<T> { Success = false, ErrorMessage = errorMessage, Errors = errors };
}
