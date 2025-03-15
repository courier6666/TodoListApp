using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Models;
public class TodoTaskStatus : ServiceModel
{
    public string Status { get; set; } = default!;
}
