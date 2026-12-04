using Cadastros_de_Contatos.Helper;
using Cadastros_de_Contatos.Models;
using Cadastros_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace Cadastros_de_Contatos.Controllers
{
    public class AlterarSenhaController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;
        public AlterarSenhaController(IUsuarioRepositorio usuarioRepositorio , ISessao sessao)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _sessao = sessao;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Alterar(AlterarSenhaModel alterarSenhaModel)
        {
            try
            {
                var usuarioLogado = _sessao.BuscarSessaoUsuario();
                alterarSenhaModel.Id = usuarioLogado.Id;
                if(ModelState.IsValid)
                {
                    // Criar um Metodo no Usuario repositorio para verificar se a senha atual corresponde a senha que o usuario mandou e assim alterar a senha
                    // buscar o usuario aqui na controller e fazer as verificações de igualdade
                    _usuarioRepositorio.MudarSenha(alterarSenhaModel);
                    TempData["MensagemSucesso"] = "Senha alterada com sucesso";
                    return RedirectToAction("Index", "Home");
                }

                return View("Index", alterarSenhaModel);
            }
            catch(Exception ex)
            {
                TempData["MensagemErro"] = $"Ops , ouve um erro ao tentar alterar sua senha , {ex.Message}";
                return View("Index", alterarSenhaModel);
            }
        }
    }
}
