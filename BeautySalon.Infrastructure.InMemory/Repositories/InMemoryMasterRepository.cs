using BeautySalon.Domain.Interfaces;
using BeautySalon.Domain.Models;

namespace BeautySalon.Infrastructure.InMemory.Repositories;

/// <summary>
/// Хранит мастеров и общий справочник их специализаций.
/// </summary>
/// <param name="masters">Начальный список мастеров.</param>
/// <param name="specializations">
/// Начальный справочник специализаций.
/// </param>
internal sealed class InMemoryMasterRepository(
    IEnumerable<Master> masters,
    IReadOnlyCollection<Specialization> specializations)
    : IRepository<Master>
{
    private readonly InMemoryRepository<Master> _masters =
        new(masters);

    private readonly Dictionary<string, Specialization> _specializations =
        specializations.ToDictionary(
            s => s.Name,
            StringComparer.OrdinalIgnoreCase);

    private readonly Lock _lock = new();

    private int _lastId = specializations
        .Select(s => s.Id)
        .DefaultIfEmpty()
        .Max();

    /// <summary>
    /// Возвращает всех мастеров в порядке возрастания идентификаторов.
    /// </summary>
    /// <returns>
    /// Список мастеров.
    /// </returns>
    public IReadOnlyList<Master> GetAll() =>
        _masters.GetAll();

    /// <summary>
    /// Находит мастера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <returns>
    /// Найденный мастер или <see langword="null"/>, если мастер не найден.
    /// </returns>
    public Master? GetById(int id) =>
        _masters.GetById(id);

    /// <summary>
    /// Добавляет мастера и связывает его со специализациями из общего справочника.
    /// Новые специализации добавляет в справочник.
    /// </summary>
    /// <param name="entity">Добавляемый мастер.</param>
    /// <returns>
    /// Мастер с присвоенным идентификатором.
    /// </returns>
    public Master Add(Master entity)
    {
        lock (_lock)
        {
            LinkSpecializations(entity);

            return _masters.Add(entity);
        }
    }

    /// <summary>
    /// Обновляет данные мастера и заменяет список его специализаций.
    /// </summary>
    /// <param name="entity">Обновленные данные мастера.</param>
    /// <returns>
    /// <see langword="true"/>, если мастер найден и обновлен.
    /// </returns>
    public bool Update(Master entity)
    {
        lock (_lock)
        {
            if (_masters.GetById(entity.Id) is null)
                return false;

            LinkSpecializations(entity);

            return _masters.Update(entity);
        }
    }

    /// <summary>
    /// Удаляет мастера по идентификатору, сохраняя общий справочник специализаций.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <returns>
    /// <see langword="true"/>, если мастер удален.
    /// </returns>
    public bool Delete(int id)
    {
        lock (_lock)
        {
            return _masters.Delete(id);
        }
    }

    /// <summary>
    /// Исключает повторяющиеся названия и связывает мастера со специализациями из общего справочника.
    /// </summary>
    /// <param name="master">Мастер, список специализаций которого нужно обновить.</param>
    private void LinkSpecializations(Master master)
    {
        master.Specializations = master.Specializations
            .Select(s => s.Name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(GetOrAdd)
            .ToList();
    }

    /// <summary>
    /// Находит специализацию по названию или добавляет её в справочник.
    /// </summary>
    /// <param name="name">Название специализации.</param>
    /// <returns>Существующая или новая специализация.</returns>
    private Specialization GetOrAdd(string name)
    {
        if (_specializations.TryGetValue(name, out var existing))
            return existing;

        var specialization = new Specialization
        {
            Id = ++_lastId,
            Name = name
        };

        _specializations.Add(name, specialization);

        return specialization;
    }
}