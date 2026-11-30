using Microsoft.AspNetCore.Mvc;
using PortfolioMvc.Common;

namespace PortfolioMvc.Controllers;

public static class RepositoryResultExtensions
{
    public static IActionResult ToAdminAction(this RepositoryResult result, Controller controller,
        string successAction, string scheme) => result.Outcome switch
    {
        RepositoryOutcome.Success => controller.RedirectToAction(successAction),
        RepositoryOutcome.Missing => controller.NotFound(),
        RepositoryOutcome.Forbidden => controller.Forbid(scheme),
        RepositoryOutcome.Conflict => RedirectWithError(result, controller, successAction),
        _ => throw new InvalidOperationException($"Unsupported repository outcome: {result.Outcome}.")
    };

    private static IActionResult RedirectWithError(RepositoryResult result, Controller controller, string action)
    {
        controller.TempData["UserError"] = result.Message;
        return controller.RedirectToAction(action);
    }
}
