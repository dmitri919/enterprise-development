namespace BeautySalon.Contracts.Analytics;

/// <summary>Свободное "окошко" мастера между двумя записями.</summary>
public sealed record FreeSlotDto(
    DateTime Start,
    DateTime End,
    int DurationMinutes);