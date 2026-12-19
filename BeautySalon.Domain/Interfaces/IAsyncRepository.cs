using System.Linq.Expressions;

namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Выполняет асинхронные операции с сущностями салона.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IAsyncRepository<T> where T : class, IEntity
{
    /// <summary>
    /// Возвращает сущности по возрастанию идентификаторов.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct);

    /// <summary>
    /// Находит сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Сущность или null, если она не найдена.</returns>
    public Task<T?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>
    /// Проверяет, есть ли сущность, удовлетворяющая условию.
    /// </summary>
    /// <param name="predicate">Условие поиска.</param>
    /// <param name="ct">Токен отмены.</param>
    public Task<bool> AnyAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken ct);

    /// <summary>
    /// Сохраняет новую сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Сущность с присвоенным идентификатором.</returns>
    public Task<T> AddAsync(T entity, CancellationToken ct);

    /// <summary>
    /// Обновляет существующую сущность.
    /// </summary>
    /// <param name="entity">Новые данные сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>true, если сущность найдена и обновлена.</returns>
    public Task<bool> UpdateAsync(T entity, CancellationToken ct);

    /// <summary>
    /// Удаляет сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>true, если сущность удалена.</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken ct);
}