namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Свободный интервал между двумя записями мастера.
/// </summary>
/// <param name="Start">Дата и время начала свободного интервала.</param>
/// <param name="End">Дата и время окончания свободного интервала.</param>
/// <param name="DurationMinutes">Продолжительность интервала в минутах.</param>
public sealed record FreeSlotDto(
    DateTime Start,
    DateTime End,
    int DurationMinutes);