using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SistemaPresupuestos.Filtros;

public class SoloAdminAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var usuario = session.GetString("Usuario");
        var rol = session.GetString("Rol");

        // Si no inició sesión, lo manda al Login
        if (string.IsNullOrEmpty(usuario))
        {
            context.Result = new RedirectToActionResult("Index", "Login", null);
            return;
        }

        // Si está logueado pero NO es Admin, le niega el acceso
        if (rol != "Admin")
        {
            context.Result = new ViewResult { ViewName = "SinPermiso" };
        }
    }
}