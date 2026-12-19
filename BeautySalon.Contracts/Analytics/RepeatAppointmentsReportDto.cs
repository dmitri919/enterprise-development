namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Отчет о повторных записях за последний месяц.
/// </summary>
/// <param name="TotalRepeatAppointments">Общее число повторных записей всех клиентов за месяц.</param>
/// <param name="Clients">Статистика по клиентам, записавшимся более одного раза за месяц.</param>
public sealed record RepeatAppointmentsReportDto(
    int TotalRepeatAppointments,
    IReadOnlyList<ClientRepeatStatsDto> Clients);