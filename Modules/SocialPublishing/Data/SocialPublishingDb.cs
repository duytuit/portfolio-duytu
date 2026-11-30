using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Models;
using PortfolioMvc.Modules.Users.Models;

namespace PortfolioMvc.Modules.SocialPublishing.Data;

public sealed class SocialPublishingDb : DbContext
{
    public SocialPublishingDb(DbContextOptions<SocialPublishingDb> options) : base(options) { }

    public DbSet<SocialPlatform> SocialPlatforms => Set<SocialPlatform>();
    public DbSet<SocialAccount> SocialAccounts => Set<SocialAccount>();
    public DbSet<SocialAccountToken> SocialAccountTokens => Set<SocialAccountToken>();
    public DbSet<SocialAccountGroup> SocialAccountGroups => Set<SocialAccountGroup>();
    public DbSet<SocialAccountGroupMember> SocialAccountGroupMembers => Set<SocialAccountGroupMember>();
    public DbSet<PublishingPreset> PublishingPresets => Set<PublishingPreset>();
    public DbSet<PublishingPresetAccount> PublishingPresetAccounts => Set<PublishingPresetAccount>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<PublishingVideo> PublishingVideos => Set<PublishingVideo>();
    public DbSet<PublishingJob> PublishingJobs => Set<PublishingJob>();
    public DbSet<SocialAnalyticsSnapshot> SocialAnalyticsSnapshots => Set<SocialAnalyticsSnapshot>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("dbo");
        model.Entity<AdminUser>().ToTable("AdminUsers", "dbo");
        model.Entity<AdminUser>().HasIndex(x => x.NormalizedUsername).IsUnique();
        model.Entity<PublishingVideo>().ToTable("PublishingVideos", "dbo");
        model.Entity<PublishingVideo>().Property(x => x.CreatedAt)
            .HasColumnName("created_at").HasDefaultValueSql("SYSUTCDATETIME()");
        model.Entity<PublishingJob>().ToTable("PublishingJobs", "dbo");
        model.Entity<SocialAnalyticsSnapshot>().ToTable("SocialAnalyticsSnapshots", "dbo");
        model.Entity<PublishingVideo>().HasIndex(x => x.Sha256).IsUnique();
        model.Entity<PublishingJob>().HasIndex(x => new { x.VideoId, x.AccountId }).IsUnique();
        model.Entity<PublishingJob>().HasIndex(x => new { x.Status, x.ScheduledAt });
        model.Entity<PublishingJob>().HasIndex(x => x.ScheduledAt);
        model.Entity<PublishingJob>().HasIndex(x => x.PlatformId);
        model.Entity<PublishingJob>().HasIndex(x => x.AccountId);
        model.Entity<PublishingJob>().HasOne(x => x.Account).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<PublishingJob>().HasOne(x => x.Video).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<SocialAnalyticsSnapshot>().HasIndex(x => new { x.JobId, x.CapturedAt });
        model.Entity<SocialAnalyticsSnapshot>().HasOne(x => x.Job).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<SocialPlatform>().HasIndex(x => x.PlatformType).IsUnique();
        model.Entity<SocialAccount>().HasOne(x => x.Platform).WithMany()
            .HasForeignKey(x => x.PlatformId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<SocialAccount>().HasIndex(x => new { x.PlatformId, x.Username }).IsUnique();
        model.Entity<SocialAccountToken>().HasKey(x => x.AccountId);
        model.Entity<SocialAccountToken>().HasOne(x => x.Account).WithOne()
            .HasForeignKey<SocialAccountToken>(x => x.AccountId);
        model.Entity<SocialAccountGroup>().HasMany(x => x.Members).WithOne().HasForeignKey(x => x.GroupId);
        model.Entity<SocialAccountGroupMember>().HasKey(x => new { x.GroupId, x.AccountId });
        model.Entity<PublishingPreset>().HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId);
        model.Entity<PublishingPreset>().HasMany(x => x.Accounts).WithOne().HasForeignKey(x => x.PresetId);
        model.Entity<PublishingPresetAccount>().HasKey(x => new { x.PresetId, x.AccountId });
        model.Entity<SocialPlatform>().HasData(
            Platform(1, "TikTok", "tiktok"), Platform(2, "Facebook Reels", "facebook-reels"),
            Platform(3, "Facebook Fanpage", "facebook-page"), Platform(4, "YouTube Shorts", "youtube"),
            Platform(5, "Instagram Reels", "instagram"), Platform(6, "Threads", "threads"),
            Platform(7, "X", "x"));
    }

    private static SocialPlatform Platform(int id, string name, string type) =>
        new() { Id = id, PlatformName = name, PlatformType = type };
}
