using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace TodoListApp.SharedFeatures.Validation.Attributes
{
    /// <summary>
    /// Validates that the due date is greater than or equal to the created date.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class DueDateGreaterOrEqualThanCreatedDateAttribute : ValidationAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DueDateGreaterOrEqualThanCreatedDateAttribute"/> class.
        /// </summary>
        /// <param name="createdDatePropertyName">The property name of the created date.</param>
        /// <param name="dueDatePropertyName">The property name of the due date.</param>
        /// <param name="errorMessage">The error message to display if validation fails.</param>
        public DueDateGreaterOrEqualThanCreatedDateAttribute(string createdDatePropertyName, string dueDatePropertyName, string? errorMessage = null)
        {
            ArgumentNullException.ThrowIfNull(createdDatePropertyName);
            ArgumentNullException.ThrowIfNull(dueDatePropertyName);

            this.CreatedDatePropertyName = createdDatePropertyName;
            this.DueDatePropertyName = dueDatePropertyName;
            this.ErrorMessage = errorMessage ?? "Due date must be greater than or equal to the created date.";
        }

        /// <summary>
        /// Gets the name of the created date property.
        /// </summary>
        public string CreatedDatePropertyName { get; }

        /// <summary>
        /// Gets the name of the due date property.
        /// </summary>
        public string DueDatePropertyName { get; }

        /// <summary>
        /// Validates the due date is greater than or equal to the created date.
        /// </summary>
        /// <param name="value">The object being validated.</param>
        /// <returns>True if valid, otherwise false.</returns>
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true;
            }

            Type type = value.GetType();

            PropertyInfo createDateProperty = type.GetProperty(this.CreatedDatePropertyName)
                ?? throw new ArgumentException($"Provided value does not contain property '{this.CreatedDatePropertyName}'.");

            PropertyInfo dueDateProperty = type.GetProperty(this.DueDatePropertyName)
                ?? throw new ArgumentException($"Provided value does not contain property '{this.DueDatePropertyName}'.");

            DateTime? createdDate = createDateProperty.GetValue(value) as DateTime?;
            DateTime? dueDate = dueDateProperty.GetValue(value) as DateTime?;

            return createdDate <= dueDate;
        }
    }
}
