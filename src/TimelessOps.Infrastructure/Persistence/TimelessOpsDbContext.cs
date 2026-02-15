using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using TimelessOps.Domain.Entities;
using TimelessOps.Domain.Identity;
namespace TimelessOps.Infrastructure.Persistence;

public class TimelessOpsDbContext(DbContextOptions<TimelessOpsDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientUser> ClientUsers => Set<ClientUser>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<ServiceTier> ServiceTiers => Set<ServiceTier>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<ServiceInstance> ServiceInstances => Set<ServiceInstance>();
    public DbSet<ServiceStatusHistory> ServiceStatusHistories => Set<ServiceStatusHistory>();
    public DbSet<ServiceUpdate> ServiceUpdates => Set<ServiceUpdate>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetEvent> AssetEvents => Set<AssetEvent>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // ---------- Client ----------
        b.Entity<Client>(e =>
        {
            e.HasKey(x => x.ClientId);

            e.Property(x => x.ClientKey).IsRequired().HasMaxLength(80);
            e.HasIndex(x => x.ClientKey).IsUnique();

            e.Property(x => x.BusinessName).IsRequired().HasMaxLength(200);

            // Avoid cascade deleting operational history if a client is deleted by mistake
            e.HasMany(x => x.ServiceInstances)
             .WithOne(x => x.Client)
             .HasForeignKey(x => x.ClientId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(x => x.Assets)
             .WithOne(x => x.Client)
             .HasForeignKey(x => x.ClientId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- ClientUser (link) ----------
        b.Entity<ClientUser>(e =>
        {
            e.HasKey(x => x.ClientUserId);

            e.HasOne(x => x.Client)
             .WithMany(x => x.ClientUsers)
             .HasForeignKey(x => x.ClientId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.User)
             .WithMany(x => x.ClientUsers)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            // One link per (Client, User)
            e.HasIndex(x => new { x.ClientId, x.UserId }).IsUnique();

            // Primary contact uniqueness: enforce in app for v1.
            // Later you can enforce via a filtered unique index:
            // unique(ClientId) where IsPrimaryContact = 1
        });

        // ---------- Status ----------
        b.Entity<Status>(e =>
        {
            e.HasKey(x => x.StatusId);
            e.Property(x => x.StatusKey).IsRequired().HasMaxLength(60);
            e.HasIndex(x => x.StatusKey).IsUnique();
            e.Property(x => x.Label).IsRequired().HasMaxLength(120);
        });

        // ---------- Service ----------
        b.Entity<Service>(e =>
        {
            e.HasKey(x => x.ServiceId);

            e.Property(x => x.ServiceKey).IsRequired().HasMaxLength(80);
            e.HasIndex(x => x.ServiceKey).IsUnique();

            e.Property(x => x.Label).IsRequired().HasMaxLength(120);

            e.HasOne(x => x.StartingStatus)
             .WithMany()
             .HasForeignKey(x => x.StartingStatusId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(x => x.Tiers)
             .WithOne(x => x.Service)
             .HasForeignKey(x => x.ServiceId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- ServiceTier ----------
        b.Entity<ServiceTier>(e =>
        {
            e.HasKey(x => x.ServiceTierId);

            e.Property(x => x.Label).IsRequired().HasMaxLength(140);

            // Unique tier per service by TierNumber
            e.HasIndex(x => new { x.ServiceId, x.TierNumber }).IsUnique();

            // Currency-safe column (SQL Server: decimal(10,2) is common)
            e.Property(x => x.BasePrice).HasPrecision(10, 2);
        });

        // ---------- ServiceInstance ----------
        b.Entity<ServiceInstance>(e =>
        {
            e.HasKey(x => x.ServiceInstanceId);

            e.Property(x => x.ScopeLabel).HasMaxLength(60);
            e.HasIndex(x => new { x.ClientId, x.ScopeLabel }); // helps group/filter

            e.Property(x => x.PriceOverride).HasPrecision(10, 2);

            e.HasOne(x => x.ServiceTier)
             .WithMany()
             .HasForeignKey(x => x.ServiceTierId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Status)
             .WithMany()
             .HasForeignKey(x => x.StatusId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(x => x.StatusHistory)
             .WithOne(x => x.ServiceInstance)
             .HasForeignKey(x => x.ServiceInstanceId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(x => x.Updates)
             .WithOne(x => x.ServiceInstance)
             .HasForeignKey(x => x.ServiceInstanceId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(x => x.Assets)
             .WithOne(x => x.ServiceInstance)
             .HasForeignKey(x => x.ServiceInstanceId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ---------- ServiceStatusHistory ----------
        b.Entity<ServiceStatusHistory>(e =>
        {
            e.HasKey(x => x.StatusHistoryId);

            e.HasOne(x => x.FromStatus)
             .WithMany()
             .HasForeignKey(x => x.FromStatusId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.ToStatus)
             .WithMany()
             .HasForeignKey(x => x.ToStatusId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.ChangedByUser)
             .WithMany()
             .HasForeignKey(x => x.ChangedByUserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ---------- ServiceUpdate ----------
        b.Entity<ServiceUpdate>(e =>
        {
            e.HasKey(x => x.ServiceUpdateId);

            e.Property(x => x.Summary).IsRequired().HasMaxLength(200);

            e.Property(x => x.OldPrice).HasPrecision(10, 2);
            e.Property(x => x.NewPrice).HasPrecision(10, 2);

            e.Property(x => x.OldScopeLabel).HasMaxLength(60);
            e.Property(x => x.NewScopeLabel).HasMaxLength(60);

            e.HasOne(x => x.CreatedByUser)
             .WithMany()
             .HasForeignKey(x => x.CreatedByUserId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(x => x.OldServiceTier)
             .WithMany()
             .HasForeignKey(x => x.OldServiceTierId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.NewServiceTier)
             .WithMany()
             .HasForeignKey(x => x.NewServiceTierId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Asset ----------
        b.Entity<Asset>(e =>
        {
            e.HasKey(x => x.AssetId);

            e.Property(x => x.Label).IsRequired().HasMaxLength(200);
            e.Property(x => x.StorageProvider).IsRequired().HasMaxLength(30);
            e.Property(x => x.StorageKey).HasMaxLength(512);
            e.Property(x => x.Uri).HasMaxLength(2048);
            e.Property(x => x.ContentType).HasMaxLength(120);
            e.Property(x => x.Checksum).HasMaxLength(128);
            e.Property(x => x.CredentialRef).HasMaxLength(300);

            e.HasOne(x => x.CreatedByUser)
             .WithMany()
             .HasForeignKey(x => x.CreatedByUserId)
             .OnDelete(DeleteBehavior.SetNull);

            e.HasMany(x => x.Events)
             .WithOne(x => x.Asset)
             .HasForeignKey(x => x.AssetId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => new { x.ClientId, x.ServiceInstanceId });
        });

        // ---------- AssetEvent ----------
        b.Entity<AssetEvent>(e =>
        {
            e.HasKey(x => x.AssetEventId);

            e.HasOne(x => x.ActorUser)
             .WithMany()
             .HasForeignKey(x => x.ActorUserId)
             .OnDelete(DeleteBehavior.SetNull);
        });
    }
}