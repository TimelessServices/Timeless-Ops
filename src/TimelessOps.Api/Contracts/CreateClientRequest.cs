namespace TimelessOps.Api.Contracts;

public sealed class CreateClientRequest
{
    public string ClientKey { get; set; } = string.Empty;      // unique slug, e.g. "johns-automechs"
    public string BusinessName { get; set; } = string.Empty;   // e.g. "John's AutoMechs"
    public string? NotesInternal { get; set; }
}