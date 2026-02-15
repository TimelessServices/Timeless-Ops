using Microsoft.EntityFrameworkCore;
using TimelessOps.Application.DTOs;
using TimelessOps.Application.Interfaces;
using TimelessOps.Infrastructure.Persistence;

namespace TimelessOps.Infrastructure.Services;

internal sealed class ServiceInstanceService : IServiceInstanceService
{
    private readonly TimelessOpsDbContext _db;
    public ServiceInstanceService(TimelessOpsDbContext db) => _db = db;

    public async Task<IReadOnlyList<ServiceInstanceListItemDto>> GetByClientAsync(Guid clientId, CancellationToken ct = default)
    {
        return await _db.ServiceInstances
            .AsNoTracking()
            .Where(si => si.ClientId == clientId)
            .OrderByDescending(si => si.CreatedAtUtc)
            .Select(si => new ServiceInstanceListItemDto(
                si.ServiceInstanceId,
                si.ClientId,
                si.ServiceTierId,
                si.StatusId,
                (short)si.WorkType,
                si.ScopeLabel
            ))
            .ToListAsync(ct);
    }
}