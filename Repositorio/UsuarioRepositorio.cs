using Cadastros_de_Contatos.Data;
using Cadastros_de_Contatos.Helper;
using Cadastros_de_Contatos.Models;
using Microsoft.EntityFrameworkCore;

namespace Cadastros_de_Contatos.Repositorio
{

    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly BancoContext _context;
        public UsuarioRepositorio(BancoContext context)
        {
            _context = context;
        }
        public UsuarioModel Adicionar(UsuarioModel usuario)
        {
            usuario.DataCadastro = DateTime.Now;
            usuario.SetSenhaHash();
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return usuario;
        }

        public UsuarioModel BuscarPorEmaileLogin(string login, string email)
        {
           return  _context.Usuarios.FirstOrDefault(x => x.Email.ToUpper() == email.ToUpper() && x.Login.ToUpper() == login.ToUpper());
        }
        public UsuarioModel BuscarPorId(int id)
        {
            return _context.Usuarios.FirstOrDefault(x => x.Id == id);
        }
        public UsuarioModel BuscarPorLogin(string login)
        {
            return _context.Usuarios.FirstOrDefault(x => x.Login.ToUpper() == login.ToUpper());
        }
        public List<UsuarioModel> BuscarTodos()
        {
            return _context.Usuarios
                .Include(x => x.Contatos)
                .ToList();
        }
        public bool DeletarPorId(UsuarioModel id)
        {
            var usuarioDB = _context.Usuarios.FirstOrDefault(x => x.Id == id.Id);
            if(usuarioDB != null)
            {
                _context.Usuarios.Remove(usuarioDB);
                _context.SaveChanges();
                return true;
            }
            return false;
        }
        public UsuarioModel Editar(UsuarioModel usuario)
        {
            var usuarioDB = _context.Usuarios.FirstOrDefault(x => x.Id == usuario.Id);
            if (usuarioDB != null)
            {
                usuarioDB.Nome = usuario.Nome;
                usuarioDB.Email = usuario.Email;
                usuarioDB.Login = usuario.Login;
                usuarioDB.Perfil = usuario.Perfil;
                usuarioDB.DataUltimaAlteracao = DateTime.Now;

                _context.Usuarios.Update(usuarioDB);
                _context.SaveChanges();
                return usuarioDB;
            }

            return usuarioDB;
        }
        public UsuarioModel AlterarSenha(string novaSenha , RedefinirSenhaModel usuario)
        {
            if (string.IsNullOrEmpty(novaSenha)) return null;
            var usuarioDb = BuscarPorEmaileLogin(usuario.Login, usuario.Email);
            if(usuarioDb != null)
            {
                usuarioDb.Senha = novaSenha.GerarHash();
                usuarioDb.DataUltimaAlteracao = DateTime.Now;
                _context.Usuarios.Update(usuarioDb);
                _context.SaveChanges();
                return usuarioDb;
            }
            return usuarioDb;
        }

        public UsuarioModel MudarSenha(AlterarSenhaModel alterarSenhaModel)
        {
            var usuarioDb = BuscarPorId(alterarSenhaModel.Id);

            if (usuarioDb == null) throw new Exception("Houve um erro na atualização da senha , usuário não encontrado!");
            if (!usuarioDb.SenhaValida(alterarSenhaModel.SenhaAtual)) throw new Exception("Senha inválida");

            if (usuarioDb.SenhaValida(alterarSenhaModel.NovaSenha)) throw new Exception("Nova senha deve ser diferente da senha atual");

            usuarioDb.SetNovaSenha(alterarSenhaModel.NovaSenha);
            usuarioDb.DataUltimaAlteracao = DateTime.Now;
            _context.Usuarios.Update(usuarioDb);
            _context.SaveChanges();
            return usuarioDb;
           
        }
    }
}
