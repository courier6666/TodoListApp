using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace TodoListApp.SharedFeatures.Validation.Attributes
{
    /// <summary>
    /// Validates that a string does not contain any of the specified symbols.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class StringMustNotContainSymbolsAttribute : ValidationAttribute
    {
        private readonly HashSet<char> symbols;

        /// <summary>
        /// Initializes a new instance of the <see cref="StringMustNotContainSymbolsAttribute"/> class with the specified symbols.
        /// </summary>
        /// <param name="symbols">The symbols that should not be contained in the string.</param>
        public StringMustNotContainSymbolsAttribute(params char[] symbols)
        {
            this.symbols = new HashSet<char>(symbols);
        }

        /// <summary>
        /// Gets the symbols that should not be contained in the string.
        /// </summary>
        public IReadOnlyCollection<char> Symbols => this.symbols;

        /// <summary>
        /// Validates that the string does not contain any of the specified symbols.
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <returns>True if valid, otherwise false.</returns>
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true; // Allow null values as valid input, unless otherwise specified
            }

            if (value is not string stringValue)
            {
                throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Attribute {0} can only be applied to string properties.", nameof(StringMustNotContainSymbolsAttribute)));
            }

            // Check if any symbol is contained in the string value
            bool containsSymbol = stringValue.Any(s => this.symbols.Contains(s));

            if (containsSymbol)
            {
                this.ErrorMessage = $"The field cannot contain any of the following symbols: {string.Join(", ", this.symbols)}";
            }

            return !containsSymbol;
        }
    }
}
