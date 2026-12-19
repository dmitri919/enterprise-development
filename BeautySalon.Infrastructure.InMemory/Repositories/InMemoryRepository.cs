using System.Collections.Concurrent;
using BeautySalon.Domain.Interfaces;

namespace BeautySalon.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранит сущности в оперативной памяти.
/// </summary>
/// <typeparam name="T">Тип хранимой сущности.</typeparam>
public sealed class InMemoryRepository<T> : IRepository<T>
    where T : class, IEntity
{
    private readonly ConcurrentDictionary<int, T> _items = new();

    private int _lastId;

    /// <summary>
    /// Создает репозиторий и загружает начальные данные.
    /// </summary>
    /// <param name="seed">Начальный набор сущностей.</param>
    public InMemoryRepository(IEnumerable<T>? seed = null)
    {
        if (seed is null)
            return;

        foreach (var entity in seed)
        {
            if (!_items.TryAdd(entity.Id, entity))
            {
                throw new InvalidOperationException(
                    $"Повторяющийся идентификатор {entity.Id} " +
                    $"в начальных данных {typeof(T).Name}");
            }

            _lastId = Math.Max(_lastId, entity.Id);
        }
    }

    /// <summary>
    /// Возвращает сущности в порядке возрастания идентификаторов.
    /// </summary>
    public IReadOnlyList<T> GetAll() =>
        _items.Values.OrderBy(e => e.Id).ToList();

    /// <summary>
    /// Возвращает сущность по идентификатору.
    /// </summary>
    public T? GetById(int id) =>
        _items.GetValueOrDefault(id);

    /// <summary>
    /// Добавляет сущность с новым идентификатором.
    /// </summary>
    public T Add(T entity)
    {
        var id = Interlocked.Increment(ref _lastId);

        entity.Id = id;
        _items[id] = entity;

        return entity;
    }

    /// <summary>
    /// Обновляет существующую сущность.
    /// </summary>
    public bool Update(T entity)
    {
        if (!_items.ContainsKey(entity.Id))
            return false;

        _items[entity.Id] = entity;

        return true;
    }

    /// <summary>
    /// Удаляет сущность по идентификатору.
    /// </summary>
    public bool Delete(int id) =>
        _items.TryRemove(id, out _);
}