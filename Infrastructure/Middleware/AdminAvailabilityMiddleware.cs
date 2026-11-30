namespace PortfolioMvc.Infrastructure.Middleware;

public sealed class AdminAvailabilityMiddleware
{
    private readonly RequestDelegate _next;

    public AdminAvailabilityMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {
        if (context.Request.Path.StartsWithSegments("/admin"))
        {
            context.Response.Headers["X-Robots-Tag"] = "noindex";
            if (!configuration.GetValue<bool>("SocialPublishing:Enabled"))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }
        }
        await _next(context);
    }
}
