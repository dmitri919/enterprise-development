using BeautySalon.Contracts.Dtos;

namespace BeautySalon.Contracts.Interfaces;

/// <summary>
/// Служба управления записями на услуги.
/// </summary>
public interface IAppointmentService : ICrudService<AppointmentDto, CreateUpdateAppointmentDto>;