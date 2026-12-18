using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// Управляет данными мастеров салона красоты.
/// </summary>
/// <param name="service">Служба управления мастерами.</param>
/// <param name="logger">Журнал запросов контроллера.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public class MastersController(
    IMasterService service,
    ILogger<MastersController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает всех мастеров салона.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<MasterDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<MasterDto>> GetAll()
    {
        logger.LogInformation("GET api/masters");

        return Ok(service.GetAll());
    }

    /// <summary>
    /// Возвращает мастера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(MasterDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<MasterDto> GetById(int id)
    {
        logger.LogInformation("GET api/masters/{Id}", id);

        var dto = service.GetById(id);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Добавляет нового мастера.
    /// </summary>
    /// <param name="dto">Данные нового мастера.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(MasterDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public ActionResult<MasterDto> Create(CreateUpdateMasterDto dto)
    {
        logger.LogInformation("POST api/masters");

        var created = service.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет данные мастера.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <param name="dto">Изменённые данные мастера.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public IActionResult Update(int id, CreateUpdateMasterDto dto)
    {
        logger.LogInformation("PUT api/masters/{Id}", id);

        return service.Update(id, dto)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет мастера из салона.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        logger.LogInformation("DELETE api/masters/{Id}", id);

        return service.Delete(id)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Возвращает записи клиентов к указанному мастеру.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(
        typeof(IReadOnlyList<AppointmentDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<AppointmentDto>> GetAppointments(int id)
    {
        logger.LogInformation(
            "GET api/masters/{Id}/appointments", id);

        var result = service.GetAppointments(id);

        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Возвращает клиентов указанного мастера без повторений.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    [HttpGet("{id:int}/clients")]
    [ProducesResponseType(
        typeof(IReadOnlyList<ClientDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<ClientDto>> GetClients(int id)
    {
        logger.LogInformation(
            "GET api/masters/{Id}/clients", id);

        var result = service.GetClients(id);

        return result is null ? NotFound() : Ok(result);
    }
}