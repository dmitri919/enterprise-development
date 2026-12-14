using BeautySalon.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BeautySalon.Application.Services;

/// <summary>
/// Базовая CRUD-служба: общая логика и логирование.
/// Наследники задают маппинг и, при необходимости, валидацию.
/// </summary>
public abstract class CrudServiceBase<TEntity, TDto, TCreateUpdateDto>(
    IRepository<TEntity> repository,
    ILogger logger)
    where TEntity : class, IEntity
{
    protected IRepository<TEntity> Repository { get; } = repository;
    protected ILogger Logger { get; } = logger;

    private static string EntityName => typeof(TEntity).Name;

    protected abstract TDto ToDto(TEntity entity);
    protected abstract TEntity ToEntity(TCreateUpdateDto dto);
    protected abstract void ApplyTo(TCreateUpdateDto dto, TEntity entity);

    /// <summary>Хук валидации перед созданием/обновлением. updatingId = null при создании.</summary>
    protected virtual Task ValidateAsync(TCreateUpdateDto dto, int? updatingId, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public async Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await Repository.GetAllAsync(cancellationToken);
        Logger.LogInformation("Получен список {Entity}: {Count} шт.", EntityName, entities.Count);
        return entities.Select(ToDto).ToList();
    }

    public async Task<TDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            Logger.LogWarning("{Entity} с Id {Id} не найден", EntityName, id);
            return default;
        }
        return ToDto(entity);
    }

    public async Task<TDto> CreateAsync(TCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(dto, null, cancellationToken);
        var entity = await Repository.AddAsync(ToEntity(dto), cancellationToken);
        Logger.LogInformation("Создан {Entity} с Id {Id}", EntityName, entity.Id);
        return ToDto(entity);
    }

    public async Task<bool> UpdateAsync(int id, TCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            Logger.LogWarning("Обновление: {Entity} с Id {Id} не найден", EntityName, id);
            return false;
        }

        await ValidateAsync(dto, id, cancellationToken);
        ApplyTo(dto, entity);
        await Repository.UpdateAsync(entity, cancellationToken);
        Logger.LogInformation("Обновлён {Entity} с Id {Id}", EntityName, id);
        return true;
    }

    /// <summary>Хук проверки целостности перед удалением.</summary>
    protected virtual Task ValidateDeleteAsync(int id, CancellationToken cancellationToken) => Task.CompletedTask;

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await Repository.GetByIdAsync(id, cancellationToken) is null)
        {
            Logger.LogWarning("Удаление: {Entity} с Id {Id} не найден", EntityName, id);
            return false;
        }

        await ValidateDeleteAsync(id, cancellationToken);
        await Repository.DeleteAsync(id, cancellationToken);
        Logger.LogInformation("Удалён {Entity} с Id {Id}", EntityName, id);
        return true;
    }
}