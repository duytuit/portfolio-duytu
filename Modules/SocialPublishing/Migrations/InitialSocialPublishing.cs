using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PortfolioMvc.Modules.SocialPublishing.Data;

namespace PortfolioMvc.Modules.SocialPublishing.Migrations;

[DbContext(typeof(SocialPublishingDb))]
[Migration("20261130000100_InitialSocialPublishing")]
public sealed class InitialSocialPublishing : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.EnsureSchema("social");
        migration.CreateTable(
            name: "SocialPlatforms", schema: "social",
            columns: table => new
            {
                Id = table.Column<int>().Annotation("SqlServer:Identity", "1, 1"),
                PlatformName = table.Column<string>(maxLength: 80),
                PlatformType = table.Column<string>(maxLength: 40),
                ApiBaseUrl = table.Column<string>(maxLength: 500),
                ClientId = table.Column<string>(maxLength: 256),
                RedirectUri = table.Column<string>(maxLength: 500),
                SupportedCapabilities = table.Column<string>(maxLength: 256),
                MaxVideoDuration = table.Column<int>(nullable: true),
                MaxFileSize = table.Column<long>(nullable: true),
                SupportedAspectRatios = table.Column<string>(maxLength: 256),
                SupportedVideoFormats = table.Column<string>(maxLength: 256),
                IsActive = table.Column<bool>()
            },
            constraints: table => table.PrimaryKey("PK_SocialPlatforms", x => x.Id));
        migration.CreateTable(
            name: "SocialAccounts", schema: "social",
            columns: table => new
            {
                Id = table.Column<int>().Annotation("SqlServer:Identity", "1, 1"),
                PlatformId = table.Column<int>(),
                AccountName = table.Column<string>(maxLength: 100),
                Username = table.Column<string>(maxLength: 100),
                ExternalAccountId = table.Column<string>(maxLength: 128),
                ProfileImage = table.Column<string>(maxLength: 500),
                AccountType = table.Column<string>(maxLength: 40),
                PageId = table.Column<string>(maxLength: 128),
                ChannelId = table.Column<string>(maxLength: 128),
                ConnectionType = table.Column<string>(maxLength: 40),
                GrantedScopes = table.Column<string>(maxLength: 2000),
                BrowserProfileId = table.Column<string>(maxLength: 128),
                DailyPostLimit = table.Column<int>(),
                MaxConcurrentJobs = table.Column<int>(),
                Priority = table.Column<int>(),
                IsActive = table.Column<bool>(),
                LoginStatus = table.Column<string>(maxLength: 40),
                LastPublishedAt = table.Column<DateTimeOffset>(nullable: true),
                LastError = table.Column<string>(maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SocialAccounts", x => x.Id);
                table.ForeignKey("FK_SocialAccounts_SocialPlatforms_PlatformId", x => x.PlatformId,
                    "SocialPlatforms", "Id", principalSchema: "social", onDelete: ReferentialAction.Restrict);
            });
        migration.CreateTable(
            name: "SocialAccountTokens", schema: "social",
            columns: table => new
            {
                AccountId = table.Column<int>(),
                ProtectedAccessToken = table.Column<string>(),
                ProtectedRefreshToken = table.Column<string>(nullable: true),
                TokenExpiresAt = table.Column<DateTimeOffset>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SocialAccountTokens", x => x.AccountId);
                table.ForeignKey("FK_SocialAccountTokens_SocialAccounts_AccountId", x => x.AccountId,
                    "SocialAccounts", "Id", principalSchema: "social", onDelete: ReferentialAction.Cascade);
            });
        migration.CreateIndex("IX_SocialPlatforms_PlatformType", "SocialPlatforms", "PlatformType",
            schema: "social", unique: true);
        migration.CreateIndex("IX_SocialAccounts_PlatformId_Username", "SocialAccounts",
            new[] { "PlatformId", "Username" }, schema: "social", unique: true);

        migration.InsertData("SocialPlatforms",
            new[] { "Id", "PlatformName", "PlatformType", "ApiBaseUrl", "ClientId", "RedirectUri",
                "SupportedCapabilities", "SupportedAspectRatios", "SupportedVideoFormats", "IsActive" },
            new[] { "int", "nvarchar(80)", "nvarchar(40)", "nvarchar(500)", "nvarchar(256)", "nvarchar(500)",
                "nvarchar(256)", "nvarchar(256)", "nvarchar(256)", "bit" },
            new object[,]
            {
                { 1, "TikTok", "tiktok", "", "", "", "Manual", "", "", true },
                { 2, "Facebook Reels", "facebook-reels", "", "", "", "Manual", "", "", true },
                { 3, "Facebook Fanpage", "facebook-page", "", "", "", "Manual", "", "", true },
                { 4, "YouTube Shorts", "youtube", "", "", "", "Manual", "", "", true },
                { 5, "Instagram Reels", "instagram", "", "", "", "Manual", "", "", true },
                { 6, "Threads", "threads", "", "", "", "Manual", "", "", true },
                { 7, "X", "x", "", "", "", "Manual", "", "", true }
            }, "social");
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropTable("SocialAccountTokens", "social");
        migration.DropTable("SocialAccounts", "social");
        migration.DropTable("SocialPlatforms", "social");
    }
}
