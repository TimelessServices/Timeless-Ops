using TimelessOps.Domain.Enums;
namespace TimelessOps.Domain.Entities;

public class Status
{
    public int StatusId { get; set; }

    public string StatusKey { get; set; } = string.Empty; // "not-started", "setup"...
    public string Label { get; set; } = string.Empty;

    // Optional constrainting; can be null for "both"
    public WorkType? AppliesToWorkType { get; set; }

    public bool IsTerminal { get; set; } = false;
    public int SortOrder { get; set; } = 0;
}