using Cadastros_de_Contatos.Models;

namespace Cadastros_de_Contatos.Helper
{
    public interface ISessao
    {
        /* Resulmo <Summary>
          Interface para controlar a sessão do Usuario  
        */
        void CriarSessaoUsuario(UsuarioModel usuario);
        void RemoverSessaoUsuario();
        UsuarioModel BuscarSessaoUsuario();
    }
}
