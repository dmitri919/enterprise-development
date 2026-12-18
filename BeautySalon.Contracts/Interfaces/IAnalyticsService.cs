using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>Аналитические запросы.</summary>
public interface IAnalyticsService
{
    /// <summary>
    /// 1. Мастера со стажем не менее 5 лет.
    /// </summary>
    public IReadOnlyList<MasterDto> GetExperiencedMasters();

    /// <summary>
    /// 2. Окошки мастера за указанную дату. null — мастер не найден.
    /// </summary>
    public IReadOnlyList<FreeSlotDto>? GetFreeSlots(int masterId, DateOnly date);

    /// <summary>
    /// 3. Топ-5 популярных услуг (при равенстве — по Id).
    /// </summary>
    public IReadOnlyList<PopularServiceDto> GetTopPopularServices();

    /// <summary>
    /// 4. Повторные записи клиентов за последний месяц.
    /// </summary>
    public Task<RepeatAppointmentsReportDto> GetRepeatAppointmentsReportAsync();

    /// <summary>
    /// 5. Клиенты, записанные к нескольким мастерам, по дате рождения.
    /// </summary>
    public IReadOnlyList<ClientDto> GetClientsWithMultipleMasters();
}