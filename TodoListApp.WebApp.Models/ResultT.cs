using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApp.Models;
public class Result<T> : Result
{
    public Result(T? value, int statusCode, bool isSuccess, string? errorDescription = null) : base(statusCode, isSuccess, errorDescription)
    {
        this.Value = value;
    }

    public Result()
    {
    }

    public T? Value { get; set; } = default!;
}
