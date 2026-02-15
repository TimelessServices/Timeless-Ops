using TimelessOps.Domain.Common;
namespace TimelessOps.Domain.Entities;

public class ServiceTier : EntityBase
{
    public int ServiceTierId { get; set; }

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public short TierNumber { get; set; } // 1..4 (4 = custom)

    // Human-facing name (e.g., "Starter", "Business", "Custom")
    public string Label { get; set; } = string.Empty;

    public string? Summary { get; set; }

    // Base price for standard tiers; tier 4 may be null or "starting from" based on your preference
    public decimal? BasePrice { get; set; }

    // Optional (keep in v1; can normalize later)
    public string? DeliverablesJson { get; set; }
    public short? DefaultDurationDays { get; set; }

    public bool IsActive { get; set; } = true;
}