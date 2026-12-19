using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MediFast.Web.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SessionAuthorizeAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!MediFastSession.Activa(context.HttpContext))
        {
            context.HttpContext.Session.Clear();
            context.HttpContext.Response.Cookies.Delete("MediFastToken");
            context.HttpContext.Session.SetString("Mensaje", "Su sesión expiró. Inicie sesión de nuevo para continuar.");
            context.Result = new RedirectToActionResult("Login", "Cuenta", null);
        }
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SessionRoleAttribute(string role) : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!MediFastSession.Activa(context.HttpContext))
        {
            context.Result = new RedirectToActionResult("Login", "Cuenta", null);
            return;
        }
        var roles = context.HttpContext.Session.GetString("Roles") ?? string.Empty;
        if (!roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Contains(role, StringComparer.OrdinalIgnoreCase))
            context.Result = new RedirectToActionResult("Index", "Home", null);
    }
}

internal static class MediFastSession
{
    internal static bool Activa(HttpContext context)
    {
        var session = context.Session;
        if (string.IsNullOrWhiteSpace(session.GetString("UsuarioId")) ||
            string.IsNullOrWhiteSpace(context.Request.Cookies["MediFastToken"]))
            return false;

        if (!DateTimeOffset.TryParse(session.GetString("TokenExpiraUtc"), out var vence))
            return false;

        return vence > DateTimeOffset.UtcNow;
    }
}
