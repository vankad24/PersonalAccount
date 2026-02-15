namespace PersonalAccount.Domain.Core.Attributes;

using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

/// <summary>
/// Атрибут для проверки российского номера телефона: начинается на +7, затем 10 цифр.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
sealed public class PhoneFormatAttribute : ValidationAttribute
{
    private const string PhoneRegexPattern = @"^\+7\d{10}$";

    public PhoneFormatAttribute()
    {
        ErrorMessage = "Поле {0} должно быть в формате +7xxxxxxxxxx (10 цифр после +7).";
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        // Если значение не задано, считаем его валидным.
        // Обязательность поля регулируется атрибутом [Required].
        if (value == null)
        {
            return ValidationResult.Success;
        }

        if (value is string stringValue)
        {
            if (Regex.IsMatch(stringValue, PhoneRegexPattern))
            {
                return ValidationResult.Success;
            }
        }
        
        // Если тип не строка или regex не прошел, возвращаем ошибку.
        return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
    }
}