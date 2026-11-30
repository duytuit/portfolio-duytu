using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PortfolioMvc.Modules.SocialPublishing.Data;

namespace PortfolioMvc.Modules.SocialPublishing.Migrations;

[DbContext(typeof(SocialPublishingDb))]
[Migration("20261130000200_PublishingPreferences")]
public sealed class PublishingPreferences : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.CreateTable("SocialAccountGroups", schema: "social",
            columns: table => new
            {
                Id = table.Column<int>().Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(maxLength: 100)
            },
            constraints: table => table.PrimaryKey("PK_SocialAccountGroups", x => x.Id));
        migration.CreateTable("SocialAccountGroupMembers", schema: "social",
            columns: table => new { GroupId = table.Column<int>(), AccountId = table.Column<int>() },
            constraints: table =>
            {
                table.PrimaryKey("PK_SocialAccountGroupMembers", x => new { x.GroupId, x.AccountId });
                table.ForeignKey("FK_SocialAccountGroupMembers_SocialAccountGroups_GroupId", x => x.GroupId,
                    "SocialAccountGroups", "Id", principalSchema: "social", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_SocialAccountGroupMembers_SocialAccounts_AccountId", x => x.AccountId,
                    "SocialAccounts", "Id", principalSchema: "social", onDelete: ReferentialAction.Cascade);
            });
        migration.CreateTable("PublishingPresets", schema: "social",
            columns: table => new
            {
                Id = table.Column<int>().Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(maxLength: 100),
                GroupId = table.Column<int>(nullable: true),
                AutoPublish = table.Column<bool>(),
                Timing = table.Column<int>(),
                RequireApproval = table.Column<bool>(),
                DailyPostLimit = table.Column<int>(),
                MinimumIntervalMinutes = table.Column<int>(),
                WindowStart = table.Column<TimeSpan>(nullable: true),
                WindowEnd = table.Column<TimeSpan>(nullable: true),
                TimeZone = table.Column<string>(maxLength: 128),
                RetryLimit = table.Column<int>(),
                Privacy = table.Column<string>(maxLength: 40),
                CommercialDisclosure = table.Column<bool>(),
                AIContentDisclosure = table.Column<bool>(),
                CollectAnalytics = table.Column<bool>(),
                CaptionOverridesJson = table.Column<string>()
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PublishingPresets", x => x.Id);
                table.ForeignKey("FK_PublishingPresets_SocialAccountGroups_GroupId", x => x.GroupId,
                    "SocialAccountGroups", "Id", principalSchema: "social");
            });
        migration.CreateTable("PublishingPresetAccounts", schema: "social",
            columns: table => new { PresetId = table.Column<int>(), AccountId = table.Column<int>() },
            constraints: table =>
            {
                table.PrimaryKey("PK_PublishingPresetAccounts", x => new { x.PresetId, x.AccountId });
                table.ForeignKey("FK_PublishingPresetAccounts_PublishingPresets_PresetId", x => x.PresetId,
                    "PublishingPresets", "Id", principalSchema: "social", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_PublishingPresetAccounts_SocialAccounts_AccountId", x => x.AccountId,
                    "SocialAccounts", "Id", principalSchema: "social", onDelete: ReferentialAction.Cascade);
            });
        migration.CreateIndex("IX_SocialAccountGroupMembers_AccountId", "SocialAccountGroupMembers", "AccountId",
            schema: "social");
        migration.CreateIndex("IX_PublishingPresets_GroupId", "PublishingPresets", "GroupId", schema: "social");
        migration.CreateIndex("IX_PublishingPresetAccounts_AccountId", "PublishingPresetAccounts", "AccountId",
            schema: "social");
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropTable("PublishingPresetAccounts", "social");
        migration.DropTable("SocialAccountGroupMembers", "social");
        migration.DropTable("PublishingPresets", "social");
        migration.DropTable("SocialAccountGroups", "social");
    }
}
