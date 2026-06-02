using InnomateApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace InnomateApp.API.Middleware;

/// <summary>
/// Ensures authenticated requests include a valid tenant_id claim so global EF filters cannot run with TenantId 0.
/// </summary>
public class TenantContextMiddleware
{
    private readonly RequestDelegate _next;

    public TenantContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantProvider tenantProvider)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() != null)
        {
            await _next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tenantId = tenantProvider.GetTenantId();
            if (tenantId <= 0)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Invalid or missing tenant context."
                });
                return;
            }
        }

        await _next(context);
    }
}
