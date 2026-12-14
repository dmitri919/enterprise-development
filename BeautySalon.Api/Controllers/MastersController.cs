using BeautySalon.Contracts.Dtos;
using BeautySalon.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>CRUD мастеров и связанные коллекции.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MastersController(IMasterService service, ILogger<MastersController> logger) : ControllerBase
{
    /// <summary>Все мастера.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MasterDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MasterDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("GET api/masters");
        return Ok(await service.GetAllAsync(ct));
    }

    /// <summary>Мастер по Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MasterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MasterDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/masters/{Id}", id);
        var dto = await service.GetByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    /// <summary>Создать мастера.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(MasterDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MasterDto>> Create(CreateUpdateMasterDto dto, CancellationToken ct)
    {
        logger.LogInformation("POST api/masters");
        var created = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить мастера.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, CreateUpdateMasterDto dto, CancellationToken ct)
    {
        logger.LogInformation("PUT api/masters/{Id}", id);
        return await service.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
    }

    /// <summary>Удалить мастера.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("DELETE api/masters/{Id}", id);
        return await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }

    /// <summary>Записи к мастеру.</summary>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAppointments(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/masters/{Id}/appointments", id);
        var result = await service.GetAppointmentsAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Клиенты мастера.</summary>
    [HttpGet("{id:int}/clients")]
    [ProducesResponseType(typeof(IReadOnlyList<ClientDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetClients(int id, CancellationToken ct)
    {
        logger.LogInformation("GET api/masters/{Id}/clients", id);
        var result = await service.GetClientsAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }
}