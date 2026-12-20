using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Infrastructure.Nats;

/// <summary>
/// Параметры обработки записей салона в JetStream.
/// </summary>
internal sealed class ConsumerOptions
{
    /// <summary>
    /// Имя потока записей.
    /// </summary>
    [Required, RegularExpression(@"[a-zA-Z0-9_-]+")]
    public string Stream { get; init; } = "";

    /// <summary>
    /// Тема сообщений генератора.
    /// </summary>
    [Required, RegularExpression(@"[\w-]+(\.[\w-]+)*")]
    public string Subject { get; init; } = "";

    /// <summary>
    /// Имя подписчика, позиция которого сохраняется между запусками.
    /// </summary>
    [Required, RegularExpression(@"[a-zA-Z0-9_-]+")]
    public string Consumer { get; init; } = "";

    /// <summary>
    /// Пауза перед повторной подпиской или обработкой сообщения.
    /// </summary>
    [Range(1, 60)]
    public int RetrySeconds { get; init; } = 3;

    /// <summary>
    /// Число попыток сохранения до переноса сообщения в тему отклонённых записей.
    /// </summary>
    [Range(1, 20)]
    public int MaxAttempts { get; init; } = 5;

    /// <summary>
    /// Тема сообщений, которые не удалось сохранить.
    /// </summary>
    public string RejectedSubject => Subject + ".rejected";
}
