using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ProyectoAnalisisyModelado.Controllers
{
    [Authorize(Roles = "Colaborador")]
    public class ColaboradorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}