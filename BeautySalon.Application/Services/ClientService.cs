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
/// <param name="queries">Запросы по связям между сущностями.</param>
/// <param name="logger">Журнал операций.</param>
/// <param name="timeProvider">Источник текущей даты и времени.</param>
public sealed class ClientService(
    IAsyncRepository<Client> repository,
    IAsyncRepository<Appointment> appointmentRepository,
    ISalonQueries queries,
    ILogger<ClientService> logger,
    TimeProvider timeProvider)
    : CrudServiceBase<Client, ClientDto, CreateUpdateClientDto>(
        repository, logger), IClientService
{
    /// <summary>
    /// Преобразует данные клиента в DTO.
    /// </summary>
    /// <param name="entity">Доменная сущность.</param>
    protected override ClientDto ToDto(Client entity) =>
        entity.ToDto();

    /// <summary>
    /// Создаёт клиента из данных запроса.
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override Client ToEntity(CreateUpdateClientDto dto) =>
        dto.ToEntity();

    /// <summary>
    /// Проверяет корректность даты рождения клиента.
    /// </summary>
    /// <param name="dto">Данные запроса.</param>
    protected override void Validate(
        CreateUpdateClientDto dto)
    {
        var today = DateOnly.FromDateTime(
            timeProvider.GetLocalNow().DateTime);

        if (dto.BirthDate.Year < 1000 || dto.BirthDate > today)
        {
            throw new ValidationException(
                "Недопустимая дата рождения");
        }
    }

    /// <summary>
    /// Возвращает записи клиента в хронологическом порядке.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(
        int clientId, CancellationToken ct)
    {
        if (!await Repository.AnyAsync(e => e.Id == clientId, ct))
        {
            Logger.LogWarning(
                "Клиент {ClientId} не найден", clientId);

            return null;
        }

        var appointments = await queries.ForClientAsync(clientId, ct);
        var result = appointments.Select(a => a.ToDto()).ToList();

        Logger.LogInformation(
            "У клиента {ClientId} найдено {Count} записей",
            clientId, result.Count);

        return result;
    }

    /// <summary>
    /// Возвращает мастеров, к которым записан клиент.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<MasterDto>?> GetMastersAsync(
        int clientId, CancellationToken ct)
    {
        if (!await Repository.AnyAsync(e => e.Id == clientId, ct))
        {
            Logger.LogWarning(
                "Клиент {ClientId} не найден", clientId);

            return null;
        }

        var items = await queries.MastersForClientAsync(clientId, ct);
        var result = items.Select(item => item.ToDto()).ToList();

        Logger.LogInformation(
            "У клиента {ClientId} найдено {Count} мастеров",
            clientId, result.Count);

        return result;
    }

    /// <summary>
    /// Проверяет наличие связанных записей перед удалением клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected override async Task ValidateDeleteAsync(int id, CancellationToken ct)
    {
        if (await appointmentRepository.AnyAsync(a => a.ClientId == id, ct))
        {
            throw new ValidationException(
                "Нельзя удалить клиента, у которого имеются записи");
        }
    }
}
