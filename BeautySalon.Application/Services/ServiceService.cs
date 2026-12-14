using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Application.Services;

/// <summary>Служба управления справочником услуг.</summary>
public sealed class ServiceService(
    IRepository<Service> repository,
    IRepository<Appointment> appointmentRepository,
    ILogger<ServiceService> logger)
    : CrudServiceBase<Service, ServiceDto, CreateUpdateServiceDto>(repository, logger), IServiceService
{
    protected override ServiceDto ToDto(Service entity) => entity.ToDto();
    protected override Service ToEntity(CreateUpdateServiceDto dto) => dto.ToEntity();
    protected override void ApplyTo(CreateUpdateServiceDto dto, Service entity) => dto.ApplyTo(entity);

    public async Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(int serviceId, CancellationToken cancellationToken = default)
    {
        if (await Repository.GetByIdAsync(serviceId, cancellationToken) is null)
        {
            Logger.LogWarning("Записи на услугу: услуга {ServiceId} не найдена", serviceId);
            return null;
        }

        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var result = appointments
            .Where(a => a.ServiceId == serviceId)
            .OrderBy(a => a.StartDateTime)
            .Select(a => a.ToDto())
            .ToList();

        Logger.LogInformation("Услуга {ServiceId}: найдено {Count} записей", serviceId, result.Count);
        return result;
    }

    protected override async Task ValidateDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        if (appointments.Any(a => a.ServiceId == id))
            throw new ValidationException($"Нельзя удалить услугу {id}: есть связанные записи");
    }
}