using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Generator;

/// <summary>
/// Адрес назначения записей и ограничение времени публикации.
/// </summary>
public sealed class PublisherOptions
{
    /// <summary>
    /// Имя потока JetStream, который должен подтвердить публикацию.
    /// </summary>
    [Required, RegularExpression(@"[a-zA-Z0-9_-]+")]
    public string Stream { get; init; } = "";

    /// <summary>
    /// Тема новых записей.
    /// </summary>
    [Required, RegularExpression(@"[\w-]+(\.[\w-]+)*")]
    public string Subject { get; init; } = "";

    /// <summary>
    /// Максимальное время ожидания подтверждения одной записи в секундах.
    /// </summary>
    [Range(1, 60)]
    public int TimeoutSeconds { get; init; } = 15;
}
