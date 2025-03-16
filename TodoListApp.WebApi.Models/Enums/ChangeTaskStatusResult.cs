using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Models.Enums;
public enum ChangeTaskStatusResult
{
    Success,
    TaskNotFound,
    StatusNotFound,
    AssigneeNotFound
}
