using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Предоставляет аналитические данные о работе салона.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// 1. Мастера со стажем не менее 5 лет.
    /// </summary>
    public IReadOnlyList<MasterDto> GetExperiencedMasters();

    /// <summary>
    /// 2. Окошки мастера за указанную дату.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="date">Дата посещения.</param>
    /// <returns>
    /// Список свободных интервалов или null,
    /// если мастер не найден.
    /// </returns>
    public IReadOnlyList<FreeSlotDto>? GetFreeSlots(
        int masterId,
        DateOnly date);

    /// <summary>
    /// 3. Пять наиболее популярных услуг салона.
    /// </summary>
    public IReadOnlyList<PopularServiceDto> GetTopPopularServices();

    /// <summary>
    /// 4. Повторные записи клиентов за последний месяц.
    /// </summary>
    public RepeatAppointmentsReportDto GetRepeatAppointmentsReport();

    /// <summary>
    /// 5. Клиенты, записанные к нескольким мастерам, по дате рождения.
    /// </summary>
    public IReadOnlyList<ClientDto> GetClientsWithMultipleMasters();
}