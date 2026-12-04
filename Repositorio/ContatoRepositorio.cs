using Cadastros_de_Contatos.Data;
using Cadastros_de_Contatos.Models;
using Microsoft.EntityFrameworkCore;

namespace Cadastros_de_Contatos.Repositorio
{

    public class ContatoRepositorio : IContatoRepositorio
    {
        private readonly BancoContext _context;
        public ContatoRepositorio(BancoContext context)
        {
            _context = context;
        }
        public ContatoModel Adicionar(ContatoModel contato)
        {
            // Gravar no banco de Dados
            _context.Contatos.Add(contato);
            _context.SaveChanges();
            return contato;

        }

        public ContatoModel BuscarPorId(int id)
        {
           var contato = _context.Contatos.FirstOrDefault(contato => contato.Id == id);
            if(contato != null)
            {
                return contato;
            }
            return null;
        }

        public List<ContatoModel> BuscarTodos()
        {
            return _context.Contatos.ToList();
        }

        public List<ContatoModel> BuscarTodos(int usuarioId)
        {
            return _context.Contatos.Where(x => x.UsuarioId == usuarioId).ToList();
        }

        public bool DeletarPorId(ContatoModel contatoPraExcluir)
        {
            var contatoDB = BuscarPorId(contatoPraExcluir.Id);
            _context.Contatos.Remove(contatoDB);
            _context.SaveChanges();
            return true;
        }

        public ContatoModel Editar(ContatoModel ContatoEditado)
        {
            var contatoPraEditar = _context.Contatos.FirstOrDefault(contato => contato.Id == ContatoEditado.Id);
            if (contatoPraEditar != null)
            {
                contatoPraEditar.Nome = ContatoEditado.Nome;
                contatoPraEditar.Email = ContatoEditado.Email;
                contatoPraEditar.Telefone = ContatoEditado.Telefone;
                _context.Contatos.Update(contatoPraEditar);
                _context.SaveChanges();
            }

            return ContatoEditado;


            
        }
    }
}
