namespace BeautySalon.Contracts.Analytics;

/// <summary>Статистика повторных записей клиента за период.</summary>
public sealed record ClientRepeatStatsDto(
    int ClientId,
    string FullName,
    int AppointmentsCount,
    int RepeatAppointmentsCount);