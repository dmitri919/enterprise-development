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
    IRepository<TEntity> repository,
    ILogger logger)
    where TEntity : class, IEntity
{
    /// <summary>
    /// Репозиторий сущностей.
    /// </summary>
    protected IRepository<TEntity> Repository { get; } = repository;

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
    /// Проверяет данные перед созданием или обновлением.
    /// </summary>
    /// <param name="dto">Проверяемые данные.</param>
    /// <param name="updatingId">
    /// Идентификатор обновляемой сущности или null при создании.
    /// </param>
    protected virtual void Validate(
        TCreateUpdateDto dto,
        int? updatingId)
    {
    }

    /// <summary>
    /// Проверяет возможность удаления сущности.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    protected virtual void ValidateDelete(int id)
    {
    }

    /// <summary>
    /// Возвращает все сущности.
    /// </summary>
    public IReadOnlyList<TDto> GetAll()
    {
        var entities = Repository.GetAll();

        Logger.LogInformation(
            "Получено {Count} сущностей {Entity}",
            entities.Count, EntityName);

        return entities.Select(ToDto).ToList();
    }

    /// <summary>
    /// Возвращает сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    public TDto? GetById(int id)
    {
        var entity = Repository.GetById(id);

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
    /// Проверяет данные и создаёт сущность.
    /// </summary>
    /// <param name="dto">Данные новой сущности.</param>
    public TDto Create(TCreateUpdateDto dto)
    {
        Validate(dto, null);

        var entity = Repository.Add(ToEntity(dto));

        Logger.LogInformation(
            "Создана сущность {Entity} с идентификатором {Id}",
            EntityName, entity.Id);

        return ToDto(entity);
    }

    /// <summary>
    /// Обновляет существующую сущность.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="dto">Новые данные сущности.</param>
    public bool Update(int id, TCreateUpdateDto dto)
    {
        if (Repository.GetById(id) is null)
        {
            Logger.LogWarning(
                "{Entity} с идентификатором {Id} не найдена",
                EntityName, id);

            return false;
        }

        Validate(dto, id);

        var updated = ToEntity(dto);
        updated.Id = id;

        if (!Repository.Update(updated))
            return false;

        Logger.LogInformation(
            "Обновлена сущность {Entity} с идентификатором {Id}",
            EntityName, id);

        return true;
    }

    /// <summary>
    /// Удаляет сущность после проверки связанных данных.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    public bool Delete(int id)
    {
        if (Repository.GetById(id) is null)
        {
            Logger.LogWarning(
                "{Entity} с идентификатором {Id} не найдена",
                EntityName, id);

            return false;
        }

        ValidateDelete(id);

        if (!Repository.Delete(id))
            return false;

        Logger.LogInformation(
            "Удалена сущность {Entity} с идентификатором {Id}",
            EntityName, id);

        return true;
    }
}