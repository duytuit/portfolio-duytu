using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PortfolioMvc.Controllers;

[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class StatusPageController : Controller
{
    [HttpGet("/errors/{statusCode:int:range(400,599)}")]
    [HttpHead("/errors/{statusCode:int:range(400,599)}")]
    public IActionResult Show(int statusCode)
    {
        if (statusCode != StatusCodes.Status404NotFound)
            return StatusCode(statusCode);

        Response.StatusCode = StatusCodes.Status404NotFound;
        var originalPath = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
        var admin = new PathString(originalPath).StartsWithSegments("/admin");
        return View("~/Views/Shared/NotFound.cshtml", admin);
    }
}
