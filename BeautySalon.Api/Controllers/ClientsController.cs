using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// Управляет данными клиентов салона и их записями.
/// </summary>
/// <param name="service">Служба управления клиентами.</param>
/// <param name="logger">Журнал запросов контроллера.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public class ClientsController(
    IClientService service,
    ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает всех клиентов салона.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ClientDto>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ClientDto>> GetAll()
    {
        logger.LogInformation("GET api/clients");

        return Ok(service.GetAll());
    }

    /// <summary>
    /// Возвращает клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(ClientDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ClientDto> GetById(int id)
    {
        logger.LogInformation("GET api/clients/{Id}", id);

        var dto = service.GetById(id);

        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>
    /// Создаёт нового клиента.
    /// </summary>
    /// <param name="dto">Данные нового клиента.</param>
    [HttpPost]
    [ProducesResponseType(
        typeof(ClientDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public ActionResult<ClientDto> Create(CreateUpdateClientDto dto)
    {
        logger.LogInformation("POST api/clients");

        var created = service.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    /// <summary>
    /// Обновляет данные клиента.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="dto">Изменённые данные клиента.</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public IActionResult Update(int id, CreateUpdateClientDto dto)
    {
        logger.LogInformation("PUT api/clients/{Id}", id);

        return service.Update(id, dto)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Удаляет клиента из салона.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        logger.LogInformation("DELETE api/clients/{Id}", id);

        return service.Delete(id)
            ? NoContent()
            : NotFound();
    }

    /// <summary>
    /// Возвращает записи клиента на услуги.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(
        typeof(IReadOnlyList<AppointmentDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<AppointmentDto>>
        GetAppointments(int id)
    {
        logger.LogInformation(
            "GET api/clients/{Id}/appointments", id);

        var result = service.GetAppointments(id);

        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Возвращает мастеров, к которым записан клиент.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    [HttpGet("{id:int}/masters")]
    [ProducesResponseType(
        typeof(IReadOnlyList<MasterDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<MasterDto>> GetMasters(int id)
    {
        logger.LogInformation(
            "GET api/clients/{Id}/masters", id);

        var result = service.GetMasters(id);

        return result is null ? NotFound() : Ok(result);
    }
}