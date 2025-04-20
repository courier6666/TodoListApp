using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.SharedFeatures.Models;
public class ApiResponse<T>
{
    public bool Success { get; set; }

    public T? Data { get; set; }

    public string? ErrorMessage { get; set; }

    public IEnumerable<string>? Errors { get; set; }

    public static ApiResponse<T> SuccessResponse(T data) => new ApiResponse<T> { Success = true, Data = data };

    public static ApiResponse<T> ErrorResponse(string errorMessage, IEnumerable<string>? errors = null) =>
        new ApiResponse<T> { Success = false, ErrorMessage = errorMessage, Errors = errors };
}
