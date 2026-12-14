using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>Служба управления записями "проверяет существование клиента/мастера/услуги и занятость мастера".</summary>
public sealed class AppointmentService(
    IRepository<Appointment> repository,
    IRepository<Client> clientRepository,
    IRepository<Master> masterRepository,
    IRepository<Service> serviceRepository,
    ILogger<AppointmentService> logger)
    : CrudServiceBase<Appointment, AppointmentDto, CreateUpdateAppointmentDto>(repository, logger), IAppointmentService
{
    protected override AppointmentDto ToDto(Appointment entity) => entity.ToDto();
    protected override Appointment ToEntity(CreateUpdateAppointmentDto dto) => dto.ToEntity();
    protected override void ApplyTo(CreateUpdateAppointmentDto dto, Appointment entity) => dto.ApplyTo(entity);

    protected override async Task ValidateAsync(CreateUpdateAppointmentDto dto, int? updatingId, CancellationToken cancellationToken)
    {
        if (await clientRepository.GetByIdAsync(dto.ClientId, cancellationToken) is null)
            throw new ValidationException($"Клиент {dto.ClientId} не найден");
        if (await masterRepository.GetByIdAsync(dto.MasterId, cancellationToken) is null)
            throw new ValidationException($"Мастер {dto.MasterId} не найден");

        var service = await serviceRepository.GetByIdAsync(dto.ServiceId, cancellationToken)
            ?? throw new ValidationException($"Услуга {dto.ServiceId} не найдена");

        var newStart = dto.StartDateTime;
        var newEnd = newStart + service.Duration;

        var servicesById = (await serviceRepository.GetAllAsync(cancellationToken)).ToDictionary(s => s.Id);
        var masterAppointments = (await Repository.GetAllAsync(cancellationToken))
            .Where(a => a.MasterId == dto.MasterId && a.Id != updatingId);

        // Пересечение интервалов: newStart < existingEnd && existingStart < newEnd
        var hasConflict = masterAppointments.Any(a =>
            newStart < a.StartDateTime + servicesById[a.ServiceId].Duration &&
            a.StartDateTime < newEnd);

        if (hasConflict)
        {
            Logger.LogWarning("Мастер {MasterId} занят в интервале {Start}–{End}", dto.MasterId, newStart, newEnd);
            throw new ValidationException($"Мастер {dto.MasterId} уже занят в это время");
        }
    }
}