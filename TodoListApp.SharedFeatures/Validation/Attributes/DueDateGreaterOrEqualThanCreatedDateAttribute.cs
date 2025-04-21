using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace TodoListApp.SharedFeatures.Validation.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class DueDateGreaterOrEqualThanCreatedDateAttribute : ValidationAttribute
{
    public DueDateGreaterOrEqualThanCreatedDateAttribute(string createdDatePropertyName, string dueDatePropertyName)
    {
        ArgumentNullException.ThrowIfNull(createdDatePropertyName);
        ArgumentNullException.ThrowIfNull(dueDatePropertyName);

        this.CreatedDatePropertyName = createdDatePropertyName;
        this.DueDatePropertyName = dueDatePropertyName;
        this.ErrorMessage = "Due date must be bigger than created date.";
    }

    public string CreatedDatePropertyName { get; }

    public string DueDatePropertyName { get; }

    public override bool IsValid(object? value)
    {
        if (value == null)
        {
            return true;
        }

        Type type = value.GetType();

        PropertyInfo createDateProperty = type.GetProperty(this.CreatedDatePropertyName) ?? throw new ArgumentException($"Provided value does not contain property '{this.CreatedDatePropertyName}'.");

        PropertyInfo dueDateProperty = type.GetProperty(this.DueDatePropertyName) ?? throw new ArgumentException($"Provided value does not contain property '{this.DueDatePropertyName}'.");

        DateTime? createdDate = createDateProperty.GetValue(value) as DateTime?;
        DateTime? dueDate = dueDateProperty.GetValue(value) as DateTime?;

        return createdDate <= dueDate;
    }
}
