using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// Управляет записями клиентов на услуги салона красоты.
/// </summary>
/// <param name="service">Служба управления записями.</param>
/// <param name="logger">Журнал запросов контроллера.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public class AppointmentsController(
    IAppointmentService service,
    ILogger<AppointmentsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает все записи клиентов.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<AppointmentDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<AppointmentDto>> GetAll()
    {
        logger.LogInformation("GET api/appointments");

        return Ok(service.GetAll());
    }

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(AppointmentDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<AppointmentDto> GetById(int id)
    {
        logger.LogInformation("GET api/appointments/{Id}", id);

        var dto = service.GetById(id);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Создаёт запись клиента на услугу.
    /// </summary>
    /// <param name="dto">Данные новой записи.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(AppointmentDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public ActionResult<AppointmentDto> Create(
        CreateUpdateAppointmentDto dto)
    {
        logger.LogInformation(
            "POST api/appointments. Мастер {MasterId}, начало {Start}",
            dto.MasterId, dto.StartDateTime);

        var created = service.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет существующую запись клиента.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="dto">Изменённые данные записи.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public IActionResult Update(
        int id,
        CreateUpdateAppointmentDto dto)
    {
        logger.LogInformation("PUT api/appointments/{Id}", id);

        return service.Update(id, dto)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет запись клиента.
    /// </summary>
    /// <param name="id">Идентификатор записи.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        logger.LogInformation("DELETE api/appointments/{Id}", id);

        return service.Delete(id)
            ? NoContent()
            : NotFound();
    }
}