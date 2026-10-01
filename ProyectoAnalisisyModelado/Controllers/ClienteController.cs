using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models.Database;

namespace ProyectoAnalisisyModelado.Controllers
{
	public class ClienteController : Controller
	{
		private readonly WellnessHubContext _context;

		public ClienteController(WellnessHubContext context)
		{
			_context = context;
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

		// =====================================================================
		// PERFIL DE CLIENTE
		// =====================================================================

		public async Task<IActionResult> Perfil()
		{
			var clienteId = ObtenerClienteIdSesion();

			var cliente = await _context.Clientes
				.Include(c => c.ClienteNavigation)
					.ThenInclude(p => p.TipoIdentificacion)
				.Include(c => c.Cita)
					.ThenInclude(c => c.EstadoCita)
				.Include(c => c.MembresiaClientes)
				.FirstOrDefaultAsync(c => c.ClienteId == clienteId);

			if (cliente == null)
				return RedirectToAction("Index");

			return View(cliente);
		}

		[HttpPost]
		public async Task<IActionResult> ActualizarPerfil([FromBody] ActualizarPerfilClienteRequest request)
		{
			// Validación de formato en servidor (escenario 2)
			var regexTel = new System.Text.RegularExpressions.Regex(@"^\d{4}-\d{4}$");
			if (!regexTel.IsMatch(request.Telefono ?? ""))
				return Json(new { success = false, mensaje = "Formato de teléfono inválido. Use el formato 0000-0000." });

			var persona = await _context.Personas.FindAsync(request.PersonaId);
			if (persona == null)
				return Json(new { success = false, mensaje = "Usuario no encontrado." });

			persona.Telefono = request.Telefono;
			persona.FechaModificacion = DateTime.Now;

			await _context.SaveChangesAsync();
			return Json(new { success = true, mensaje = "Información actualizada correctamente." });
		}

		// Ajustar según cómo el equipo maneja la sesión
		private int ObtenerClienteIdSesion()
		{
			// Ejemplo: return int.Parse(HttpContext.Session.GetString("ClienteId") ?? "1");
			return 1;
		}
	}

	public class ActualizarPerfilClienteRequest
	{
		public int PersonaId { get; set; }
		public string? Telefono { get; set; }
	}
}