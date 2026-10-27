using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.ViewModel;
using ProyectoAnalisisyModelado.Models;

namespace ProyectoAnalisisyModelado.Controllers
{
    public partial class ClienteController : Controller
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

        public async Task<IActionResult> Index()
        {
            // Mostrar el nombre real del cliente que inició sesión.
            var usuarioId = _userManager.GetUserId(User);
            string? nombreCliente = null;

            if (!string.IsNullOrEmpty(usuarioId))
            {
                nombreCliente = await _context.Personas
                    .AsNoTracking()
                    .Where(p => p.UsuarioId == usuarioId && p.Activo)
                    .Select(p => p.Nombre)
                    .FirstOrDefaultAsync();
            }

            ViewBag.NombreCliente = string.IsNullOrWhiteSpace(nombreCliente)
                ? "Cliente"
                : nombreCliente.Trim();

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

        // SCRUM-47: Consultar los datos reales de Persona para el cliente autenticado.
        [Authorize(Roles = "Cliente")]
        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            var usuarioId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(usuarioId))
                return Challenge();

            var persona = await _context.Personas
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId && p.Activo);

            if (persona == null || !await _context.Clientes
                    .AnyAsync(c => c.IdCliente == persona.PersonaId && c.CuentaActiva))
                return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

            var usuario = await _userManager.FindByIdAsync(usuarioId);
            var modelo = new PerfilViewModel
            {
                IdCliente = persona.PersonaId,
                NombreCliente = persona.Nombre,
                PrimerApellido = persona.PrimerApellido,
                SegundoApellido = persona.SegundoApellido,
                ApellidosCliente = UnirApellidos(persona.PrimerApellido, persona.SegundoApellido),
                CorreoCliente = usuario?.Email ?? string.Empty,
                TelefonoCliente = persona.Telefono,
                FechaNacimientoCliente = persona.FechaNacimiento
            };

            await CargarResumenMembresiaAsync(modelo, persona.PersonaId);
            return View(modelo);
        }

        // SCRUM-47: Guardar ÚNICAMENTE campos permitidos de la persona que inició sesión.
        [Authorize(Roles = "Cliente")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(
            [Bind("NombreCliente,PrimerApellido,SegundoApellido,TelefonoCliente,FechaNacimientoCliente")]
            PerfilViewModel modelo)
        {
            var usuarioId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(usuarioId))
                return Challenge();

            var persona = await _context.Personas
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId && p.Activo);

            if (persona == null || !await _context.Clientes
                    .AnyAsync(c => c.IdCliente == persona.PersonaId && c.CuentaActiva))
                return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

            if (modelo.FechaNacimientoCliente.HasValue &&
                modelo.FechaNacimientoCliente.Value.Date > DateTime.UtcNow.Date)
            {
                ModelState.AddModelError(nameof(modelo.FechaNacimientoCliente),
                    "La fecha de nacimiento no puede ser futura.");
            }

            if (string.IsNullOrWhiteSpace(modelo.NombreCliente))
                ModelState.AddModelError(nameof(modelo.NombreCliente), "Ingresá tu nombre.");

            if (string.IsNullOrWhiteSpace(modelo.PrimerApellido))
                ModelState.AddModelError(nameof(modelo.PrimerApellido), "Ingresá tu primer apellido.");

            if (!ModelState.IsValid)
            {
                var usuario = await _userManager.FindByIdAsync(usuarioId);
                modelo.IdCliente = persona.PersonaId;
                modelo.CorreoCliente = usuario?.Email ?? string.Empty;
                modelo.ApellidosCliente = UnirApellidos(modelo.PrimerApellido, modelo.SegundoApellido);
                await CargarResumenMembresiaAsync(modelo, persona.PersonaId);
                return View(modelo);
            }

            persona.Nombre = modelo.NombreCliente.Trim();
            persona.PrimerApellido = modelo.PrimerApellido.Trim();
            persona.SegundoApellido = string.IsNullOrWhiteSpace(modelo.SegundoApellido)
                ? null : modelo.SegundoApellido.Trim();
            persona.Telefono = string.IsNullOrWhiteSpace(modelo.TelefonoCliente)
                ? null : modelo.TelefonoCliente.Trim();
            persona.FechaNacimiento = modelo.FechaNacimientoCliente?.Date;

            await _context.SaveChangesAsync();
            TempData["PerfilActualizado"] = "Tu información personal se guardó correctamente.";
            return RedirectToAction(nameof(Perfil));
        }

        private static string UnirApellidos(string? primero, string? segundo) =>
            string.Join(" ", new[] { primero, segundo }
                .Where(x => !string.IsNullOrWhiteSpace(x)));

        private async Task CargarResumenMembresiaAsync(PerfilViewModel modelo, int clienteId)
        {
            var membresia = await _context.ClienteMembresias
                .AsNoTracking()
                .Where(m => m.IdCliente == clienteId)
                .OrderByDescending(m => m.FechaVencimiento)
                .Select(m => new
                {
                    Nombre = m.TipoMembresia.NombreMembresia,
                    Estado = m.EstadoMembresia.NombreEstado,
                    m.FechaInicio,
                    m.FechaVencimiento
                })
                .FirstOrDefaultAsync();

            if (membresia != null)
            {
                modelo.NombreMembresia = membresia.Nombre;
                modelo.EstadoMembresia = membresia.Estado;
                modelo.FechaInicioMembresia = membresia.FechaInicio;
                modelo.FechaVencimientoMembresia = membresia.FechaVencimiento;
            }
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

