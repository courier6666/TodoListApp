using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.DatabaseAccess.Entities;
public class Entity
{
    public Entity(long id = 0)
    {
        this.Id = id;
    }
    public long Id { get; set; }
}
