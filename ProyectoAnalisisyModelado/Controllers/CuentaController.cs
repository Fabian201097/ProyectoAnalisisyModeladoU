using Microsoft.AspNetCore.Mvc;

namespace ProyectoAnalisisyModelado.Controllers
{
    public class CuentaController : Controller
    {
        public IActionResult Registrar()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Registrar(string nombre, string correo, string telefono)
        {
            return RedirectToAction("Index", "Cliente");
        }
        public IActionResult RegistrarAdmin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult RegistrarAdmin(string nombre, string correo, string telefono)
        {
            return RedirectToAction("Index", "Admin");
        }
    }
}

