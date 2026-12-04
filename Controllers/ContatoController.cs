using Cadastros_de_Contatos.Filters;
using Cadastros_de_Contatos.Helper;
using Cadastros_de_Contatos.Models;
using Cadastros_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace Cadastros_de_Contatos.Controllers
{
    [PaginaParaUsuarioLogado]
    public class ContatoController : Controller
    {
        private readonly IContatoRepositorio _contatoRepositorio;
        private readonly ISessao _sessao;
        public ContatoController(IContatoRepositorio contatoRepositorio , ISessao sessao)
        {
            _contatoRepositorio = contatoRepositorio;
            _sessao = sessao;
        }
        public IActionResult Index()
        {
            var usuarioLogado = _sessao.BuscarSessaoUsuario();
            var contatos = _contatoRepositorio.BuscarTodos(usuarioLogado.Id);
            return View(contatos);
        }

        public IActionResult Criar()
        {
            return View();
        }

        public IActionResult Editar(int id)
        {
            var contato = _contatoRepositorio.BuscarPorId(id);
            return View(contato);
        }

        public IActionResult ApagarConfirmacao(int id)
        {
            var contato = _contatoRepositorio.BuscarPorId(id);
            return View(contato);
        }
     
        public IActionResult Apagar(int id)
        {
            try
            {
                var contato = _contatoRepositorio.BuscarPorId(id);
                _contatoRepositorio.DeletarPorId(contato);
                TempData["MensagemSucesso"] = "Contato Deletado com Sucesso";
                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                TempData["MensagemErro"] = $"Erro ao excluir Contato {ex.Message}";
                return RedirectToAction("Index");
            }
            
        }
        [HttpPost]
        public IActionResult Criar(ContatoModel contato)
        {
            try
            {
                
                
                if (ModelState.IsValid)
                {
                    var usuarioLogado = _sessao.BuscarSessaoUsuario();
                    contato.UsuarioId = usuarioLogado.Id;
                    _contatoRepositorio.Adicionar(contato);
                    TempData["MensagemSucesso"] = $"Contato salvo com Sucesso! {contato.Nome}";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["MensagemErro"] = $"Erro Contato invalido ";
                }

                return View(contato);
            }
            catch(Exception ex)
            {
                TempData["MensagemErro"] = $"Erro ao Salvar Contato {ex.Message}";
                return View(contato);
            }
        }
        [HttpPost]
        public IActionResult Editar(ContatoModel contato)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var usuarioLogado = _sessao.BuscarSessaoUsuario();
                    contato.UsuarioId = usuarioLogado.Id;
                    _contatoRepositorio.Editar(contato);
                    TempData["MensagemSucesso"] = $"Contato salvo com Sucesso! {contato.Nome}";
                    return RedirectToAction("Index");
                }
                return View(contato);
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Erro ao Salvar Contato {ex.Message}";
                return View(contato);
            }
           
           
        }
    }
}
