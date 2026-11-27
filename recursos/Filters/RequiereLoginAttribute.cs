using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TP_repaso2025.Filters
{
    // Filtro: si no hay usuario en sesion redirige al login (guardando la url pedida)
    public class RequiereLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var pedido = context.HttpContext.Request;
            if (context.HttpContext.Session.GetString("Usuario") is null)
            {
                context.Result = new RedirectToActionResult("Index", "Login",
                    new { returnUrl = pedido.Path + pedido.QueryString });
            }
        }
    }
}
