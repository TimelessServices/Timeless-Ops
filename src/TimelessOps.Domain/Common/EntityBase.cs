namespace TimelessOps.Domain.Common;
public abstract class EntityBase
{
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public void Touch() => UpdatedAtUtc = DateTime.UtcNow;
}