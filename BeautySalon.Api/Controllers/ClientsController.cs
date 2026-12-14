using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>CRUD клиентов и связанные коллекции.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientsController(IClientService service, ILogger<ClientsController> logger) : ControllerBase
{
    /// <summary>Все клиенты.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ClientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/clients");
        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>Клиент по Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/clients/{Id}", id);
        var dto = await service.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Создать клиента.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClientDto>> Create(CreateUpdateClientDto dto, CancellationToken ct)
    {
        logger.LogInformation("POST api/clients");
        var created = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить клиента.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, CreateUpdateClientDto dto, CancellationToken ct)
    {
        logger.LogInformation("PUT api/clients/{Id}", id);
        return await service.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
    }

    /// <summary>Удалить клиента.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("DELETE api/clients/{Id}", id);
        return await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }

    /// <summary>Записи клиента.</summary>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAppointments(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/clients/{Id}/appointments", id);
        var result = await service.GetAppointmentsAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Мастера, к которым записан клиент.</summary>
    [HttpGet("{id:int}/masters")]
    [ProducesResponseType(typeof(IReadOnlyList<MasterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<MasterDto>>> GetMasters(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/clients/{Id}/masters", id);
        var result = await service.GetMastersAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }
}