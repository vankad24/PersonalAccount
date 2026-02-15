namespace PersonalAccount.Domain.Core.Attributes;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

/// <summary>
/// Атрибут для проверки, что строка состоит только из цифр и имеет определенную длину.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
sealed public class NumericStringLengthAttribute : ValidationAttribute
{
    public int Length { get; }

    public NumericStringLengthAttribute(int length)
    {
        Length = length;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        // Если значение не задано, считаем его валидным, 
        // чтобы можно было использовать совместно с [Required].
        if (value == null)
        {
            return ValidationResult.Success;
        }

        if (value is string stringValue)
        {
            if (stringValue.Length != Length)
            {
                return new ValidationResult($"Поле {validationContext.DisplayName} должно содержать {Length} цифр.");
            }

            if (!Regex.IsMatch(stringValue, @"^\d+$"))
            {
                return new ValidationResult($"Поле {validationContext.DisplayName} должно состоять только из цифр.");
            }

            return ValidationResult.Success;
        }

        return new ValidationResult($"Неверный тип данных для поля {validationContext.DisplayName}.");
    }
}