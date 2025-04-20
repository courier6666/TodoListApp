using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApp.Models.Api;
public class BadRequestModel
{
    /// <summary>
    /// Gets or sets a general title for the error.
    /// </summary>
    public string Title { get; set; } = "Validation Failed";

    /// <summary>
    /// Gets or sets the HTTP status code for the error.
    /// </summary>
    public int Status { get; set; } = 400;

    /// <summary>
    /// Gets or sets a dictionary containing the validation errors, where the key is the field name and the value is a list of error messages.
    /// </summary>
    public Dictionary<string, string[]> Errors { get; set; } = default!;
}
