using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Управляет справочником услуг салона.
/// </summary>
/// <param name="repository">Репозиторий услуг.</param>
/// <param name="appointmentRepository">Репозиторий записей.</param>
/// <param name="logger">Журнал операций.</param>
public sealed class CatalogService(
    IRepository<Service> repository,
    IRepository<Appointment> appointmentRepository,
    ILogger<CatalogService> logger)
    : CrudServiceBase<Service, ServiceDto, CreateUpdateServiceDto>(
        repository, logger), ICatalogService
{
    /// <summary>
    /// Преобразует услугу в DTO.
    /// </summary>
    /// <param name="entity">Услуга из каталога салона.</param>
    protected override ServiceDto ToDto(Service entity) =>
        entity.ToDto();

    /// <summary>
    /// Создаёт услугу из данных запроса.
    /// </summary>
    /// <param name="dto">Данные для создания или изменения услуги.</param>
    protected override Service ToEntity(CreateUpdateServiceDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Возвращает записи на указанную услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int serviceId)
    {
        if (Repository.GetById(serviceId) is null)
        {
            Logger.LogWarning(
                "Услуга {ServiceId} не найдена", serviceId);

            return null;
        }

        var result = appointmentRepository.GetAll()
            .Where(a => a.ServiceId == serviceId)
            .OrderBy(a => a.StartDateTime)
            .Select(a => a.ToDto())
            .ToList();

        Logger.LogInformation(
            "Для услуги {ServiceId} найдено {Count} записей",
            serviceId, result.Count);

        return result;
    }

    /// <summary>
    /// Проверяет наличие записей перед удалением услуги.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой услуги.</param>
    protected override void ValidateDelete(int id)
    {
        if (appointmentRepository.GetAll().Any(a => a.ServiceId == id))
        {
            throw new ValidationException(
                "Нельзя удалить услугу, на которую существуют записи");
        }
    }
}