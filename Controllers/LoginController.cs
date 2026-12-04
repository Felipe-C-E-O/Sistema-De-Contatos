using Cadastros_de_Contatos.Helper;
using Cadastros_de_Contatos.Models;
using Cadastros_de_Contatos.Repositorio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop;

namespace Cadastros_de_Contatos.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;
        private readonly IEmail _email;
        public LoginController(IUsuarioRepositorio usuarioRepositorio , ISessao sessao , IEmail email)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _sessao = sessao;
            _email = email;
        }
        public IActionResult Index()
        {
            // se o usuario estiver logado redirecionar para a Home Index
            if(_sessao.BuscarSessaoUsuario()!= null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginModel loginModel)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    var usuarioLogin = _usuarioRepositorio.BuscarPorLogin(loginModel.Login);
                    if(usuarioLogin != null )
                    {
                        if(usuarioLogin.SenhaValida(loginModel.Senha))
                        {
                            _sessao.CriarSessaoUsuario(usuarioLogin);
                           return RedirectToAction("Index", "Home");
                        }

                        TempData["MensagemErro"] = $"Senha Inválida , Tente Novamente";
                    }
                    else
                    {
                        TempData["MensagemErro"] = $"Usuario e/ou Inválido(s). Por favor , tente novamente";
                    }
                    
                    
                }
                return View("Index");
            }
            catch(Exception ex)
            {
                TempData["MessageErro"] = $"Ops não conseguimos realizar seu Login {ex.Message}";
                return View("Index");
            }
        }

        public IActionResult Sair()
        {
            _sessao.RemoverSessaoUsuario();
            return RedirectToAction("Index", "Login");
        }
        public IActionResult RedefinirSenha()
        {
            return View();
        }

        [HttpPost]
        public IActionResult EnviarLinkParaRedefinirSenha(RedefinirSenhaModel redefinirSenhaModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var usuarioLogin = _usuarioRepositorio.BuscarPorEmaileLogin(redefinirSenhaModel.Login,redefinirSenhaModel.Email);
                    if (usuarioLogin != null)
                    {
                        // Gerando nova senha
                        string novaSenha = usuarioLogin.GerarNovaSenha();
                        
                        bool emailEnviado = _email.Enviar(usuarioLogin.Email, "Senha Alterada", $"Ola {usuarioLogin.Nome} sua senha foi Alterada \nSua nova senha {novaSenha}");
                        if(emailEnviado)
                        {
                            // primeiro foi tentato enviar o email se deu certo eu altero a senha do usuario
                            _usuarioRepositorio.AlterarSenha(novaSenha, redefinirSenhaModel);
                            TempData["MensagemSucesso"] = $"Enviamos para seu Email cadastrado uma nova senha.";
                        }
                        else
                        {
                            TempData["MensagemErro"] = "Ops não conseguimos enviar o email para seu contato por favor tente novamente,";
                        }

                        
                        return RedirectToAction("Index", "Login");
                    }
                    else
                    {
                        TempData["MensagemErro"] = $"Não conseguimos redefinir sua senha por favor verifique os dados informados!";
                    }


                }
                return View("Index");
            }
            catch (Exception ex)
            {
                TempData["MessageErro"] = $"Ops não conseguimos redefinir sua senha {ex.Message}";
                return View("Index");
            }
        }
    }
}
