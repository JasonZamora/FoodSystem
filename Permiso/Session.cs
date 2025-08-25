using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FoodSystem.Permiso
{
    public class Session : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Verificar si la sesión "Correo" está vacía
            var correo = context.HttpContext.Session.GetString("Correo");

            if (string.IsNullOrEmpty(correo))
            {
                // Redirigir al login si no hay sesión
                context.Result = new RedirectToActionResult("Login", "Cliente", null);
            }

            base.OnActionExecuting(context);
        }
    }
}
