using TimelessOps.Domain.Enums;
using TimelessOps.Domain.Identity;
namespace TimelessOps.Domain.Entities;

public class AssetEvent
{
    public Guid AssetEventId { get; set; } = Guid.NewGuid();

    public Guid AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public AssetEventType EventType { get; set; }

    public string? ActorUserId { get; set; }
    public ApplicationUser? ActorUser { get; set; }

    public string? EventNote { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}