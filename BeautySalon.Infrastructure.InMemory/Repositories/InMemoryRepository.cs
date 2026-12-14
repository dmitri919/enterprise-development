using System.Collections.Concurrent;
using BeautySalon.Domain.Interfaces;

namespace BeautySalon.Infrastructure.InMemory.Repositories;

/// <summary>
/// Потокобезопасный in-memory репозиторий.
/// Id существующих сущностей сохраняются при засидке; новым назначается max(Id) + 1.
/// </summary>
public sealed class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<int, T> _items = new();
    private int _lastId;

    /// <param name="seed">Начальные данные (Id сохраняются).</param>
    public InMemoryRepository(IEnumerable<T>? seed = null)
    {
        if (seed is null)
            return;

        foreach (var entity in seed)
        {
            if (!_items.TryAdd(entity.Id, entity))
                throw new InvalidOperationException(
                    $"Дубликат Id {entity.Id} в датасиде {typeof(T).Name}");

            _lastId = Math.Max(_lastId, entity.Id);
        }
    }

    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<T>>(_items.Values.OrderBy(e => e.Id).ToList());

    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.GetValueOrDefault(id));

    public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        var id = Interlocked.Increment(ref _lastId);
        entity.Id = id;
        _items[id] = entity;
        return Task.FromResult(entity);
    }

    public Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        if (!_items.ContainsKey(entity.Id))
            return Task.FromResult(false);

        _items[entity.Id] = entity;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.TryRemove(id, out _));
}