using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Generator;

/// <summary>
/// Параметры одной серии записей.
/// </summary>
public sealed record GenerationRequest : IValidatableObject
{
    /// <summary>
    /// Общее количество записей.
    /// </summary>
    [Range(1, 500)]
    public int Count { get; init; } = 10;

    /// <summary>
    /// Число сообщений между паузами.
    /// </summary>
    [Range(1, 100)]
    public int BatchSize { get; init; } = 5;

    /// <summary>
    /// Пауза между партиями в миллисекундах.
    /// </summary>
    [Range(0, 5000)]
    public int DelayMs { get; init; } = 200;

    /// <summary>
    /// Начало серии. Без даты первая серия начинается завтра.
    /// </summary>
    public DateOnly? FirstDate { get; init; }

    /// <summary>
    /// Проверяет, что все даты серии помещаются в диапазон MySQL.
    /// </summary>
    /// <param name="validationContext">Контекст проверки запроса.</param>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FirstDate is { } date &&
            (date.Year < 1000 || date.DayNumber > DateOnly.MaxValue.DayNumber - (Count - 1)))
        {
            yield return new ValidationResult("Недопустимый диапазон дат.", [nameof(FirstDate)]);
        }
    }
}
