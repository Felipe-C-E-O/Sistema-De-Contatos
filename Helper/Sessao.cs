using Cadastros_de_Contatos.Models;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Cadastros_de_Contatos.Helper
{
    public class Sessao : ISessao
    {
        private readonly IHttpContextAccessor _HttpContext;
        public Sessao(IHttpContextAccessor httpContextAccessor)
        {
            _HttpContext = httpContextAccessor;
        }
        public UsuarioModel BuscarSessaoUsuario()
        {
            string sessaoUsuario = _HttpContext.HttpContext.Session.GetString("sessaoUsaurioLogado");
            if (string.IsNullOrEmpty(sessaoUsuario)) return null;

            return JsonConvert.DeserializeObject<UsuarioModel>(sessaoUsuario);
        }

        public void CriarSessaoUsuario(UsuarioModel usuario)
        {
            string valor = JsonConvert.SerializeObject(usuario);
            _HttpContext.HttpContext.Session.SetString("sessaoUsaurioLogado",valor);
        }

        public void RemoverSessaoUsuario()
        {
            _HttpContext.HttpContext.Session.Remove("sessaoUsaurioLogado");
        }
    }
}
