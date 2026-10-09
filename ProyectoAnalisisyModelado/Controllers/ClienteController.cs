using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.ViewModel;

namespace ProyectoAnalisisyModelado.Controllers
{
    public class ClienteController:Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ClienteController(
        AppDbContext context,
        UserManager<IdentityUser> userManager)
        {
            _context = context;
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

        [Authorize]
        public async Task<IActionResult> Perfil()
        {
            // Obtener el ID del usuario autenticado
            var idUsuario = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(idUsuario))
            {
                return Challenge();
            }

            // Buscar al cliente asociado con ese usuario
            var cliente = await _context.Clientes
                .AsNoTracking()
                .Where(c => c.IdUsuario == idUsuario)
                .Select(c => new PerfilViewModel
                {
                    IdCliente = c.IdCliente,
                    NombreCliente = c.NombreCliente,
                    ApellidosCliente = c.ApellidosCliente,
                    CorreoCliente = c.CorreoCliente,
                    TelefonoCliente = c.TelefonoCliente,
                    FechaNacimientoCliente = c.FechaNacimientoCliente,
                    GeneroCliente = c.GeneroCliente,
                    DireccionCliente = c.DireccionCliente,

                    NombreMembresia = c.ClienteMembresias
                        .OrderByDescending(m => m.FechaVencimiento)
                        .Select(m => m.TipoMembresia.NombreMembresia)
                        .FirstOrDefault(),

                    EstadoMembresia = c.ClienteMembresias
                        .OrderByDescending(m => m.FechaVencimiento)
                        .Select(m => m.EstadoMembresia.NombreEstado)
                        .FirstOrDefault(),

                    FechaInicioMembresia = c.ClienteMembresias
                        .OrderByDescending(m => m.FechaVencimiento)
                        .Select(m => (DateTime?)m.FechaInicio)
                        .FirstOrDefault(),

                    FechaVencimientoMembresia = c.ClienteMembresias
                        .OrderByDescending(m => m.FechaVencimiento)
                        .Select(m => (DateTime?)m.FechaVencimiento)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            if (cliente == null)
            {
                return NotFound(
                    "No se encontró el perfil asociado a tu cuenta.");
            }

            return View(cliente);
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
    }
}
