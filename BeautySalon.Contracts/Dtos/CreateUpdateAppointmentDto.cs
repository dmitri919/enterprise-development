using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Contracts.Dtos;

/// <summary>
/// Данные для создания или обновления записи.
/// </summary>
public sealed record CreateUpdateAppointmentDto
{
    /// <summary>
    /// Идентификатор клиента.
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int ClientId { get; init; }

    /// <summary>
    /// Идентификатор мастера.
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int MasterId { get; init; }

    /// <summary>
    /// Идентификатор услуги.
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int ServiceId { get; init; }

    /// <summary>
    /// Дата и время начала сеанса.
    /// </summary>
    public required DateTime StartDateTime { get; init; }

    /// <summary>
    /// Постоянный ли клиент.
    /// </summary>
    public bool IsRegularClient { get; init; }
}