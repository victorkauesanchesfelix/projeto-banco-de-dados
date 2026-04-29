using Microsoft.AspNetCore.Mvc;

namespace banco_de_dados.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
