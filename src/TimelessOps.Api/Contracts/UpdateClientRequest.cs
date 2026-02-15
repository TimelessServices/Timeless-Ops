namespace TimelessOps.Api.Contracts;

public sealed class UpdateClientRequest
{
    public string ClientKey { get; set; } = string.Empty;     // allow updating slug (optional; keep if you want)
    public string BusinessName { get; set; } = string.Empty;
    public string? NotesInternal { get; set; }
    public bool IsActive { get; set; } = true;
}