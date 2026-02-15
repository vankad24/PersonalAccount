using System;

namespace PersonalAccount.Domain.Models;

using System.ComponentModel.DataAnnotations;
using PersonalAccount.Domain.Core.Attributes;


/// <summary>
/// Представляет информацию об организации (компании) с полями,
/// необходимыми для идентификации и осуществления банковских операций.
/// Класс включает атрибуты валидации для обеспечения корректности данных,
/// такие как обязательность заполнения, формат ИНН, БИК, расчетных счетов,
/// а также специфические форматы для кода адреса (КЛАДР) и российского номера телефона.
/// Наследуется от AbstractModel, добавляя уникальный идентификатор Guid Id.
/// </summary>
public class Company : AbstractModel
{
    /// <summary>
    /// Наименование организации
    /// </summary>
    [Required(ErrorMessage = "Наименование организации не может быть пустым.")]
    public string Name { get; set; }

    /// <summary>
    /// Адрес (Код КЛАДР/ФИАС)
    /// </summary>
    [Required(ErrorMessage = "Код адреса (КЛАДР) не может быть пустым.")]
    [AdressKLADR]
    public string Adress { get; set; }

    /// <summary>
    /// Идентификационный номер налогоплательщика (ИНН)
    /// </summary>
    [Required(ErrorMessage = "ИНН не может быть пустым.")]
    [NumericStringLength(12, ErrorMessage = "ИНН должен состоять из 12 цифр.")]
    public string Inn { get; set; }

    /// <summary>
    /// Расчетный счет организации
    /// </summary>
    [Required(ErrorMessage = "Расчетный счет не может быть пустым.")]
    [NumericStringLength(20, ErrorMessage = "Расчетный счет должен состоять из 20 цифр.")]
    public string Account { get; set; }

    /// <summary>
    /// Корреспондентский счет банка организации
    /// </summary>
    [Required(ErrorMessage = "Корреспондентский счет не может быть пустым.")]
    [NumericStringLength(20, ErrorMessage = "Корреспондентский счет должен состоять из 20 цифр.")]
    public string CorrAccount { get; set; }

    /// <summary>
    /// Банковский идентификационный код (БИК)
    /// </summary>
    [Required(ErrorMessage = "БИК не может быть пустым.")]
    [NumericStringLength(9, ErrorMessage = "БИК должен состоять из 9 цифр.")]
    public string Bik { get; set; }

    /// <summary>
    /// Вид собственности организации
    /// </summary>
    [Required(ErrorMessage = "Вид собственности не может быть пустым.")]
    [StringLength(5, MinimumLength = 2, ErrorMessage = "Вид собственности должен содержать от 2 до 5 символов.")]
    public string Ownership { get; set; }

    /// <summary>
    /// Телефон (российский формат +7xxxxxxxxxx)
    /// </summary>
    [Required(ErrorMessage = "Телефон не может быть пустым.")]
    [PhoneFormat]
    public string Phone { get; set; } 
}