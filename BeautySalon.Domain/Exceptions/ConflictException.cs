namespace BeautySalon.Domain.Exceptions;

/// <summary>
/// Операция конфликтует с текущими данными салона.
/// </summary>
/// <param name="message">Описание конфликта для пользователя API.</param>
/// <param name="innerException">Исходная ошибка при сохранении данных.</param>
public sealed class ConflictException(string message, Exception? innerException = null)
    : Exception(message, innerException);
