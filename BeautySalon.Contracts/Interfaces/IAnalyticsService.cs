using BeautySalon.Contracts.Analytics;
using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>Аналитические запросы.</summary>
public interface IAnalyticsService
{
    /// <summary>1. Мастера со стажем не менее 5 лет.</summary>
    public Task<IReadOnlyList<MasterDto>> GetExperiencedMastersAsync(CancellationToken cancellationToken = default);

    /// <summary>2. Окошки мастера за указанную дату. null — мастер не найден.</summary>
    public Task<IReadOnlyList<FreeSlotDto>?> GetFreeSlotsAsync(int masterId, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>3. Топ-5 популярных услуг (при равенстве — по Id).</summary>
    public Task<IReadOnlyList<PopularServiceDto>> GetTopPopularServicesAsync(CancellationToken cancellationToken = default);

    /// <summary>4. Повторные записи клиентов за последний месяц.</summary>
    public Task<RepeatAppointmentsReportDto> GetRepeatAppointmentsReportAsync(CancellationToken cancellationToken = default);

    /// <summary>5. Клиенты, записанные к нескольким мастерам, по дате рождения.</summary>
    public Task<IReadOnlyList<ClientDto>> GetClientsWithMultipleMastersAsync(CancellationToken cancellationToken = default);
}