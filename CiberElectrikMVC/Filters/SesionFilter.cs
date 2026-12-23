using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CiberElectrikMVC.Filters
{
    // Si no hay sesión iniciada, envía al Login (excepto en el propio Login)
    public class SesionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var controlador = context.RouteData.Values["controller"]?.ToString();
            if (controlador == "Login") return;

            if (context.HttpContext.Session.GetInt32("codemp") == null)
                context.Result = new RedirectToActionResult("Index", "Login", null);
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
