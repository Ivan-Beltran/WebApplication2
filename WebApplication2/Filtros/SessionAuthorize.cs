using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication2.Filtros
{
    public class SessionAuthorize:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var usuario = context.HttpContext.Session.GetString("usuario");
            if (usuario == null)
            {
                context.Result=new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}
