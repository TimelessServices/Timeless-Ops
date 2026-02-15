using Microsoft.AspNetCore.Mvc;
using TimelessOps.Api.Contracts;
using TimelessOps.Application.Interfaces;

namespace TimelessOps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ClientsController(IClientService clients) : ControllerBase
{
    private readonly IClientService _clients = clients;

    [HttpGet("{clientId:guid}")]
    public async Task<IActionResult> GetById(Guid clientId, CancellationToken ct)
    {
        var item = await _clients.GetByIdAsync(clientId, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var items = await _clients.GetActiveClientsAsync(ct);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClientRequest req, CancellationToken ct)
    {
        try
        {
            var created = await _clients.CreateAsync(req.ClientKey, req.BusinessName, req.NotesInternal, ct);
            return CreatedAtAction(nameof(Get), new { }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPut("{clientId:guid}")]
    public async Task<IActionResult> Update(Guid clientId, [FromBody] UpdateClientRequest req, CancellationToken ct)
    {
        try
        {
            var updated = await _clients.UpdateAsync(
                clientId,
                req.ClientKey,
                req.BusinessName,
                req.NotesInternal,
                req.IsActive,
                ct);

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Client not found." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPatch("{clientId:guid}")]
    public async Task<IActionResult> Patch(Guid clientId, [FromBody] PatchClientRequest req, CancellationToken ct)
    {
        try
        {
            var updated = await _clients.PatchAsync(
                clientId,
                req.ClientKey,
                req.BusinessName,
                req.NotesInternal,
                req.IsActive,
                ct);

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Client not found." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpDelete("{clientId:guid}")]
    public async Task<IActionResult> Delete(Guid clientId, CancellationToken ct)
    {
        var ok = await _clients.DeactivateAsync(clientId, ct);
        return ok ? NoContent() : NotFound();
    }
}