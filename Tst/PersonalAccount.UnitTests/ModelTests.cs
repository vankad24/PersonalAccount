namespace PersonalAccount.UnitTests;

using NUnit.Framework;
using PersonalAccount.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

[TestFixture]
public class ModelTests
{
    // Вспомогательный метод для выполнения валидации
    private List<ValidationResult> ValidateModel(Company company)
    {
        var validationContext = new ValidationContext(company, serviceProvider: null, items: null);
        var validationResults = new List<ValidationResult>();
        Validator.TryValidateObject(company, validationContext, validationResults, validateAllProperties: true);
        return validationResults;
    }

    // Вспомогательный метод для создания валидного объекта Company
    private Company GetValidCompany()
    {
        return new Company
        {
            Name = "ООО \"Тестовая Компания\"",
            Adress = "77000000000000000", // 17 цифр, валидно
            Inn = "123456789012",       // 12 цифр
            Account = "40702810138250100000", // 20 цифр
            CorrAccount = "30101810400000000225", // 20 цифр
            Bik = "044525225",           // 9 цифр
            Ownership = "ООО",            // 3 символа
            Phone = "+79991234567"        // +7 и 10 цифр
        };
    }

    // Вспомогательный метод для проверки наличия ошибки валидации
    void AssertHasValidationError(List<ValidationResult> results)
    {
        Assert.That(results, Has.One.Matches<ValidationResult>(r => !string.IsNullOrEmpty(r.ErrorMessage)));
    }

    [Test]
    public void ValidCompany_ShouldPassValidation()
    {
        // Подготовка
        var company = GetValidCompany();

        // Действие
        var results = ValidateModel(company);

        // Проверка
        Assert.That(results, Is.Empty);
    }

    #region Name Validation Tests
    [Test]
    public void Name_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Name = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Name_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Name = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }
    #endregion

    #region Adress Validation Tests
    [Test]
    public void Adress_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Adress = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Adress_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Adress = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Adress_TooShort_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Adress = "123456789012"; // 12 цифр, min 13

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Adress_TooLong_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Adress = "123456789012345678901234"; // 24 цифры, max 23

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Adress_ContainsNonDigits_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Adress = "123456789012A";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }
    #endregion

    #region Inn Validation Tests
    [Test]
    public void Inn_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Inn = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Inn_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Inn = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Inn_WrongLength_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Inn = "12345678901"; // 11 цифр, ожидается 12

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Inn_ContainsNonDigits_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Inn = "12345678901A";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }
    #endregion

    #region Account Validation Tests
    [Test]
    public void Account_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Account = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Account_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Account = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Account_WrongLength_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Account = "1234567890123456789"; // 19 цифр, ожидается 20

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Account_ContainsNonDigits_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Account = "1234567890123456789A";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }
    #endregion

    #region CorrAccount Validation Tests
    [Test]
    public void CorrAccount_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.CorrAccount = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void CorrAccount_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.CorrAccount = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void CorrAccount_WrongLength_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.CorrAccount = "1234567890123456789"; // 19 цифр, ожидается 20

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void CorrAccount_ContainsNonDigits_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.CorrAccount = "1234567890123456789A";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }
    #endregion

    #region Bik Validation Tests
    [Test]
    public void Bik_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Bik = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Bik_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Bik = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Bik_WrongLength_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Bik = "12345678"; // 8 цифр, ожидается 9

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Bik_ContainsNonDigits_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Bik = "12345678A";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }
    #endregion

    #region Ownership Validation Tests
    [Test]
    public void Ownership_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Ownership = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Ownership_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Ownership = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Ownership_TooShort_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Ownership = "О"; // 1 символ, min 2

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Ownership_TooLong_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Ownership = "ОАОООО"; // 6 символов, max 5

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }
    #endregion

    #region Phone Validation Tests
    [Test]
    public void Phone_ShouldBeRequired()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Phone = null;

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Phone_EmptyString_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Phone = "";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Phone_NotStartingWithPlus7_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Phone = "89991234567"; // Не начинается с +7

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Phone_WrongDigitCount_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Phone = "+7999123456"; // 9 цифр после +7

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Phone_ContainsNonDigits_ShouldFailValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Phone = "+7(999)123-45-67"; // Содержит символы

        // Действие
        var results = ValidateModel(company);

        // Проверка
        AssertHasValidationError(results);
    }

    [Test]
    public void Phone_ValidPhone_ShouldPassValidation()
    {
        // Подготовка
        var company = GetValidCompany();
        company.Phone = "+71234567890";

        // Действие
        var results = ValidateModel(company);

        // Проверка
        Assert.That(results, Is.Empty);
    }
    #endregion
}