using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Services.Models
{
    public class TodoTaskTag : ServiceModel
    {
        public string TagName { get; set; } = default!;

        public ICollection<TodoTask> Tasks { get; set; } = default!;
    }
}
