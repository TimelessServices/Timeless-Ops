using TimelessOps.Domain.Identity;
namespace TimelessOps.Domain.Entities;

public class ServiceStatusHistory
{
    public Guid StatusHistoryId { get; set; } = Guid.NewGuid();

    public Guid ServiceInstanceId { get; set; }
    public ServiceInstance ServiceInstance { get; set; } = null!;

    public int? FromStatusId { get; set; }
    public Status? FromStatus { get; set; }

    public int ToStatusId { get; set; }
    public Status ToStatus { get; set; } = null!;

    public string? ChangedByUserId { get; set; } // Identity user id
    public ApplicationUser? ChangedByUser { get; set; }

    public string? ChangeNote { get; set; }
    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
}