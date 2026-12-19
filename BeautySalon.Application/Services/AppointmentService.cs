using System.ComponentModel.DataAnnotations;
using BeautySalon.Application.Mapping;
using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Domain.Exceptions;
using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Управляет записями клиентов на услуги салона.
/// </summary>
/// <param name="repository">Репозиторий записей.</param>
/// <param name="clientRepository">Репозиторий клиентов.</param>
/// <param name="queries">Запросы к расписанию салона.</param>
/// <param name="logger">Журнал операций.</param>
public sealed class AppointmentService(
    IAsyncRepository<Appointment> repository,
    IAsyncRepository<Client> clientRepository,
    ISalonQueries queries,
    ILogger<AppointmentService> logger) : IAppointmentService
{
    /// <summary>
    /// Возвращает все записи с данными клиентов, мастеров и услуг.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<AppointmentDto>> GetAllAsync(CancellationToken ct)
    {
        var items = await queries.GetAppointmentsAsync(ct);
        logger.LogInformation("Получено {Count} записей", items.Count);
        return items.Select(item => item.ToDto()).ToList();
    }

    /// <summary>
    /// Возвращает запись по идентификатору или null, если запись отсутствует.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var item = await queries.GetAppointmentAsync(id, ct);
        return item?.ToDto();
    }

    /// <summary>
    /// Создает запись и возвращает ее со связанными данными.
    /// </summary>
    /// <param name="dto">Данные новой записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<AppointmentDto> CreateAsync(
        CreateUpdateAppointmentDto dto, CancellationToken ct)
    {
        await ValidateAsync(dto, ct);
        var created = await repository.AddAsync(dto.ToEntity(), ct);
        logger.LogInformation("Создана запись {Id}", created.Id);

        return await GetByIdAsync(created.Id, ct)
            ?? throw new ConflictException("Запись удалена до формирования ответа.");
    }

    /// <summary>
    /// Изменяет запись, если она существует.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="dto">Новые данные записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<bool> UpdateAsync(
        int id, CreateUpdateAppointmentDto dto, CancellationToken ct)
    {
        await ValidateAsync(dto, ct);
        var appointment = dto.ToEntity();
        appointment.Id = id;

        if (!await repository.UpdateAsync(appointment, ct))
            return false;

        logger.LogInformation("Обновлена запись {Id}", id);
        return true;
    }

    /// <summary>
    /// Удаляет запись, если она существует.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        if (!await repository.DeleteAsync(id, ct))
            return false;

        logger.LogInformation("Удалена запись {Id}", id);
        return true;
    }

    /// <summary>
    /// Проверяет дату записи и наличие клиента.
    /// </summary>
    /// <param name="dto">Данные записи.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    private async Task ValidateAsync(CreateUpdateAppointmentDto dto, CancellationToken ct)
    {
        if (dto.StartDateTime.Year < 1000)
            throw new ValidationException("Недопустимая дата записи.");

        if (!await clientRepository.ExistsAsync(dto.ClientId, ct))
            throw new ValidationException($"Клиент {dto.ClientId} не найден.");
    }
}
