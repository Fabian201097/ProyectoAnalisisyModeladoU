using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;

namespace ProyectoAnalisisyModelado.Controllers
{
    public class HomeController : Controller
    {
        private readonly WellnessHubContext _context;

        public HomeController(WellnessHubContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cantidadClientes = await _context.Clientes.CountAsync();

            ViewBag.CantidadClientes = cantidadClientes;

            return View();
        }
    }
}
