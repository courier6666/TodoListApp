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
}
