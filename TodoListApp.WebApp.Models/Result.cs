using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApp.Models
{
    public class Result
    {
        public Result(int statusCode, bool isSuccess, string? errorDescription = null)
        {
            this.StatusCode = statusCode;
            this.IsSuccess = isSuccess;
            this.ErrorDescription = errorDescription;
        }

        public Result()
        {
        }

        public int StatusCode { get; set; }

        public bool IsSuccess { get; set; }

        public string? ErrorDescription { get; set; } = default!;

        public bool Failed => !this.IsSuccess;

        public static Result Success(int statusCode)
        {
            return new Result(statusCode, true, null);
        }

        public static Result Failure(int statusCode, string errorDescription)
        {
            return new Result(statusCode, false, errorDescription);
        }
    }

    public class Result<T> : Result
        where T : class
    {
        public Result(T value, int statusCode, bool isSuccess, string? errorDescription = null) : base(statusCode, isSuccess, errorDescription)
        {
            this.Value = value;
        }

        public Result()
        {
        }

        public T? Value { get; set; } = default!;

        public static Result<T> Success(T value, int statusCode)
        {
            return new Result<T>(value, statusCode, true, null);
        }

        public static new Result<T> Failure(int statusCode, string errorDescription)
        {
            return new Result<T>(null!, statusCode, false, errorDescription);
        }
    }
}
