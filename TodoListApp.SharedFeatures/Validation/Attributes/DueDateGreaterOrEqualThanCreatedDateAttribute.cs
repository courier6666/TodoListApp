using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.SharedFeatures.Validation.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class DueDateGreaterOrEqualThanCreatedDateAttribute : ValidationAttribute
{
    private readonly string createDatePropertyName;

    private readonly string dueDatePropertyName;

    public DueDateGreaterOrEqualThanCreatedDateAttribute(string createdDatePropertyName, string dueDatePropertyName)
    {
        ArgumentNullException.ThrowIfNull(createdDatePropertyName);
        ArgumentNullException.ThrowIfNull(dueDatePropertyName);

        this.createDatePropertyName = createdDatePropertyName;
        this.dueDatePropertyName = dueDatePropertyName;
        this.ErrorMessage = "Due date must be bigger than created date.";
    }

    public override bool IsValid(object? value)
    {
        ArgumentNullException.ThrowIfNull(value);
        Type type = value.GetType();

        PropertyInfo createDateProperty = type.GetProperty(this.createDatePropertyName) ?? throw new ArgumentException($"Provided value does not contain property '{this.createDatePropertyName}'.");

        PropertyInfo dueDateProperty = type.GetProperty(this.dueDatePropertyName) ?? throw new ArgumentException($"Provided value does not contain property '{this.dueDatePropertyName}'.");

        DateTime? createdDate = createDateProperty.GetValue(value) as DateTime?;
        DateTime? dueDate = dueDateProperty.GetValue(value) as DateTime?;

        return createdDate <= dueDate;
    }
}
