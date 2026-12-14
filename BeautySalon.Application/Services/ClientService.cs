using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>Служба управления клиентами.</summary>
public sealed class ClientService(
    IRepository<Client> repository,
    IRepository<Appointment> appointmentRepository,
    IRepository<Master> masterRepository,
    ILogger<ClientService> logger,
    TimeProvider timeProvider)
    : CrudServiceBase<Client, ClientDto, CreateUpdateClientDto>(repository, logger), IClientService
{
    protected override ClientDto ToDto(Client entity) => entity.ToDto();
    protected override Client ToEntity(CreateUpdateClientDto dto) => dto.ToEntity();
    protected override void ApplyTo(CreateUpdateClientDto dto, Client entity) => dto.ApplyTo(entity);

    protected override Task ValidateAsync(CreateUpdateClientDto dto, int? updatingId, CancellationToken cancellationToken)
    {
        if (dto.BirthDate > DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime))
            throw new ValidationException("Дата рождения не может быть в будущем");
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(int clientId, CancellationToken cancellationToken = default)
    {
        if (await Repository.GetByIdAsync(clientId, cancellationToken) is null)
        {
            Logger.LogWarning("Записи клиента: клиент {ClientId} не найден", clientId);
            return null;
        }

        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var result = appointments
            .Where(a => a.ClientId == clientId)
            .OrderBy(a => a.StartDateTime)
            .Select(a => a.ToDto())
            .ToList();

        Logger.LogInformation("Клиент {ClientId}: найдено {Count} записей", clientId, result.Count);
        return result;
    }

    public async Task<IReadOnlyList<MasterDto>?> GetMastersAsync(int clientId, CancellationToken cancellationToken = default)
    {
        if (await Repository.GetByIdAsync(clientId, cancellationToken) is null)
        {
            Logger.LogWarning("Мастера клиента: клиент {ClientId} не найден", clientId);
            return null;
        }

        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var masterIds = appointments
            .Where(a => a.ClientId == clientId)
            .Select(a => a.MasterId)
            .Distinct()
            .ToHashSet();

        var masters = await masterRepository.GetAllAsync(cancellationToken);
        var result = masters
            .Where(m => masterIds.Contains(m.Id))
            .Select(m => m.ToDto())
            .ToList();

        Logger.LogInformation("Клиент {ClientId}: найдено {Count} мастеров", clientId, result.Count);
        return result;
    }

    protected override async Task ValidateDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        if (appointments.Any(a => a.ClientId == id))
            throw new ValidationException($"Нельзя удалить клиента {id}: есть связанные записи");
    }
}