using TimelessOps.Domain.Common;
using TimelessOps.Domain.Identity;
namespace TimelessOps.Domain.Entities;

public class ClientUser : EntityBase
{
    public Guid ClientUserId { get; set; } = Guid.NewGuid();

    // FKs
    public Guid ClientId { get; set; }
    public string UserId { get; set; } = string.Empty; // IdentityUser key type is string by default

    // Relationship semantics
    public bool IsPrimaryContact { get; set; } = false;
    public string? ContactTitle { get; set; }

    // Nav
    public Client Client { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}