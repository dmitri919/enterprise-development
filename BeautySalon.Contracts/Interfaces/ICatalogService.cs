using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления справочником услуг.
/// </summary>
public interface ICatalogService : ICrudService<ServiceDto, CreateUpdateServiceDto>
{
    /// <summary>
    /// Записи на услугу.
    /// </summary>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int serviceId);
}