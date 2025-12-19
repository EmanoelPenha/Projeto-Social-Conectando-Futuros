using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace COGNITA.Filters
{
    public class AuthFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Permite ações com [AllowAnonymous]
            var permiteAnonimo =
                context.ActionDescriptor.EndpointMetadata
                    .OfType<AllowAnonymousAttribute>()
                    .Any();

            if (permiteAnonimo)
                return;

            var session = context.HttpContext.Session;
            // Aceitar diferentes chaves de sessão usadas no projeto
            var usuarioId = session.GetString("UsuarioId")
                            ?? session.GetString("UserId")
                            ?? session.GetString("UserEmail");

            if (string.IsNullOrEmpty(usuarioId))
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
