using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Управляет данными клиентов салона.
/// </summary>
/// <param name="repository">Репозиторий клиентов.</param>
/// <param name="appointmentRepository">Репозиторий записей.</param>
/// <param name="masterRepository">Репозиторий мастеров.</param>
/// <param name="logger">Журнал операций.</param>
/// <param name="timeProvider">Источник текущей даты и времени.</param>
public sealed class ClientService(
    IRepository<Client> repository,
    IRepository<Appointment> appointmentRepository,
    IRepository<Master> masterRepository,
    ILogger<ClientService> logger,
    TimeProvider timeProvider)
    : CrudServiceBase<Client, ClientDto, CreateUpdateClientDto>(
        repository, logger), IClientService
{
    /// <summary>
    /// Преобразует данные клиента в DTO.
    /// </summary>
    /// <param name="entity">Клиент салона.</param>
    protected override ClientDto ToDto(Client entity) =>
        entity.ToDto();

    /// <summary>
    /// Создаёт клиента из данных запроса.
    /// </summary>
    /// <param name="dto">Данные для создания или изменения сведений о клиенте.</param>
    protected override Client ToEntity(CreateUpdateClientDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Проверяет корректность даты рождения клиента.
    /// </summary>
    /// <param name="dto">Проверяемые данные клиента.</param>
    /// <param name="updatingId">
    /// Идентификатор клиента при обновлении или <see langword="null"/> при создании.
    /// </param>
    protected override void Validate(
        CreateUpdateClientDto dto,
        int? updatingId)
    {
        var today = DateOnly.FromDateTime(
            timeProvider.GetLocalNow().DateTime);

        if (dto.BirthDate > today)
        {
            throw new ValidationException(
                "Дата рождения не может быть в будущем");
        }
    }

    /// <summary>
    /// Возвращает записи клиента в хронологическом порядке.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    public IReadOnlyList<AppointmentDto>? GetAppointments(int clientId)
    {
        if (Repository.GetById(clientId) is null)
        {
            Logger.LogWarning(
                "Клиент {ClientId} не найден", clientId);

            return null;
        }

        var result = appointmentRepository.GetAll()
            .Where(a => a.ClientId == clientId)
            .OrderBy(a => a.StartDateTime)
            .Select(a => a.ToDto())
            .ToList();

        Logger.LogInformation(
            "У клиента {ClientId} найдено {Count} записей",
            clientId, result.Count);

        return result;
    }

    /// <summary>
    /// Возвращает мастеров, к которым записан клиент.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    public IReadOnlyList<MasterDto>? GetMasters(int clientId)
    {
        if (Repository.GetById(clientId) is null)
        {
            Logger.LogWarning(
                "Клиент {ClientId} не найден", clientId);

            return null;
        }

        var masterIds = appointmentRepository.GetAll()
            .Where(a => a.ClientId == clientId)
            .Select(a => a.MasterId)
            .ToHashSet();

        var result = masterRepository.GetAll()
            .Where(m => masterIds.Contains(m.Id))
            .Select(m => m.ToDto())
            .ToList();

        Logger.LogInformation(
            "У клиента {ClientId} найдено {Count} мастеров",
            clientId, result.Count);

        return result;
    }

    /// <summary>
    /// Проверяет наличие связанных записей перед удалением клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    protected override void ValidateDelete(int id)
    {
        if (appointmentRepository.GetAll().Any(a => a.ClientId == id))
        {
            throw new ValidationException(
                "Нельзя удалить клиента, у которого имеются записи");
        }
    }
}