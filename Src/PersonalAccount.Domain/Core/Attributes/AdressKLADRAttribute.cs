namespace PersonalAccount.Domain.Core.Attributes;

using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

/// <summary>
/// Атрибут для проверки кода адреса по КЛАДР/ФИАС.
/// Проверяет, что строка состоит из 13-23 цифр.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
sealed public class AdressKLADRAttribute : ValidationAttribute
{
    private const string KladrRegexPattern = @"^\d{13,23}$";
    // Альтернативный regex
    // ^(0[1-9]|[1-7]\d|8[012])\d{9}(00|\d{2})$ | ^(0[1-9]|[1-7]\d|8[012])\d{13}(00|\d{2})$ | ^(0[1-9]|[1-7]\d|8[012])\d{15}$ | ^(0[1-9]|[1-7]\d|8[012])\d{17}(00|\d{2})$ | ^(0[1-9]|[1-7]\d|8[012])\d{17}\d{2}$ | ^(0[1-9]|[1-7]\d|8[012])\d{21}$


    public AdressKLADRAttribute()
    {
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
            if (Regex.IsMatch(stringValue, KladrRegexPattern))
            {
                return ValidationResult.Success;
            }
        }
        
        // Если тип не строка или regex не прошел, возвращаем ошибку.
        return new ValidationResult($"Поле {validationContext.DisplayName} должно содержать код КЛАДР/ФИАС (от 13 до 23 цифр).");
    }
}