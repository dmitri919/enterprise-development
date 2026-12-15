using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>Служба управления мастерами.</summary>
public sealed class MasterService(
    IRepository<Client> clientRepository,
    IRepository<Master> repository,
    IRepository<Appointment> appointmentRepository,
    ILogger<MasterService> logger,
    TimeProvider timeProvider)
    : CrudServiceBase<Master, MasterDto, CreateUpdateMasterDto>(repository, logger), IMasterService
{
    protected override MasterDto ToDto(Master entity) => entity.ToDto();
    protected override Master ToEntity(CreateUpdateMasterDto dto) => dto.ToEntity();

    protected override async Task ValidateAsync(CreateUpdateMasterDto dto, int? updatingId, CancellationToken cancellationToken)
    {
        if (dto.BirthDate > DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime))
            throw new ValidationException("Дата рождения не может быть в будущем");

        if (dto.Specializations.Any(string.IsNullOrWhiteSpace))
            throw new ValidationException("Специализации не могут быть пустыми строками");

        var masters = await Repository.GetAllAsync(cancellationToken);
        if (masters.Any(m => m.Id != updatingId &&
                             string.Equals(m.PassportNumber, dto.PassportNumber, StringComparison.OrdinalIgnoreCase)))
            throw new ValidationException("Мастер с таким номером паспорта уже существует");
    }

    public async Task<IReadOnlyList<AppointmentDto>?> GetAppointmentsAsync(int masterId, CancellationToken cancellationToken = default)
    {
        if (await Repository.GetByIdAsync(masterId, cancellationToken) is null)
        {
            Logger.LogWarning("Записи мастера: мастер {MasterId} не найден", masterId);
            return null;
        }

        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var result = appointments
            .Where(a => a.MasterId == masterId)
            .OrderBy(a => a.StartDateTime)
            .Select(a => a.ToDto())
            .ToList();

        Logger.LogInformation("Мастер {MasterId}: найдено {Count} записей", masterId, result.Count);
        return result;
    }

    public async Task<IReadOnlyList<ClientDto>?> GetClientsAsync(int masterId, CancellationToken cancellationToken = default)
    {
        if (await Repository.GetByIdAsync(masterId, cancellationToken) is null)
        {
            Logger.LogWarning("Клиенты мастера: мастер {MasterId} не найден", masterId);
            return null;
        }

        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        var clientIds = appointments
            .Where(a => a.MasterId == masterId)
            .Select(a => a.ClientId)
            .Distinct()
            .ToHashSet();

        var clients = await clientRepository.GetAllAsync(cancellationToken);
        var result = clients
            .Where(c => clientIds.Contains(c.Id))
            .Select(c => c.ToDto())
            .ToList();

        Logger.LogInformation("Мастер {MasterId}: найдено {Count} клиентов", masterId, result.Count);
        return result;
    }

    protected override async Task ValidateDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var appointments = await appointmentRepository.GetAllAsync(cancellationToken);
        if (appointments.Any(a => a.MasterId == id))
            throw new ValidationException($"Нельзя удалить мастера {id}: есть связанные записи");
    }
}