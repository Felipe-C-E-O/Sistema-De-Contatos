using Cadastros_de_Contatos.Models;

namespace Cadastros_de_Contatos.Repositorio
{
    public interface IRepositorio<T> where T : class
    {
        T Adicionar(T entity);
        T Editar(T contato);
        List<T> BuscarTodos();
        T BuscarPorId(int id);
        bool DeletarPorId(T entity);
    }
}
