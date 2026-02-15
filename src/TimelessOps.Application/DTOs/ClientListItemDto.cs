namespace TimelessOps.Application.DTOs;

public sealed record ClientListItemDto(
    Guid ClientId,
    string ClientKey,
    string BusinessName,
    bool IsActive
);