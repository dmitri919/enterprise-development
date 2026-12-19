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
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ServiceDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/catalog");

        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>
    /// Возвращает услугу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(ServiceDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/catalog/{Id}", id);

        var dto = await service.GetByIdAsync(id, ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Добавляет новую услугу в каталог.
    /// </summary>
    /// <param name="dto">Данные новой услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(ServiceDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<ServiceDto>> Create(
        CreateUpdateServiceDto dto,
        CancellationToken ct)
    {
        logger.LogInformation("POST api/catalog");

        var created = await service.CreateAsync(dto, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет информацию об услуге.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    /// <param name="dto">Измененные данные услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> Update(
        int id,
        CreateUpdateServiceDto dto,
        CancellationToken ct)
    {
        logger.LogInformation("PUT api/catalog/{Id}", id);

        return await service.UpdateAsync(id, dto, ct)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет услугу из каталога.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("DELETE api/catalog/{Id}", id);

        return await service.DeleteAsync(id, ct)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Возвращает записи клиентов на указанную услугу.
    /// </summary>
    /// <param name="id">Идентификатор услуги.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(
        typeof(IReadOnlyList<AppointmentDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAppointments(
        int id,
        CancellationToken ct)
    {
        logger.LogInformation(
            "GET api/catalog/{Id}/appointments", id);

        var result = await service.GetAppointmentsAsync(id, ct);

        return result is null ? NotFound() : Ok(result);
    }
}
