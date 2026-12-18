using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>Служба управления справочником услуг.</summary>
public interface ICatalogService : ICrudService<ServiceDto, CreateUpdateServiceDto>
{
    /// <summary>Записи на услугу. null — услуга не найдена (404).</summary>
    public Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(int serviceId, CancellationToken cancellationToken = default);
}