using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Cadastros_de_Contatos.Models;
using Cadastros_de_Contatos.Filters;

namespace Cadastros_de_Contatos.Controllers;

[PaginaParaUsuarioLogado]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
