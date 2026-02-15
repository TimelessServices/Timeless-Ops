using Microsoft.EntityFrameworkCore;

using TimelessOps.Domain.Entities;
using TimelessOps.Application.DTOs;
using TimelessOps.Application.Interfaces;
using TimelessOps.Infrastructure.Persistence;

namespace TimelessOps.Infrastructure.Services;

internal sealed class ClientService(TimelessOpsDbContext db) : IClientService
{
    private readonly TimelessOpsDbContext _db = db;

    public async Task<IReadOnlyList<ClientListItemDto>> GetActiveClientsAsync(CancellationToken ct = default)
    {
        return await _db.Clients
            .AsNoTracking()
            .OrderByDescending(c => c.IsActive)
            .ThenBy(c => c.BusinessName)
            .Select(c => new ClientListItemDto(c.ClientId, c.ClientKey, c.BusinessName, c.IsActive))
            .ToListAsync(ct);
    }
    public async Task<ClientListItemDto?> GetByIdAsync(Guid clientId, CancellationToken ct = default)
    {
        return await _db.Clients
            .AsNoTracking()
            .Where(c => c.ClientId == clientId)
            .Select(c => new ClientListItemDto(c.ClientId, c.ClientKey, c.BusinessName, c.IsActive))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<ClientListItemDto> CreateAsync( string clientKey, string businessName, string? notesInternal = null, CancellationToken ct = default)
    {
        clientKey = (clientKey ?? "").Trim();
        businessName = (businessName ?? "").Trim();

        if (string.IsNullOrWhiteSpace(clientKey))
            throw new ArgumentException("ClientKey is required.", nameof(clientKey));

        if (string.IsNullOrWhiteSpace(businessName))
            throw new ArgumentException("BusinessName is required.", nameof(businessName));

        // Enforce uniqueness (DB also has unique index, but this gives a nicer error)
        var exists = await _db.Clients.AsNoTracking()
            .AnyAsync(c => c.ClientKey == clientKey, ct);

        if (exists)
            throw new InvalidOperationException($"ClientKey '{clientKey}' already exists.");

        var entity = new Client
        {
            ClientKey = clientKey,
            BusinessName = businessName,
            NotesInternal = notesInternal,
            IsActive = true
        };

        _db.Clients.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new ClientListItemDto(entity.ClientId, entity.ClientKey, entity.BusinessName, entity.IsActive);
    }

    public async Task<ClientListItemDto> UpdateAsync(
    Guid clientId,
    string clientKey,
    string businessName,
    string? notesInternal,
    bool isActive,
    CancellationToken ct = default)
    {
        clientKey = (clientKey ?? "").Trim();
        businessName = (businessName ?? "").Trim();

        if (string.IsNullOrWhiteSpace(clientKey))
            throw new ArgumentException("ClientKey is required.", nameof(clientKey));

        if (string.IsNullOrWhiteSpace(businessName))
            throw new ArgumentException("BusinessName is required.", nameof(businessName));

        var entity = await _db.Clients.FirstOrDefaultAsync(c => c.ClientId == clientId, ct);
        if (entity is null)
            throw new KeyNotFoundException("Client not found.");

        // Only check uniqueness if the key is actually changing
        if (!string.Equals(entity.ClientKey, clientKey, StringComparison.Ordinal))
        {
            var keyTaken = await _db.Clients.AsNoTracking()
                .AnyAsync(c => c.ClientKey == clientKey && c.ClientId != clientId, ct);

            if (keyTaken)
                throw new InvalidOperationException($"ClientKey '{clientKey}' already exists.");
        }

        entity.ClientKey = clientKey;
        entity.BusinessName = businessName;
        entity.NotesInternal = notesInternal;
        entity.IsActive = isActive;
        entity.Touch(); // from EntityBase

        await _db.SaveChangesAsync(ct);

        return new ClientListItemDto(entity.ClientId, entity.ClientKey, entity.BusinessName, entity.IsActive);
    }

    public async Task<ClientListItemDto> PatchAsync(
    Guid clientId,
    string? clientKey,
    string? businessName,
    string? notesInternal,
    bool? isActive,
    CancellationToken ct = default)
    {
        var entity = await _db.Clients.FirstOrDefaultAsync(c => c.ClientId == clientId, ct);
        if (entity is null)
            throw new KeyNotFoundException("Client not found.");

        var changed = false;

        if (clientKey is not null)
        {
            var key = clientKey.Trim();
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("ClientKey cannot be empty when provided.", nameof(clientKey));

            if (!string.Equals(entity.ClientKey, key, StringComparison.Ordinal))
            {
                var keyTaken = await _db.Clients.AsNoTracking()
                    .AnyAsync(c => c.ClientKey == key && c.ClientId != clientId, ct);

                if (keyTaken)
                    throw new InvalidOperationException($"ClientKey '{key}' already exists.");

                entity.ClientKey = key;
                changed = true;
            }
        }

        if (businessName is not null)
        {
            var name = businessName.Trim();
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("BusinessName cannot be empty when provided.", nameof(businessName));

            if (!string.Equals(entity.BusinessName, name, StringComparison.Ordinal))
            {
                entity.BusinessName = name;
                changed = true;
            }
        }

        // Notes: allow clearing by sending empty string; allow "no change" by sending null
        if (notesInternal is not null)
        {
            if (!string.Equals(entity.NotesInternal, notesInternal, StringComparison.Ordinal))
            {
                entity.NotesInternal = notesInternal;
                changed = true;
            }
        }

        if (isActive.HasValue && entity.IsActive != isActive.Value)
        {
            entity.IsActive = isActive.Value;
            changed = true;
        }

        if (changed)
        {
            entity.Touch();
            await _db.SaveChangesAsync(ct);
        }

        return new ClientListItemDto(entity.ClientId, entity.ClientKey, entity.BusinessName, entity.IsActive);
    }

    public async Task<bool> DeactivateAsync(Guid clientId, CancellationToken ct = default)
    {
        var entity = await _db.Clients.FirstOrDefaultAsync(c => c.ClientId == clientId, ct);
        if (entity is null) return false;

        if (entity.IsActive)
        {
            entity.IsActive = false;
            entity.Touch();
            await _db.SaveChangesAsync(ct);
        }

        return true;
    }
}