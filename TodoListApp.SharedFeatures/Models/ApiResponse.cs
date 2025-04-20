using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.SharedFeatures.Models;
public class ApiResponse
{
    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }

    public IEnumerable<string>? Errors { get; set; }

    public static ApiResponse SuccessResponse() => new ApiResponse { Success = true };

    public static ApiResponse ErrorResponse(string errorMessage, IEnumerable<string>? errors = null) =>
        new ApiResponse { Success = false, ErrorMessage = errorMessage, Errors = errors };
}
