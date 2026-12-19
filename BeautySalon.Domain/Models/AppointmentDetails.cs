namespace BeautySalon.Domain.Models;

/// <summary>
/// Запись с данными, необходимыми для отображения в расписании.
/// </summary>
/// <param name="Appointment">Запись на прием.</param>
/// <param name="ClientName">ФИО клиента.</param>
/// <param name="MasterName">ФИО мастера.</param>
/// <param name="Service">Заказанная услуга.</param>
public sealed record AppointmentDetails(
    Appointment Appointment,
    string ClientName,
    string MasterName,
    Service Service);
