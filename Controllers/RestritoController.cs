using Cadastros_de_Contatos.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Cadastros_de_Contatos.Controllers
{
    [PaginaParaUsuarioLogado]
    public class RestritoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
