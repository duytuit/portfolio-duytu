using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioMvc.Modules.SocialPublishing;
using PortfolioMvc.Modules.Users.Models;

namespace PortfolioMvc.Controllers;

[Authorize(Policy = SocialPublishingModule.Policy)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AdminController : Controller
{
    [HttpGet("/admin")]
    [HttpGet("/admin/dashboard")]
    public IActionResult Index() => User.IsInRole(AdminUser.SuperAdmin) || User.IsInRole(AdminUser.Administrator)
        ? RedirectToAction("Index", "Users")
        : RedirectToAction("Index", "SocialPublishing");

    [AllowAnonymous, HttpGet("/" + SocialPublishingModule.RoutePrefix + "/login")]
    public IActionResult LegacyLogin(string? returnUrl) =>
        RedirectToAction("Login", "SocialPublishing", new { returnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null });
}
