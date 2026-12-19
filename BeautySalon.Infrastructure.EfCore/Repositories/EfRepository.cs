using System.ComponentModel.DataAnnotations;
using BeautySalon.Domain.Exceptions;
using BeautySalon.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace BeautySalon.Infrastructure.EfCore.Repositories;

/// <summary>
/// Выполняет операции с сущностями через EF Core.
/// </summary>
/// <typeparam name="T">Тип сущности.</typeparam>
/// <param name="db">Контекст базы данных салона.</param>
internal class EfRepository<T>(BeautySalonDbContext db)
    : IAsyncRepository<T>
    where T : class, IEntity
{
    /// <summary>
    /// Контекст текущего запроса.
    /// </summary>
    protected BeautySalonDbContext Db { get; } = db;

    /// <summary>
    /// Запрос с необходимыми для сущности связями.
    /// </summary>
    protected virtual IQueryable<T> Query => Db.Set<T>();

    /// <summary>
    /// Возвращает все сущности без отслеживания изменений.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    public async Task<IReadOnlyList<T>> GetAllAsync(
        CancellationToken ct) =>
        await Query.AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync(ct);

    /// <summary>
    /// Находит сущность по идентификатору без отслеживания изменений.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    public Task<T?> GetByIdAsync(int id, CancellationToken ct) =>
        Query.AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id, ct);

    /// <summary>
    /// Проверяет существование сущности по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> ExistsAsync(int id, CancellationToken ct) =>
        Db.Set<T>().AnyAsync(entity => entity.Id == id, ct);

    /// <summary>
    /// Добавляет сущность и возвращает ее с идентификатором из MySQL.
    /// </summary>
    /// <param name="entity">Добавляемая сущность.</param>
    /// <param name="ct">Токен отмены.</param>
    public virtual async Task<T> AddAsync(
        T entity,
        CancellationToken ct)
    {
        Db.Set<T>().Add(entity);

        await SaveEntityAsync(entity, ct);

        return entity;
    }

    /// <summary>
    /// Обновляет поля найденной сущности.
    /// </summary>
    /// <param name="entity">Новые данные сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    public virtual async Task<bool> UpdateAsync(
        T entity,
        CancellationToken ct)
    {
        var current = await Db.Set<T>()
            .FindAsync([entity.Id], ct);

        if (current is null)
            return false;

        Db.Entry(current).CurrentValues.SetValues(entity);

        await SaveEntityAsync(entity, ct);

        return true;
    }

    /// <summary>
    /// Удаляет сущность, если она существует.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken ct)
    {
        var current = await Db.Set<T>()
            .FindAsync([id], ct);

        if (current is null)
            return false;

        Db.Set<T>().Remove(current);

        await SaveAsync(ct);

        return true;
    }

    /// <summary>
    /// Сохраняет создание или обновление сущности.
    /// </summary>
    /// <param name="entity">Сохраняемая сущность.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    protected virtual Task SaveEntityAsync(T entity, CancellationToken ct) =>
        SaveAsync(ct);

    /// <summary>
    /// Сохраняет изменения и сообщает о нарушении ограничений MySQL.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <param name="acceptChanges">Подтвердить изменения сразу после сохранения.</param>
    protected async Task SaveAsync(CancellationToken ct, bool acceptChanges = true)
    {
        try
        {
            await Db.SaveChangesAsync(acceptChanges, ct);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is MySqlException
            {
                ErrorCode: MySqlErrorCode.DuplicateKeyEntry
            })
        {
            throw new ConflictException(
                "Запись с таким уникальным значением уже существует.", ex);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is MySqlException
            {
                ErrorCode: MySqlErrorCode.RowIsReferenced2
            })
        {
            throw new ConflictException(
                "Удаление невозможно, пока существуют связанные записи.", ex);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is MySqlException
            {
                ErrorCode: MySqlErrorCode.NoReferencedRow2
            })
        {
            throw new ValidationException(
                "Связанная сущность не найдена.", ex);
        }
    }
}
