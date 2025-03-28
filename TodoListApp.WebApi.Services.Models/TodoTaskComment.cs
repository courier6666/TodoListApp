using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Services.Models
{
    public class TodoTaskComment : ServiceModel
    {
        public string Content { get; set; } = default!;

        public DateTime? CreatedAt { get; set; } = default!;

        public long TaskId { get; set; }

        public TodoTask Task { get; set; } = default!;

        public long AuthorId { get; set; }
    }
}
