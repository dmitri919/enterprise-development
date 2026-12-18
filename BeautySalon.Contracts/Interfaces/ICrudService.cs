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
    public TDto? GetById(int id);

    /// <summary>
    /// Создаёт новый элемент.
    /// </summary>
    public TDto Create(TCreateUpdateDto dto);

    /// <summary>
    /// Обновляет существующий элемент.
    /// </summary>
    public bool Update(int id, TCreateUpdateDto dto);

    /// <summary>
    /// Удаляет элемент по идентификатору.
    /// </summary>
    public bool Delete(int id);
}