using Cadastros_de_Contatos.Controllers;
using Cadastros_de_Contatos.Models;

namespace Cadastros_de_Contatos.Repositorio
{
    public interface IContatoRepositorio : IRepositorio<ContatoModel>
    {
        List<ContatoModel> BuscarTodos(int usuarioId);
    }
}
