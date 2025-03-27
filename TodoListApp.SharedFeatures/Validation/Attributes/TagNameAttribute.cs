using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.SharedFeatures.Validation.Attributes;
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class TagNameAttribute : ValidationAttribute
{
    public TagNameAttribute()
    {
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

        HashSet<char> symbols = new HashSet<char>(stringValue);

        this.ErrorMessage = $"Tag '{stringValue}' must only contain lower or upper case letters, '-' symbol or numbers!";

        return !symbols.Any(c => !char.IsLetter(c) && c != '-' && !char.IsNumber(c));
    }
}
