using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Models
{
    public class TodoTaskFilter
    {
        public TodoTaskFilter()
        {

        }

        public DateTime? MaxCreateDate { get; set; } = default!;

        public DateTime? MinCreateDate { get; set; } = default!;

        public DateTime? MaxDueDate { get; set; } = default!;

        public DateTime? MinDueDate { get; set; } = default!;

        public IEnumerable<string>? Statuses { get; set; } = default!;

        public bool OrderByStatuses { get; set; } = default!;

        public bool OrderByCreatedDate { get; set; } = default!;

        public bool OrderByDueDate { get; set; } = default!;
    }
}
