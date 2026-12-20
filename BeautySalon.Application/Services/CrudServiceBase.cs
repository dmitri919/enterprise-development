using BeautySalon.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Реализует общие операции создания, чтения,
/// обновления и удаления сущностей.
/// </summary>
/// <typeparam name="TEntity">Тип сущности.</typeparam>
/// <typeparam name="TDto">Тип данных для чтения.</typeparam>
/// <typeparam name="TCreateUpdateDto">
/// Тип данных для создания и обновления.
/// </typeparam>
/// <param name="repository">Репозиторий сущностей.</param>
/// <param name="logger">Журнал операций.</param>
public abstract class CrudServiceBase<TEntity, TDto, TCreateUpdateDto>(
    IAsyncRepository<TEntity> repository,
    ILogger logger)
    where TEntity : class, IEntity
{
    /// <summary>
    /// Репозиторий сущностей.
    /// </summary>
    protected IAsyncRepository<TEntity> Repository { get; } = repository;

    /// <summary>
    /// Журнал операций службы.
    /// </summary>
    protected ILogger Logger { get; } = logger;

    /// <summary>
    /// Имя типа сущности для сообщений журнала.
    /// </summary>
    private static string EntityName => typeof(TEntity).Name;

    /// <summary>
    /// Преобразует сущность в DTO.
    /// </summary>
    /// <param name="entity">Сущность для преобразования в DTO.</param>
    protected abstract TDto ToDto(TEntity entity);

    /// <summary>
    /// Создаёт сущность из данных запроса.
    /// </summary>
    /// <param name="dto">Данные для создания или обновления сущности.</param>
    protected abstract TEntity ToEntity(TCreateUpdateDto dto);

    /// <summary>
    /// Проверяет поля запроса перед сохранением.
    /// </summary>
    /// <param name="dto">Входные данные.</param>
    protected abstract void Validate(TCreateUpdateDto dto);

    /// <summary>
    /// Проверяет ограничения, для которых нужны данные из базы.
    /// </summary>
    /// <param name="dto">Входные данные.</param>
    /// <param name="updatingId">Идентификатор при обновлении или null при создании.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected virtual Task ValidateReferencesAsync(
        TCreateUpdateDto dto, int? updatingId, CancellationToken ct) =>
        Task.CompletedTask;

    /// <summary>
    /// Проверяет зависимости перед удалением.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected virtual Task ValidateDeleteAsync(int id, CancellationToken ct) =>
        Task.CompletedTask;

    /// <summary>
    /// Возвращает все элементы.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<IReadOnlyList<TDto>> GetAllAsync(
        CancellationToken ct)
    {
        var entities = await Repository.GetAllAsync(ct);

        Logger.LogInformation(
            "Получено {Count} сущностей {Entity}",
            entities.Count, EntityName);

        return entities.Select(ToDto).ToList();
    }

    /// <summary>
    /// Возвращает элемент по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<TDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        var entity = await Repository.GetByIdAsync(id, ct);

        if (entity is null)
        {
            Logger.LogWarning(
                "{Entity} с идентификатором {Id} не найдена",
                EntityName, id);

            return default;
        }

        return ToDto(entity);
    }

    /// <summary>
    /// Создает новый элемент.
    /// </summary>
    /// <param name="dto">Входные данные.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<TDto> CreateAsync(
        TCreateUpdateDto dto, CancellationToken ct)
    {
        Validate(dto);
        await ValidateReferencesAsync(dto, null, ct);

        var entity = await Repository.AddAsync(ToEntity(dto), ct);

        Logger.LogInformation(
            "Создана сущность {Entity} с идентификатором {Id}",
            EntityName, entity.Id);

        return ToDto(entity);
    }

    /// <summary>
    /// Обновляет существующий элемент.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="dto">Входные данные.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<bool> UpdateAsync(
        int id, TCreateUpdateDto dto, CancellationToken ct)
    {
        if (!await Repository.ExistsAsync(id, ct))
        {
            Logger.LogWarning(
                "{Entity} с идентификатором {Id} не найдена",
                EntityName, id);

            return false;
        }

        Validate(dto);
        await ValidateReferencesAsync(dto, id, ct);

        var updated = ToEntity(dto);
        updated.Id = id;

        if (!await Repository.UpdateAsync(updated, ct))
            return false;

        Logger.LogInformation(
            "Обновлена сущность {Entity} с идентификатором {Id}",
            EntityName, id);

        return true;
    }

    /// <summary>
    /// Удаляет элемент по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public async Task<bool> DeleteAsync(
        int id, CancellationToken ct)
    {
        await ValidateDeleteAsync(id, ct);

        if (!await Repository.DeleteAsync(id, ct))
            return false;

        Logger.LogInformation(
            "Удалена сущность {Entity} с идентификатором {Id}",
            EntityName, id);

        return true;
    }
}
