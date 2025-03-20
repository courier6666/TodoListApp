using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.DatabaseAccess.Entities
{
    public class TodoTaskTagEntity : Entity
    {
        public TodoTaskTagEntity()
        {
        }

        public TodoTaskTagEntity(long id)
            : base(id)
        {
        }

        public string TagName { get; set; } = default!;

        public virtual ICollection<TodoTaskEntity> Tasks { get; set; } = default!;
    }
}
