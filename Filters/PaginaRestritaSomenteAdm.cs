using Cadastros_de_Contatos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Cadastros_de_Contatos.Filters
{
    public class PaginaRestritaSomenteAdm : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Usando o ActionFilter Para Bloquer acesso de usuarios Perfil padão ai painel administrativo as controllers
            string sessaoUsuario = context.HttpContext.Session.GetString("sessaoUsaurioLogado");
            if(string.IsNullOrEmpty(sessaoUsuario))
            {
                context.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "login" }, { "action", "index" } });
            }
            else
            {
                var usuario = JsonConvert.DeserializeObject<UsuarioModel>(sessaoUsuario);
                if(usuario == null)
                {
                    context.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "login" }, { "action", "index" } });
                }

                if(usuario.Perfil != PerfilEnum.Adm)
                {
                    context.Result = new RedirectToRouteResult(new RouteValueDictionary { { "controller", "Restrito" }, { "action", "index" } });
                }
            }


            base.OnActionExecuting(context);

        }
    }
}
