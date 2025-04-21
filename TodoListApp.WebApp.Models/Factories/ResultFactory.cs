namespace TodoListApp.WebApp.Models.Factories;
public static class ResultFactory
{
    public static Result<TResult> Success<TResult>(TResult value, int statusCode)
    {
        return new Result<TResult>(value, statusCode, true, null);
    }

    public static Result<TResult> Failure<TResult>(int statusCode, string errorDescription)
    {
        return new Result<TResult>(default!, statusCode, false, errorDescription);
    }
}
