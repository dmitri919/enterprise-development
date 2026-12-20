using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления справочником услуг.
/// </summary>
public interface ICatalogService : ICrudService<ServiceDto, CreateUpdateServiceDto>
{
    /// <summary>
    /// Возвращает записи на указанную услугу в хронологическом порядке.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <returns>Список записей или <see langword="null"/>, если услуга не найдена.</returns>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int serviceId);
}