using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ProyectoAnalisisyModelado.Controllers
{
    [Authorize(Roles = "Colaborador")]
    public class ColaboradorController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public ColaboradorController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST + token: cierra la sesión real de ASP.NET Identity.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarSesion()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
