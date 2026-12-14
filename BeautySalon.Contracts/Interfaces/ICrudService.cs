namespace BeautySalon.Contracts.Interfaces;

/// <summary>Базовый контракт CRUD-службы.</summary>
/// <typeparam name="TDto">DTO для чтения.</typeparam>
/// <typeparam name="TCreateUpdateDto">DTO для создания/обновления.</typeparam>
public interface ICrudService<TDto, TCreateUpdateDto>
{
    /// <summary>Получить все сущности.</summary>
    public Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить по идентификатору или null, если не найдено.</summary>
    public Task<TDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Создать сущность; Id назначает сервер.</summary>
    public Task<TDto> CreateAsync(TCreateUpdateDto dto, CancellationToken cancellationToken = default);

    /// <summary>Обновить сущность; false, если не найдена.</summary>
    public Task<bool> UpdateAsync(int id, TCreateUpdateDto dto, CancellationToken cancellationToken = default);

    /// <summary>Удалить сущность; false, если не найдена.</summary>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}