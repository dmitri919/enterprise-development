namespace BeautySalon.Contracts.Analytics;

/// <summary>Отчёт о повторных записях за последний месяц.</summary>
public sealed record RepeatAppointmentsReportDto(
    int TotalRepeatAppointments,
    IReadOnlyList<ClientRepeatStatsDto> Clients);