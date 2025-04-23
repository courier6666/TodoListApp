using System.Text.Json.Serialization;

namespace TodoListApp.WebApp.Models.Api;
public class BadRequestModel
{
    [JsonConstructor]
    public BadRequestModel(string title, int status, Dictionary<string, string[]> errors)
    {
        this.Title = title;
        this.Status = status;
        this.Errors = errors;
    }

    /// <summary>
    /// Gets or sets a general title for the error.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status code for the error.
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// Gets a dictionary containing the validation errors, where the key is the field name and the value is a list of error messages.
    /// </summary>
    public Dictionary<string, string[]> Errors { get; init; }
}
