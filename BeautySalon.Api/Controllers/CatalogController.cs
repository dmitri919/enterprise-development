using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// Управляет каталогом услуг салона красоты.
/// </summary>
/// <param name="service">Служба управления каталогом услуг.</param>
/// <param name="logger">Журнал запросов контроллера.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public class CatalogController(
    ICatalogService service,
    ILogger<CatalogController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает все услуги салона.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ServiceDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ServiceDto>> GetAll()
    {
        logger.LogInformation("GET api/catalog");

        return Ok(service.GetAll());
    }

    /// <summary>
    /// Возвращает услугу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(ServiceDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ServiceDto> GetById(int id)
    {
        logger.LogInformation("GET api/catalog/{Id}", id);

        var dto = service.GetById(id);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Добавляет новую услугу в каталог.
    /// </summary>
    /// <param name="dto">Данные новой услуги.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(ServiceDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public ActionResult<ServiceDto> Create(CreateUpdateServiceDto dto)
    {
        logger.LogInformation("POST api/catalog");

        var created = service.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет информацию об услуге.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    /// <param name="dto">Изменённые данные услуги.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public IActionResult Update(int id, CreateUpdateServiceDto dto)
    {
        logger.LogInformation("PUT api/catalog/{Id}", id);

        return service.Update(id, dto)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет услугу из каталога.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        logger.LogInformation("DELETE api/catalog/{Id}", id);

        return service.Delete(id)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Возвращает записи клиентов на указанную услугу.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(
        typeof(IReadOnlyList<AppointmentDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<AppointmentDto>> GetAppointments(int id)
    {
        logger.LogInformation(
            "GET api/catalog/{Id}/appointments", id);

        var result = service.GetAppointments(id);

        return result is null ? NotFound() : Ok(result);
    }
}