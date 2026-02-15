namespace TimelessOps.Api.Contracts;

public sealed class PatchClientRequest
{
    public string? ClientKey { get; set; }
    public string? BusinessName { get; set; }
    public string? NotesInternal { get; set; }
    public bool? IsActive { get; set; }
}