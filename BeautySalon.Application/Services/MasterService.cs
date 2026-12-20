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
/// <param name="clientRepository">Репозиторий клиентов.</param>
/// <param name="repository">Репозиторий мастеров.</param>
/// <param name="appointmentRepository">Репозиторий записей.</param>
/// <param name="logger">Журнал операций.</param>
/// <param name="timeProvider">Источник текущей даты и времени.</param>
public sealed class MasterService(
    IRepository<Client> clientRepository,
    IRepository<Master> repository,
    IRepository<Appointment> appointmentRepository,
    ILogger<MasterService> logger,
    TimeProvider timeProvider)
    : CrudServiceBase<Master, MasterDto, CreateUpdateMasterDto>(
        repository, logger), IMasterService
{
    /// <summary>
    /// Преобразует данные мастера в DTO.
    /// </summary>
    /// <param name="entity">Мастер салона.</param>
    protected override MasterDto ToDto(Master entity) =>
        entity.ToDto();

    /// <summary>
    /// Создаёт мастера из данных запроса.
    /// </summary>
    /// <param name="dto">Данные для создания или изменения сведений о мастере.</param>
    protected override Master ToEntity(CreateUpdateMasterDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Проверяет дату рождения, специализации
    /// и уникальность номера паспорта мастера.
    /// </summary>
    /// <param name="dto">Проверяемые данные мастера.</param>
    /// <param name="updatingId">
    /// Идентификатор мастера при обновлении или <see langword="null"/> при создании.
    /// </param>
    protected override void Validate(
        CreateUpdateMasterDto dto,
        int? updatingId)
    {
        var today = DateOnly.FromDateTime(
            timeProvider.GetLocalNow().DateTime);

        if (dto.BirthDate > today)
        {
            throw new ValidationException(
                "Дата рождения не может быть в будущем");
        }

        if (dto.Specializations.Any(string.IsNullOrWhiteSpace))
        {
            throw new ValidationException(
                "Специализации не могут быть пустыми");
        }

        var masters = Repository.GetAll();

        if (masters.Any(m =>
                m.Id != updatingId &&
                string.Equals(
                    m.PassportNumber,
                    dto.PassportNumber,
                    StringComparison.OrdinalIgnoreCase)))
        {
            throw new ValidationException(
                "Мастер с таким номером паспорта уже существует");
        }
    }

    /// <summary>
    /// Возвращает записи к мастеру в хронологическом порядке.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int masterId)
    {
        if (Repository.GetById(masterId) is null)
        {
            Logger.LogWarning(
                "Мастер {MasterId} не найден", masterId);

            return null;
        }

        var result = appointmentRepository.GetAll()
            .Where(a => a.MasterId == masterId)
            .OrderBy(a => a.StartDateTime)
            .Select(a => a.ToDto())
            .ToList();

        Logger.LogInformation(
            "У мастера {MasterId} найдено {Count} записей",
            masterId, result.Count);

        return result;
    }

    /// <summary>
    /// Возвращает клиентов указанного мастера без повторений.
    /// </summary>
    /// <param name="masterId">Идентификатор мастера.</param>
    public IReadOnlyList<ClientDto>? GetClients(int masterId)
    {
        if (Repository.GetById(masterId) is null)
        {
            Logger.LogWarning(
                "Мастер {MasterId} не найден", masterId);

            return null;
        }

        var clientIds = appointmentRepository.GetAll()
            .Where(a => a.MasterId == masterId)
            .Select(a => a.ClientId)
            .ToHashSet();

        var result = clientRepository.GetAll()
            .Where(c => clientIds.Contains(c.Id))
            .Select(c => c.ToDto())
            .ToList();

        Logger.LogInformation(
            "У мастера {MasterId} найдено {Count} клиентов",
            masterId, result.Count);

        return result;
    }

    /// <summary>
    /// Проверяет наличие записей перед удалением мастера.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    protected override void ValidateDelete(int id)
    {
        if (appointmentRepository.GetAll().Any(a => a.MasterId == id))
        {
            throw new ValidationException(
                "Нельзя удалить мастера, к которому имеются записи");
        }
    }
}