using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления справочником услуг.
/// </summary>
public interface ICatalogService
    : ICrudService<ServiceDto, CreateUpdateServiceDto>
{
    /// <summary>
    /// Возвращает записи на услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(
        int serviceId, CancellationToken ct);
}