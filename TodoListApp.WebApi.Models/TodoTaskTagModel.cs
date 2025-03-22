using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.SharedFeatures.Validation.Attributes;

namespace TodoListApp.WebApi.Models
{
    public class TodoTaskTagModel
    {
        public long? Id { get; set; }

        [Required]
        [MaxLength(100)]
        [StringMustNotContainSymbols(' ')]
        public string TagName { get; set; } = default!;

        public ICollection<TodoTaskModel>? Tasks { get; set; } = default!;
    }
}
