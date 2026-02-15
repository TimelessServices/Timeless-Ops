using TimelessOps.Domain.Enums;
using TimelessOps.Domain.Common;
namespace TimelessOps.Domain.Entities;

public class Service : EntityBase
{
    public int ServiceId { get; set; }

    public string ServiceKey { get; set; } = string.Empty; // "website", "branding"...
    public string Label { get; set; } = string.Empty;      // "Website"
    public string? Description { get; set; }

    public WorkType DefaultWorkType { get; set; } = WorkType.Project;

    // Default starting status for new instances of this service
    public int StartingStatusId { get; set; }
    public Status StartingStatus { get; set; } = null!;

    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    // Nav
    public ICollection<ServiceTier> Tiers { get; set; } = new List<ServiceTier>();
}