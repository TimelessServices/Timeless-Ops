using TimelessOps.Domain.Enums;
using TimelessOps.Domain.Identity;
namespace TimelessOps.Domain.Entities;

public class ServiceUpdate
{
    public Guid ServiceUpdateId { get; set; } = Guid.NewGuid();

    public Guid ServiceInstanceId { get; set; }
    public ServiceInstance ServiceInstance { get; set; } = null!;

    public ServiceUpdateType UpdateType { get; set; } = ServiceUpdateType.Note;

    public string Summary { get; set; } = string.Empty; // short human-readable line
    public string? Details { get; set; }                // optional longer context

    // Structured diffs (nullable; only populate when relevant)
    public decimal? OldPrice { get; set; }
    public decimal? NewPrice { get; set; }

    public int? OldServiceTierId { get; set; }
    public ServiceTier? OldServiceTier { get; set; }

    public int? NewServiceTierId { get; set; }
    public ServiceTier? NewServiceTier { get; set; }

    public string? OldScopeLabel { get; set; }
    public string? NewScopeLabel { get; set; }

    public bool IsClientVisible { get; set; } = false;

    public string? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}