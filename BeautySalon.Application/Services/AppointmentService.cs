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
/// <param name="logger">Журнал операций.</param>
public sealed class AppointmentService(
    IAsyncRepository<Appointment> repository,
    IAsyncRepository<Client> clientRepository,
    ILogger<AppointmentService> logger)
    : CrudServiceBase<Appointment, AppointmentDto,
        CreateUpdateAppointmentDto>(repository, logger),
        IAppointmentService
{
    /// <summary>
    /// Преобразует запись клиента в DTO.
    /// </summary>
    /// <param name="entity">Доменная сущность.</param>
    protected override AppointmentDto ToDto(Appointment entity) =>
        entity.ToDto();

    /// <summary>
    /// Создает запись клиента из данных запроса.
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override Appointment ToEntity(
        CreateUpdateAppointmentDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Проверяет дату записи перед сохранением в MySQL.
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override void Validate(CreateUpdateAppointmentDto dto)
    {
        if (dto.StartDateTime.Year < 1000)
            throw new ValidationException("Недопустимая дата записи.");
    }

    /// <summary>
    /// Проверяет наличие клиента.
    /// </summary>
    /// <param name="dto">Данные записи.</param>
    /// <param name="updatingId">Идентификатор при обновлении или null при создании.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override async Task ValidateReferencesAsync(
        CreateUpdateAppointmentDto dto, int? updatingId, CancellationToken ct)
    {
        if (!await clientRepository.AnyAsync(c => c.Id == dto.ClientId, ct))
            throw new ValidationException($"Клиент {dto.ClientId} не найден");
    }
}
