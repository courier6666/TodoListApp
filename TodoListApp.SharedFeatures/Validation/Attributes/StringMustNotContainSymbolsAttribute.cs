using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.SharedFeatures.Validation.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class StringMustNotContainSymbolsAttribute : ValidationAttribute
    {
        private readonly HashSet<char> symbols;

        public StringMustNotContainSymbolsAttribute(params char[] symbols)
        {
            this.symbols = new HashSet<char>(symbols);
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return false;
            }

            if (value is not string stringValue)
            {
                throw new ArgumentException("Invalid argument type! Must be string!");
            }

            return !stringValue.Any(s => this.symbols.Contains(s));
        }
    }
}
