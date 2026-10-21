using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {

            return View();

        }
        public IActionResult Consultas()
        {
            return View();
        }
        public IActionResult Promociones()
        {
            return View();
        }
        public IActionResult Biblioteca()
        {
            return View();
        }

        public IActionResult Perfil()
        {
            return View();
        }
        public IActionResult Membresia()
        {
            return View();
        }
        public IActionResult Pagos()
        {
            return View();
        }
        public IActionResult Facturacion()
        {
            return View();
        }
        public IActionResult Citas()
        {
            return View();
        }
        public IActionResult Entrenamiento()
        {
            return View();
        }
        public IActionResult Nutricion()
        {
            return View();
        }
        public IActionResult Progreso()
        {
            return View();
        }
        public IActionResult Dashboard()
        {
            return View();
        }
        public IActionResult Horarios()
        {
            return View();
        }
        public IActionResult Actividades()
        {
            return View();
        }
        public IActionResult Inventario()
        {
            return View();
        }
        public IActionResult Notificaciones()
        {
            return View();
        }
        // La lista corresponde a usuarios reales en la base de datos, no datos de ejemplo.
        private async Task<IActionResult> MostrarColaboradoresAsync(CrearColaboradorViewModel modelo)
        {
            var colaboradores = await _userManager.GetUsersInRoleAsync("Colaborador");
            var nombres = new Dictionary<string, string>();
            foreach (var colaborador in colaboradores)
            {
                var claims = await _userManager.GetClaimsAsync(colaborador);
                nombres[colaborador.Id] = claims
                    .FirstOrDefault(c => c.Type == "NombreCompleto")?.Value ?? "Sin nombre registrado";
            }

            ViewBag.Colaboradores = colaboradores;
            ViewBag.NombresColaboradores = nombres;
            return View("Colaboradores", modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Colaboradores()
        {
            return await MostrarColaboradoresAsync(new CrearColaboradorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearColaborador(CrearColaboradorViewModel modelo)
        {
            if (!ModelState.IsValid)
                return await MostrarColaboradoresAsync(modelo);

            var correo = modelo.Correo.Trim();
            var existente = await _userManager.FindByEmailAsync(correo);
            if (existente != null)
            {
                ModelState.AddModelError(nameof(modelo.Correo), "Ya existe una cuenta con ese correo.");
                return await MostrarColaboradoresAsync(modelo);
            }

            var usuario = new IdentityUser
            {
                UserName = correo,
                Email = correo,
                PhoneNumber = string.IsNullOrWhiteSpace(modelo.Telefono) ? null : modelo.Telefono.Trim(),
                EmailConfirmed = true
            };

            var resultadoCrear = await _userManager.CreateAsync(usuario, modelo.Password);
            if (!resultadoCrear.Succeeded)
            {
                foreach (var error in resultadoCrear.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return await MostrarColaboradoresAsync(modelo);
            }

            var resultadoRol = await _userManager.AddToRoleAsync(usuario, "Colaborador");
            if (!resultadoRol.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);
                foreach (var error in resultadoRol.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return await MostrarColaboradoresAsync(modelo);
            }

            // Guardamos el nombre como claim de Identity, sin modificar el esquema de negocio existente.
            var resultadoClaim = await _userManager.AddClaimAsync(
                usuario,
                new System.Security.Claims.Claim(
                    "NombreCompleto",
                    $"{modelo.Nombre.Trim()} {modelo.Apellidos.Trim()}"));

            if (!resultadoClaim.Succeeded)
            {
                await _userManager.RemoveFromRoleAsync(usuario, "Colaborador");
                await _userManager.DeleteAsync(usuario);
                foreach (var error in resultadoClaim.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return await MostrarColaboradoresAsync(modelo);
            }

            TempData["MensajeColaborador"] = $"La cuenta de colaborador para {modelo.Nombre.Trim()} {modelo.Apellidos.Trim()} se creó correctamente.";
            return RedirectToAction(nameof(Colaboradores));
        }
        public IActionResult Evaluaciones()
        {
            return View();
        }
        public IActionResult PlanesNutricionales()
        {
            return View();
        }
        public IActionResult Promocionesadmin()
        {
            return View();
        }
    }
}

