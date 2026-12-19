using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Управляет данными мастеров салона.
/// </summary>
/// <param name="repository">Репозиторий мастеров.</param>
/// <param name="appointmentRepository">Репозиторий записей.</param>
/// <param name="queries">Запросы по связям между сущностями.</param>
/// <param name="logger">Журнал операций.</param>
/// <param name="timeProvider">Источник текущей даты и времени.</param>
public sealed class MasterService(
    IAsyncRepository<Master> repository,
    IAsyncRepository<Appointment> appointmentRepository,
    ISalonQueries queries,
    ILogger<MasterService> logger,
    TimeProvider timeProvider)
    : CrudServiceBase<Master, MasterDto, CreateUpdateMasterDto>(
        repository, logger), IMasterService
{
    /// <summary>
    /// Преобразует данные мастера в DTO.
    /// </summary>
    /// <param name="entity">Доменная сущность.</param>
    protected override MasterDto ToDto(Master entity) =>
        entity.ToDto();

    /// <summary>
    /// Создает мастера из данных запроса.
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override Master ToEntity(CreateUpdateMasterDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Проверяет дату рождения и названия специализаций.
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override void Validate(
        CreateUpdateMasterDto dto)
    {
        var today = DateOnly.FromDateTime(
            timeProvider.GetLocalNow().DateTime);

        if (dto.BirthDate.Year < 1000 || dto.BirthDate > today)
        {
            throw new ValidationException(
                "Недопустимая дата рождения");
        }

        if (dto.Specializations.Count == 0 || dto.Specializations.Any(
                name => string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100))
        {
            throw new ValidationException(
                "Укажите специализации длиной от 1 до 100 символов.");
        }
    }

    /// <summary>
    /// Проверяет уникальность номера паспорта среди остальных мастеров.
    /// </summary>
    /// <param name="dto">Данные мастера.</param>
    /// <param name="updatingId">Идентификатор при обновлении или null при создании.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override async Task ValidateReferencesAsync(
        CreateUpdateMasterDto dto, int? updatingId, CancellationToken ct)
    {
        if (await Repository.AnyAsync(
                m => m.Id != updatingId && m.PassportNumber == dto.PassportNumber, ct))
        {
            throw new ValidationException(
                "Мастер с таким номером паспорта уже существует");
        }
    }

    /// <summary>
    /// Возвращает записи к мастеру в хронологическом порядке.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(
        int masterId, CancellationToken ct)
    {
        if (!await Repository.AnyAsync(e => e.Id == masterId, ct))
        {
            Logger.LogWarning(
                "Мастер {MasterId} не найден", masterId);

            return null;
        }

        var appointments = await queries.ForMasterAsync(masterId, ct);
        var result = appointments.Select(a => a.ToDto()).ToList();

        Logger.LogInformation(
            "У мастера {MasterId} найдено {Count} записей",
            masterId, result.Count);

        return result;
    }

    /// <summary>
    /// Возвращает клиентов указанного мастера без повторений.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<ClientDto>?> GetClientsAsync(
        int masterId, CancellationToken ct)
    {
        if (!await Repository.AnyAsync(e => e.Id == masterId, ct))
        {
            Logger.LogWarning(
                "Мастер {MasterId} не найден", masterId);

            return null;
        }

        var items = await queries.ClientsForMasterAsync(masterId, ct);
        var result = items.Select(item => item.ToDto()).ToList();

        Logger.LogInformation(
            "У мастера {MasterId} найдено {Count} клиентов",
            masterId, result.Count);

        return result;
    }

    /// <summary>
    /// Проверяет наличие записей перед удалением мастера.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override async Task ValidateDeleteAsync(int id, CancellationToken ct)
    {
        if (await appointmentRepository.AnyAsync(a => a.MasterId == id, ct))
        {
            throw new ValidationException(
                "Нельзя удалить мастера, к которому имеются записи");
        }
    }
}
