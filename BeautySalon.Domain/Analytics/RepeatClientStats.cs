namespace BeautySalon.Domain.Analytics;

/// <summary>
/// Строка отчета о повторных записях за выбранный период.
/// </summary>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="AppointmentsCount">Все записи клиента за период.</param>
/// <param name="RepeatCount">Число записей клиента за вычетом первой.</param>
/// <param name="TotalRepeats">Сумма повторных записей по всем клиентам.</param>
public sealed record RepeatClientStats(
    int ClientId,
    string FullName,
    int AppointmentsCount,
    int RepeatCount,
    int TotalRepeats);