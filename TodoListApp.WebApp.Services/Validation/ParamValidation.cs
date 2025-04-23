using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApp.Services.Validation;

/// <summary>
/// This class contains methods for validating parameters.
/// </summary>
public static class ParamValidation
{
    /// <summary>
    /// Validates the paging parameters and throws an exception if the parameters are invalid.
    /// </summary>
    /// <param name="page">Page.</param>
    /// <param name="pageLength">Page length.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when page or page length is less or equalt to zero.</exception>
    public static void ValidatePagingParams(int page, int pageLength)
    {
        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }

        if (pageLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "The value is less than or equal to zero!");
        }
    }
}
