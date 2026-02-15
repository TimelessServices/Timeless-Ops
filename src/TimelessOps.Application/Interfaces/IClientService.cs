using TimelessOps.Application.DTOs;
namespace TimelessOps.Application.Interfaces;

public interface IClientService
{
    Task<IReadOnlyList<ClientListItemDto>> GetActiveClientsAsync(CancellationToken ct = default);

    Task<ClientListItemDto> CreateAsync(
        string clientKey,
        string businessName,
        string? notesInternal = null,
        CancellationToken ct = default
    );

    Task<ClientListItemDto?> GetByIdAsync(Guid clientId, CancellationToken ct = default);

    Task<ClientListItemDto> UpdateAsync(
        Guid clientId,
        string clientKey,
        string businessName,
        string? notesInternal,
        bool isActive,
        CancellationToken ct = default);

    Task<ClientListItemDto> PatchAsync(
    Guid clientId,
    string? clientKey,
    string? businessName,
    string? notesInternal,
    bool? isActive,
    CancellationToken ct = default);

    Task<bool> DeactivateAsync(Guid clientId, CancellationToken ct = default);
}