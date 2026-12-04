using Cadastros_de_Contatos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Cadastros_de_Contatos.Filters
{
    public class PaginaParaUsuarioLogado : ActionFilterAttribute
    {
        // Usando o ActionFilter Para Bloquer acesso de usuarios não logados as controllers
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string sessapUsuario = context.HttpContext.Session.GetString("sessaoUsaurioLogado");

            if(string.IsNullOrEmpty(sessapUsuario))
            {
                context.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "login" }, { "action", "index" } });
            }
            else
            {
                var usuario = JsonConvert.DeserializeObject<UsuarioModel>(sessapUsuario);
                if(usuario == null)
                {
                    context.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "login" }, { "action", "index" } });
                }

            }

            base.OnActionExecuting(context);

        }
    }
}
