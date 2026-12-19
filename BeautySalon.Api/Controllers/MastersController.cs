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
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<MasterDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MasterDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/masters");

        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>
    /// Возвращает мастера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(MasterDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MasterDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/masters/{Id}", id);

        var dto = await service.GetByIdAsync(id, ct);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Добавляет нового мастера.
    /// </summary>
    /// <param name="dto">Данные нового мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(MasterDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<MasterDto>> Create(
        CreateUpdateMasterDto dto,
        CancellationToken ct)
    {
        logger.LogInformation("POST api/masters");

        var created = await service.CreateAsync(dto, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет данные мастера.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <param name="dto">Измененные данные мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> Update(
        int id,
        CreateUpdateMasterDto dto,
        CancellationToken ct)
    {
        logger.LogInformation("PUT api/masters/{Id}", id);

        return await service.UpdateAsync(id, dto, ct)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет мастера из салона.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("DELETE api/masters/{Id}", id);

        return await service.DeleteAsync(id, ct)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Возвращает записи клиентов к указанному мастеру.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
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
            "GET api/masters/{Id}/appointments", id);

        var result = await service.GetAppointmentsAsync(id, ct);

        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Возвращает клиентов указанного мастера без повторений.
    /// </summary>
    /// <param name="id">Идентификатор мастера.</param>
    /// <param name="ct">Токен отмены запроса.</param>
    [HttpGet("{id:int}/clients")]
    [ProducesResponseType(
        typeof(IReadOnlyList<ClientDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetClients(
        int id,
        CancellationToken ct)
    {
        logger.LogInformation(
            "GET api/masters/{Id}/clients", id);

        var result = await service.GetClientsAsync(id, ct);

        return result is null ? NotFound() : Ok(result);
    }
}
