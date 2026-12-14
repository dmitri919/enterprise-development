namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Репозиторий сущностей.
/// </summary>
public interface IRepository<T> where T : IEntity
{
    /// <summary>Все сущности.</summary>
    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Сущность по Id или null.</summary>
    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Добавить; Id назначает репозиторий.</summary>
    public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Обновить; false, если не найдена.</summary>
    public Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Удалить; false, если не найдена.</summary>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}