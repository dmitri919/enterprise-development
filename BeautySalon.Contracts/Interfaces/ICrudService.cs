namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Определяет основные операции управления сущностями.
/// </summary>
/// <typeparam name="TDto">Данные для чтения.</typeparam>
/// <typeparam name="TCreateUpdateDto">
/// Данные для создания и обновления.
/// </typeparam>
public interface ICrudService<TDto, TCreateUpdateDto>
{
    /// <summary>
    /// Возвращает все элементы.
    /// </summary>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<IReadOnlyList<TDto>> GetAllAsync(
        CancellationToken ct);

    /// <summary>
    /// Возвращает элемент по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<TDto?> GetByIdAsync(
        int id, CancellationToken ct);

    /// <summary>
    /// Создает новый элемент.
    /// </summary>
    /// <param name="dto">Входные данные.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<TDto> CreateAsync(
        TCreateUpdateDto dto, CancellationToken ct);

    /// <summary>
    /// Обновляет существующий элемент.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="dto">Входные данные.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> UpdateAsync(
        int id, TCreateUpdateDto dto, CancellationToken ct);

    /// <summary>
    /// Удаляет элемент по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    public Task<bool> DeleteAsync(
        int id, CancellationToken ct);
}