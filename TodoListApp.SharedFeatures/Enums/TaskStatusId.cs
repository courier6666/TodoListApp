using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.SharedFeatures.Enums
{
    public enum TaskStatusId
    {
        [EnumMember(Value = "NotStarted")]
        NotStarted = 1,

        [EnumMember(Value = "InProgress")]
        InProgress = 2,

        [EnumMember(Value = "Completed")]
        Completed = 3,
    }
}
