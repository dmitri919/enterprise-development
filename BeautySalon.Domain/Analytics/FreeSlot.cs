namespace BeautySalon.Domain.Analytics;

/// <summary>
/// Свободное время между сеансами одного мастера.
/// </summary>
/// <param name="StartsAt">Начало свободного интервала.</param>
/// <param name="EndsAt">Время следующей записи.</param>
/// <param name="DurationMinutes">Число полных свободных минут.</param>
public sealed record FreeSlot(
    DateTime StartsAt,
    DateTime EndsAt,
    int DurationMinutes);