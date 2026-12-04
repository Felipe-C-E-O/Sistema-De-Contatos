using Cadastros_de_Contatos.Models;

namespace Cadastros_de_Contatos.Repositorio
{
    public interface IUsuarioRepositorio : IRepositorio<UsuarioModel>
    {
        UsuarioModel BuscarPorLogin(string login);
        UsuarioModel BuscarPorEmaileLogin(string login, string email);
        UsuarioModel AlterarSenha(string novaSenha,RedefinirSenhaModel usuario);
        UsuarioModel MudarSenha(AlterarSenhaModel alterarSenhaModel);
    }
}
