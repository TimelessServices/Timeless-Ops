using TimelessOps.Domain.Enums;
using TimelessOps.Domain.Common;
using TimelessOps.Domain.Identity;
namespace TimelessOps.Domain.Entities;

public class Asset : EntityBase
{
    public Guid AssetId { get; set; } = Guid.NewGuid();

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public Guid? ServiceInstanceId { get; set; }
    public ServiceInstance? ServiceInstance { get; set; }

    public AssetType AssetType { get; set; } = AssetType.File;
    public string Label { get; set; } = string.Empty;

    public bool IsClientVisible { get; set; } = false;

    // Storage
    public string StorageProvider { get; set; } = "s3";
    public string? StorageKey { get; set; } // required for File
    public string? Uri { get; set; }        // required for Link
    public string? ContentType { get; set; }
    public long? FileSizeBytes { get; set; }
    public string? Checksum { get; set; }

    // Credentials (safe ref only; no secrets)
    public string? CredentialRef { get; set; }

    // Soft delete
    public DateTime? DeletedAtUtc { get; set; }

    public string? CreatedByUserId { get; set; }
    public ApplicationUser? CreatedByUser { get; set; }

    public ICollection<AssetEvent> Events { get; set; } = new List<AssetEvent>();

    public void SoftDelete(string? actorUserId = null, string? note = null)
    {
        DeletedAtUtc = DateTime.UtcNow;
        Touch();
        // Event creation typically handled in service layer; kept minimal here.
    }
}