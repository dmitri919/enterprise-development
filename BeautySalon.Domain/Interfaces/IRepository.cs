namespace BeautySalon.Domain.Interfaces;

/// <summary>
/// Предоставляет операции с хранящимися сущностями.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T> where T : IEntity
{
    /// <summary>
    /// Все сущности.
    /// </summary>
    public IReadOnlyList<T> GetAll();

    /// <summary>
    /// Сущность по Id.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>
    /// Найденная сущность или null.
    /// </returns>
    public T? GetById(int id);

    /// <summary>
    /// Добавляет сущность.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    public T Add(T entity);

    /// <summary>
    /// Обновляет сущность.
    /// </summary>
    /// <param name="entity">Обновленная сущность.</param>
    /// <returns>
    /// true, если сущность найдена и обновлена.
    /// </returns>
    public bool Update(T entity);

    /// <summary>
    /// Удаляет сущность по id.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>
    /// true, если сущность удалена.
    /// </returns>
    public bool Delete(int id);
}