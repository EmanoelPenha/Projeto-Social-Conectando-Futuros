using COGNITA.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace COGNITA.Filters
{
    public class AutorOuAdminFilter : IActionFilter
    {
        private readonly string _paramId;

        public AutorOuAdminFilter(string paramId = "id")
        {
            _paramId = paramId;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;

            var usuarioId = session.GetString("UsuarioId");
            var isAdmin = session.GetString("IsAdmin") == "true";

            if (isAdmin) return;

            if (!context.ActionArguments.ContainsKey(_paramId))
            {
                context.Result = new ForbidResult();
                return;
            }

            var id = (int)context.ActionArguments[_paramId]!;
            var service = context.HttpContext.RequestServices
                .GetRequiredService<QuestaoService>();

            var questao = service.ObterPorId(id);

            if (questao == null || questao.AutorId != usuarioId)
            {
                context.Result = new ForbidResult();
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
