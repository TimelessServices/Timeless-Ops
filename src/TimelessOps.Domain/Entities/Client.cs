using TimelessOps.Domain.Common;
namespace TimelessOps.Domain.Entities;

public class Client : EntityBase
{
    public Guid ClientId { get; set; } = Guid.NewGuid();

    // Required
    public string ClientKey { get; set; } = string.Empty;      // unique slug
    public string BusinessName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Optional internal-only notes (v1)
    public string? NotesInternal { get; set; }

    // Nav
    public ICollection<ClientUser> ClientUsers { get; set; } = new List<ClientUser>();
    public ICollection<ServiceInstance> ServiceInstances { get; set; } = new List<ServiceInstance>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}