using System.ComponentModel.DataAnnotations;

namespace TodoListApp.SharedFeatures.Validation.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class TagNameAttribute : ValidationAttribute
    {
        public TagNameAttribute()
            : base("{0} must only contain letters, numbers, or '-' symbol.")
        {
        }

        /// <summary>
        /// Validates that the tag name contains only valid characters (letters, numbers, or '-' symbol).
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <returns>True if the value is valid; otherwise, false.</returns>
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return false; // null is considered invalid
            }

            if (value is not string stringValue)
            {
                throw new ArgumentException("Invalid argument type! Must be string!");
            }

            // Check if the string contains only valid characters (letters, numbers, or '-')
            bool isValid = stringValue.All(c => char.IsLetter(c) || c == '-' || char.IsNumber(c));

            if (!isValid)
            {
                this.ErrorMessage = $"Tag '{stringValue}' must only contain letters, numbers, or the '-' symbol.";
            }

            return isValid;
        }
    }
}
