using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Services.Models.Enums;
public enum ModifyTodoTaskTagsResult
{
    [EnumMember(Value = "Success")]
    Success,

    [EnumMember(Value = "TaskNotFound")]

    TaskNotFound,

    [EnumMember(Value = "TagNotFound")]
    TagNotFound,

    [EnumMember(Value = "ExistingTagInTaskNotFound")]
    ExistingTagInTaskNotFound,
}
