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
/// <param name="queries">Запросы по связям между сущностями.</param>
/// <param name="logger">Журнал операций.</param>
public sealed class CatalogService(
    IAsyncRepository<Service> repository,
    IAsyncRepository<Appointment> appointmentRepository,
    ISalonQueries queries,
    ILogger<CatalogService> logger)
    : CrudServiceBase<Service, ServiceDto, CreateUpdateServiceDto>(
        repository, logger), ICatalogService
{
    /// <summary>
    /// Преобразует услугу в DTO.
    /// </summary>
    /// <param name="entity">Доменная сущность.</param>
    protected override ServiceDto ToDto(Service entity) =>
        entity.ToDto();

    /// <summary>
    /// Создаёт услугу из данных запроса.
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override Service ToEntity(CreateUpdateServiceDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Проверяет точность цены перед сохранением в decimal(10, 2).
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override void Validate(CreateUpdateServiceDto dto)
    {
        if (decimal.Round(dto.Price, 2) != dto.Price)
            throw new ValidationException("Стоимость указывается с точностью до копеек.");
    }

    /// <summary>
    /// Возвращает записи на указанную услугу.
    /// </summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(
        int serviceId, CancellationToken ct)
    {
        if (!await Repository.AnyAsync(e => e.Id == serviceId, ct))
        {
            Logger.LogWarning(
                "Услуга {ServiceId} не найдена", serviceId);

            return null;
        }

        var appointments = await queries.ForServiceAsync(serviceId, ct);
        var result = appointments.Select(a => a.ToDto()).ToList();

        Logger.LogInformation(
            "Для услуги {ServiceId} найдено {Count} записей",
            serviceId, result.Count);

        return result;
    }

    /// <summary>
    /// Проверяет наличие записей перед удалением услуги.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override async Task ValidateDeleteAsync(int id, CancellationToken ct)
    {
        if (await appointmentRepository.AnyAsync(a => a.ServiceId == id, ct))
        {
            throw new ValidationException(
                "Нельзя удалить услугу, на которую существуют записи");
        }
    }
}
