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
    public IReadOnlyList<TDto> GetAll();

    /// <summary>
    /// Возвращает элемент по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор искомой сущности.</param>
    public TDto? GetById(int id);

    /// <summary>
    /// Создаёт новый элемент.
    /// </summary>
    /// <param name="dto">Данные новой сущности.</param>
    public TDto Create(TCreateUpdateDto dto);

    /// <summary>
    /// Обновляет существующий элемент.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="dto">Новые данные сущности.</param>
    public bool Update(int id, TCreateUpdateDto dto);

    /// <summary>
    /// Удаляет элемент по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    public bool Delete(int id);
}