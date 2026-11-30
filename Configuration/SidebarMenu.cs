using PortfolioMvc.Modules.SocialPublishing;
using PortfolioMvc.Modules.Users;

namespace PortfolioMvc.Configuration;

public sealed record SidebarMenuItem(string Title, string Controller, string Action, string Policy);

public static class SidebarMenu
{
    public static IReadOnlyList<SidebarMenuItem> Items { get; } = Array.AsReadOnly(new[]
    {
        new SidebarMenuItem("Nền tảng và tài khoản", "SocialPublishing", "Index", SocialPublishingModule.Policy),
        new SidebarMenuItem("Nhóm và preset", "SocialPublishing", "Settings", SocialPublishingModule.Policy),
        new SidebarMenuItem("Lịch đăng và video", "PublishingQueue", "Index", SocialPublishingModule.Policy),
        new SidebarMenuItem("Người dùng", "Users", "Index", UsersModule.AdministratorPolicy)
    });
}
