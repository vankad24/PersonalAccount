namespace PersonalAccount.Domain.Models;

using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Абстрактный базовый класс для всех моделей,
/// предоставляющий уникальный идентификатор (GUID).
/// </summary>
public abstract class AbstractModel
{
    /// <summary>
    /// Уникальный идентификатор модели.
    /// Автоматически инициализируется новым GUID при создании объекта.
    /// </summary>
    [Key] // Атрибут [Key] обычно используется для обозначения первичного ключа в базах данных.
    public Guid Id { get; set; } = Guid.NewGuid();

    protected AbstractModel()
    {
        // Конструктор по умолчанию, если Id не задан, будет использовать Guid.NewGuid() из инициализатора свойства.
        // Это гарантирует, что каждый новый объект будет иметь уникальный Id.
    }
}