namespace TimelessOps.Application.DTOs;

public sealed record ServiceInstanceListItemDto(
    Guid ServiceInstanceId,
    Guid ClientId,
    int ServiceTierId,
    int StatusId,
    short WorkType,
    string? ScopeLabel
);