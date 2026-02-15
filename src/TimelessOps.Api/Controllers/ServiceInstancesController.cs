using Microsoft.AspNetCore.Mvc;
using TimelessOps.Application.Interfaces;

namespace TimelessOps.Api.Controllers;

[ApiController]
[Route("api/clients/{clientId:guid}/service-instances")]
public sealed class ServiceInstancesController(IServiceInstanceService instances) : ControllerBase
{
    private readonly IServiceInstanceService _instances = instances;

    [HttpGet]
    public async Task<IActionResult> Get(Guid clientId, CancellationToken ct)
    {
        var items = await _instances.GetByClientAsync(clientId, ct);
        return Ok(items);
    }
}