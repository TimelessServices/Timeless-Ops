using TimelessOps.Application.DTOs;
namespace TimelessOps.Application.Interfaces;

public interface IServiceInstanceService
{
    Task<IReadOnlyList<ServiceInstanceListItemDto>> GetByClientAsync(Guid clientId, CancellationToken ct = default);
}