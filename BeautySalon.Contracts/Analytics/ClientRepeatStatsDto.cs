namespace BeautySalon.Contracts.Analytics;

/// <summary>
/// Статистика повторных записей клиента за период.
/// </summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="AppointmentsCount">Общее число записей клиента за период.</param>
/// <param name="RepeatAppointmentsCount">Количество записей клиента за рассматриваемый период.</param>
public sealed record ClientRepeatStatsDto(
    int ClientId,
    string FullName,
    int AppointmentsCount,
    int RepeatAppointmentsCount);