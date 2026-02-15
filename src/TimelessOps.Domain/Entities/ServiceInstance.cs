using TimelessOps.Domain.Enums;
using TimelessOps.Domain.Common;
namespace TimelessOps.Domain.Entities;

public class ServiceInstance : EntityBase
{
    public Guid ServiceInstanceId { get; set; } = Guid.NewGuid();

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int ServiceTierId { get; set; }
    public ServiceTier ServiceTier { get; set; } = null!;

    public WorkType WorkType { get; set; }

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    // Nullable; used only for rare duplicate-scope cases (normalized)
    public string? ScopeLabel { get; private set; }

    // Dates
    public DateOnly? StartDate { get; set; }
    public DateOnly? TargetDate { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    // Pricing
    public decimal? PriceOverride { get; set; }

    // “Current summary” notes (history goes in ServiceUpdates)
    public string? NotesInternal { get; set; }
    public string? NotesClientVisible { get; set; }

    // Nav
    public ICollection<ServiceStatusHistory> StatusHistory { get; set; } = new List<ServiceStatusHistory>();
    public ICollection<ServiceUpdate> Updates { get; set; } = new List<ServiceUpdate>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();

    // Minimal write-time normalization (UI also normalizes)
    public void SetScopeLabel(string? raw)
    {
        ScopeLabel = LabelNormalizer.NormalizeScopeLabel(raw);
    }
}