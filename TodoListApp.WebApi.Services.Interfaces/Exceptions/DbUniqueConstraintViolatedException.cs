using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Services.Interfaces.Exceptions;
public class DbUniqueConstraintViolatedException : Exception
{
    public DbUniqueConstraintViolatedException(string message) : base(message)
    {
    }

    public DbUniqueConstraintViolatedException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public DbUniqueConstraintViolatedException()
    {
    }
}
