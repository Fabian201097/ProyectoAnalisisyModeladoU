using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models.Database;

namespace ProyectoAnalisisyModelado.Controllers
{
	public class AdminController : Controller
	{
		private readonly WellnessHubContext _context;

		public AdminController(WellnessHubContext context)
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

		public IActionResult Colaboradores()
		{
			return View();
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

		// =====================================================================
		// GESTIÓN DE PERFILES
		// =====================================================================

		public async Task<IActionResult> Perfil()
		{
			var personas = await _context.Personas
				.Include(p => p.Cliente)
				.Include(p => p.Colaborador)
				.Include(p => p.TipoIdentificacion)
				.Where(p => p.Activo)
				.ToListAsync();

			return View(personas);
		}

		[HttpPost]
		public async Task<IActionResult> EditarPerfilUsuario([FromBody] EditarPerfilRequest request)
		{
			var persona = await _context.Personas.FindAsync(request.PersonaId);
			if (persona == null)
				return Json(new { success = false, mensaje = "Usuario no encontrado." });

			var datosAnteriores = System.Text.Json.JsonSerializer.Serialize(new
			{
				persona.Nombre,
				persona.PrimerApellido,
				persona.SegundoApellido,
				persona.Telefono
			});

			persona.Nombre = request.Nombre;
			persona.PrimerApellido = request.PrimerApellido;
			persona.SegundoApellido = request.SegundoApellido;
			persona.Telefono = request.Telefono;
			persona.FechaModificacion = DateTime.Now;

			_context.Auditoria.Add(new Auditorium
			{
				TipoAccionAuditoriaId = 2,
				Entidad = "Persona",
				RegistroId = request.PersonaId.ToString(),
				DatosAnteriores = datosAnteriores,
				DatosNuevos = System.Text.Json.JsonSerializer.Serialize(request),
				FechaEvento = DateTime.Now,
				PersonaId = request.PersonaId,
				Observacion = "Edición de perfil realizada por administrador"
			});

			await _context.SaveChangesAsync();
			return Json(new { success = true, mensaje = "Perfil actualizado correctamente." });
		}

		[HttpPost]
		public async Task<IActionResult> DesactivarUsuario([FromBody] AccionUsuarioRequest request)
		{
			var persona = await _context.Personas
				.Include(p => p.Cliente)
				.Include(p => p.Colaborador)
				.FirstOrDefaultAsync(x => x.PersonaId == request.PersonaId);

			if (persona == null)
				return Json(new { success = false, mensaje = "Usuario no encontrado." });

			persona.Activo = false;
			persona.FechaModificacion = DateTime.Now;

			if (persona.Cliente != null) persona.Cliente.Activo = false;
			if (persona.Colaborador != null) persona.Colaborador.Activo = false;

			_context.Auditoria.Add(new Auditorium
			{
				TipoAccionAuditoriaId = 2,
				Entidad = "Persona",
				RegistroId = request.PersonaId.ToString(),
				FechaEvento = DateTime.Now,
				PersonaId = request.PersonaId,
				Observacion = "Perfil desactivado por administrador. Datos conservados para reactivación."
			});

			await _context.SaveChangesAsync();
			return Json(new { success = true, mensaje = "Usuario desactivado. Sus datos se conservan en el sistema." });
		}

		[HttpPost]
		public async Task<IActionResult> EliminarUsuario([FromBody] AccionUsuarioRequest request)
		{
			var persona = await _context.Personas
				.Include(p => p.Cliente)
				.Include(p => p.Colaborador)
				.FirstOrDefaultAsync(x => x.PersonaId == request.PersonaId);

			if (persona == null)
				return Json(new { success = false, mensaje = "Usuario no encontrado." });

			_context.Auditoria.Add(new Auditorium
			{
				TipoAccionAuditoriaId = 3,
				Entidad = "Persona",
				RegistroId = request.PersonaId.ToString(),
				DatosAnteriores = System.Text.Json.JsonSerializer.Serialize(new
				{
					persona.Nombre,
					persona.PrimerApellido,
					persona.Telefono,
					persona.NumeroIdentificacion
				}),
				FechaEvento = DateTime.Now,
				Observacion = "Eliminación definitiva de perfil por administrador. Datos archivados."
			});

			_context.Personas.Remove(persona);
			await _context.SaveChangesAsync();
			return Json(new { success = true, mensaje = "Usuario eliminado y datos archivados correctamente." });
		}

		// =====================================================================
		// ROLES Y PERMISOS
		// =====================================================================

		public async Task<IActionResult> RolesPermisos()
		{
			var personas = await _context.Personas
				.Include(p => p.Cliente)
				.Include(p => p.Colaborador)
				.Where(p => p.Activo)
				.ToListAsync();

			return View(personas);
		}
	}

	// Clases auxiliares para recibir datos del fetch
	public class EditarPerfilRequest
	{
		public int PersonaId { get; set; }
		public string Nombre { get; set; } = string.Empty;
		public string PrimerApellido { get; set; } = string.Empty;
		public string? SegundoApellido { get; set; }
		public string? Telefono { get; set; }
	}

	public class AccionUsuarioRequest
	{
		public int PersonaId { get; set; }
	}
}