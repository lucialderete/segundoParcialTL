using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TP_repaso2025.Filters
{
    // Filtro: si el rol de la sesion no coincide muestra la vista AccesoDenegado (403)
    // Se usa junto con [RequiereLogin]
    public class RequiereRolAttribute : ActionFilterAttribute
    {
        private readonly string _rol;
        public RequiereRolAttribute(string rol)
        {
            _rol = rol;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetString("Rol") != _rol)
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Result = new ViewResult { ViewName = "AccesoDenegado" };
            }
        }
    }
}
