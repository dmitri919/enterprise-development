using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Управляет записями клиентов на услуги салона.
/// </summary>
/// <param name="repository">Репозиторий записей.</param>
/// <param name="clientRepository">Репозиторий клиентов.</param>
/// <param name="masterRepository">Репозиторий мастеров.</param>
/// <param name="serviceRepository">Репозиторий услуг.</param>
/// <param name="logger">Журнал операций.</param>
public sealed class AppointmentService(
    IRepository<Appointment> repository,
    IRepository<Client> clientRepository,
    IRepository<Master> masterRepository,
    IRepository<Service> serviceRepository,
    ILogger<AppointmentService> logger)
    : CrudServiceBase<Appointment, AppointmentDto,
        CreateUpdateAppointmentDto>(repository, logger),
        IAppointmentService
{
    /// <summary>
    /// Преобразует запись клиента в DTO.
    /// </summary>
    /// <param name="entity">Запись клиента на услугу.</param>
    protected override AppointmentDto ToDto(Appointment entity) =>
        entity.ToDto();

    /// <summary>
    /// Создаёт запись клиента из данных запроса.
    /// </summary>
    /// <param name="dto">Данные для создания или изменения записи.</param>
    protected override Appointment ToEntity(
        CreateUpdateAppointmentDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Проверяет существование клиента, мастера и услуги, а также занятость мастера в выбранное время.
    /// </summary>
    /// <param name="dto">Данные записи.</param>
    /// <param name="updatingId">
    /// Идентификатор изменяемой записи или null при создании.
    /// </param>
    protected override void Validate(
        CreateUpdateAppointmentDto dto,
        int? updatingId)
    {
        if (clientRepository.GetById(dto.ClientId) is null)
        {
            throw new ValidationException(
                $"Клиент {dto.ClientId} не найден");
        }

        if (masterRepository.GetById(dto.MasterId) is null)
        {
            throw new ValidationException(
                $"Мастер {dto.MasterId} не найден");
        }

        var service = serviceRepository.GetById(dto.ServiceId)
            ?? throw new ValidationException(
                $"Услуга {dto.ServiceId} не найдена");

        var newStart = dto.StartDateTime;
        var newEnd = newStart + service.Duration;

        var servicesById = serviceRepository.GetAll()
            .ToDictionary(s => s.Id);

        var masterAppointments = Repository.GetAll()
            .Where(a => a.MasterId == dto.MasterId &&
                        a.Id != updatingId);

        var hasConflict = masterAppointments.Any(a =>
            newStart < a.StartDateTime + servicesById[a.ServiceId].Duration &&
            a.StartDateTime < newEnd);

        if (hasConflict)
        {
            Logger.LogWarning(
                "Мастер {MasterId} занят в интервале {Start}–{End}",
                dto.MasterId, newStart, newEnd);

            throw new ValidationException(
                $"Мастер {dto.MasterId} уже занят в это время");
        }
    }
}