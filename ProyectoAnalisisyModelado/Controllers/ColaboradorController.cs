using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models.Database;

namespace ProyectoAnalisisyModelado.Controllers
{
	public class ColaboradorController : Controller
	{
		private readonly WellnessHubContext _context;

		public ColaboradorController(WellnessHubContext context)
		{
			_context = context;
		}

		public IActionResult Index()
		{
			return View();
		}

		// GET: /Colaborador/Perfil
		// Escenario 1: ver perfil profesional
		public async Task<IActionResult> Perfil()
		{
			var colaboradorId = ObtenerColaboradorIdSesion();

			var colaborador = await _context.Colaboradors
				.Include(c => c.ColaboradorNavigation)
					.ThenInclude(p => p.TipoIdentificacion)
				.Include(c => c.ColaboradorEspecialidads)
					.ThenInclude(ce => ce.Especialidad)
				.FirstOrDefaultAsync(c => c.ColaboradorId == colaboradorId);

			if (colaborador == null)
				return RedirectToAction("Index");

			return View(colaborador);
		}

		// POST: /Colaborador/ActualizarPerfil
		// Escenario 1: guardar especialidad, certificaciones y descripción
		[HttpPost]
		public async Task<IActionResult> ActualizarPerfil(int colaboradorId, string telefono, string descripcionProfesional)
		{
			// Validación de formato de teléfono en servidor (igual que cliente)
			var regexTel = new System.Text.RegularExpressions.Regex(@"^\d{4}-\d{4}$");
			if (!regexTel.IsMatch(telefono))
				return Json(new { success = false, mensaje = "Formato de teléfono inválido. Use el formato 0000-0000." });

			var colaborador = await _context.Colaboradors
				.Include(c => c.ColaboradorNavigation)
				.FirstOrDefaultAsync(c => c.ColaboradorId == colaboradorId);

			if (colaborador == null)
				return Json(new { success = false, mensaje = "Colaborador no encontrado." });

			colaborador.DescripcionProfesional = descripcionProfesional;
			colaborador.ColaboradorNavigation.Telefono = telefono;
			colaborador.ColaboradorNavigation.FechaModificacion = DateTime.Now;

			await _context.SaveChangesAsync();

			return Json(new { success = true, mensaje = "Perfil profesional actualizado correctamente." });
		}

		// POST: /Colaborador/CambiarContrasena
		// Escenario 3: cambio de contraseña con validación
		[HttpPost]
		public async Task<IActionResult> CambiarContrasena(int personaId, string contrasenaNueva)
		{
			if (contrasenaNueva.Length < 8)
				return Json(new { success = false, mensaje = "La contraseña debe tener al menos 8 caracteres." });

			// Aquí va la logica real de cambio de contraseña según el sistema de auth del proyecto (FABIAN)
			// se me ocurre algo como ASP.NET Identity: await _userManager.ChangePasswordAsync(...)

			return Json(new { success = true, mensaje = "Contraseña actualizada exitosamente." });
		}

		// Método auxiliar — La lógica real de sesión del proyecto
		private int ObtenerColaboradorIdSesion()
		{
			// Ejemplo: return int.Parse(HttpContext.Session.GetString("ColaboradorId") ?? "1");
			return 1;
		}
	}
}
