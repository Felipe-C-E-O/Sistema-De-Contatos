using Cadastros_de_Contatos.Filters;
using Cadastros_de_Contatos.Models;
using Cadastros_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace Cadastros_de_Contatos.Controllers
{
    [PaginaParaUsuarioLogado]
    [PaginaRestritaSomenteAdm]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        public UsuarioController(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }
        public IActionResult Index()
        {
            var usuarios = _usuarioRepositorio.BuscarTodos();
            return View(usuarios);
                
        }
        public IActionResult Editar(int id)
        {
            var usuario = _usuarioRepositorio.BuscarPorId(id);
            return View(usuario);
        }
        public IActionResult Criar()
        {
            return View();
        }
        public IActionResult ApagarConfirmacao(int id)
        {
            var usuario = _usuarioRepositorio.BuscarPorId(id);
            if(usuario == null)
                return NotFound();
            return View(usuario);
        }

        public IActionResult Apagar(int id)
        {
            try
            {
                var contato = _usuarioRepositorio.BuscarPorId(id);
                _usuarioRepositorio.DeletarPorId(contato);
                TempData["MensagemSucesso"] = "Usuario Deletado com Sucesso";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Erro ao excluir Usuario {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Criar(UsuarioModel usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _usuarioRepositorio.Adicionar(usuario);
                    TempData["MensagemSucesso"] = $"Usuario salvo com Sucesso! {usuario.Nome}";
                    return RedirectToAction("Index");
                }
                return View(usuario);
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Erro ao Salvar Usuario {ex.Message}";
                return View(usuario);
            }
        }

        [HttpPost]
        public IActionResult Editar(UsuarioModel usuario)
        {
            try
            {
                ModelState.Remove("Senha");
                if(ModelState.IsValid)
                {
                    _usuarioRepositorio.Editar(usuario);
                    TempData["MensagemSucesso"] = $"Usuario salvo com Sucesso {usuario.Login}";
                    return RedirectToAction("Index");
                }
                return View(usuario);
            }
            catch(Exception ex)
            {
                TempData["MensagemErro"] = $"Erro ao Salvar Usuario {ex.Message}";
                return View(usuario);
            }

         
        }
    }
}
