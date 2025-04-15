using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApp.Models.Factories;
public static class ResultFactory
{
    public static Result<TResult> Success<TResult>(TResult value, int statusCode)
    {
        return new Result<TResult>(value, statusCode, true, null);
    }

    public static new Result<TResult> Failure<TResult>(int statusCode, string errorDescription)
    {
        return new Result<TResult>(default!, statusCode, false, errorDescription);
    }
}
