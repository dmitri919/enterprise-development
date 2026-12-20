using System.ComponentModel.DataAnnotations;
using BeautySalon.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Infrastructure.EfCore.Repositories;

/// <summary>
/// Сохраняет мастеров и их связи с общим справочником специализаций.
/// </summary>
/// <param name="db">Контекст базы данных салона.</param>
internal sealed class MasterRepository(BeautySalonDbContext db)
    : EfRepository<Master>(db)
{
    /// <summary>
    /// Загружает мастеров вместе со специализациями.
    /// </summary>
    protected override IQueryable<Master> Query =>
        Db.Masters.Include(m => m.Specializations);

    /// <summary>
    /// Связывает нового мастера с существующими и новыми специализациями.
    /// </summary>
    /// <param name="entity">Добавляемый мастер.</param>
    /// <param name="ct">Токен отмены.</param>
    public override async Task<Master> AddAsync(
        Master entity,
        CancellationToken ct)
    {
        entity.Specializations = await ResolveAsync(
            entity.Specializations, ct);

        return await base.AddAsync(entity, ct);
    }

    /// <summary>
    /// Обновляет мастера и заменяет его связи со специализациями.
    /// </summary>
    /// <param name="entity">Новые данные мастера.</param>
    /// <param name="ct">Токен отмены.</param>
    public override async Task<bool> UpdateAsync(
        Master entity,
        CancellationToken ct)
    {
        var current = await Query
            .SingleOrDefaultAsync(m => m.Id == entity.Id, ct);

        if (current is null)
            return false;

        var specializations = await ResolveAsync(
            entity.Specializations, ct);

        Db.Entry(current).CurrentValues.SetValues(entity);

        current.Specializations = specializations;

        await SaveAsync(ct);

        return true;
    }

    /// <summary>
    /// Находит специализации по названию и создаёт объекты для тех, которых ещё нет в справочнике.
    /// </summary>
    /// <param name="requested">Специализации, указанные для мастера.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Список специализаций без повторяющихся названий.</returns>
    private async Task<List<Specialization>> ResolveAsync(
        IEnumerable<Specialization> requested,
        CancellationToken ct)
    {
        var names = requested
            .Select(s => s.Name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (names.Length == 0 ||
            names.Any(n => n.Length is 0 or > 100))
        {
            throw new ValidationException(
                "Укажите специализации длиной от 1 до 100 символов.");
        }

        var existing = await Db.Specializations
            .Where(s => names.Contains(s.Name))
            .ToDictionaryAsync(
                s => s.Name,
                StringComparer.OrdinalIgnoreCase,
                ct);

        return names.Select(name =>
            existing.TryGetValue(name, out var item)
                ? item
                : new Specialization { Name = name })
            .ToList();
    }
}